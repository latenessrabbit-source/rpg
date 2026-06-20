using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopUI : MonoBehaviour
{
    [Header("パネル")]
    [SerializeField] private GameObject panel;

    [Header("タブ")]
    [SerializeField] private Button tabBuy;
    [SerializeField] private Button tabSell;

    [Header("コンテンツ")]
    [SerializeField] private GameObject buyContent;
    [SerializeField] private GameObject sellContent;
    [SerializeField] private Transform buyGrid;
    [SerializeField] private Transform sellGrid;

    [Header("スロットプレハブ")]
    [SerializeField] private GameObject shopSlotPrefab;

    [Header("ヘッダー情報")]
    [SerializeField] private TextMeshProUGUI shopNameText;
    [SerializeField] private TextMeshProUGUI goldText;

    [Header("確認パネル")]
    [SerializeField] private GameObject confirmPanel;
    [SerializeField] private Image confirmIcon;
    [SerializeField] private TextMeshProUGUI confirmItemNameText;
    [SerializeField] private TextMeshProUGUI confirmDescriptionText;
    [SerializeField] private TextMeshProUGUI confirmTotalPriceText;
    [SerializeField] private TextMeshProUGUI confirmQuantityText;
    [SerializeField] private TextMeshProUGUI confirmActionText;
    [SerializeField] private Button confirmActionButton;
    [SerializeField] private Button confirmCancelButton;
    [SerializeField] private Button quantityPlusButton;
    [SerializeField] private Button quantityMinusButton;

    private static readonly Color TabActiveColor   = new Color(1.00f, 0.85f, 0.28f, 1f);
    private static readonly Color TabInactiveColor = new Color(0.28f, 0.28f, 0.28f, 1f);

    private ShopController currentShop;
    private PlayerWallet wallet;
    private Inventory inventory;

    private readonly List<ShopSlotUI> buySlots  = new();
    private readonly List<ShopSlotUI> sellSlots = new();
    private ShopSlotUI selectedSlot;

    private bool showingBuy = true;
    private int confirmQuantity;
    private int confirmUnitPrice;
    private bool confirmIsBuy;

    private static ShopUI instance;
    public static ShopUI Instance => instance;

    private void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;

        if (panel == null) panel = FindChildByName(gameObject, "ShopPanel");
        if (panel != null) panel.SetActive(false);
    }

    private void Start()
    {
        var player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            wallet    = player.GetComponent<PlayerWallet>();
            inventory = player.GetComponent<Inventory>();
        }

        if (wallet != null)    wallet.OnGoldChanged += RefreshGoldText;
        if (inventory != null) inventory.OnInventoryChanged += OnInventoryChanged;

        if (tabBuy  != null) tabBuy.onClick.AddListener(() => SwitchTab(true));
        if (tabSell != null) tabSell.onClick.AddListener(() => SwitchTab(false));

        if (confirmActionButton != null) confirmActionButton.onClick.AddListener(ExecuteConfirm);
        if (confirmCancelButton != null) confirmCancelButton.onClick.AddListener(HideConfirmPanel);
        if (quantityPlusButton  != null) quantityPlusButton.onClick.AddListener(() => ChangeQuantity(1));
        if (quantityMinusButton != null) quantityMinusButton.onClick.AddListener(() => ChangeQuantity(-1));

        if (panel != null)
        {
            var closeGO = FindChildByName(panel, "CloseButton");
            closeGO?.GetComponent<Button>()?.onClick.AddListener(CloseShop);
        }

        if (confirmPanel != null) confirmPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (wallet != null)    wallet.OnGoldChanged       -= RefreshGoldText;
        if (inventory != null) inventory.OnInventoryChanged -= OnInventoryChanged;
        if (instance == this)  instance = null;
    }

    public void OpenShop(ShopController shop)
    {
        currentShop = shop;
        if (panel == null) return;
        panel.SetActive(true);

        if (shopNameText != null) shopNameText.text = shop.ShopData.ShopName;
        if (tabSell != null)      tabSell.gameObject.SetActive(shop.ShopData.CanSell);

        RefreshGoldText();
        SwitchTab(true);
    }

    public void CloseShop()
    {
        HideConfirmPanel();
        if (panel != null) panel.SetActive(false);
        currentShop?.CloseShop();
        currentShop = null;
    }

    private void SwitchTab(bool toBuy)
    {
        showingBuy = toBuy;
        if (buyContent  != null) buyContent.SetActive(toBuy);
        if (sellContent != null) sellContent.SetActive(!toBuy);
        SetTabColor(tabBuy,  toBuy);
        SetTabColor(tabSell, !toBuy);
        selectedSlot = null;
        HideConfirmPanel();
        if (toBuy) RefreshBuySlots();
        else       RefreshSellSlots();
    }

    private void RefreshBuySlots()
    {
        ClearSlots(buySlots);
        if (currentShop == null || buyGrid == null || shopSlotPrefab == null) return;

        foreach (var entry in currentShop.ShopData.Entries)
        {
            var slot = CreateSlot(buyGrid);
            slot.SetBuyEntry(entry);
            slot.OnClicked += HandleBuySlotClicked;
            buySlots.Add(slot);
        }
    }

    private void RefreshSellSlots()
    {
        ClearSlots(sellSlots);
        if (currentShop == null || sellGrid == null || shopSlotPrefab == null || inventory == null) return;

        foreach (var entry in inventory.UseItems)
        {
            var slot = CreateSlot(sellGrid);
            slot.SetSellItem(entry.item, entry.count, currentShop.GetSellPrice(entry.item));
            slot.OnClicked += HandleSellItemSlotClicked;
            sellSlots.Add(slot);
        }

        foreach (var eq in inventory.HeldEquipment)
        {
            var slot = CreateSlot(sellGrid);
            slot.SetSellEquipment(eq, currentShop.GetSellPrice(eq));
            slot.OnClicked += HandleSellEquipSlotClicked;
            sellSlots.Add(slot);
        }
    }

    private void HandleBuySlotClicked(ShopSlotUI slot)
    {
        SelectSlot(slot);
        var entry = slot.GetShopEntry();
        if (entry == null) return;
        ShowConfirmPanel(entry.GetIcon(), entry.GetName(), entry.GetDescription(), entry.GetBuyPrice(), isBuy: true, isEquipSell: false);
    }

    private void HandleSellItemSlotClicked(ShopSlotUI slot)
    {
        SelectSlot(slot);
        var item = slot.GetSellItem();
        if (item == null) return;
        ShowConfirmPanel(item.Icon, item.ItemName, item.Description, currentShop.GetSellPrice(item), isBuy: false, isEquipSell: false);
    }

    private void HandleSellEquipSlotClicked(ShopSlotUI slot)
    {
        SelectSlot(slot);
        var eq = slot.GetSellEquipment();
        if (eq == null) return;
        ShowConfirmPanel(eq.Icon, eq.ItemName, eq.Description, currentShop.GetSellPrice(eq), isBuy: false, isEquipSell: true);
    }

    private void ShowConfirmPanel(Sprite icon, string itemName, string description, int unitPrice, bool isBuy, bool isEquipSell)
    {
        if (confirmPanel == null) return;

        confirmIsBuy     = isBuy;
        confirmQuantity  = 1;
        confirmUnitPrice = unitPrice;
        confirmPanel.SetActive(true);

        if (confirmIcon        != null) { confirmIcon.sprite = icon; confirmIcon.enabled = icon != null; }
        if (confirmItemNameText != null) confirmItemNameText.text = itemName;
        if (confirmDescriptionText != null) confirmDescriptionText.text = description;
        if (confirmActionText  != null) confirmActionText.text = isBuy ? "購入" : "売却";

        bool showQuantity = !isEquipSell;
        if (quantityPlusButton  != null) quantityPlusButton.gameObject.SetActive(showQuantity);
        if (quantityMinusButton != null) quantityMinusButton.gameObject.SetActive(showQuantity);
        if (confirmQuantityText != null) confirmQuantityText.gameObject.SetActive(showQuantity);

        RefreshConfirmPrice();
    }

    private void ChangeQuantity(int delta)
    {
        confirmQuantity = Mathf.Max(1, confirmQuantity + delta);
        RefreshConfirmPrice();
    }

    private void RefreshConfirmPrice()
    {
        if (confirmTotalPriceText != null)
            confirmTotalPriceText.text = $"G {confirmUnitPrice * confirmQuantity:N0}";
        if (confirmQuantityText != null)
            confirmQuantityText.text = confirmQuantity.ToString();
    }

    private void ExecuteConfirm()
    {
        if (selectedSlot == null || currentShop == null) return;

        if (confirmIsBuy)
        {
            var entry = selectedSlot.GetShopEntry();
            if (entry == null) return;

            var result = currentShop.TryBuy(entry, confirmQuantity);
            if (result != BuyResult.Success)
            {
                Debug.LogWarning($"[ShopUI] 購入失敗: {result}");
                return;
            }
            RefreshBuySlots();
        }
        else
        {
            var item = selectedSlot.GetSellItem();
            var eq   = selectedSlot.GetSellEquipment();

            if (item != null)
            {
                var result = currentShop.TrySell(item, confirmQuantity);
                if (result != SellResult.Success)
                {
                    Debug.LogWarning($"[ShopUI] 売却失敗: {result}");
                    return;
                }
            }
            else if (eq != null)
            {
                var result = currentShop.TrySellEquipment(eq);
                if (result == SellResult.ItemEquipped)
                {
                    Debug.LogWarning("[ShopUI] 装備中のアイテムは売却できません。");
                    return;
                }
                if (result != SellResult.Success)
                {
                    Debug.LogWarning($"[ShopUI] 売却失敗: {result}");
                    return;
                }
            }
            RefreshSellSlots();
        }

        HideConfirmPanel();
        RefreshGoldText();
    }

    private void HideConfirmPanel()
    {
        if (confirmPanel != null) confirmPanel.SetActive(false);
        SelectSlot(null);
    }

    private void SelectSlot(ShopSlotUI slot)
    {
        selectedSlot?.SetSelected(false);
        selectedSlot = slot;
        selectedSlot?.SetSelected(true);
    }

    private void RefreshGoldText()
    {
        if (goldText != null && wallet != null)
            goldText.text = $"G: {wallet.Gold:N0}";
    }

    private void OnInventoryChanged()
    {
        if (!showingBuy && panel != null && panel.activeSelf)
            RefreshSellSlots();
    }

    private ShopSlotUI CreateSlot(Transform parent)
    {
        var go = Instantiate(shopSlotPrefab, parent);
        return go.GetComponent<ShopSlotUI>();
    }

    private void ClearSlots(List<ShopSlotUI> slots)
    {
        foreach (var s in slots) if (s != null) Destroy(s.gameObject);
        slots.Clear();
    }

    private static void SetTabColor(Button tab, bool active)
    {
        if (tab == null) return;
        var img = tab.GetComponent<Image>();
        if (img != null) img.color = active ? TabActiveColor : TabInactiveColor;
    }

    private static GameObject FindChildByName(GameObject parent, string childName)
    {
        foreach (Transform t in parent.GetComponentsInChildren<Transform>(true))
            if (t.name == childName) return t.gameObject;
        return null;
    }
}
