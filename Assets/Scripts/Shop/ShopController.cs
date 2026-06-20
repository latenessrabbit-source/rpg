using System;
using UnityEngine;

public class ShopController : MonoBehaviour, IInteractable
{
    [SerializeField] private ShopData shopData;

    private PlayerWallet wallet;
    private Inventory inventory;
    private PlayerEquipment playerEquipment;

    public ShopData ShopData => shopData;
    public string InteractLabel => shopData != null ? $"{shopData.ShopName}を開く" : "ショップを開く";

    public event Action<ShopController> OnShopOpened;
    public event Action OnShopClosed;

    private void Start()
    {
        var player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            wallet          = player.GetComponent<PlayerWallet>();
            inventory       = player.GetComponent<Inventory>();
            playerEquipment = player.GetComponent<PlayerEquipment>();
        }

        shopData?.InitializeStock();
    }

    public void Interact() => OpenShop();

    public void OpenShop()
    {
        OnShopOpened?.Invoke(this);
        ShopUI.Instance?.OpenShop(this);
    }

    public void CloseShop() => OnShopClosed?.Invoke();

    public BuyResult TryBuy(ShopEntry entry, int quantity = 1)
    {
        if (entry == null)   return BuyResult.InvalidEntry;
        if (wallet == null)  return BuyResult.NoWallet;
        if (quantity <= 0)   return BuyResult.InvalidEntry;

        int totalCost = entry.GetBuyPrice() * quantity;

        if (entry.GetRemainingStock() < quantity) return BuyResult.OutOfStock;
        if (wallet.Gold < totalCost)             return BuyResult.NotEnoughGold;
        if (!entry.TryConsume(quantity))         return BuyResult.OutOfStock;

        wallet.Spend(totalCost);

        for (int i = 0; i < quantity; i++)
        {
            if (entry.Item != null)           inventory.AddItem(entry.Item, 1);
            else if (entry.Equipment != null) inventory.AddEquipment(entry.Equipment);
        }

        return BuyResult.Success;
    }

    public SellResult TrySell(ItemData item, int quantity = 1)
    {
        if (!shopData.CanSell)  return SellResult.CannotSell;
        if (item == null)       return SellResult.InvalidItem;
        if (wallet == null)     return SellResult.NoWallet;
        if (quantity <= 0)      return SellResult.InvalidItem;

        int owned = 0;
        foreach (var entry in inventory.UseItems)
            if (entry.item == item) { owned = entry.count; break; }

        if (owned < quantity) return SellResult.ItemNotOwned;

        int sellPrice = Mathf.FloorToInt(item.Price * shopData.SellRatio) * quantity;

        for (int i = 0; i < quantity; i++)
            inventory.UseItem(item);

        wallet.Earn(sellPrice);
        return SellResult.Success;
    }

    public SellResult TrySellEquipment(EquipmentData equipment)
    {
        if (!shopData.CanSell)   return SellResult.CannotSell;
        if (equipment == null)   return SellResult.InvalidItem;
        if (wallet == null)      return SellResult.NoWallet;

        if (playerEquipment != null && playerEquipment.GetEquipped(equipment.Slot) == equipment)
            return SellResult.ItemEquipped;

        int sellPrice = Mathf.FloorToInt(equipment.Price * shopData.SellRatio);

        if (!inventory.RemoveEquipment(equipment)) return SellResult.ItemNotOwned;

        wallet.Earn(sellPrice);
        return SellResult.Success;
    }

    public int GetSellPrice(ItemData item) =>
        item == null ? 0 : Mathf.FloorToInt(item.Price * shopData.SellRatio);

    public int GetSellPrice(EquipmentData equipment) =>
        equipment == null ? 0 : Mathf.FloorToInt(equipment.Price * shopData.SellRatio);
}
