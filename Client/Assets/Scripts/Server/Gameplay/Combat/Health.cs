using System;
using Mirror;
using UnityEngine;

namespace LostIsland.Combat
{
    public class Health : NetworkBehaviour, IDamageable
    {

        [SerializeField] private int maxHealth = 100;

        [SyncVar(hook = nameof(OnCurrentChanged))]
        private int current;

        public int Current => current;

        public int Max => maxHealth;

        public bool IsDead => current <= 0;

        #region Lifecycle

        public override void OnStartServer()
        {
            current = maxHealth;
        }

        #endregion

        #region Health

        public bool IsFull() => current >= maxHealth;

        public event Action<int, int> HealthChanged;
        public event Action Died;
        public event Action ServerDied;              // sadece sunucuda (maç sistemi için)

        [Server]
        public void TakeDamage(int amount)
        {
            if (IsDead || amount <= 0) return;

            current = Mathf.Max(0, current - amount);
            Debug.Log("[PLAYER] DAmaged!!");

            if (current == 0)
                ServerDied?.Invoke();

        }

        [Server]
        public bool TryHeal(int amount)
        {
            if (amount <= 0 || IsDead || current >= maxHealth) return false;

            current = Mathf.Min(maxHealth, current + amount);
            return true;
        }

        #endregion

        #region SyncVar Callbacks

        private void OnCurrentChanged(int oldvalue, int newvalue)
        {
            HealthChanged?.Invoke(newvalue, maxHealth);

            if (oldvalue > 0 && newvalue <= 0)
            {
                Died?.Invoke();
                
            }
        }

        #endregion
    }
}