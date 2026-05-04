using System.Collections;
using UnityEngine;

namespace SeventeenYA
{
    /// <summary>
    /// The 5-minute timer, the shooter event, the reset.
    /// </summary>
    public class LoopManager : MonoBehaviour
    {
        public static LoopManager Instance { get; private set; }

        [Header("Loop Timing")]
        [Tooltip("Loop length in seconds. Design says 5 minutes.")]
        public float loopLengthSeconds = 300f;
        [Tooltip("Buffer window after timer hits zero before shooter fires.")]
        public float shooterBufferSeconds = 5f;
        [Tooltip("Hard cut to black duration before reload.")]
        public float blackoutSeconds = 1.5f;

        [Header("Debug")]
        public bool debugFastLoop = false;
        public float debugLoopLength = 30f;

        public float TimeRemaining { get; private set; }
        public bool IsRunning { get; private set; }
        public bool InEndSequence { get; private set; }

        public System.Action<float> OnTick;
        public System.Action OnTimerHitZero;
        public System.Action OnShooterFires;
        public System.Action OnRoomReloaded;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        void Start()
        {
            StartLoop();
        }

        public void StartLoop()
        {
            float length = debugFastLoop ? debugLoopLength : loopLengthSeconds;
            TimeRemaining = length;
            IsRunning = true;
            InEndSequence = false;
        }

        void Update()
        {
            if (!IsRunning) return;
            TimeRemaining -= Time.deltaTime;
            OnTick?.Invoke(TimeRemaining);
            if (TimeRemaining <= 0f)
            {
                IsRunning = false;
                StartCoroutine(EndSequence());
            }
        }

        IEnumerator EndSequence()
        {
            InEndSequence = true;
            OnTimerHitZero?.Invoke();
            yield return new WaitForSeconds(shooterBufferSeconds);
            OnShooterFires?.Invoke();
            yield return new WaitForSeconds(blackoutSeconds);
            ReloadRoom();
        }

        public void ReloadRoom()
        {
            var gs = GameState.Instance;
            // Check transition gate before raising reset
            if (gs != null && gs.knowledge.ShouldTransitionToChamber())
            {
                gs.SetRoomState(RoomState.Chamber);
            }
            gs?.RaiseLoopReset();
            OnRoomReloaded?.Invoke();
            StartLoop();
        }
    }
}
