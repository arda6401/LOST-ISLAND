using System.Collections.Generic;
using Mirror;
using UnityEngine;


namespace LostIsland.Tracking
{
    public class TrackSystem : MonoBehaviour
    {
        public static TrackSystem Instance { get; private set; }
        [SerializeField, Min(1f)] private float retetionSeconds = 6f;
        [SerializeField] private bool drawGizmos = true;


        private readonly Queue<TrackPoint> points = new Queue<TrackPoint>();
        public void Clear() => points.Clear();

        public int Count => points.Count;
        public IEnumerable<TrackPoint> Points => points; // for debug

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }
        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void Add(uint ownerId, Vector3 position)
        {
            if (!NetworkServer.active) return;

            points.Enqueue(new TrackPoint(position, Time.time, ownerId));
        }


        private void FixedUpdate()
        {
            if (!NetworkServer.active) return;

            float oldest = Time.time - retetionSeconds;
            while (points.Count > 0 && points.Peek().Time < oldest)
                points.Dequeue();
        }

        public void Query(Vector3 center, float radius, float minAge, float maxAge, uint excludeOwnerId, List<TrackPoint> results)
        {
            results.Clear();
            if (!NetworkServer.active) return;

            float sqrRadius = radius * radius;
            float now = Time.time;


            foreach (TrackPoint p in points)
            {
                if (p.OwnerId == excludeOwnerId) continue;
                float age = now - p.Time;
                if (age < minAge || age > maxAge) continue;

                float dx = p.Position.x - center.x;
                float dz = p.Position.z - center.z;
                if (dx * dx + dz * dz <= sqrRadius)
                    results.Add(p);
            }

        }
        public bool TryGetNearestPlayer(Vector3 center, uint excludeNetId, float radius, float minAge, float maxAge, out TrackPoint nearest)
        {
            nearest = default;

            if (!NetworkServer.active) return false;

            float bestSqr = radius * radius;
            float now = Time.time;
            bool found = false;

            foreach (TrackPoint p in points)
            {
                if (p.OwnerId == excludeNetId) continue;
                float age = now - p.Time;
                if (age < minAge || age > maxAge) continue;

                bool hasNewerPoint = false;

                foreach (TrackPoint other in points)
                {
                    if (other.OwnerId != p.OwnerId) continue;
                    float otherAge = now - other.Time;
                    if (otherAge < minAge || otherAge > maxAge) continue;

                    if (other.Time > p.Time)
                    {
                        hasNewerPoint = true;
                        break;
                    }
                }
                if (hasNewerPoint) continue;


                float dx = p.Position.x - center.x;
                float dz = p.Position.z - center.z;
                float sqr = dx * dx + dz * dz;

                if (sqr <= bestSqr) { bestSqr = sqr; nearest = p; found = true; }
            }
            return found;


        }
        private void OnDrawGizmos()
        {
            if (!drawGizmos || !Application.isPlaying || !NetworkServer.active) return;

            float now = Time.time;
            foreach (TrackPoint p in points)
            {
                // Taze iz yeşil, yaşlandıkça kırmızıya döner
                float age01 = Mathf.Clamp01((now - p.Time) / retetionSeconds);
                Gizmos.color = Color.Lerp(Color.green, Color.red, age01);
                Gizmos.DrawSphere(p.Position + Vector3.up * 0.05f, 0.12f);
            }
        }

    }
}