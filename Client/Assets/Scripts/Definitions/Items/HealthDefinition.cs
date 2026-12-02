using UnityEngine;

namespace LostIsland.Items
{
    [CreateAssetMenu(fileName = "Health_", menuName = "LostIsland/Health Definition")]
    public  class HealthDefinition : ItemDefinition
    {
      public int healthAmount = 10;

        public override bool OnPickup(Player.PlayerEntity player)
        {
            if (player.health.IsFull())
            {
                return false;
            }
            return player.health.TryHeal(this.healthAmount);
        }
        public override bool CanPickup(Player.PlayerEntity player)
        {
            return !player.health.IsFull();
        }
    
    } 
}