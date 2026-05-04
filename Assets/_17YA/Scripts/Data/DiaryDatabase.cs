using System.Collections.Generic;
using UnityEngine;

namespace SeventeenYA
{
    /// <summary>
    /// All diary entries the game can produce, keyed by ID.
    /// Conditions evaluated against KnowledgeState to find the highest-context
    /// applicable entry on each trigger.
    /// </summary>
    public static class DiaryDatabase
    {
        // ----- Per-object first-interaction entries -----
        public static readonly Dictionary<ObjectId, string> FirstInteraction = new Dictionary<ObjectId, string>
        {
            { ObjectId.Duck,      "There is a duck on the floor. It says a name when I touch it. The voice is small. It calls me something I do not yet remember." },
            { ObjectId.Stopwatch, "A stopwatch. The face is dusty. It is counting down. I do not remember setting it." },
            { ObjectId.Cloth,     "A cloth, near the cupboard. Folded. Faded from many washes. I know exactly where it should be." },
            { ObjectId.Portrait,  "A photograph on the wall. Three of us. The woman's face will not resolve, no matter how long I look." },
            { ObjectId.Necklace,  "Half of a necklace. Cold. The break is clean — somewhere there is the other half." },
            { ObjectId.Letter,    "A letter on the desk. Most of it is faded ink. Only the first line is legible. The rest is waiting to be remembered." },
            { ObjectId.Mirror,    "It looks like a door. I try the handle. It does not open. The proportions are wrong." },
            { ObjectId.Window,    "Morning light through the window. Or what my mind has decided is morning." },
        };

        // ----- Final lines (first time touched in Chamber state) -----
        public static readonly Dictionary<ObjectId, string> FinalLine = new Dictionary<ObjectId, string>
        {
            { ObjectId.Duck,      "She is not coming to get it." },
            { ObjectId.Stopwatch, "It was never going to be enough time." },
            { ObjectId.Cloth,     "She left it because she thought she was coming back." },
            { ObjectId.Portrait,  "There were three of us." },
            { ObjectId.Necklace,  "I couldn't save either of them." },
            { ObjectId.Letter,    "Finish it." },
            { ObjectId.Mirror,    "That's me." },
            { ObjectId.Window,    "Thirteen days." },
        };

        // ----- Combination outcomes -----
        public class ComboOutcome
        {
            public string entryId;
            public string text;
            public ProgressorWord wordYielded;
            public System.Action<KnowledgeState> applyKnowledge;
        }

        public static ComboOutcome ResolveCombo(ObjectId a, ObjectId b, KnowledgeState k)
        {
            var key = new CombinationKey(a, b);

            if (key.Equals(new CombinationKey(ObjectId.Cloth, ObjectId.Stopwatch)))
            {
                return new ComboOutcome
                {
                    entryId = "combo.cloth_stopwatch",
                    text = "I wiped the dust from the back. There is engraving. 'For Ilya.' She is real. She is mine. Her name is Ilya.",
                    wordYielded = ProgressorWord.Ilya,
                    applyKnowledge = ks => { ks.clothStopwatchCombined = true; ks.b1_isFather = true; }
                };
            }

            if (key.Equals(new CombinationKey(ObjectId.Cloth, ObjectId.Portrait)))
            {
                return new ComboOutcome
                {
                    entryId = "combo.cloth_portrait",
                    text = "I dragged the cloth across the glass. The face I could not see is gone. The handwriting remains. 'mama.' She is dead. She has been dead for a long time.",
                    wordYielded = ProgressorWord.Mama,
                    applyKnowledge = ks => { ks.clothPortraitCombined = true; ks.b1_isHusband = true; ks.b1_isGrieving = true; }
                };
            }

            if (key.Equals(new CombinationKey(ObjectId.Cloth, ObjectId.Necklace)))
            {
                return new ComboOutcome
                {
                    entryId = "combo.cloth_necklace",
                    text = "I held them together. The cold metal against the soft cloth. She always folded the cloth. She always wore the necklace. I am holding two of her things.",
                    wordYielded = ProgressorWord.None,
                    applyKnowledge = ks => { ks.clothNecklaceCombined = true; ks.b3_wifeDiedFromDisease = true; }
                };
            }

            if (key.Equals(new CombinationKey(ObjectId.Necklace, ObjectId.Stopwatch)))
            {
                if (k.b3_ilyaHasSameCondition)
                {
                    return new ComboOutcome
                    {
                        entryId = "combo.necklace_stopwatch_postB32",
                        text = "Time. And the chain. The bravest thing she ever did was keep getting up. I want to tell her that. She is the bravest person I have ever known.",
                        wordYielded = ProgressorWord.Bravest,
                        applyKnowledge = ks => { ks.necklaceStopwatchCombined = true; }
                    };
                }
                return new ComboOutcome
                {
                    entryId = "combo.necklace_stopwatch_pre",
                    text = "I held them both. The chain in one hand, the time in the other. They did not say anything to each other yet.",
                    wordYielded = ProgressorWord.None,
                    applyKnowledge = ks => { ks.necklaceStopwatchCombined = true; }
                };
            }

            if (key.Equals(new CombinationKey(ObjectId.Necklace, ObjectId.Portrait)))
            {
                return new ComboOutcome
                {
                    entryId = "combo.necklace_portrait",
                    text = "Her half is on her chest in the photograph. Mine is in my hand. I never gave it back.",
                    wordYielded = ProgressorWord.Sleeping,
                    applyKnowledge = ks => { ks.necklacePortraitCombined = true; ks.b3_wifeDiedFromDisease = true; ks.b3_ilyaHasSameCondition = true; }
                };
            }

            if (key.Equals(new CombinationKey(ObjectId.Duck, ObjectId.Stopwatch)))
            {
                return new ComboOutcome
                {
                    entryId = "combo.duck_stopwatch",
                    text = "Her toy. Her time. They came in with me. I am here for her. I have always been here for her. I am waiting for the next thing to remember.",
                    wordYielded = ProgressorWord.Waiting,
                    applyKnowledge = ks => { ks.duckStopwatchCombined = true; ks.b2_isHereForIlya = true; ks.b4_isExperiment = true; }
                };
            }

            // Fallback flavour
            return new ComboOutcome
            {
                entryId = $"combo.flavour.{a}_{b}",
                text = "I held them together for a moment. Nothing in particular happened. They were just two things.",
                wordYielded = ProgressorWord.None,
                applyKnowledge = null
            };
        }
    }
}
