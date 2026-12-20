using UnityEngine;

namespace LostIsland.Operators
{

    [CreateAssetMenu(menuName = "LostIsland/Operators", fileName = "OperatorName")]
    public class OperatorDefinition : ScriptableObject
    {
        [SerializeField] private string displayName = "operator";
        [SerializeField] private Sprite icon;
        [SerializeField] private AbilityDefinition ability ;

        public string DisplayName => displayName;
        public Sprite Icon => icon;
        public AbilityDefinition Ability => ability;

        #region Lifecycle

        void Start()
        {

        }

        // Update is called once per frame

        void Update()
        {

        }

        #endregion
    }
}