using System;
using UnityEngine;
using DeliveryKing.Data;

namespace DeliveryKing.Core
{
    /// <summary>
    /// 게임 전체 상태머신: Ready → Playing → GameOver.
    /// 시간·점수·결과 집계를 보관, 이벤트로 UI에 알린다.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public enum State { Ready, Playing, GameOver }
        public enum PathfindingAlgorithm { Dijkstra, AStar, WeightedAStar }

        [Header("게임 설정")]
        [SerializeField] private float gameDurationSeconds = 180f;
        [SerializeField] private bool autoStart = true;
        [SerializeField] private int expiredPenalty = -30;

        [Header("연결 — Scene Builder가 자동 연결")]
        [SerializeField] private OrderManager orderManager;

        public State CurrentState { get; private set; } = State.Ready;
        public bool IsPlaying => CurrentState == State.Playing;

        public float RemainingTime { get; private set; }
        public float ElapsedTime => Mathf.Max(0f, gameDurationSeconds - RemainingTime);
        public float TotalDuration => gameDurationSeconds;
        public int CompletedOrders { get; private set; }
        public int ExpiredOrders   { get; private set; }
        public int Score { get; private set; }
        public PathfindingAlgorithm CurrentAlgorithm { get; set; } = PathfindingAlgorithm.AStar;

        public event Action OnGameStarted;
        public event Action OnGameEnded;
        public event Action OnScoreChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            RemainingTime = gameDurationSeconds;
        }

        private void Start()
        {
            if (orderManager != null)
            {
                orderManager.OnOrderDelivered += HandleDelivered;
                orderManager.OnOrderExpired   += HandleExpired;
            }
            if (autoStart) StartGame();
        }

        public void StartGame()
        {
            CurrentState = State.Playing;
            RemainingTime = gameDurationSeconds;
            CompletedOrders = 0;
            ExpiredOrders   = 0;
            Score = 0;
            OnGameStarted?.Invoke();
            OnScoreChanged?.Invoke();
        }

        public void RestartGame() => StartGame();

        private void Update()
        {
            if (CurrentState != State.Playing) return;

            RemainingTime -= Time.deltaTime;
            if (RemainingTime <= 0f)
            {
                RemainingTime = 0f;
                EndGame();
            }
        }

        private void EndGame()
        {
            CurrentState = State.GameOver;
            OnGameEnded?.Invoke();
            Debug.Log($"[GameManager] 게임 종료 — 완료: {CompletedOrders}, 만료: {ExpiredOrders}, 점수: {Score}");
        }

        private void HandleDelivered(Order o)
        {
            CompletedOrders++;
            Score += o.RewardScore;
            OnScoreChanged?.Invoke();
        }

        private void HandleExpired(Order o)
        {
            ExpiredOrders++;
            Score += expiredPenalty;
            OnScoreChanged?.Invoke();
        }
    }
}
