using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SeventeenYA
{
    /// <summary>
    /// Listens to LoopManager events, fades a black overlay image to/from black.
    /// Also displays the loop number briefly on reload.
    /// </summary>
    public class LoopFader : MonoBehaviour
    {
        public Image blackOverlay;
        public Text loopNumberText;

        public float fadeOutDuration = 0.3f;
        public float fadeInDuration = 1.0f;
        public float loopNumberHoldSeconds = 0.8f;

        void OnEnable()
        {
            if (LoopManager.Instance != null)
            {
                LoopManager.Instance.OnShooterFires += HandleShooterFires;
                LoopManager.Instance.OnRoomReloaded += HandleRoomReloaded;
            }
            if (blackOverlay != null) SetAlpha(0f);
            if (loopNumberText != null) loopNumberText.gameObject.SetActive(false);
        }

        void OnDisable()
        {
            if (LoopManager.Instance != null)
            {
                LoopManager.Instance.OnShooterFires -= HandleShooterFires;
                LoopManager.Instance.OnRoomReloaded -= HandleRoomReloaded;
            }
        }

        void HandleShooterFires() { StartCoroutine(FadeTo(1f, fadeOutDuration)); }

        void HandleRoomReloaded()
        {
            StartCoroutine(ShowLoopNumberThenFadeIn());
        }

        IEnumerator ShowLoopNumberThenFadeIn()
        {
            if (loopNumberText != null && GameState.Instance != null)
            {
                loopNumberText.text = GameState.Instance.knowledge.loopCount.ToString();
                loopNumberText.gameObject.SetActive(true);
            }
            yield return new WaitForSeconds(loopNumberHoldSeconds);
            if (loopNumberText != null) loopNumberText.gameObject.SetActive(false);
            yield return FadeTo(0f, fadeInDuration);
        }

        IEnumerator FadeTo(float target, float dur)
        {
            if (blackOverlay == null) yield break;
            float start = blackOverlay.color.a;
            float t = 0f;
            while (t < dur)
            {
                t += Time.deltaTime;
                SetAlpha(Mathf.Lerp(start, target, t / dur));
                yield return null;
            }
            SetAlpha(target);
        }

        void SetAlpha(float a)
        {
            var c = blackOverlay.color;
            c.a = a;
            blackOverlay.color = c;
        }
    }
}
