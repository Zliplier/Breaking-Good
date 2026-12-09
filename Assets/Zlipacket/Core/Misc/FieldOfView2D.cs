using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Zlipacket.Core.Misc
{
    /// <summary>
    /// Raycast-based line of sight with a drawn view mesh for a 3D project that
    /// plays like 2D (orthographic camera, side-scroller, gameplay on the XY plane).
    /// Uses 3D physics (Physics.Raycast, 3D colliders).
    ///
    /// - outerRadius : how far the vision reaches.
    /// - innerRadius : where the DRAWN mesh starts (visual only, so the cone does not pinch to a point).
    ///                 Rays are still cast from the eye, so walls inside the inner radius still block sight.
    /// - obstacleMask: layers that BLOCK vision.
    /// - targetMask  : layers that can be DETECTED (the player).
    ///
    /// Setup:
    ///  1. Add this script to your enemy / camera / turret.
    ///  2. Set obstacleMask to your wall/ground layers and targetMask to your Player layer.
    ///  3. Keep the player's layer OUT of obstacleMask.
    ///  4. Make sure obstacle colliders extend through the gameplay Z plane (the rays travel at the
    ///     enemy's Z position). Thin or offset colliders will let rays slip past.
    ///  5. (Optional) assign a transparent material to viewMaterial.
    /// </summary>
    [DisallowMultipleComponent]
    public class FieldOfView2D : MonoBehaviour
    {
        public enum AimSource
        {
            [Tooltip("Aim along transform.right. Flipping by rotating 180° on Y, or rotating on Z, both work.")]
            TransformRight,
            [Tooltip("Aim along 'manualAim'. Set it from your own movement script with SetAim().")]
            Manual
        }

        // ───────────────────────── Shape ─────────────────────────
        [Header("Shape")]
        [Tooltip("How far the line of sight reaches.")]
        [Min(0.1f)] public float outerRadius = 8f;

        [Tooltip("Where the drawn mesh starts. Visual only - detection still works from the eye.")]
        [Min(0f)] public float innerRadius = 0.5f;

        [Range(1f, 360f)] public float viewAngle = 60f;

        [Tooltip("Eye position in local space (XY). Rays start here.")]
        public Vector2 eyeOffset = new Vector2(0.3f, 1.5f);

        // ───────────────────────── Aim ─────────────────────────
        [Header("Aim")]
        public AimSource aimSource = AimSource.TransformRight;

        [Tooltip("TransformRight only: also flip the aim when the object is mirrored with negative X scale.")]
        public bool flipWithNegativeScaleX = true;

        [Tooltip("Manual only: direction the cone points (XY).")]
        public Vector2 manualAim = Vector2.right;

        // ───────────────────────── Layers ─────────────────────────
        [Header("Layers")]
        [Tooltip("Layers that block line of sight.")]
        public LayerMask obstacleMask;

        [Tooltip("Layers that can be detected (e.g. Player).")]
        public LayerMask targetMask;

        // ───────────────────────── Detection ─────────────────────────
        [Header("Detection")]
        [Tooltip("Seconds between target scans. 0 = every frame.")]
        [Min(0f)] public float detectionInterval = 0.1f;

        [Tooltip("If false, targets closer than innerRadius are ignored.")]
        public bool detectInsideInnerRadius = true;

        [Header("Proximity Sphere")]
        [Tooltip("Small sphere around the eye. Anything touching/inside it is detected regardless of view angle. 0 = off.")]
        [Min(0f)] public float proximityRadius = 0.75f;

        [Tooltip("Off: proximity detection ignores walls (catches a player overlapping the eye point). On: walls still block it.")]
        public bool proximityRequiresLineOfSight = false;

        [Header("Events (like OnTriggerEnter / Stay / Exit)")]
        [Tooltip("Fires once, the scan a target first becomes visible.")]
        public UnityEvent<Transform> OnTargetEnter;

        [Tooltip("Fires every scan (see Detection Interval) while a target stays visible. Not on the same scan as Enter.")]
        public UnityEvent<Transform> OnTargetStay;

        [Tooltip("Fires once, the scan a target stops being visible (or this component is disabled).")]
        public UnityEvent<Transform> OnTargetExit;

        // ───────────────────────── Mesh ─────────────────────────
        [Header("View Mesh")]
        [Tooltip("Optional. If empty, a child object 'View Mesh' is created automatically.")]
        public MeshFilter viewMeshFilter;
        public Material viewMaterial;
        public Color fallbackColor = new Color(1f, 0.2f, 0.2f, 0.35f);

        [Tooltip("Rays per degree. Higher = smoother edges, more cost.")]
        [Range(0.1f, 4f)] public float meshResolution = 1f;

        [Tooltip("Binary-search steps to sharpen corners of obstacles. 0 = off.")]
        [Range(0, 10)] public int edgeIterations = 5;

        [Tooltip("Distance jump between neighbouring rays that triggers edge refinement.")]
        [Min(0.01f)] public float edgeDistanceThreshold = 0.5f;

        [Tooltip("Z offset of the drawn mesh. With a camera looking along +Z, negative = closer to the camera (in front of sprites).")]
        public float meshZOffset = -0.1f;

        [Header("Sorting")]
        [Tooltip("Name of the Sorting Layer for the view mesh. Must match a layer in Project Settings > Tags and Layers > Sorting Layers.")]
        public string sortingLayerName = "Default";

        [Tooltip("Order within the sorting layer. Higher draws on top.")]
        public int sortingOrder = 0;

        // ───────────────────────── Public state ─────────────────────────
        public IReadOnlyList<Transform> VisibleTargets => _visible;
        public Transform ClosestTarget { get; private set; }
        public bool CanSeeTarget => _visible.Count > 0;

        /// <summary>World position rays start from (on the gameplay Z plane).</summary>
        public Vector3 EyePosition
        {
            get
            {
                Vector3 p = transform.TransformPoint(new Vector3(eyeOffset.x, eyeOffset.y, 0f));
                p.z = transform.position.z;
                return p;
            }
        }

        /// <summary>Call from your movement script when using AimSource.Manual (e.g. SetAim(Vector2.left)).</summary>
        public void SetAim(Vector2 direction)
        {
            if (direction.sqrMagnitude > 0.0001f) manualAim = direction.normalized;
        }

        // ───────────────────────── Internals ─────────────────────────
        private readonly List<Transform> _visible = new();
        private readonly HashSet<Transform> _visibleSet = new();
        private readonly HashSet<Transform> _previous = new();
        private readonly Collider[] _overlapBuffer = new Collider[64];
        private readonly Collider[] _proximityBuffer = new Collider[32];
        private readonly HashSet<Transform> _proximitySet = new();

        private readonly List<ViewCastInfo> _casts = new();
        private readonly List<Vector3> _vertices = new();
        private readonly List<int> _triangles = new();

        private Mesh _mesh;
        private MeshRenderer _renderer;
        private Transform _meshTransform;
        private float _timer;
        private float _baseAngle; // aim angle in degrees, 0 = +X, 90 = +Y

        private readonly struct ViewCastInfo
        {
            public readonly bool hit;
            public readonly float dist;
            public readonly float angle; // local angle relative to aim, degrees (positive = counter-clockwise)

            public ViewCastInfo(bool hit, float dist, float angle)
            {
                this.hit = hit;
                this.dist = dist;
                this.angle = angle;
            }
        }

        // ───────────────────────── Unity ─────────────────────────
        private void Awake()
        {
            SetupMesh();
        }

        private void OnValidate()
        {
            outerRadius = Mathf.Max(0.1f, outerRadius);
            innerRadius = Mathf.Clamp(innerRadius, 0f, outerRadius - 0.01f);
            ApplySorting(); // live-update while tweaking in play mode
        }

        private void Update()
        {
            _timer -= Time.deltaTime;
            if (_timer <= 0f)
            {
                _timer = detectionInterval;
                FindVisibleTargets();
            }
        }

        private void LateUpdate()
        {
            DrawFieldOfView();
        }

        private void OnDisable()
        {
            // Like a disabled collider, end every ongoing "Enter" with an "Exit"
            for (int i = _visible.Count - 1; i >= 0; i--)
            {
                Transform t = _visible[i];
                _visible.RemoveAt(i);
                _visibleSet.Remove(t);
                if (t != null) OnTargetExit?.Invoke(t);
            }
            ClosestTarget = null;
        }

        private void OnDestroy()
        {
            if (_mesh != null) Destroy(_mesh);
        }

        // ───────────────────────── Setup ─────────────────────────
        private void SetupMesh()
        {
            if (viewMeshFilter == null)
            {
                var go = new GameObject("View Mesh");
                go.transform.SetParent(transform, false);
                viewMeshFilter = go.AddComponent<MeshFilter>();
                var mr = go.AddComponent<MeshRenderer>();
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                mr.receiveShadows = false;

                if (viewMaterial != null)
                {
                    mr.sharedMaterial = viewMaterial;
                }
                else
                {
                    // Sprites/Default works in Built-in, URP and HDRP, supports transparency and is double-sided.
                    var mat = new Material(UnityEngine.Shader.Find("Sprites/Default")) { color = fallbackColor };
                    mr.sharedMaterial = mat;
                }
            }

            _meshTransform = viewMeshFilter.transform;
            _mesh = new Mesh { name = "View Mesh 2D" };
            _mesh.MarkDynamic();
            viewMeshFilter.sharedMesh = _mesh;

            _renderer = viewMeshFilter.GetComponent<MeshRenderer>();
            ApplySorting();
        }

        /// <summary>Applies sortingLayerName / sortingOrder to the view mesh renderer. Call again after changing them at runtime.</summary>
        public void ApplySorting()
        {
            if (_renderer == null) return;

            int id = SortingLayer.NameToID(sortingLayerName);
            if (!SortingLayer.IsValid(id))
            {
                Debug.LogWarning($"[FieldOfView2D] Sorting layer '{sortingLayerName}' does not exist. Using 'Default'.", this);
                id = SortingLayer.NameToID("Default");
            }

            _renderer.sortingLayerID = id;
            _renderer.sortingOrder = sortingOrder;
        }

        // ───────────────────────── Aim ─────────────────────────
        private Vector2 GetAimDirection()
        {
            Vector3 d;

            if (aimSource == AimSource.Manual)
            {
                d = manualAim;
            }
            else
            {
                d = transform.right;
                if (flipWithNegativeScaleX && transform.lossyScale.x < 0f) d = -d;
            }

            d.z = 0f;
            if (d.sqrMagnitude < 0.0001f) return Vector2.right;
            return ((Vector2)d).normalized;
        }

        private void UpdateAim()
        {
            Vector2 aim = GetAimDirection();
            _baseAngle = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;
        }

        private Vector3 DirFromAngle(float localAngleDeg)
        {
            float a = (_baseAngle + localAngleDeg) * Mathf.Deg2Rad;
            return new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
        }

        // ───────────────────────── Detection ─────────────────────────
        private void FindVisibleTargets()
        {
            UpdateAim();

            _previous.Clear();
            _previous.UnionWith(_visibleSet);
            _visible.Clear();
            _visibleSet.Clear();
            ClosestTarget = null;

            Vector3 origin = EyePosition;
            Vector3 aim = DirFromAngle(0f);
            float halfAngle = viewAngle * 0.5f;
            float closestSqr = float.MaxValue;

            // Proximity sphere: anything whose collider touches this small sphere around the eye is detected
            // regardless of view angle or the (undrawn) inner radius. An overlap is used instead of a cast
            // because casts never report colliders they start inside, which is exactly the case here.
            _proximitySet.Clear();
            if (proximityRadius > 0f)
            {
                int pCount = Physics.OverlapSphereNonAlloc(
                    origin, Mathf.Min(proximityRadius, outerRadius), _proximityBuffer,
                    targetMask, QueryTriggerInteraction.Ignore);

                for (int i = 0; i < pCount; i++)
                    _proximitySet.Add(_proximityBuffer[i].transform);
            }

            int count = Physics.OverlapSphereNonAlloc(
                origin, outerRadius, _overlapBuffer, targetMask, QueryTriggerInteraction.Ignore);

            for (int i = 0; i < count; i++)
            {
                Collider col = _overlapBuffer[i];
                Transform target = col.transform;
                if (_visibleSet.Contains(target)) continue; // already confirmed via another collider

                // Flatten the target onto the gameplay plane so rays stay on XY
                Vector3 targetPoint = col.bounds.center;
                targetPoint.z = origin.z;

                Vector3 toTarget = targetPoint - origin;
                float dist = toTarget.magnitude;

                bool inProximity = _proximitySet.Contains(target);

                if (!inProximity)
                {
                    if (dist > outerRadius) continue;
                    if (!detectInsideInnerRadius && dist < innerRadius) continue;

                    // Angle check (skip if basically on top of us)
                    if (dist > 0.01f && Vector3.Angle(aim, toTarget) > halfAngle) continue;
                }

                // Line-of-sight check: anything on the obstacle layers between us and the target blocks it.
                // Proximity hits skip this unless proximityRequiresLineOfSight is on.
                if ((!inProximity || proximityRequiresLineOfSight) && dist > 0.01f &&
                    Physics.Raycast(origin, toTarget / dist, dist, obstacleMask, QueryTriggerInteraction.Ignore))
                    continue;

                _visible.Add(target);
                _visibleSet.Add(target);

                float sqr = toTarget.sqrMagnitude;
                if (sqr < closestSqr)
                {
                    closestSqr = sqr;
                    ClosestTarget = target;
                }
            }

            // Enter (first scan visible) or Stay (visible on consecutive scans)
            for (int i = 0; i < _visible.Count; i++)
            {
                Transform t = _visible[i];
                if (_previous.Contains(t)) OnTargetStay?.Invoke(t);
                else OnTargetEnter?.Invoke(t);
            }

            // Exit (was visible last scan, not anymore)
            foreach (var t in _previous)
                if (t != null && !_visibleSet.Contains(t)) OnTargetExit?.Invoke(t);
        }

        // ───────────────────────── Mesh drawing ─────────────────────────
        private void DrawFieldOfView()
        {
            if (_mesh == null) return;

            UpdateAim();
            Vector3 origin = EyePosition;

            int stepCount = Mathf.Max(1, Mathf.RoundToInt(viewAngle * meshResolution));
            float stepAngle = viewAngle / stepCount;

            _casts.Clear();
            ViewCastInfo old = default;

            for (int i = 0; i <= stepCount; i++)
            {
                float angle = -viewAngle * 0.5f + stepAngle * i;
                ViewCastInfo cast = ViewCast(origin, angle);

                if (i > 0 && edgeIterations > 0)
                {
                    bool distJump = Mathf.Abs(old.dist - cast.dist) > edgeDistanceThreshold;
                    if (old.hit != cast.hit || (old.hit && cast.hit && distJump))
                    {
                        FindEdge(origin, old, cast, out ViewCastInfo minEdge, out ViewCastInfo maxEdge);
                        _casts.Add(minEdge);
                        _casts.Add(maxEdge);
                    }
                }

                _casts.Add(cast);
                old = cast;
            }

            // Build a strip: for each ray -> one INNER vertex and one OUTER vertex
            _vertices.Clear();
            _triangles.Clear();

            Vector3 zOffset = new Vector3(0f, 0f, meshZOffset);

            for (int i = 0; i < _casts.Count; i++)
            {
                ViewCastInfo c = _casts[i];
                Vector3 dir = DirFromAngle(c.angle);

                // If a wall is closer than innerRadius, both vertices collapse onto the wall hit point.
                float innerDist = Mathf.Min(innerRadius, c.dist);

                Vector3 innerWorld = origin + dir * innerDist + zOffset;
                Vector3 outerWorld = origin + dir * c.dist + zOffset;

                _vertices.Add(_meshTransform.InverseTransformPoint(innerWorld)); // index 2i
                _vertices.Add(_meshTransform.InverseTransformPoint(outerWorld)); // index 2i + 1
            }

            for (int i = 0; i < _casts.Count - 1; i++)
            {
                int a = 2 * i;       // inner (this ray)
                int b = 2 * i + 1;   // outer (this ray)
                int c = 2 * i + 3;   // outer (next ray)
                int d = 2 * i + 2;   // inner (next ray)

                // Angles increase counter-clockwise, so wind (a, c, b) to be clockwise
                // as seen by a camera looking along +Z.
                _triangles.Add(a); _triangles.Add(c); _triangles.Add(b);
                _triangles.Add(a); _triangles.Add(d); _triangles.Add(c);
            }

            _mesh.Clear();
            _mesh.SetVertices(_vertices);
            _mesh.SetTriangles(_triangles, 0);
            _mesh.RecalculateNormals();
        }

        private ViewCastInfo ViewCast(Vector3 origin, float localAngle)
        {
            Vector3 dir = DirFromAngle(localAngle);

            // The ray starts at the eye (NOT at innerRadius) so nothing inside the inner radius is skipped.
            if (Physics.Raycast(origin, dir, out RaycastHit hit, outerRadius, obstacleMask, QueryTriggerInteraction.Ignore))
                return new ViewCastInfo(true, hit.distance, localAngle);

            return new ViewCastInfo(false, outerRadius, localAngle);
        }

        private void FindEdge(Vector3 origin, ViewCastInfo min, ViewCastInfo max,
            out ViewCastInfo minEdge, out ViewCastInfo maxEdge)
        {
            float minAngle = min.angle;
            float maxAngle = max.angle;
            minEdge = min;
            maxEdge = max;

            for (int i = 0; i < edgeIterations; i++)
            {
                float angle = (minAngle + maxAngle) * 0.5f;
                ViewCastInfo cast = ViewCast(origin, angle);

                bool distJump = Mathf.Abs(min.dist - cast.dist) > edgeDistanceThreshold;
                if (cast.hit == min.hit && !distJump)
                {
                    minAngle = angle;
                    minEdge = cast;
                }
                else
                {
                    maxAngle = angle;
                    maxEdge = cast;
                }
            }
        }

        // ───────────────────────── Gizmos ─────────────────────────
        private void OnDrawGizmosSelected()
        {
            UpdateAim();

            Vector3 origin = EyePosition;
            float half = viewAngle * 0.5f;

            Gizmos.color = Color.yellow;
            DrawArc(origin, outerRadius, half);

            Gizmos.color = Color.cyan;
            DrawArc(origin, innerRadius, half);

            Gizmos.color = Color.yellow;
            Vector3 a = DirFromAngle(-half);
            Vector3 b = DirFromAngle(half);
            Gizmos.DrawLine(origin + a * innerRadius, origin + a * outerRadius);
            Gizmos.DrawLine(origin + b * innerRadius, origin + b * outerRadius);

            if (proximityRadius > 0f)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(origin, Mathf.Min(proximityRadius, outerRadius));
            }

            Gizmos.color = Color.red;
            foreach (var t in _visible)
                if (t != null) Gizmos.DrawLine(origin, new Vector3(t.position.x, t.position.y, origin.z));
        }

        private void DrawArc(Vector3 origin, float radius, float halfAngle)
        {
            if (radius <= 0f) return;

            const int segments = 32;
            float step = (halfAngle * 2f) / segments;
            Vector3 prev = origin + DirFromAngle(-halfAngle) * radius;

            for (int i = 1; i <= segments; i++)
            {
                Vector3 next = origin + DirFromAngle(-halfAngle + step * i) * radius;
                Gizmos.DrawLine(prev, next);
                prev = next;
            }
        }
    }
}