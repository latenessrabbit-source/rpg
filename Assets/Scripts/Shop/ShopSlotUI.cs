using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class ShopSlotUI : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image itemIcon;
    [SerializeField] private Image background;
    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private TextMeshProUGUI stockText;

    private static readonly Color NormalBg   = new Color(0.18f, 0.18f, 0.18f, 0.90f);
    private static readonly Color SelectedBg = new Color(1.00f, 0.85f, 0.28f, 0.95f);
    private static readonly Color SoldOutBg  = new Color(0.35f, 0.18f, 0.18f, 0.90f);

    private ShopEntry shopEntry;
    private ItemData sellItem;
    private EquipmentData sellEquipment;

    public event Action<ShopSlotUI> OnClicked;

    public ShopEntry GetShopEntry()           => shopEntry;
    public ItemData GetSellItem()             => sellItem;
    public EquipmentData GetSellEquipment()   => sellEquipment;

    private void FindComponents()
    {
        if (background   == null) background   = transform.Find("Background")?.GetComponent<Image>() ?? GetComponent<Image>();
        if (itemIcon     == null) itemIcon      = transform.Find("ItemIcon")?.GetComponent<Image>();
        if (itemNameText == null) itemNameText  = transform.Find("ItemName")?.GetComponent<TextMeshProUGUI>();
        if (priceText    == null) priceText     = transform.Find("PriceText")?.GetComponent<TextMeshProUGUI>();
        if (stockText    == null) stockText     = transform.Find("StockText")?.GetComponent<TextMeshProUGUI>();
    }

    public void SetBuyEntry(ShopEntry entry)
    {
        shopEntry     = entry;
        sellItem      = null;
        sellEquipment = null;
        FindComponents();

        bool soldOut = !entry.IsInfiniteStock && entry.GetRemainingStock() <= 0;

        if (itemIcon     != null) { itemIcon.sprite = entry.GetIcon(); itemIcon.enabled = entry.GetIcon() != null; }
        if (itemNameText != null) itemNameText.text = entry.GetName();
        if (priceText    != null) priceText.text    = $"G {entry.GetBuyPrice():N0}";
        if (stockText    != null)
        {
            stockText.gameObject.SetActive(!entry.IsInfiniteStock);
            if (!entry.IsInfiniteStock)
                stockText.text = soldOut ? "売切" : $"残{entry.GetRemainingStock()}";
        }

        SetSelected(false);
        if (soldOut && background != null) background.color = SoldOutBg;
    }

    public void SetSellItem(ItemData item, int count, int price)
    {
        sellItem      = item;
        shopEntry     = null;
        sellEquipment = null;
        FindComponents();

        if (itemIcon     != null) { itemIcon.sprite = item?.Icon; itemIcon.enabled = item?.Icon != null; }
        if (itemNameText != null) itemNameText.text = item?.ItemName ?? "";
        if (priceText    != null) priceText.text    = $"G {price:N0}";
        if (stockText    != null) { stockText.text = $"x{count}"; stockText.gameObject.SetActive(true); }
        SetSelected(false);
    }

    public void SetSellEquipment(EquipmentData eq, int price)
    {
        sellEquipment = eq;
        shopEntry     = null;
        sellItem      = null;
        FindComponents();

        if (itemIcon     != null) { itemIcon.sprite = eq?.Icon; itemIcon.enabled = eq?.Icon != null; }
        if (itemNameText != null) itemNameText.text = eq?.ItemName ?? "";
        if (priceText    != null) priceText.text    = $"G {price:N0}";
        if (stockText    != null) stockText.gameObject.SetActive(false);
        SetSelected(false);
    }

    public void SetSelected(bool selected)
    {
        if (background == null) background = transform.Find("Background")?.GetComponent<Image>() ?? GetComponent<Image>();
        if (background != null) background.color = selected ? SelectedBg : NormalBg;
    }

    public void OnPointerClick(PointerEventData eventData) => OnClicked?.Invoke(this);
}
