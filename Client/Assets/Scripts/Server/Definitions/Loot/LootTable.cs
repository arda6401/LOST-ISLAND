using UnityEngine;

namespace LostIsland.Items
{

    [CreateAssetMenu(menuName = "LostIsland/Loot Table")]
    public  class LootTable : ScriptableObject
    {

        [System.Serializable]
        public struct Entry
        {
            public ItemDefinition item;
            [Min(0f)] public float weight;
        }

        [SerializeField] private Entry[] entries;

// todo: not any item again come

        #region Loot Selection

        public ItemDefinition Roll()
        {
            float total = 0f;
            foreach(Entry e in entries)
            {
                if(e.item != null) total += e.weight;
            }
            if(total <= 0) return null;

            float r = Random.value * total;
            ItemDefinition last = null;

            foreach(Entry e in entries)
            {
                if(e.item  == null || e.weight <= 0) continue;
                last = e.item;
                if(r<e.weight) return e.item;
                r -= e.weight;
            }
            return last;
        }

        #endregion
    }
}