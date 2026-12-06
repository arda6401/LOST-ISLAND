using LostIsland.Player;
using UnityEngine;


namespace LostIsland.Operators
{
    [CreateAssetMenu(menuName = "LostIsland/Abilities/Debug", fileName = "Ability_Debug")]
    public class DebugAbility : AbilityDefinition
    {

        public override bool ServerExecute(PlayerEntity caster)
        {
            Debug.Log($"[DebugAbility] {caster.name} yeteneği kullandı. t={Time.time:F2}");
            return true;
        }
    }
}