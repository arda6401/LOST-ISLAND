using LostIsland.Items;
using UnityEngine;


namespace LostIsland.Match
{
    public enum LootPointType { Ground, Chest }
    public class LootSpawnPoint : MonoBehaviour
    {
        [SerializeField] private LootPointType type;
        [SerializeField] private LootTable lootTable;
        [SerializeField, Range(0, 1)] private float chance = 0.7f;


        public LootPointType Type => type;
        public LootTable Table => lootTable;
        public float Chance => chance;



        private void OnDrawGizmos()
        {
            Gizmos.color = type == LootPointType.Chest ? Color.yellow : Color.cyan;
            Gizmos.DrawWireSphere(transform.position, 0.5f);
        }
    }
}