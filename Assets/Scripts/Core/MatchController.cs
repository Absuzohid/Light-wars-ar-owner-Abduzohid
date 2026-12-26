using UnityEngine;

namespace LightWars.Core
{
    public sealed class MatchController : MonoBehaviour
    {
        [SerializeField] private float matchDurationSeconds = 180f;
        [SerializeField] private int startingScore;

        public MatchState State { get; private set; } = MatchState.Boot;
        public float RemainingTime { get; private set; }
        public int Score { get; private set; }

        public event System.Action<MatchState> StateChanged;

        private void Awake()
        {
            RemainingTime = matchDurationSeconds;
            Score = startingScore;
            SetState(MatchState.Menu);
        }

        private void Update()
        {
            if (State != MatchState.Playing)
            {
                return;
            }

            RemainingTime = Mathf.Max(0f, RemainingTime - Time.deltaTime);
            if (RemainingTime <= 0f)
            {
                SetState(MatchState.Results);
            }
        }

        public void SetState(MatchState state)
        {
            if (State == state)
            {
                return;
            }

            State = state;
            StateChanged?.Invoke(State);
        }

        public void AddScore(int amount)
        {
            Score = Mathf.Max(0, Score + amount);
        }

        public void RestartMatch()
        {
            RemainingTime = matchDurationSeconds;
            Score = startingScore;
            SetState(MatchState.Playing);
        }
    }
}

