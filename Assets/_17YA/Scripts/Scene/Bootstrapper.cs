using UnityEngine;

namespace SeventeenYA
{
    /// <summary>
    /// Sits on a persistent GameObject in the scene. Ensures GameState and LoopManager
    /// instances exist before anything else runs.
    /// </summary>
    [DefaultExecutionOrder(-10000)]
    public class Bootstrapper : MonoBehaviour
    {
        void Awake()
        {
            if (GameState.Instance == null)
            {
                var go = new GameObject("GameState");
                go.AddComponent<GameState>();
            }
            if (LoopManager.Instance == null)
            {
                var go = new GameObject("LoopManager");
                go.AddComponent<LoopManager>();
            }
        }
    }
}
