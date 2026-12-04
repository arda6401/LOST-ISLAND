using LostIsland.Weapons;
using Mirror.BouncyCastle.Pqc.Crypto.Ntru;
using UnityEngine;


namespace LostIsland.Items
{
    public interface IItemCollector 
    {
            bool IsDead {get;}
            bool IsHealthFull();
            bool TryHeal(int amount);
            bool TryPickupWeapon(WeaponDefinition weapon);
    }
}