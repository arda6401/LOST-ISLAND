

using UnityEngine;

namespace LostIsland.Tracking
{
    public struct TrackPoint
    {
        public readonly Vector3 Position;
        public readonly float Time;
        public readonly uint OwnerId;

        public TrackPoint(Vector3 position, float time, uint ownerId)
        {
            Position = position;
            Time = time;
            OwnerId = ownerId;
        }

    }

}