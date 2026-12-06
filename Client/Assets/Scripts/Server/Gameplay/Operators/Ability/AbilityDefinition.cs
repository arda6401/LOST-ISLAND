using LostIsland.Player;
using UnityEngine;

namespace LostIsland.Operators
{
    [CreateAssetMenu(fileName = "AbilityDefinition", menuName = "AbilityDefinition", order = 0)]
    public abstract class AbilityDefinition : ScriptableObject
    {
           [SerializeField] private string displayName = "ability";
           [SerializeField] private Sprite icon;
           [SerializeField,Min(0f)] private float cooldown  = 10;



           public string  DisplayName =>  displayName;
           public Sprite Icon => icon;
           public float Cooldown => cooldown;

           public abstract bool ServerExecute(PlayerEntity caster);

    }
}