using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LostIsland.Operators
{
    // Sadece test için. Gün 11'de TargetRpc bu işi devralınca silinecek.
    public class ScanWaveTester : MonoBehaviour
    {
        [SerializeField] private ScanWaveEffect prefab;
        [SerializeField] private Transform center;   // boşsa bu objenin konumu
        [SerializeField, Min(0.1f)] private float radius = 18f;

        [Header("Tekrar")]
        [SerializeField, Min(1)] private int pulseCount = 1;
        [SerializeField, Min(0.05f)] private float pulseInterval = 0.3f;

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.tKey.wasPressedThisFrame)
                StartCoroutine(PlayPulses());
        }

        private IEnumerator PlayPulses()
        {
            // Konum basış anında alınır: dalga oyuncuyla gitmez, tarama yapılan yerde kalır.
            Vector3 pos = center != null ? center.position : transform.position;

            for (int i = 0; i < pulseCount; i++)
            {
             //   ScanWaveEffect.Spawn(prefab, pos, radius);
                yield return new WaitForSeconds(pulseInterval);
            }
        }
    }
}