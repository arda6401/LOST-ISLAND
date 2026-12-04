
using UnityEngine;

namespace LostIsland.Items
{
    public abstract class ItemDefinition : ScriptableObject
    {

        public ushort Id;
        [Header("Eşya")]
        public string displayName = "Eşya";
        public Sprite Icon;

        [Tooltip("Envanterde bir yuvada en fazla kaç tane durur")]
        public int maxStack = 1;

        [Header("Toplama")]
        [Tooltip("Alanda kesintisiz durulması gereken süre (sn)")]
        public float pickupTime = 0.5f;

        [Header("Geçici görsel")]
        public GameObject ItemPrefab;

        public virtual bool OnPickup(IItemCollector player) => false;
        public virtual bool CanPickup(IItemCollector player) => false;
    } 
}