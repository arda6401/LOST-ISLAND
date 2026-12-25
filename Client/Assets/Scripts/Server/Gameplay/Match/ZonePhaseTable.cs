using System;
using UnityEngine;


namespace LostIsland.Match
{

    [Serializable]
    public struct ZonePhase
    {
        [Min(0f)] public float waitSeconds;
        [Min(0.1f)] public float shrinkSeconds;
        [Min(0f)] public float targetRadius;
        [Min(0)] public int damagePerSecond;
    }


    [CreateAssetMenu(fileName = "ZonePhaseTable", menuName = "ZonePhaseTable", order = 0)]
    public class ZonePhaseTable : ScriptableObject
    {
        [Min(1)] public float startRadius = 150f;
        public ZonePhase[] phases;
    }
}