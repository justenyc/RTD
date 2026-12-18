using Player;
using UnityEngine;

public class AddItemToInventory : Interactable
{
    [SerializeField] GameObject rootObj;
    [SerializeField] float destroyDelay = 0f;
    [SerializeField] int amount;
    //TODO: Make this a dropdown menu
    [SerializeField] string itemName;

    public override void Interact(PlayerController player)
    {
        Execute(player);
    }

    void Execute(PlayerController player)
    {
        Inventory inv = player.GetComponent<Inventory>();

        if(inv == null)
        {
            Logger.LogError($"No <color=cyan>Inventory</color> found on {player.gameObject.name}");
            return;
        }

        Item item = DB_SO.instance.itemSO.GetItem(itemName);

        if(item == null)
        {
            Logger.LogError($"No item by the name of <color=lightgreen>{itemName}</color> was found");
            return;
        }

        int i = inv.AddOrRemoveItemFromInventory(item, amount);

        if(rootObj != null)
        {
            transform.position = transform.position + Vector3.up * 1000;

            hub.ForciblyRemove(this);
            Destroy(rootObj, destroyDelay); 
            return;
        }

        transform.position = transform.position + Vector3.up * 1000;

        if (destroyAfterInteract)
        {
            hub.ForciblyRemove(this);
            Destroy(this.gameObject, destroyDelay);
        }
    }
}