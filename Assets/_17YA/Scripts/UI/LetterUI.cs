using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace SeventeenYA
{
    /// <summary>
    /// Fullscreen two-panel: diary on left, letter on right.
    /// Player clicks a collected progressor word in the diary panel,
    /// then clicks a blank in the letter to place it.
    /// Game ends when all 7 required words are placed.
    /// </summary>
    public class LetterUI : MonoBehaviour
    {
        [Header("Roots")]
        public GameObject letterPanel;
        public Transform wordButtonContainer;   // listing collected words on the left
        public Transform blankButtonContainer;  // listing letter blanks on the right
        public Button wordButtonPrefab;
        public Button blankButtonPrefab;
        public Text letterPreview;              // optional - renders the assembled letter
        public Text statusLine;

        ProgressorWord selectedWord = ProgressorWord.None;

        // Letter blank order: ILYA, DUCK, WAITING, SLEEPING, MAMA, BRAVEST, PAPA
        static readonly ProgressorWord[] LetterSlots = {
            ProgressorWord.Ilya, ProgressorWord.Duck, ProgressorWord.Waiting,
            ProgressorWord.Sleeping, ProgressorWord.Mama, ProgressorWord.Bravest,
            ProgressorWord.Papa
        };

        readonly List<Button> wordButtons = new List<Button>();
        readonly List<Button> blankButtons = new List<Button>();

        void OnEnable()
        {
            var gs = GameState.Instance;
            if (gs == null) return;
            gs.OnWordCollected += _ => Rebuild();
            gs.OnWordPlaced += _ => Rebuild();
            gs.OnGameComplete += HandleGameComplete;
        }

        void Start()
        {
            if (letterPanel != null) letterPanel.SetActive(false);
        }

        public void Toggle()
        {
            if (letterPanel == null) return;
            bool open = !letterPanel.activeSelf;
            letterPanel.SetActive(open);
            if (open) Rebuild();
        }

        void Rebuild()
        {
            if (GameState.Instance == null) return;
            var k = GameState.Instance.knowledge;

            // Clear
            foreach (var b in wordButtons) if (b != null) Destroy(b.gameObject);
            foreach (var b in blankButtons) if (b != null) Destroy(b.gameObject);
            wordButtons.Clear();
            blankButtons.Clear();

            // Word buttons (only collected, unplaced)
            if (wordButtonContainer != null && wordButtonPrefab != null)
            {
                foreach (var w in k.wordsCollected)
                {
                    if (k.wordsPlaced.Contains(w)) continue;
                    var b = Instantiate(wordButtonPrefab, wordButtonContainer);
                    var label = b.GetComponentInChildren<Text>();
                    if (label != null) label.text = w.ToString().ToUpper();
                    var captured = w;
                    b.onClick.AddListener(() => SelectWord(captured));
                    wordButtons.Add(b);
                }
            }

            // Blank buttons (in letter order; show placed words filled in)
            if (blankButtonContainer != null && blankButtonPrefab != null)
            {
                foreach (var slot in LetterSlots)
                {
                    var b = Instantiate(blankButtonPrefab, blankButtonContainer);
                    var label = b.GetComponentInChildren<Text>();
                    bool placed = k.wordsPlaced.Contains(slot);
                    if (label != null)
                        label.text = placed ? slot.ToString().ToUpper() : "_____";
                    b.interactable = !placed;
                    var captured = slot;
                    b.onClick.AddListener(() => TryPlace(captured));
                    blankButtons.Add(b);
                }
            }

            UpdatePreview(k);
        }

        void UpdatePreview(KnowledgeState k)
        {
            if (letterPreview == null) return;
            string fill(ProgressorWord w) => k.wordsPlaced.Contains(w) ? w.ToString().ToUpper() : "_____";
            letterPreview.text =
                $"Dear {fill(ProgressorWord.Ilya)},\n\n" +
                $"I have been away. Your {fill(ProgressorWord.Duck)} is here with me. I am {fill(ProgressorWord.Waiting)}.\n\n" +
                $"Lately I think of mama. She is only {fill(ProgressorWord.Sleeping)}.\n" +
                $"Tell {fill(ProgressorWord.Mama)} I tried.\n\n" +
                $"You are the {fill(ProgressorWord.Bravest)}.\n\n" +
                $"All the love.\n\n" +
                $"- {fill(ProgressorWord.Papa)}";
            if (statusLine != null)
            {
                int placedCount = k.wordsPlaced.Count;
                statusLine.text = k.gameComplete
                    ? "COMPLETE."
                    : $"{placedCount} / 7 placed. Select a word, then a blank.";
            }
        }

        void SelectWord(ProgressorWord w)
        {
            selectedWord = w;
            if (statusLine != null) statusLine.text = $"Selected: {w}. Click a blank.";
        }

        void TryPlace(ProgressorWord slot)
        {
            if (selectedWord == ProgressorWord.None)
            {
                if (statusLine != null) statusLine.text = "Select a word first.";
                return;
            }
            if (selectedWord != slot)
            {
                if (statusLine != null) statusLine.text = $"'{selectedWord}' does not belong here.";
                return;
            }
            GameState.Instance.PlaceWord(slot);
            selectedWord = ProgressorWord.None;
            Rebuild();
        }

        void HandleGameComplete()
        {
            if (statusLine != null) statusLine.text = "COMPLETE.";
        }
    }
}
