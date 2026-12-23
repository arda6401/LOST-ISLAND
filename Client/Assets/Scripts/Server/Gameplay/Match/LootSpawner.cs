using System.Collections.Generic;
using LostIsland.Items;
using Mirror;
using UnityEngine;


namespace LostIsland.Match
{
    public class LootSpawner : NetworkBehaviour
    {
        [SerializeField] private WorldItem worldItemPrefab;
        [SerializeField] private LootChest chestPrefab;

        [SerializeField] private LootSpawnPoint[] points;


        private readonly List<GameObject> chests = new();
        private MatchManager matchManager;

        public override void OnStartServer()
        {
            base.OnStartServer();
            matchManager = MatchManager.Instance;
            if (matchManager == null)
            {
                Debug.LogError("[LootSpawner] MatchManager bulunamadı.");
                return;
            }

            matchManager.ServerStateChanged += OnMatchStateChanged;
            if (matchManager.State == MatchState.InProgress)
                SpawnAll();
        }

        public override void OnStopServer()
        {
            if (matchManager != null)
                matchManager.ServerStateChanged -= OnMatchStateChanged;
            matchManager = null;
            base.OnStopServer();
        }

        private void OnMatchStateChanged(MatchState state)
        {
            if (state == MatchState.InProgress)
                SpawnAll();
        }



        [Server]
        private void SpawnAll()
        {
            ClearAll();


            foreach (var point in points)
            {
                if (point == null) continue;
                if (Random.value > point.Chance) continue;

                if (point.Type == LootPointType.Chest) SpawnChest(point.transform);
                else SpawnGround(point);
            }
        }


        [Server]
        private void ClearAll()
        {
            foreach (var item in FindObjectsByType<WorldItem>(FindObjectsSortMode.None))
                NetworkServer.Destroy(item.gameObject);

            foreach (var chest in chests)
                if (chest != null) NetworkServer.Destroy(chest);


            chests.Clear();
        }

        [Server]
        private void SpawnChest(Transform point)
        {
            var chest = Instantiate(chestPrefab, point.position, point.rotation);
            NetworkServer.Spawn(chest.gameObject);
            chests.Add(chest.gameObject);
        }

        [Server]
        private void SpawnGround(LootSpawnPoint point)
        {
            if (point.Table == null) return;

            ItemDefinition definition = point.Table.Roll();
            if (definition == null) return;

            WorldItem item = WorldItem.SpawnWorldItem(definition.Id, 1, point.transform.position);
            
        }
    }
}
