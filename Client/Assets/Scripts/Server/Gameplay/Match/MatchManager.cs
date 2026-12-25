using System;
using System.Collections.Generic;
using System.Linq;
using LostIsland.Player;
using LostIsland.Tracking;
using Mirror;
using UnityEngine;

namespace LostIsland.Match
{
    public class MatchManager : NetworkBehaviour
    {
        public static MatchManager Instance { get; private set; }

        [SyncVar(hook = nameof(OnStateChanged))]
        private MatchState state;

        [SerializeField] private MatchSettings settings;

        [SyncVar(hook = nameof(OnAliveCountChanged))]
        private int aliveCount;

        [SyncVar] private double countdownEndTime;
        [SyncVar] private uint winnerNetId;

        public MatchState State => state;
        public double CountdownEndTime => countdownEndTime;
        public uint WinnerNetId => winnerNetId;
        public int GetMinPlayer => settings.MinPlayer;
        public IReadOnlyCollection<PlayerEntity> Alive => alive;

        public event Action<MatchState> StateChanged;
        public event Action<MatchState> ServerStateChanged;
        public event Action<int> AliveCountChanged;

        // only server

        private readonly HashSet<PlayerEntity> players = new();
        private readonly HashSet<PlayerEntity> alive = new();
        private double endedAt;

        public Transform WaitPos;

        #region Lifecycle

        private void Awake()
        {
            Instance = this;
        }

        public override void OnStartServer()
        {
            base.OnStartServer();
            SetState(MatchState.Waiting);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        #endregion

        #region Match Loop

        [ServerCallback]

        private void FixedUpdate()
        {
            switch (state)
            {
                case MatchState.Waiting:
                    if (players.Count >= settings.MinPlayer) EnterCountdown();
                    break;
                case MatchState.Countdown:
                    if (players.Count < settings.MinPlayer) SetState(MatchState.Waiting);
                    else if (NetworkTime.time >= countdownEndTime) EnterInProgress();
                    break;
                case MatchState.InProgress:
                    break;
                case MatchState.Ended:
                    break;
            }
        }

        #endregion

        #region Server Match Flow


        [ContextMenu("Reset Match")]
        private void ResetMatch()
        {
            if (!NetworkServer.active) return;
            SetState(MatchState.Waiting);


            KickPlayers();
            ClearMatchData();
            ClearWorld();

        }



        [Server]
        private void KickPlayers()
        {
            var connections = new List<NetworkConnectionToClient>(NetworkServer.connections.Values);

            foreach (var con in connections)
                con.Disconnect();
        }

        [Server]
        private void ClearMatchData()
        {
            players.Clear();
            alive.Clear();

            aliveCount = 0;
            winnerNetId = 0;
            countdownEndTime = 0;
            endedAt = 0;
        }
        [Server]
        private void ClearWorld()
        {
            if (TrackSystem.Instance != null)
                TrackSystem.Instance.Clear();
        }

        [Server]
        private void SetState(MatchState state)
        {
            if (this.state == state) return;

            this.state = state;
            ServerStateChanged?.Invoke(this.state);
        }

        [Server]
        private void EnterCountdown()
        {
            countdownEndTime = NetworkTime.time + settings.CountdownSeconds;
            SetState(MatchState.Countdown);
        }

        [Server]
        private void EnterInProgress()
        {
            alive.Clear();
            foreach (var p in players)
                alive.Add(p);

            aliveCount = alive.Count;

            SpawnPlayers();

            SetState(MatchState.InProgress);
        }

        [Server]
        private void EnterEnded()
        {
            winnerNetId = 0;
            foreach (var p in alive)
                winnerNetId = p.netId;

            endedAt = NetworkTime.time;
            SetState(MatchState.Ended);
        }

        [Server]
        public void RegisterPlayer(PlayerEntity player)
        {
            if (!players.Add(player)) return;

            player.playerMotor.TeleportTo(WaitPos.position, player.transform.rotation);
        }

        [Server]
        public void UnRegisterPlayer(PlayerEntity player)
        {
            players.Remove(player);
            OnPlayerDied(player); // protip için. normal şartlarda bot devreye giricek veya karakter oyunda kalacak.

        }
        [Server]
        private void SpawnPlayers()
        {
            var points = new List<SpawnPoint>(SpawnPoint.All);

            if (points.Count == 0)
            {
                Debug.LogError("Sahnede SpawnPoint yok!");
                return;
            }

            if (points.Count < players.Count)
                Debug.LogError($"Spawn noktası yetersiz: {points.Count} nokta, {players.Count} oyuncu");


            for (int i = points.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                (points[i], points[j]) = (points[j], points[i]);
            }
            int index = 0;
            foreach (var p in players)
            {
                var point = points[index++ % points.Count];
                p.playerMotor.TeleportTo(point.Position, point.Rotation);
            }
        }

        [Server]
        public void OnPlayerDied(PlayerEntity player)
        {
            if (state != MatchState.InProgress) return;
            if (!alive.Remove(player)) return;
            aliveCount = alive.Count;
            if (alive.Count <= 1) EnterEnded();
        }

        #endregion

        #region SyncVar Callbacks

        private void OnStateChanged(MatchState oldV, MatchState newV)
        {
            Debug.Log($"[MATCH MANAGER] CURRENT STATE: {oldV} -> {newV}");
            StateChanged?.Invoke(newV);

        }

        private void OnAliveCountChanged(int oldV, int newV) => AliveCountChanged?.Invoke(newV);

        #endregion
    }
}