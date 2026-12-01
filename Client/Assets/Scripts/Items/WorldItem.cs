using System;
using System.Collections.Generic;
using LostIsland.Combat;
using LostIsland.Player;
using LostIsland.Weapons;
using Mirror;
using UnityEngine;
using UnityEngine.UI;


namespace LostIsland.Items
{

    [RequireComponent(typeof(SphereCollider),typeof(NetworkIdentity))]
    public class WorldItem : HoldInteracttable
    {
        [Header("data")]
        private static ItemDatabase database => ItemDatabase.Instance;
        [SerializeField] private GameObject ModelRoot;

        [SyncVar] private ushort itemId;
        [SyncVar] private int amount;


        [Server]
        public void Init(ushort id, int amount)
        {
            itemId = id;
            this.amount = amount;
        }
        public ItemDefinition Definition => database.Get(itemId);

        protected override float HoldDuration => Definition.pickupTime;


        protected override bool Interact(PlayerEntity player)
        {
            if (player.Inventory.TryPickup(itemId))
            {
                NetworkServer.Destroy(gameObject);
                return true;
            }

            return false;
        }

        [Server]
        public static WorldItem SpawnWorldItem(ushort id, int amount,Vector3 pos)
        {
            if (!database.TryGetWeapon(id, out WeaponDefinition weapon))
            {
                Debug.LogError($"Cannot spawn world item: item {id} is not a weapon.");
                return null;
            }

            NetworkManager networkManager = NetworkManager.singleton;
            if (networkManager == null)
            {
                Debug.LogError("Cannot spawn world item: NetworkManager is not active.");
                return null;
            }

            GameObject prefab = networkManager.spawnPrefabs.Find(
                candidate => candidate != null && candidate.GetComponent<WorldItem>() != null);
            if (prefab == null)
            {
                Debug.LogError("Cannot spawn world item: no WorldItem prefab is registered in NetworkManager.");
                return null;
            }

            GameObject root = Instantiate(prefab, pos, Quaternion.identity);
            root.name = weapon.displayName;
            WorldItem worldItem = root.GetComponent<WorldItem>();
            worldItem.Init(id, amount);
            NetworkServer.Spawn(root);
            return worldItem;


            
        }


        #region Client


        public override void OnStartClient()
        {
            ItemDefinition def = Definition;
            if (def == null) return;

            if (def.ItemPrefab != null)
            {
                Transform oldModel = ModelRoot != null ? ModelRoot.transform : null;
                Vector3 localPosition = oldModel != null ? oldModel.localPosition : Vector3.zero;
                Quaternion localRotation = oldModel != null ? oldModel.localRotation : Quaternion.identity;
                Vector3 localScale = oldModel != null ? oldModel.localScale : Vector3.one;

                if (ModelRoot != null) Destroy(ModelRoot);
                ModelRoot = Instantiate(def.ItemPrefab, transform);
                ModelRoot.transform.localPosition = localPosition;
                ModelRoot.transform.localRotation = localRotation;
                ModelRoot.transform.localScale = localScale;
            }

        }



        #endregion
    }
}