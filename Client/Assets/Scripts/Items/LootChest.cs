using LostIsland.Items;
using LostIsland.Player;
using Mirror;
using UnityEngine;

public class LootChest :HoldInteracttable
{
    private ItemDatabase itemDatabase => ItemDatabase.Instance;

   

    [SerializeField] private LootTable lootTable;
    [SerializeField] private int dropCount = 2;
    [SerializeField] private float spawnRadius = 2f;
    [SerializeField] private float holdDuration;
     

     [Header("Virtual")]
     [SerializeField] private GameObject Visual;
     [SerializeField] private GameObject RingZone;


[SyncVar(hook = nameof(OnOpenedChanged))]
     private bool isOpened = false;
    protected override float HoldDuration => isOpened ? float.PositiveInfinity : holdDuration;




    protected override bool Interact(PlayerEntity player)
    {
       if(isOpened) return false;
       isOpened = true;
       SpawnLoot();
       Visual.SetActive(false);
       return true;
    }


    [Server]
    private void SpawnLoot()
    {
        float angleStep = Random.value * 360f;
        for(int i =0; i<dropCount; i++)
        {
            ItemDefinition item = lootTable.Roll();
            if(item == null)
            {
                Debug.LogWarning("[LOOTCHEST:SPAWNLOOT] LootTable returned null item.");
              continue;  
            } 

            float angle = angleStep + (360f / dropCount) * i;
            Vector3 offset = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), 0f, Mathf.Sin(angle * Mathf.Deg2Rad)) * spawnRadius;
            Vector3 spawnPosition = transform.position + offset;

           WorldItem worldItem = WorldItem.SpawnWorldItem(item.Id,1, spawnPosition);

        }
    }
         // todo: visual state
    public override void OnStartClient()
    {
     //  ApplyVisualState(isOpened);
    }

    private void OnOpenedChanged(bool oldValue, bool newValue)
    {
      //  ApplyVisualState(newValue);
    }

    private void ApplyVisualState(bool opened)
    {
        Visual.SetActive(opened);
        RingZone.SetActive(opened);
    }
}
