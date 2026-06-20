using System;
using UnityEngine;

[Serializable]
public class ShopEntry
{
    [SerializeField] private ItemData item;
    [SerializeField] private EquipmentData equipment;
    [Tooltip("0 の場合はアイテム自身の price を使用")]
    [SerializeField] private int priceOverride;
    [Tooltip("-1 で無限在庫")]
    [SerializeField] private int stock = -1;

    private int currentStock;

    public ItemData Item           => item;
    public EquipmentData Equipment => equipment;
    public bool IsInfiniteStock    => stock < 0;

    public void Initialize() => currentStock = stock;

    public string GetName()
    {
        if (item != null)      return item.ItemName;
        if (equipment != null) return equipment.ItemName;
        return string.Empty;
    }

    public Sprite GetIcon()
    {
        if (item != null)      return item.Icon;
        if (equipment != null) return equipment.Icon;
        return null;
    }

    public string GetDescription()
    {
        if (item != null)      return item.Description;
        if (equipment != null) return equipment.Description;
        return string.Empty;
    }

    public int GetBuyPrice()
    {
        if (priceOverride > 0) return priceOverride;
        if (item != null)      return item.Price;
        if (equipment != null) return equipment.Price;
        return 0;
    }

    public int GetRemainingStock() => IsInfiniteStock ? int.MaxValue : currentStock;

    public bool TryConsume(int quantity = 1)
    {
        if (IsInfiniteStock) return true;
        if (currentStock < quantity) return false;
        currentStock -= quantity;
        return true;
    }
}
