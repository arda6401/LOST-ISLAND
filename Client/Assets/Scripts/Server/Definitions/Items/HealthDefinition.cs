using UnityEngine;

namespace LostIsland.Items
{
    [CreateAssetMenu(fileName = "Health_", menuName = "LostIsland/Health Definition")]
    public  class HealthDefinition : ItemDefinition
    {
      public int healthAmount = 10;

        public override bool OnPickup(IItemCollector player)
        {
            if (player.IsHealthFull())
            {
                return false;
            }
            return player.TryHeal(this.healthAmount);
        }
        public override bool CanPickup(IItemCollector player)
        {
            return !player.IsHealthFull();
        }
    
    } 
}