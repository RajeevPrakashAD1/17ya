using System;
using System.Collections.Generic;
using UnityEngine;

namespace SeventeenYA
{
    /// <summary>
    /// The single persistent truth of the game. Survives every loop reset.
    /// Only thing the loop cannot touch.
    /// </summary>
    [Serializable]
    public class KnowledgeState
    {
        // Discovered objects
        public bool duckFound;
        public bool stopwatchFound;
        public bool clothFound;
        public bool portraitFound;
        public bool necklaceFound;
        public bool letterFound;
        public bool windowFound;
        public bool mirrorFound;

        // Combinations triggered
        public bool clothStopwatchCombined;
        public bool clothPortraitCombined;
        public bool clothNecklaceCombined;
        public bool duckStopwatchCombined;
        public bool necklaceStopwatchCombined;
        public bool necklacePortraitCombined;

        // Branch knowledge
        public bool b1_isFather;
        public bool b1_isHusband;
        public bool b1_isGrieving;
        public bool b2_isHereForIlya;
        public bool b3_wifeDiedFromDisease;
        public bool b3_ilyaHasSameCondition;
        public bool b4_isExperiment;
        public bool b4_roomIsChamber;
        public bool b4_doorIsMirror;
        public bool b4_isTheShooter;

        // Progressor words
        public HashSet<ProgressorWord> wordsCollected = new HashSet<ProgressorWord>();
        public HashSet<ProgressorWord> wordsPlaced = new HashSet<ProgressorWord>();

        // State + meta
        public RoomState roomState = RoomState.House;
        public int loopCount = 1;
        public bool gameComplete;

        // Per-object first-time-in-chamber lines
        public HashSet<ObjectId> finalLineSeen = new HashSet<ObjectId>();

        // Diary entries seen
        public HashSet<string> diaryEntriesSeen = new HashSet<string>();

        public bool HasWord(ProgressorWord w) => wordsCollected.Contains(w);
        public bool HasPlaced(ProgressorWord w) => wordsPlaced.Contains(w);

        public void CollectWord(ProgressorWord w)
        {
            if (w == ProgressorWord.None) return;
            if (wordsCollected.Add(w))
            {
                Debug.Log($"[Knowledge] Collected progressor word: {w}");
            }
        }

        public void PlaceWord(ProgressorWord w)
        {
            wordsPlaced.Add(w);
            CheckCompletion();
        }

        public void CheckCompletion()
        {
            ProgressorWord[] required = {
                ProgressorWord.Ilya, ProgressorWord.Duck, ProgressorWord.Sleeping,
                ProgressorWord.Mama, ProgressorWord.Bravest, ProgressorWord.Waiting,
                ProgressorWord.Papa
            };
            foreach (var w in required)
                if (!wordsPlaced.Contains(w)) return;
            gameComplete = true;
        }

        public bool ShouldTransitionToChamber()
        {
            return b4_isExperiment && b3_ilyaHasSameCondition && roomState == RoomState.House;
        }
    }
}
