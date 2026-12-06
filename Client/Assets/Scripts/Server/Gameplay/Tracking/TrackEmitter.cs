using LostIsland.Player;
using Mirror;
using UnityEngine;



namespace LostIsland.Tracking
{
    [RequireComponent(typeof(PlayerEntity))]
    public class TrackEmitter : NetworkBehaviour
    {
        [SerializeField, Min(0.1f)] private float stepDistance = 0.75f;



        private PlayerEntity player;
        private Vector3 lastPoint;
        private bool hasLast;

        private void Awake()
        {
            player = GetComponent<PlayerEntity>();

        }

        public override void OnStartServer()
        {
            hasLast = false;
        }

        [ServerCallback]
        private void FixedUpdate()
        {
            if (player == null || player.IsDead) return;

            TrackSystem system = TrackSystem.Instance;
            if (system == null) return;


            Vector3 pos = transform.position;

            // first tick: take start pos, iz bırakma.
            if (!hasLast)
            {
                lastPoint = pos;
                hasLast = true;
                return;
            }

            float dx = pos.x - lastPoint.x;
            float dz = pos.z - lastPoint.z;
            if (dx * dx + dz * dz < stepDistance * stepDistance) return;

              lastPoint = pos;
              system.Add(netId,pos);
        }
    }
}