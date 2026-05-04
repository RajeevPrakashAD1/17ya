using System;
using System.Collections.Generic;
using UnityEngine;

namespace SeventeenYA
{
    /// <summary>
    /// Central runtime singleton. Holds KnowledgeState, hand inventory,
    /// and brokers events between systems. The room state authority.
    /// </summary>
    public class GameState : MonoBehaviour
    {
        public static GameState Instance { get; private set; }

        [Header("State")]
        public KnowledgeState knowledge = new KnowledgeState();

        [Header("Hand Inventory")]
        public ObjectId leftHand = ObjectId.None;
        public ObjectId rightHand = ObjectId.None;

        // ---- Events ----
        public event Action<DiaryEntry> OnDiaryEntryAdded;
        public event Action<ProgressorWord> OnWordCollected;
        public event Action<ProgressorWord> OnWordPlaced;
        public event Action<RoomState> OnRoomStateChanged;
        public event Action OnLoopReset;
        public event Action OnGameComplete;
        public event Action<ObjectId, ObjectId> OnHandsChanged;

        // ---- Diary log (chronological) ----
        public List<DiaryEntry> diaryLog = new List<DiaryEntry>();

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void AddDiaryEntry(string id, string text)
        {
            if (knowledge.diaryEntriesSeen.Contains(id)) return;
            knowledge.diaryEntriesSeen.Add(id);
            var entry = new DiaryEntry(id, text, knowledge.loopCount);
            diaryLog.Add(entry);
            OnDiaryEntryAdded?.Invoke(entry);
            Debug.Log($"[Diary +] {id}: {text}");
        }

        public void CollectWord(ProgressorWord w)
        {
            bool wasNew = !knowledge.wordsCollected.Contains(w);
            knowledge.CollectWord(w);
            if (wasNew) OnWordCollected?.Invoke(w);
        }

        public void PlaceWord(ProgressorWord w)
        {
            bool wasComplete = knowledge.gameComplete;
            knowledge.PlaceWord(w);
            OnWordPlaced?.Invoke(w);
            if (!wasComplete && knowledge.gameComplete)
                OnGameComplete?.Invoke();
        }

        public void SetRoomState(RoomState s)
        {
            if (knowledge.roomState == s) return;
            knowledge.roomState = s;
            knowledge.b4_roomIsChamber = (s == RoomState.Chamber);
            OnRoomStateChanged?.Invoke(s);
        }

        // ---- Hand management ----
        public bool TryTake(ObjectId id)
        {
            if (leftHand == ObjectId.None)
            {
                leftHand = id;
                OnHandsChanged?.Invoke(leftHand, rightHand);
                return true;
            }
            if (rightHand == ObjectId.None)
            {
                rightHand = id;
                OnHandsChanged?.Invoke(leftHand, rightHand);
                return true;
            }
            return false; // hands full
        }

        public bool IsHolding(ObjectId id) => leftHand == id || rightHand == id;

        public void Drop(ObjectId id)
        {
            if (leftHand == id) leftHand = ObjectId.None;
            else if (rightHand == id) rightHand = ObjectId.None;
            OnHandsChanged?.Invoke(leftHand, rightHand);
        }

        public void ClearHands()
        {
            leftHand = ObjectId.None;
            rightHand = ObjectId.None;
            OnHandsChanged?.Invoke(leftHand, rightHand);
        }

        public void RaiseLoopReset()
        {
            knowledge.loopCount = NextLoopCount(knowledge.loopCount);
            OnLoopReset?.Invoke();
        }

        // Exponential-ish loop count: 1 -> 4 -> 9 -> 17 -> 31 -> 53...
        static int NextLoopCount(int current)
        {
            // Sequence: 1, 4, 9, 17, 31, 53, 88...
            // Approx: next = round(current * 1.7 + 1)
            return Mathf.Max(current + 1, Mathf.RoundToInt(current * 1.7f + 1f));
        }
    }
}
