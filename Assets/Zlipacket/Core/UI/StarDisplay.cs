using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Zlipacket.Core.UI
{
    /// <summary>
    /// Score star display. Assign the star Images in order (left to right),
    /// then call Show(count) to reveal that many stars one after another,
    /// each scaling up from 0 to 1 with DOTween.
    /// </summary>
    public class StarDisplay : MonoBehaviour
    {
        [Header("Stars (in reveal order)")]
        [SerializeField] private List<Image> stars = new List<Image>();

        [Header("Animation")]
        [Tooltip("Wait before the first star appears.")]
        [SerializeField] private float startDelay = 0.3f;
        [Tooltip("Time between the start of one star and the next.")]
        [SerializeField] private float delayBetweenStars = 0.3f;
        [Tooltip("How long each star takes to scale from 0 to 1.")]
        [SerializeField] private float scaleDuration = 0.4f;
        [SerializeField] private Ease scaleEase = Ease.OutBack;
        [Tooltip("Also fade the star in while it scales.")]
        [SerializeField] private bool fadeIn = true;
        [Tooltip("If true, the animation follows Time.timeScale. If false, it ignores it and keeps playing even when Time.timeScale = 0 (e.g. on a paused result screen).")]
        [SerializeField] private bool affectedByTimeScale = false;

        [Header("Events")]
        [Tooltip("Invoked when each star starts appearing. Passes the star index (0-based). Good for SFX.")]
        public UnityEvent<int> onStarShown;
        [Tooltip("Invoked after the last star has finished animating.")]
        public UnityEvent onAnimationComplete;

        [Header("Testing")]
        [SerializeField, Range(0, 10)] private int testCount = 3;

        private Coroutine showRoutine;

        public int MaxStars => stars.Count;
        public bool IsPlaying => showRoutine != null;

        private void Awake()
        {
            HideAll();
        }

        private void OnDisable()
        {
            StopAnimation();
        }

        /// <summary>
        /// Show 'count' stars. Count is clamped to the number of Images in the list.
        /// </summary>
        public void Show(int count, bool animate = true)
        {
            StopAnimation();
            HideAll();

            count = Mathf.Clamp(count, 0, stars.Count);

            if (animate)
            {
                showRoutine = StartCoroutine(ShowRoutine(count));
            }
            else
            {
                for (int i = 0; i < count; i++)
                {
                    SetStarVisible(stars[i], true);
                    stars[i].transform.localScale = Vector3.one;
                    SetAlpha(stars[i], 1f);
                }
                onAnimationComplete?.Invoke();
            }
        }

        /// <summary>
        /// Hide every star and reset its scale so it is ready to animate again.
        /// </summary>
        public void HideAll()
        {
            StopAnimation();

            foreach (Image star in stars)
            {
                if (star == null) continue;

                star.transform.DOKill();
                star.DOKill();
                star.transform.localScale = Vector3.zero;
                SetAlpha(star, fadeIn ? 0f : 1f);
                SetStarVisible(star, false);
            }
        }

        private IEnumerator ShowRoutine(int count)
        {
            if (startDelay > 0f)
                yield return Wait(startDelay);

            for (int i = 0; i < count; i++)
            {
                Image star = stars[i];
                if (star == null) continue;

                SetStarVisible(star, true);
                star.transform.localScale = Vector3.zero;

                star.transform
                    .DOScale(Vector3.one, scaleDuration)
                    .SetEase(scaleEase)
                    .SetUpdate(!affectedByTimeScale);

                if (fadeIn)
                {
                    SetAlpha(star, 0f);
                    star.DOFade(1f, scaleDuration * 0.5f).SetUpdate(!affectedByTimeScale);
                }

                onStarShown?.Invoke(i);

                // Wait between stars; on the last one wait for its tween to finish instead.
                bool isLast = i == count - 1;
                yield return Wait(isLast ? scaleDuration : delayBetweenStars);
            }

            showRoutine = null;
            onAnimationComplete?.Invoke();
        }

        private void StopAnimation()
        {
            if (showRoutine != null)
            {
                StopCoroutine(showRoutine);
                showRoutine = null;
            }
        }

        private object Wait(float seconds)
        {
            return affectedByTimeScale
                ? new WaitForSeconds(seconds)
                : new WaitForSecondsRealtime(seconds);
        }

        private static void SetStarVisible(Image star, bool visible)
        {
            star.gameObject.SetActive(visible);
        }

        private static void SetAlpha(Image star, float alpha)
        {
            Color c = star.color;
            c.a = alpha;
            star.color = c;
        }

#if UNITY_EDITOR
        [ContextMenu("Test Show (Play Mode)")]
        private void TestShow()
        {
            if (Application.isPlaying)
                Show(testCount);
        }

        [ContextMenu("Test Hide (Play Mode)")]
        private void TestHide()
        {
            if (Application.isPlaying)
                HideAll();
        }
#endif
    }
}