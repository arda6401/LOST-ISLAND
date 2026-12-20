using System;
using System.Collections.Generic;
using LostIsland.Player;
using Mirror;
using UnityEngine;

namespace LostIsland.Match
{
    public class MatchManager : NetworkBehaviour
    {
        public static MatchManager Instance { get; private set; }

        [SyncVar(hook = nameof(OnStateChanged))]
        public MatchState state;
        //[SerializeField] private matchse

        [SyncVar]
        private int aliveCount;

        [SyncVar] private double countdownEndTime;
        [SyncVar] private uint winnerNetId;

        public MatchState State => state;
        public double CountdownEndTime => countdownEndTime;
        public uint WinnerNetId => winnerNetId;


        public event Action<MatchState> StateChanged;
        public event Action<int> AliveCountChanged;



        // only server

        private readonly HashSet<PlayerEntity> players = new();
        private readonly HashSet<PlayerEntity> alive = new();
        private double endedAt;


        private void Awake()
        {
            Instance = this;
        }
        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public override void OnStartServer()
        {
            base.OnStartServer();
            state = MatchState.Waiting;
        }


        private void OnStateChanged(MatchState oldV, MatchState newV)
        {
            StateChanged?.Invoke(newV);
        }
        private void OnAliveCountChanged(int oldV, int newV)
        {
            AliveCountChanged?.Invoke(newV);
        }


        [ServerCallback]


        private void FixedUpdate()
        {
            switch (state)
            {
              case MatchState.Waiting:
              break;
            }
        }


    }
}