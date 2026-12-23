using LostIsland.Combat;
using LostIsland.Items;
using LostIsland.Match;
using LostIsland.Weapons;
using Mirror;
using UnityEngine;

namespace LostIsland.Player
{
    [DisallowMultipleComponent]
    public class PlayerEntity : NetworkBehaviour, IItemCollector
    {
        public Health health { get; private set; }
        public PlayerInventory Inventory { get; private set; }
        public PlayerMotor playerMotor { get; private set; }

        public bool IsDead => health.IsDead;



        private void Awake()
        {
            health = GetComponent<Health>();
            Inventory = GetComponent<PlayerInventory>();
            playerMotor = GetComponent<PlayerMotor>();
            if (health == null)
            {
                Debug.LogError("[PLAYER ENTİTY] health is not added");

            }
            if (Inventory == null)
            {
                Debug.LogError("[PLAYER ENTİTY] Inventory is not added");

            }


        }
        // PlayerEntity.cs
        public override void OnStartServer()
        {
            base.OnStartServer();
            MatchManager.Instance?.RegisterPlayer(this);

            health.ServerDied += HandleServerDied;
        }

        public override void OnStopServer()
        {
            MatchManager.Instance?.UnRegisterPlayer(this);
            health.ServerDied -= HandleServerDied;
            base.OnStopServer();
        }

        public override void OnStartClient()
        {
            PlayerRegistry.Add(this);
        }
        public override void OnStopClient()
        {

            PlayerRegistry.Remove(this);
        }

        private void HandleServerDied() => MatchManager.Instance?.OnPlayerDied(this);


        public bool IsHealthFull() => health.IsFull();

        public bool TryHeal(int amount) => health.TryHeal(amount);

        public bool TryPickupWeapon(WeaponDefinition weapon) => Inventory.TryPickup(weapon);
    }
}