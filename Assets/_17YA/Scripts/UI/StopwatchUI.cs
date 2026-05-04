using UnityEngine;
using UnityEngine.UI;

namespace SeventeenYA
{
    /// <summary>Reads LoopManager time + draws it as MM:SS.</summary>
    public class StopwatchUI : MonoBehaviour
    {
        public Text timerText;

        void Update()
        {
            if (LoopManager.Instance == null || timerText == null) return;
            float t = Mathf.Max(0f, LoopManager.Instance.TimeRemaining);
            int m = Mathf.FloorToInt(t / 60f);
            int s = Mathf.FloorToInt(t % 60f);
            timerText.text = $"{m:00}:{s:00}";
        }
    }
}
