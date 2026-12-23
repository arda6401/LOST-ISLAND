using System;
using LostIsland.Core;
using UnityEngine;


namespace LostIsland.Player
{
    public class LocalSilhouetteLayer : MonoBehaviour
    {

        [SerializeField] private Transform playerVisual;
        private const string LocalSilhouette = "LocalSilhouette";

        private Renderer[] renderers;
        private int[] originalLayers;

        private void Awake()
        {
            playerVisual = transform;

            renderers = GetComponentsInChildren<Renderer>(true);
            originalLayers = new int[renderers.Length];

            for (int i = 0; i < renderers.Length; i++)
                originalLayers[i] = renderers[i].gameObject.layer;
        }


        private void OnEnable()
        {
            LocalPlayerEvents.Spawned += HandleSpawned;
            LocalPlayerEvents.Despawned += RestoreLayers;
        }

        private void OnDisable()
        {
            LocalPlayerEvents.Spawned -= HandleSpawned;
            LocalPlayerEvents.Despawned -= RestoreLayers;
            RestoreLayers();
        }

        private void HandleSpawned(Transform player)
        {
            if (player == null || !transform.IsChildOf(player)) return;

            int layer = LayerMask.NameToLayer(LocalSilhouette);
            if (layer == -1) return;

            foreach (Renderer renderer in renderers)
                renderer.gameObject.layer = layer;
        }

        private void RestoreLayers()
        {
            if (renderers == null) return;

            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                    renderers[i].gameObject.layer = originalLayers[i];
            }
        }
    }
}