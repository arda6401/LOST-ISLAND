using LostIsland.Items;
using LostIsland.Player;
using UnityEngine;



namespace LostIsland.Weapons
{

    [CreateAssetMenu(fileName = "Weapon_", menuName = "LostIsland/Weapon Definition")]
    public class WeaponDefinition : ItemDefinition
    {
      
        

        [Header("Atış")]
        [Tooltip("İki atış arası süre (sn). 0.15 = saniyede ~6,7 atış")]
        public float fireInterval = 0.15f;

        [Header("Silahın mermi sayısı")]
        public int magazineSize = 50; 

        [Header("Mermi")]
        [Tooltip("Mermi hızı (m/sn)")]
        public float projectileSpeed = 40f;

        [Tooltip("Çarpışma küresinin yarıçapı (m)")]
        public float projectileRadius = 0.1f;

        [Tooltip("Isabet alan mesafe (metre)")]
        public float range = 15f;

        [Tooltip("Tek mermi hasarı")]
        public int damage = 10;


        public override bool OnPickup(PlayerEntity player)
        {
            return player.Inventory.TryPickup(this);
        }
        public override bool CanPickup(PlayerEntity player)
        {
            return !player.IsDead; //?!
        }

    }
}