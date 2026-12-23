using System.Collections.Generic;
using UnityEngine;

namespace LostIsland.Match
{
    public class SpawnPoint : MonoBehaviour
    {
        public static readonly List<SpawnPoint> All = new();
        [SerializeField] private float radius = 1f;


        public Vector3 Position => transform.position;
        public Quaternion Rotation => transform.rotation;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => All.Clear();

        private void OnEnable() => All.Add(this);
        private void OnDisable() => All.Remove(this);

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.3f, 0.8f, 0.4f, 0.9f);
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.1f, radius);
            Gizmos.DrawRay(transform.position + Vector3.up * 0.5f, transform.forward * 1.5f);
        }
    }
}