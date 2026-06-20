using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [Serializable]
    public class ItemEntry
    {
        public ItemData item;
        public int count;
    }

    [Header("初期装備アイテム")]
    [SerializeField] private EquipmentData[] initialEquipment = Array.Empty<EquipmentData>();

    [Header("初期使用アイテム")]
    [SerializeField] private ItemEntry[] initialItems = Array.Empty<ItemEntry>();

    private readonly List<ItemEntry> useItems = new();
    private readonly List<EquipmentData> heldEquipment = new();

    public IReadOnlyList<ItemEntry> UseItems => useItems;
    public IReadOnlyList<EquipmentData> HeldEquipment => heldEquipment;

    public event Action OnInventoryChanged;

    private void Awake()
    {
        foreach (var eq in initialEquipment)
            if (eq != null) heldEquipment.Add(eq);

        foreach (var entry in initialItems)
            if (entry?.item != null) AddItem(entry.item, entry.count);
    }

    public void AddItem(ItemData item, int count = 1)
    {
        var entry = useItems.Find(e => e.item == item);
        if (entry != null) entry.count += count;
        else useItems.Add(new ItemEntry { item = item, count = count });
        OnInventoryChanged?.Invoke();
    }

    public bool UseItem(ItemData item)
    {
        var entry = useItems.Find(e => e.item == item);
        if (entry == null || entry.count <= 0) return false;
        entry.count--;
        if (entry.count == 0) useItems.Remove(entry);
        OnInventoryChanged?.Invoke();
        return true;
    }

    public void AddEquipment(EquipmentData equipment)
    {
        heldEquipment.Add(equipment);
        OnInventoryChanged?.Invoke();
    }

    public bool RemoveEquipment(EquipmentData equipment)
    {
        bool removed = heldEquipment.Remove(equipment);
        if (removed) OnInventoryChanged?.Invoke();
        return removed;
    }
}
