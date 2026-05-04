using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace SeventeenYA
{
    /// <summary>
    /// Notebook bottom-edge glow + look-down to read diary entries.
    /// Press Tab to toggle the diary panel. Entries shown most-recent-first.
    /// </summary>
    public class DiaryUI : MonoBehaviour
    {
        [Header("Refs")]
        public GameObject diaryPanel;       // root of the open notebook
        public GameObject glowIndicator;    // small bottom-edge bar
        public Text diaryText;              // single text block listing entries
        public Text pageTitle;              // optional - shows "Diary" or count

        [Header("Hotkey")]
        public KeyCode toggleKey = KeyCode.Tab;

        [Header("Glow")]
        public float glowDuration = 2.5f;

        float glowEndTime;

        void OnEnable()
        {
            if (GameState.Instance != null)
                GameState.Instance.OnDiaryEntryAdded += HandleEntryAdded;
        }

        void OnDisable()
        {
            if (GameState.Instance != null)
                GameState.Instance.OnDiaryEntryAdded -= HandleEntryAdded;
        }

        void Start()
        {
            if (diaryPanel != null) diaryPanel.SetActive(false);
            if (glowIndicator != null) glowIndicator.SetActive(false);
            Refresh();
        }

        void HandleEntryAdded(DiaryEntry e)
        {
            glowEndTime = Time.time + glowDuration;
            if (glowIndicator != null) glowIndicator.SetActive(true);
            Refresh();
        }

        void Update()
        {
            if (Input.GetKeyDown(toggleKey))
            {
                bool open = !diaryPanel.activeSelf;
                diaryPanel.SetActive(open);
                if (open) Refresh();
                // Glow off when opened
                if (open && glowIndicator != null) glowIndicator.SetActive(false);
            }

            if (glowIndicator != null && glowIndicator.activeSelf && Time.time > glowEndTime)
            {
                glowIndicator.SetActive(false);
            }
        }

        void Refresh()
        {
            if (diaryText == null || GameState.Instance == null) return;
            var entries = GameState.Instance.diaryLog;
            // Most recent first
            var lines = entries.AsEnumerable().Reverse()
                .Select(e => $"[loop {e.loopCountStamp}]\n{e.text}")
                .ToArray();
            diaryText.text = string.Join("\n\n", lines);
            if (pageTitle != null) pageTitle.text = $"Diary  -  {entries.Count} entries";
        }
    }
}
