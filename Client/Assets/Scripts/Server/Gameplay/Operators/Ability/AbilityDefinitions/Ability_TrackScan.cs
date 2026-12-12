using System;
using System.Collections.Generic;
using System.Linq;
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
        [SerializeField] private ScanWaveEffect WavePrefab;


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

            OperatorController controller = caster.GetComponent<OperatorController>();
            if (controller != null)
            {

                AbilityFxData Data = new AbilityFxData
                {
                    origin = caster.transform.position
                };


                if (system.TryGetNearestPlayer(caster.transform.position, caster.netId, radius, MinAge, maxAge, out TrackPoint point))
                {
                    Data.targetPos = point.Position;
                    Data.hasTargetPos = true;
                    Debug.Log("Nearest player: "+ point.Position);
                }


                controller.ServerSendFx(Data);
            }




            return true;
        }
        public override void ClientPlayFx(AbilityFxData fxData)
        {
            if (WavePrefab != null)
            {
                Vector3? targetPos = fxData.hasTargetPos ? fxData.targetPos : (Vector3?)null;
                ScanWaveEffect.Spawn(WavePrefab, fxData.origin, radius, targetPos);
            }
        }
    }
}