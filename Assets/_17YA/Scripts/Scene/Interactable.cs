using UnityEngine;

namespace SeventeenYA
{
    /// <summary>
    /// Tags a GameObject as one of the 8 game objects (Duck, Stopwatch, etc.).
    /// Provides hooks for first-interaction diary entries, take-into-hand, examine.
    /// Visibility per RoomState handled here so we can hide State-1-only objects in Chamber.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class Interactable : MonoBehaviour
    {
        [Header("Identity")]
        public ObjectId objectId = ObjectId.None;

        [Header("Display Name")]
        [Tooltip("Shown in cursor tooltip on hover.")]
        public string displayName;

        [Header("State Visibility")]
        public bool visibleInHouse = true;
        public bool visibleInChamber = true;

        [Header("Behavior")]
        [Tooltip("If true, this object can be picked up into hand. Otherwise only Examined.")]
        public bool canBeTaken = true;

        [Tooltip("If true (e.g. Letter), examining opens its dedicated UI rather than a generic close-up.")]
        public bool hasCustomExamineUI;

        Vector3 originalPosition;
        Quaternion originalRotation;
        Renderer[] renderers;

        void Awake()
        {
            originalPosition = transform.position;
            originalRotation = transform.rotation;
            renderers = GetComponentsInChildren<Renderer>(true);
        }

        void OnEnable()
        {
            if (GameState.Instance != null)
            {
                GameState.Instance.OnRoomStateChanged += HandleRoomStateChanged;
                GameState.Instance.OnLoopReset += HandleLoopReset;
                ApplyRoomState(GameState.Instance.knowledge.roomState);
            }
        }

        void OnDisable()
        {
            if (GameState.Instance != null)
            {
                GameState.Instance.OnRoomStateChanged -= HandleRoomStateChanged;
                GameState.Instance.OnLoopReset -= HandleLoopReset;
            }
        }

        void HandleRoomStateChanged(RoomState s) => ApplyRoomState(s);

        void ApplyRoomState(RoomState s)
        {
            bool show = (s == RoomState.House) ? visibleInHouse : visibleInChamber;
            foreach (var r in renderers) if (r != null) r.enabled = show;
            var col = GetComponent<Collider>();
            if (col != null) col.enabled = show;
        }

        void HandleLoopReset()
        {
            // Object positions reset every loop
            transform.position = originalPosition;
            transform.rotation = originalRotation;
        }

        public void OnHover(bool hovering)
        {
            // Reserved for cursor / outline feedback. No glow per design.
        }

        /// <summary>Called by InteractionRaycaster on click. Returns the diary text, if any, that should fire.</summary>
        public void OnInteract()
        {
            var gs = GameState.Instance;
            if (gs == null) return;

            // Mark as found (first interaction)
            MarkFound(gs.knowledge);

            // Decide which line: chamber-final-line takes priority if not yet seen post-transition
            if (gs.knowledge.roomState == RoomState.Chamber &&
                !gs.knowledge.finalLineSeen.Contains(objectId) &&
                DiaryDatabase.FinalLine.TryGetValue(objectId, out var finalText))
            {
                gs.knowledge.finalLineSeen.Add(objectId);
                gs.AddDiaryEntry($"final.{objectId}", finalText);
            }
            else if (DiaryDatabase.FirstInteraction.TryGetValue(objectId, out var firstText))
            {
                gs.AddDiaryEntry($"first.{objectId}", firstText);
            }

            // Side-effects per object (e.g. duck pickup yields Duck word)
            if (objectId == ObjectId.Duck)
            {
                gs.CollectWord(ProgressorWord.Duck);
            }

            // Take into hand if allowed
            if (canBeTaken)
            {
                gs.TryTake(objectId);
            }
        }

        void MarkFound(KnowledgeState k)
        {
            switch (objectId)
            {
                case ObjectId.Duck: k.duckFound = true; break;
                case ObjectId.Stopwatch: k.stopwatchFound = true; break;
                case ObjectId.Cloth: k.clothFound = true; break;
                case ObjectId.Portrait: k.portraitFound = true; break;
                case ObjectId.Necklace: k.necklaceFound = true; break;
                case ObjectId.Letter: k.letterFound = true; break;
                case ObjectId.Window: k.windowFound = true; break;
                case ObjectId.Mirror: k.mirrorFound = true; break;
            }
        }
    }
}
