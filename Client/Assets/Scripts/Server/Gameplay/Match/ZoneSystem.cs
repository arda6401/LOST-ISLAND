using System;
using System.Collections.Generic;
using LostIsland.Player;
using Mirror;
using UnityEngine;


namespace LostIsland.Match
{
    public class ZoneSystem : NetworkBehaviour
    {
        [SerializeField] private ZonePhaseTable table;

        [SyncVar] private bool active;
        [SyncVar] private float fromRadius;
        [SyncVar] private float toRadius;
        [SyncVar] private double shrinkStartTime;
        [SyncVar] private double shrinkEndTime;



        private readonly List<PlayerEntity> targets = new();
        private MatchManager matchManager;
        private int phaseIndex;
        private double nextDamageTime;



        public Vector3 Center => transform.position;


        public float CurrentRadius
        {
            get
            {
                if (!active) return table.startRadius;

                float t = Mathf.InverseLerp((float)shrinkStartTime, (float)shrinkEndTime, (float)NetworkTime.time);

                return Mathf.Lerp(fromRadius, toRadius, t);
            }
        }


        #region Lifecycle


        public override void OnStartServer()
        {
            base.OnStartServer();

            matchManager = MatchManager.Instance;
            if (matchManager == null)
            {
                Debug.LogError("[ZoneSystem] MatchManager bulunamadı.");
                return;
            }
            matchManager.ServerStateChanged += OnMatchStateChanged;
        }


        public override void OnStopServer()
        {
            if (matchManager != null)
                matchManager.ServerStateChanged -= OnMatchStateChanged;
            matchManager = null;
            base.OnStopServer();
        }

        #endregion


        #region  Server
        [Server]
        private void OnMatchStateChanged(MatchState state)
        {
            if (state != MatchState.InProgress)
            {
                if (state != MatchState.Ended) active = false;
                return;
            }


            if (table == null || table.phases == null || table.phases.Length == 0)
            {
                Debug.LogError("[ZoneSystem] ZonePhaseTable boş.");
                return;
            }


            BeginPhase(0, table.startRadius);
            nextDamageTime = NetworkTime.time + 1;
            active = true;
        }



        [Server]
        private void BeginPhase(int index, float radius)
        {
            phaseIndex = index;
            ZonePhase phase = table.phases[index];

            fromRadius = radius;
            toRadius = phase.targetRadius;
            shrinkStartTime = NetworkTime.time + phase.waitSeconds;
            shrinkEndTime = shrinkStartTime + phase.shrinkSeconds;

        }


        [ServerCallback]
        private void FixedUpdate()
        {
            if (!active || matchManager == null || matchManager.State != MatchState.InProgress) return;

            if (NetworkTime.time >= shrinkEndTime && phaseIndex + 1 < table.phases.Length)
                BeginPhase(phaseIndex + 1, toRadius);


            if (NetworkTime.time < nextDamageTime) return;

            nextDamageTime += 1;
            DamageOutside();
        }
        [Server]
        private void DamageOutside()
        {
            float radius = CurrentRadius;
            float sqrRadius = radius * radius;
            int damage = table.phases[phaseIndex].damagePerSecond;

            targets.Clear();
            targets.AddRange(matchManager.Alive);

            foreach (var player in targets)
            {
                if (matchManager.State != MatchState.InProgress) return; // kazanan belli oldu
                if (player == null) continue;

                Vector3 offset = player.transform.position;
                offset.y = 0;

                if (offset.sqrMagnitude > sqrRadius)
                    player.health.TakeDamage(damage);
            }
        }
        #endregion


        private void OnDrawGizmos()
        {
            if (table == null) return;

            Gizmos.color = Color.cyan;
            float radius = Application.isPlaying ? CurrentRadius : table.startRadius;
            Vector3 previous = Center + new Vector3(radius, 0f, 0f);

            for (int i = 1; i <= 64; i++)
            {
                float a = i / 64f * Mathf.PI * 2f;
                Vector3 next = Center + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * radius;
                Gizmos.DrawLine(previous, next);
                previous = next;
            }
        }


    }
}