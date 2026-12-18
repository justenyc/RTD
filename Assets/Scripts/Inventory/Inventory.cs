using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    //[SerializeField] SerializableDictionaryBase<Item, int> inventory;
    [SerializeField] int maxInventorySize = 10;
    [SerializeField] int m_currentInventoryIndex = 0;
    [SerializeField] List<InventorySlot> inventory = new List<InventorySlot>();
    [SerializeField] string m_currentItem = null;
    
    public int CurrentInventoryIndex => m_currentInventoryIndex;
    public string CurrentItem => m_currentItem;

    [System.Serializable]
    class InventorySlot
    {
        public int inventoryIndex;
        public string itemName;
        public int amount;
        public int max;
        
        public InventorySlot(int index, string itemName, int amount, int max)
        {
            this.inventoryIndex = index;
            this.itemName = itemName;
            this.amount = amount;
            this.max = max;
        }
    }

    private void Start()
    {
        ////Forcibly add some items for testing
        //if (DB_SO.instance.itemSO != null)
        //{
        //    AddOrRemoveItemFromInventory(DB_SO.instance.itemSO.GetItem("Firebomb"), 10);
        //    AddOrRemoveItemFromInventory(DB_SO.instance.itemSO.GetItem("Torch"), 10);
        //    AddOrRemoveItemFromInventory(DB_SO.instance.itemSO.GetItem("Nectar"), 10);
        //}

        if (inventory.Count < 1)
            return;

        m_currentInventoryIndex = Mathf.Clamp(m_currentInventoryIndex, 0, inventory.Count - 1);

        if (inventory.Count > 0)
        {
            m_currentItem = inventory[0].itemName;
        }

        PlayerStatusHudController.Instance.SetCurrentItemThumbnail(GetCurrentItem().uiThumbnail);
    }

    InventorySlot IsInInventory(Item item)
    {
        foreach(InventorySlot slot in inventory)
        {
            if(slot.itemName == item.itemName)
            {
                return slot;
            }
        }
        Logger.LogMessage($"Item <color=cyan>{item.itemName}</color> was not found in the Inventory component of <color=green>{gameObject.name}</color>");
        return null;
    }

    public int AddOrRemoveItemFromInventory(Item item, int amount = 1)
    {
        var slot = IsInInventory(item);
        if (slot != null && slot.amount < slot.max)
        {
            inventory[slot.inventoryIndex].amount += amount;
            if (m_currentItem == item.itemName)
            {
                InGameUiManager.instance.UpdateQuantityNum(inventory[slot.inventoryIndex].amount.ToString());
            }

            if (inventory[slot.inventoryIndex].amount < 1)
            {
                if (item.OnUseSuccess != null)
                {
                    foreach (System.Delegate d in item.OnUseSuccess.GetInvocationList())
                    {
                        item.OnUseSuccess -= (System.Action<GameObject>)d;
                    }
                }

                inventory.Remove(slot);
                UpdateIndices();
                MoveCurrentItemIndex(1);
            }
            return 1;
        }

        if(inventory.Count >= maxInventorySize)
        {
            Logger.LogMessage($"<color=cyan>Inventory</color> on <color=green>{gameObject.name}</color> exceeded max number of slots");
            return 2;
        }

        inventory.Add(new InventorySlot(inventory.Count, item.itemName, amount, item.maxStacks));
        InGameUiManager.instance.UpdateQuantityNum(inventory[0].amount.ToString());
        if(inventory.Count < 2) MoveCurrentItemIndex(1);
        return 0;
    }

    void UpdateIndices()
    {
        if (inventory.Count < 1) return;
        for (int ii = 0; ii < inventory.Count; ii++)
        {
            inventory[ii].inventoryIndex = ii;
        }
    }

    public int MoveCurrentItemIndex(int direction)
    {
        if(inventory.Count < 1)
        {
            m_currentItem = "";
            return 0;
        }

        direction = Mathf.Clamp(direction, -1, 1);
        m_currentInventoryIndex += direction;
        m_currentInventoryIndex = m_currentInventoryIndex > inventory.Count - 1 ? 0 : m_currentInventoryIndex < 0 ? inventory.Count - 1 : m_currentInventoryIndex;
        m_currentItem = inventory[m_currentInventoryIndex].itemName;
        InGameUiManager.instance.UpdateQuantityNum(inventory[m_currentInventoryIndex].amount.ToString());
        PlayerStatusHudController.Instance?.SetCurrentItemThumbnail(GetCurrentItem().uiThumbnail);
        return m_currentInventoryIndex;
    }

    public Item GetCurrentItem()
    {
        return DB_SO.instance.itemSO.GetItem(inventory[CurrentInventoryIndex].itemName);
    }

    public Item RequestItem(Item item)
    {
        var slot = IsInInventory(item);
        if (slot != null)
        {
            AddOrRemoveItemFromInventory(item, -1);
            return item;
        }
        return null;
    }

    public void UseCurrentItem(GameObject requester)
    {
        UseItem(requester, GetCurrentItem());
    }

    public void UseItem(GameObject requester, Item item)
    {
        if (IsInInventory(item) == null)
        {
            Logger.LogMessage($"<color=cyan>{item.itemName}</color> was not found when attempting <color=yellow>UseItem()</color>");
            return;
        }

        item.Use(this.gameObject, (e) => AddOrRemoveItemFromInventory(item, -item.consumptionRate));
    }

    public int GetCount()
    {
        return inventory.Count;
    }
}
