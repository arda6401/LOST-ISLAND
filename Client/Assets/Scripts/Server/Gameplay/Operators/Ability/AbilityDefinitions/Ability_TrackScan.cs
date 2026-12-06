using System;
using System.Collections.Generic;
using LostIsland.Player;
using LostIsland.Tracking;
using UnityEngine;


namespace LostIsland.Operators
{
    [CreateAssetMenu(menuName = "LostIsland/Abilities/TrackScan", fileName = "Ability_TrackScan")]
    public class Ability_TrackScan : AbilityDefinition
    {

        [Header("Data")]
        [SerializeField, Min(0f)] private float radius = 18f;
        [SerializeField, Min(0f)] private float MinAge = 0;
        [SerializeField, Min(0f)] private float maxAge = 5f;


        [NonSerialized] private List<TrackPoint> buffer;


        private void OnValidate()
        {
            if (maxAge < MinAge) maxAge = MinAge;
        }
        public override bool ServerExecute(PlayerEntity caster)
        {
            if (caster == null) return false;
            TrackSystem system = TrackSystem.Instance;
            if (system == null)
            {
                Debug.LogWarning("[TrackScan] TrackSystem sahnede yok.");
                return false;
            }

            if (buffer == null) buffer = new List<TrackPoint>();


            system.Query(caster.transform.position, radius, MinAge, maxAge, caster.netId, buffer);

            Debug.Log($"[TrackScan] {caster.name}: {buffer.Count} iz noktası bulundu " +
                      $"(toplam={system.Count}, r={radius}, yaş {MinAge}-{maxAge} sn)");

            // day 11: buffer'daki konumlar TargetRpc ile sadece caster'a gönderilecek.

         return true;
        }
    }
}