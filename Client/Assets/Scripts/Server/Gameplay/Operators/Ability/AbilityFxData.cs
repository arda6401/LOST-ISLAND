using UnityEngine;

namespace LostIsland.Operators
{
    public struct AbilityFxData
    {
        public Vector3 origin;
        public Vector3 radius;
       // public Vector3[] points;  // first system: just send very yakın enemy. after belki update :d
       public Vector3 targetPos;
       public bool hasTargetPos;
    }
}