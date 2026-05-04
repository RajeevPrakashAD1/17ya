using UnityEngine;
using UnityEngine.UI;

namespace SeventeenYA
{
    /// <summary>
    /// Tracks hand inventory display + handles combine input.
    /// Combine: hold both LMB and RMB simultaneously while two objects are held.
    /// Resolves via DiaryDatabase.ResolveCombo, applies side-effects, writes diary, yields words.
    /// </summary>
    public class HandsController : MonoBehaviour
    {
        [Header("UI Labels (placeholder Text)")]
        public Text leftHandLabel;
        public Text rightHandLabel;
        public Text combinePrompt;

        [Header("Drop Key")]
        public KeyCode dropLeft = KeyCode.Q;
        public KeyCode dropRight = KeyCode.E;

        void OnEnable()
        {
            if (GameState.Instance != null)
                GameState.Instance.OnHandsChanged += HandleHandsChanged;
        }

        void OnDisable()
        {
            if (GameState.Instance != null)
                GameState.Instance.OnHandsChanged -= HandleHandsChanged;
        }

        void Start()
        {
            if (GameState.Instance != null)
                HandleHandsChanged(GameState.Instance.leftHand, GameState.Instance.rightHand);
        }

        void HandleHandsChanged(ObjectId left, ObjectId right)
        {
            if (leftHandLabel != null) leftHandLabel.text = $"L: {(left == ObjectId.None ? "-" : left.ToString())}";
            if (rightHandLabel != null) rightHandLabel.text = $"R: {(right == ObjectId.None ? "-" : right.ToString())}";

            bool canCombine = left != ObjectId.None && right != ObjectId.None;
            if (combinePrompt != null) combinePrompt.gameObject.SetActive(canCombine);
        }

        void Update()
        {
            var gs = GameState.Instance;
            if (gs == null) return;

            if (Input.GetKeyDown(dropLeft) && gs.leftHand != ObjectId.None)
                gs.Drop(gs.leftHand);

            if (Input.GetKeyDown(dropRight) && gs.rightHand != ObjectId.None)
                gs.Drop(gs.rightHand);

            // Combine: both buttons held (last frame had at least one not pressed)
            // Simple version: trigger on LMB+RMB just-pressed conjunction
            if (gs.leftHand != ObjectId.None && gs.rightHand != ObjectId.None)
            {
                if (Input.GetMouseButton(0) && Input.GetMouseButton(1) &&
                    (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)))
                {
                    TriggerCombine();
                }
            }
        }

        void TriggerCombine()
        {
            var gs = GameState.Instance;
            var outcome = DiaryDatabase.ResolveCombo(gs.leftHand, gs.rightHand, gs.knowledge);
            if (outcome == null) return;

            outcome.applyKnowledge?.Invoke(gs.knowledge);
            gs.AddDiaryEntry(outcome.entryId, outcome.text);
            if (outcome.wordYielded != ProgressorWord.None)
                gs.CollectWord(outcome.wordYielded);

            // After a combine, hands empty (objects return to room next loop reset)
            gs.ClearHands();
        }
    }
}
