using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Zlipacket.Core.UI
{
    /// <summary>
    /// Coverflow-style snap scroller for a Unity ScrollRect.
    /// - Item closest to the viewport center is scaled up (and optionally un-faded) and drawn on top.
    /// - Releasing / wheel-scrolling snaps the nearest item to dead center.
    /// - Works for horizontal or vertical lists and does NOT depend on pivots.
    ///
    /// Put this on the same GameObject as the ScrollRect.
    /// Content children = the items (no spacer objects needed, padding is generated automatically).
    /// </summary>
    [RequireComponent(typeof(ScrollRect))]
    public class CoverFlowManager : MonoBehaviour,
        IBeginDragHandler, IEndDragHandler, IScrollHandler, IPointerClickHandler
    {
        [Header("References")]
        [SerializeField] private ScrollRect scrollRect;
        [SerializeField] private RectTransform viewport;
        [SerializeField] private RectTransform content;

        [Header("Layout")]
        [SerializeField] private bool horizontal = true;
        [Tooltip("After building the layout, disable Layout Group + Content Size Fitter so items can be " +
                 "scaled / reordered without the layout moving them.")]
        [SerializeField] private bool freezeLayoutAfterBuild = true;
        [Tooltip("Keep the items invisible until the first build has positioned them, so they never flash at the " +
                 "edge / unscaled while the canvas is still settling. Adds a CanvasGroup to Content if it has none.")]
        [SerializeField] private bool hideUntilFirstBuild = true;

        [Header("ScrollRect Setup (applied on Awake)")]
        [SerializeField] private bool autoConfigureScrollRect = true;
        [SerializeField, Range(0.01f, 0.5f)] private float decelerationRate = 0.1f;
        [SerializeField] private float scrollSensitivity = 20f;

        [Header("Scale")]
        [SerializeField] private float maxScale = 1.25f;
        [SerializeField] private float minScale = 0.75f;
        [Tooltip("Distance (in item widths/heights) from center at which an item reaches Min Scale.")]
        [SerializeField] private float falloffItems = 1.5f;
        [Tooltip("X: 0 = far from center, 1 = at center.  Y: 0 = min, 1 = max.")]
        [SerializeField] private AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Header("Fade (optional)")]
        [SerializeField] private bool fadeNonSelected = false;
        [SerializeField, Range(0f, 1f)] private float minAlpha = 0.5f;

        [Header("Snap")]
        [Tooltip("Higher = snappier. Frame-rate independent.")]
        [SerializeField] private float snapSpeed = 12f;
        [Tooltip("Snap once speed drops below (this x item size) per second.")]
        [SerializeField] private float settleVelocityRatio = 0.5f;
        [Tooltip("Seconds to wait after the last input before snapping (also debounces mouse wheel).")]
        [SerializeField] private float snapDelay = 0.05f;

        [Header("Options")]
        [SerializeField] private bool bringCenterToFront = true;
        [Tooltip("Tapping an off-center item scrolls it to center. Buttons on off-center items pass the tap through " +
                 "only when 'Only Center Interactable' is on; otherwise call ScrollToItem() from their OnClick.")]
        [SerializeField] private bool clickToSelect = true;

        [Header("Interaction")]
        [Tooltip("Buttons / Toggles / Sliders inside items only work on the item at the center. " +
                 "Off-center items still respond to click-to-select.")]
        [SerializeField] private bool onlyCenterInteractable = false;

        [Header("Events")]
        public UnityEvent<int> onSelectionChanged;

        // ---------- Public state ----------
        /// <summary>Index of the item that was last snapped to (the "selected" item).</summary>
        public int SelectedIndex { get; private set; } = -1;
        /// <summary>Index of the item currently closest to center (live, changes while dragging).</summary>
        public int CenteredIndex { get; private set; } = -1;
        public int ItemCount => items.Count;
        public RectTransform SelectedItem =>
            (SelectedIndex >= 0 && SelectedIndex < items.Count) ? items[SelectedIndex] : null;
        public bool IsReady => isReady;

        /// <summary>When true, only the item at the center has working Buttons / Toggles / Sliders.</summary>
        public bool OnlyCenterInteractable
        {
            get => onlyCenterInteractable;
            set { onlyCenterInteractable = value; appliedInteractIndex = -2; }
        }

        // ---------- Internals ----------
        private readonly List<RectTransform> items = new List<RectTransform>();
        private readonly List<CanvasGroup> groups = new List<CanvasGroup>();
        private readonly List<Selectable[]> selectables = new List<Selectable[]>();
        private int appliedInteractIndex = -2;  // -2 = force re-apply on next frame

        private bool isReady;
        private bool isDragging;
        private bool isSnapping;
        private bool pendingSnap;
        private float snapTimer;
        private const float SnapTimeout = 1.5f; // safety net: a snap can never stay "in progress" forever
        private float lastInputTime;
        private Vector2 snapTarget;
        private float pitch = 100f;            // distance between neighbouring item centers
        private int frontIndex = -1;
        private Vector2 lastViewportSize;
        private Coroutine buildRoutine;
        private RectTransform selectedItemRef;  // lets selection survive items being added/removed
        private bool rebuildQueued;             // rebuild requested; runs in this frame's LateUpdate
        private int rebuildStartIndex = -1;
        private bool hasBuilt;                  // true after the first completed build
        private readonly List<KeyValuePair<RectTransform, int>> pendingInserts = new List<KeyValuePair<RectTransform, int>>();
        private CanvasGroup contentGroup;
        private float contentAlphaBackup = 1f;
        private bool contentHidden;
        private int queuedIndex = -1;           // ScrollToIndex() requested before the build finished

        private float SettleVelocity => settleVelocityRatio * pitch;

        // =====================================================================
        // Unity lifecycle
        // =====================================================================
        private void Reset()
        {
            scrollRect = GetComponent<ScrollRect>();
            if (scrollRect != null)
            {
                viewport = scrollRect.viewport;
                content = scrollRect.content;
            }
        }

        private void OnValidate()
        {
            appliedInteractIndex = -2; // picks up Inspector changes made during play mode
        }

        private void Awake()
        {
            if (scrollRect == null) scrollRect = GetComponent<ScrollRect>();
            if (viewport == null) viewport = scrollRect.viewport != null ? scrollRect.viewport : (RectTransform)scrollRect.transform;
            if (content == null) content = scrollRect.content;

            if (autoConfigureScrollRect) ConfigureScrollRect();
        }

        private void OnEnable()
        {
            Rebuild();
        }

        private void OnDisable()
        {
            SetAllSelectablesEnabled(true); // don't leave buttons switched off behind us
            appliedInteractIndex = -2;
            isReady = false;
            isSnapping = false;
            pendingSnap = false;
            buildRoutine = null;
            rebuildQueued = false;
        }

        private void Update()
        {
            if (!isReady || items.Count == 0) return;

            if (isSnapping)
            {
                // Stop ScrollRect from adding its own inertia / spring velocity on top of our motion.
                scrollRect.StopMovement();

                snapTimer += Time.unscaledDeltaTime;
                float t = 1f - Mathf.Exp(-snapSpeed * Time.unscaledDeltaTime);
                content.anchoredPosition = Vector2.Lerp(content.anchoredPosition, snapTarget, t);

                bool close = (content.anchoredPosition - snapTarget).sqrMagnitude < 0.25f;
                if (close || snapTimer >= SnapTimeout)
                {
                    content.anchoredPosition = snapTarget;
                    isSnapping = false;
                    scrollRect.StopMovement();
                }
            }
            else if (pendingSnap && !isDragging)
            {
                bool settled = scrollRect.velocity.magnitude < SettleVelocity;
                bool waited = Time.unscaledTime - lastInputTime >= snapDelay;

                // With Elastic, let ScrollRect finish its own spring-back first; snapping mid-spring
                // makes the two fight over the content position.
                bool inBounds = scrollRect.movementType != ScrollRect.MovementType.Elastic || !IsOutOfBounds();

                if (settled && waited && inBounds)
                    SnapTo(GetNearestIndex(), false);
            }
        }

        // Run after ScrollRect / snap moved the content so visuals never lag a frame behind.
        private void LateUpdate()
        {
            // Adds / removes / resizes requested earlier this frame are applied here, before anything is
            // rendered, so a new item never shows up at the wrong place for even one frame.
            if (rebuildQueued && isReady)
            {
                int idx = rebuildStartIndex;
                BuildNow(idx);
            }

            if (isReady) UpdateVisuals();
        }

        private void OnRectTransformDimensionsChange()
        {
            // Screen rotation / window resize: padding depends on viewport size, so rebuild.
            if (!isReady || viewport == null) return;
            Vector2 size = viewport.rect.size;
            if ((size - lastViewportSize).sqrMagnitude > 0.5f)
                Rebuild();
        }

        // =====================================================================
        // Input
        // =====================================================================
        public void OnBeginDrag(PointerEventData eventData)
        {
            isDragging = true;
            isSnapping = false;
            pendingSnap = false;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            isDragging = false;
            pendingSnap = true;
            lastInputTime = Time.unscaledTime;
        }

        public void OnScroll(PointerEventData eventData)
        {
            // Mouse wheel / trackpad: ScrollRect moves the content, we snap shortly after it stops.
            isSnapping = false;
            pendingSnap = true;
            lastInputTime = Time.unscaledTime;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!clickToSelect || !isReady) return;
            GameObject hit = eventData.pointerCurrentRaycast.gameObject;
            if (hit == null) return;

            // Climb up until we reach a direct child of Content.
            Transform t = hit.transform;
            while (t != null && t.parent != content) t = t.parent;
            if (t == null) return;

            ScrollToItem(t as RectTransform);
        }

        // =====================================================================
        // Public API
        // =====================================================================
        
        public void ScrollToIndex(int index, bool instant = false)
        {
            if (!isReady || items.Count == 0)
            {
                // Called too early (e.g. from another script's Start() right after a scene load, or before
                // any items exist): remember it and apply as soon as a build with items finishes.
                queuedIndex = index;
                return;
            }

            SnapTo(index, instant);
        }

        public void ScrollToItem(RectTransform item, bool instant = false)
        {
            int i = items.IndexOf(item);
            if (i >= 0) ScrollToIndex(i, instant);
        }

        public void Next() => ScrollToIndex(Mathf.Min(SelectedIndex + 1, items.Count - 1));
        public void Previous() => ScrollToIndex(Mathf.Max(SelectedIndex - 1, 0));

        /// <summary>Call after adding / removing items at runtime.</summary>
        public void Rebuild(int startIndex = -1)
        {
            if (!isActiveAndEnabled) return;

            // Fast path: already built and the viewport has a valid size, so there is nothing to wait for.
            // Rebuild in this frame's LateUpdate (before rendering) instead of a few frames later.
            if (isReady && HasValidViewport())
            {
                rebuildQueued = true;
                if (startIndex >= 0) rebuildStartIndex = startIndex;
                return;
            }

            // Slow path: first build / canvas still settling. Wait for a valid viewport.
            if (buildRoutine != null) StopCoroutine(buildRoutine);
            buildRoutine = StartCoroutine(BuildRoutine(startIndex));
        }

        /// <summary>Instantiate a prefab as a new item. index &lt; 0 appends to the end.</summary>
        public RectTransform AddItem(GameObject prefab, int index = -1, global::System.Action<RectTransform> setup = null)
        {
            var rt = (RectTransform)Instantiate(prefab, content).transform;
            setup?.Invoke(rt); // fill in text / images now, before the layout measures the item
            AddItem(rt, index);
            return rt;
        }

        public T AddItem<T>(T prefab, int index = -1, global::System.Action<RectTransform> setup = null) where T : Component
        {
            T item = Instantiate(prefab, content).GetComponent<T>();
            var rt = (RectTransform)item.gameObject.transform;
            setup?.Invoke(rt);
            AddItem(rt, index);
            return item;
        }

        /// <summary>Add an existing RectTransform as an item. index &lt; 0 appends to the end.</summary>
        public void AddItem(RectTransform item, int index = -1)
        {
            if (item == null || items.Contains(item)) return;

            if (item.parent != content) item.SetParent(content, false);

            // Invisible until the rebuild places it, so it can't flash at the content origin.
            // (BuildNow resets the scale and UpdateVisuals gives it its proper one.)
            item.localScale = Vector3.zero;

            // Appending needs nothing extra: the new child is already last in the hierarchy.
            // A middle insert is recorded and applied during the rebuild, so the live lists stay consistent.
            if (index >= 0)
                pendingInserts.Add(new KeyValuePair<RectTransform, int>(item, index));

            Rebuild(); // keeps the currently selected item selected
        }

        public void RemoveItem(int index, bool destroy = true)
        {
            if (index < 0 || index >= items.Count) return;
            RemoveItem(items[index], destroy);
        }

        public void RemoveItem(RectTransform item, bool destroy = true)
        {
            int i = items.IndexOf(item);
            if (i < 0) return;

            items.RemoveAt(i);

            SetSelectablesEnabled(item, true);  // restore its buttons before it goes away
            item.gameObject.SetActive(false);   // leaves the layout right now; Destroy() is only deferred
            if (destroy) Destroy(item.gameObject);

            Rebuild(); // keeps the selected item if it still exists, otherwise selects its neighbour
        }

        // =====================================================================
        // Setup
        // =====================================================================
        private void ConfigureScrollRect()
        {
            scrollRect.viewport = viewport;
            scrollRect.content = content;
            scrollRect.horizontal = horizontal;
            scrollRect.vertical = !horizontal;
            scrollRect.movementType = ScrollRect.MovementType.Elastic;
            scrollRect.elasticity = 0.1f;
            scrollRect.inertia = true;
            scrollRect.decelerationRate = decelerationRate;
            scrollRect.scrollSensitivity = scrollSensitivity;
            scrollRect.horizontalScrollbar = null;
            scrollRect.verticalScrollbar = null;
        }

        private IEnumerator BuildRoutine(int startIndex)
        {
            isReady = false;
            isSnapping = false;
            pendingSnap = false;

            if (hideUntilFirstBuild && !hasBuilt) HideContent(); // don't show unpositioned items

            yield return null; // let the Canvas compute the viewport size first

            // After a scene load the canvas / parent layouts can take a few frames to settle, and the
            // viewport may report size 0 meanwhile. Building then gives wrong padding and snapping, so
            // wait until the size is valid and unchanged between two frames.
            Vector2 prevSize = new Vector2(-1f, -1f);
            float waited = 0f;
            bool warned = false;
            while (true)
            {
                UnityEngine.Canvas.ForceUpdateCanvases();
                Vector2 size = viewport.rect.size;
                float axisSize = horizontal ? size.x : size.y;

                if (axisSize > 1f && (size - prevSize).sqrMagnitude < 0.01f) break;

                prevSize = size;
                waited += Time.unscaledDeltaTime;
                if (waited > 3f && !warned)
                {
                    warned = true;
                    Debug.LogWarning("CoverFlowManager is still waiting for the Viewport to get a valid size " +
                                     "(check anchors, parent layouts and that the Canvas is enabled).", this);
                }
                yield return null;
            }

            BuildNow(startIndex);
            buildRoutine = null;
        }

        // Synchronous build: collect items, lay them out, add centering padding, freeze, snap to selection.
        // Safe to call from LateUpdate so a change never renders in an intermediate state.
        private void BuildNow(int startIndex)
        {
            rebuildQueued = false;
            rebuildStartIndex = -1;
            isSnapping = false;
            pendingSnap = false;

            RestoreSiblingOrder();
            CollectItems();

            if (items.Count == 0)
            {
                SelectedIndex = -1;
                CenteredIndex = -1;
                selectedItemRef = null;
                hasBuilt = true;
                ShowContent();
                isReady = true; // ready, just empty: the next AddItem() can take the fast path
                return;
            }

            scrollRect.StopMovement();
            foreach (var it in items) it.localScale = Vector3.one;

            var layout = content.GetComponent<HorizontalOrVerticalLayoutGroup>();
            var fitter = content.GetComponent<ContentSizeFitter>();
            if (layout != null) layout.enabled = true;
            if (fitter != null) fitter.enabled = true;

            // Pass 1: lay out so item sizes are known. Pass 2: add padding so first/last can reach center.
            UnityEngine.Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(content);
            ApplyCenteringPadding(layout);
            LayoutRebuilder.ForceRebuildLayoutImmediate(content);

            pitch = items.Count > 1
                ? Mathf.Abs(GetOffsetFromCenter(items[1]) - GetOffsetFromCenter(items[0]))
                : GetSize(items[0]);
            pitch = Mathf.Max(1f, pitch);

            if (freezeLayoutAfterBuild)
            {
                if (fitter != null) fitter.enabled = false;
                if (layout != null) layout.enabled = false;
            }

            lastViewportSize = viewport.rect.size;
            frontIndex = -1;
            appliedInteractIndex = -2;
            isReady = true;

            int start;
            if (queuedIndex >= 0)
            {
                start = queuedIndex; // ScrollToIndex() was called before the build finished
                queuedIndex = -1;
            }
            else if (startIndex >= 0)
            {
                start = startIndex;
            }
            else
            {
                int kept = selectedItemRef != null ? items.IndexOf(selectedItemRef) : -1;
                if (kept >= 0)
                {
                    // Same item, possibly a new index: update silently, no selection event.
                    start = kept;
                    SelectedIndex = kept;
                }
                else
                {
                    // Selected item was removed (or first build): select what's now at that slot.
                    start = Mathf.Max(0, SelectedIndex);
                    SelectedIndex = -1; // force onSelectionChanged to fire
                }
            }
            SnapTo(Mathf.Clamp(start, 0, items.Count - 1), true);

            hasBuilt = true;
            ShowContent();
        }

        private bool HasValidViewport()
        {
            Vector2 s = viewport.rect.size;
            return (horizontal ? s.x : s.y) > 1f;
        }

        private void HideContent()
        {
            if (contentHidden) return;

            if (contentGroup == null)
            {
                contentGroup = content.GetComponent<CanvasGroup>();
                if (contentGroup == null) contentGroup = content.gameObject.AddComponent<CanvasGroup>();
            }

            contentAlphaBackup = contentGroup.alpha;
            contentGroup.alpha = 0f;
            contentHidden = true;
        }

        private void ShowContent()
        {
            if (!contentHidden) return;
            if (contentGroup != null) contentGroup.alpha = contentAlphaBackup;
            contentHidden = false;
        }

        private void RestoreSiblingOrder()
        {
            // We reorder siblings at runtime for draw order; put them back in logical order
            // before the Layout Group runs again, otherwise it would shuffle positions.
            items.RemoveAll(x => x == null); // items destroyed since the last build

            // Middle inserts requested via AddItem(..., index): put them at their logical position now,
            // so the sibling order below is restored around them. (Appended items need nothing.)
            if (hasBuilt)
            {
                foreach (var p in pendingInserts)
                    if (p.Key != null && !items.Contains(p.Key))
                        items.Insert(Mathf.Clamp(p.Value, 0, items.Count), p.Key);
            }
            pendingInserts.Clear();

            for (int i = 0; i < items.Count; i++)
                items[i].SetSiblingIndex(i);
        }

        private void CollectItems()
        {
            items.Clear();
            groups.Clear();
            selectables.Clear();

            foreach (Transform child in content)
            {
                if (!child.gameObject.activeSelf) continue;
                var rt = child as RectTransform;
                if (rt == null) continue;

                items.Add(rt);

                CanvasGroup cg = null;
                if (fadeNonSelected)
                {
                    cg = rt.GetComponent<CanvasGroup>();
                    if (cg == null) cg = rt.gameObject.AddComponent<CanvasGroup>();
                }
                groups.Add(cg);
                selectables.Add(rt.GetComponentsInChildren<Selectable>(true));
            }
        }

        private void ApplyCenteringPadding(HorizontalOrVerticalLayoutGroup layout)
        {
            if (layout == null || items.Count == 0) return;

            float viewSize = horizontal ? viewport.rect.width : viewport.rect.height;
            int first = Mathf.Max(0, Mathf.RoundToInt((viewSize - GetSize(items[0])) * 0.5f));
            int last = Mathf.Max(0, Mathf.RoundToInt((viewSize - GetSize(items[items.Count - 1])) * 0.5f));

            if (horizontal)
            {
                layout.padding.left = first;
                layout.padding.right = last;
            }
            else
            {
                layout.padding.top = first;
                layout.padding.bottom = last;
            }
        }

        // =====================================================================
        // Core math
        // =====================================================================
        private float GetSize(RectTransform rt) => horizontal ? rt.rect.width : rt.rect.height;

        /// <summary>
        /// Signed distance (in viewport-local units) from the viewport's visual center to the
        /// item's visual center, along the scroll axis. Independent of any pivot.
        /// </summary>
        private float GetOffsetFromCenter(RectTransform item)
        {
            Vector3 world = item.TransformPoint(item.rect.center);
            Vector3 local = viewport.InverseTransformPoint(world);
            Vector2 center = viewport.rect.center;
            return horizontal ? local.x - center.x : local.y - center.y;
        }

        // Disabling the Selectable *component* (instead of setting interactable = false) is deliberate:
        // a disabled component no longer consumes pointer events, so the click bubbles up to this
        // manager and click-to-select keeps working on off-center items.
        private void ApplyInteractable(int centerIndex)
        {
            for (int i = 0; i < selectables.Count; i++)
            {
                bool on = !onlyCenterInteractable || i == centerIndex;
                foreach (var s in selectables[i])
                    if (s != null && s.enabled != on) s.enabled = on;
            }
        }

        private void SetAllSelectablesEnabled(bool on)
        {
            foreach (var arr in selectables)
            foreach (var s in arr)
                if (s != null) s.enabled = on;
        }

        private static void SetSelectablesEnabled(RectTransform item, bool on)
        {
            foreach (var s in item.GetComponentsInChildren<Selectable>(true))
                s.enabled = on;
        }

        // Content edges vs viewport edges along the scroll axis (the same bounds ScrollRect uses).
        private void GetEdges(out float cMin, out float cMax, out float vMin, out float vMax)
        {
            Vector3 a = viewport.InverseTransformPoint(content.TransformPoint(content.rect.min));
            Vector3 b = viewport.InverseTransformPoint(content.TransformPoint(content.rect.max));
            Rect v = viewport.rect;

            if (horizontal)
            {
                cMin = Mathf.Min(a.x, b.x); cMax = Mathf.Max(a.x, b.x);
                vMin = v.xMin;              vMax = v.xMax;
            }
            else
            {
                cMin = Mathf.Min(a.y, b.y); cMax = Mathf.Max(a.y, b.y);
                vMin = v.yMin;              vMax = v.yMax;
            }
        }

        // Range of content movement (along the axis) that keeps it inside the ScrollRect bounds.
        private void GetMoveRange(out float minMove, out float maxMove)
        {
            GetEdges(out float cMin, out float cMax, out float vMin, out float vMax);
            minMove = vMax - cMax;
            maxMove = vMin - cMin;
        }

        private bool IsOutOfBounds()
        {
            GetMoveRange(out float minMove, out float maxMove);
            if (minMove > maxMove) return false; // content smaller than viewport
            return minMove > 0.5f || maxMove < -0.5f;
        }

        private int GetNearestIndex()
        {
            int best = 0;
            float bestDist = float.MaxValue;
            for (int i = 0; i < items.Count; i++)
            {
                float d = Mathf.Abs(GetOffsetFromCenter(items[i]));
                if (d < bestDist) { bestDist = d; best = i; }
            }
            return best;
        }

        private void SnapTo(int index, bool instant)
        {
            index = Mathf.Clamp(index, 0, items.Count - 1);

            selectedItemRef = items[index];

            // Moving content by -offset brings the item exactly onto the viewport center.
            float move = -GetOffsetFromCenter(items[index]);

            // Never aim outside the ScrollRect's own bounds, otherwise Elastic keeps pulling it back
            // (e.g. 0.5px of rounding in the padding is enough to make it twitch forever).
            GetMoveRange(out float minMove, out float maxMove);
            if (minMove <= maxMove) move = Mathf.Clamp(move, minMove, maxMove);

            Vector2 target = content.anchoredPosition;
            if (horizontal) target.x += move; else target.y += move;

            scrollRect.StopMovement();
            pendingSnap = false;
            snapTarget = target;
            snapTimer = 0f;

            if (instant)
            {
                content.anchoredPosition = target;
                isSnapping = false;
            }
            else
            {
                isSnapping = true;
            }

            if (index != SelectedIndex)
            {
                SelectedIndex = index;

                // A listener that isn't initialised yet (common right after a scene load) must not be
                // able to abort the build half-way, so isolate its errors.
                try { onSelectionChanged?.Invoke(index); }
                catch (global::System.Exception e) { Debug.LogException(e, this); }
            }

            if (instant) UpdateVisuals();
        }

        private void UpdateVisuals()
        {
            if (items.Count == 0) return;

            float falloff = Mathf.Max(1f, pitch * falloffItems);
            int nearest = 0;
            float nearestDist = float.MaxValue;

            for (int i = 0; i < items.Count; i++)
            {
                float dist = Mathf.Abs(GetOffsetFromCenter(items[i]));

                float t = 1f - Mathf.Clamp01(dist / falloff);   // 1 = at center, 0 = far away
                float k = scaleCurve.Evaluate(t);                // curve should go 0 -> 1
                float s = Mathf.LerpUnclamped(minScale, maxScale, k);
                items[i].localScale = new Vector3(s, s, 1f);

                if (groups[i] != null)
                    groups[i].alpha = Mathf.Lerp(minAlpha, 1f, k);

                if (dist < nearestDist) { nearestDist = dist; nearest = i; }
            }

            CenteredIndex = nearest;

            // Only touch the Selectables when the centered item actually changes.
            if (nearest != appliedInteractIndex)
            {
                appliedInteractIndex = nearest;
                ApplyInteractable(nearest);
            }

            // Only touch the hierarchy when the front item actually changes.
            if (bringCenterToFront && nearest != frontIndex)
            {
                items[nearest].SetAsLastSibling();
                frontIndex = nearest;
            }
        }
    }
}