using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class ItemBoxUI : MonoBehaviour
{
    [Header("パネル")]
    [SerializeField] private GameObject panel;
    [SerializeField] private Key toggleKey = Key.I;

    [Header("タブ (未設定の場合は自動検索)")]
    [SerializeField] private Button tabUseItem;
    [SerializeField] private Button tabEquipment;

    [Header("コンテンツ (未設定の場合は自動検索)")]
    [SerializeField] private GameObject useItemContent;
    [SerializeField] private GameObject equipmentContent;
    [SerializeField] private Transform useItemGrid;
    [SerializeField] private Transform equipmentGrid;

    [Header("スロットプレハブ")]
    [SerializeField] private GameObject itemSlotPrefab;

    private static readonly Color TabActiveColor   = new Color(1.00f, 0.85f, 0.28f, 1f);
    private static readonly Color TabInactiveColor = new Color(0.28f, 0.28f, 0.28f, 1f);

    private Inventory inventory;
    private PlayerEquipment playerEquipment;
    private readonly List<ItemSlotUI> useItemSlots   = new();
    private readonly List<ItemSlotUI> equipmentSlots = new();
    private ItemSlotUI selectedSlot;
    private bool showingUseItems = true;

    private void Awake()
    {
        // パネルが未設定なら子から検索
        if (panel == null)
            panel = FindChildByName(gameObject, "ItemBoxPanel");

        if (panel == null) { Debug.LogError("[ItemBoxUI] ItemBoxPanel が見つかりません。"); return; }

        if (tabUseItem  == null) tabUseItem  = FindChildByName(panel, "Tab_UseItem")?.GetComponent<Button>();
        if (tabEquipment == null) tabEquipment = FindChildByName(panel, "Tab_Equipment")?.GetComponent<Button>();

        if (useItemContent  == null) useItemContent  = FindChildByName(panel, "UseItemContent");
        if (equipmentContent == null) equipmentContent = FindChildByName(panel, "EquipmentContent");

        if (useItemGrid  == null && useItemContent  != null) useItemGrid  = FindChildByName(useItemContent,  "UseItemGrid")?.transform;
        if (equipmentGrid == null && equipmentContent != null) equipmentGrid = FindChildByName(equipmentContent, "EquipmentGrid")?.transform;

        if (itemSlotPrefab == null)
            Debug.LogWarning("[ItemBoxUI] itemSlotPrefab が設定されていません。Inspectorで Assets/Prefabs/ItemSlotPrefab を割り当ててください。");
    }

    private void Start()
    {
        var player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            inventory       = player.GetComponent<Inventory>();
            playerEquipment = player.GetComponent<PlayerEquipment>();
        }
        else
            Debug.LogWarning("[ItemBoxUI] 'Player'タグのオブジェクトが見つかりません。");

        if (inventory != null)
            inventory.OnInventoryChanged += RefreshCurrentTab;
        if (playerEquipment != null)
            playerEquipment.OnEquipmentChanged += OnEquipmentChanged;

        if (tabUseItem  != null) tabUseItem.onClick.AddListener(() => SwitchTab(true));
        if (tabEquipment != null) tabEquipment.onClick.AddListener(() => SwitchTab(false));

        // CloseButton を名前で探して接続
        if (panel != null)
        {
            var closeGO = FindChildByName(panel, "CloseButton");
            closeGO?.GetComponent<Button>()?.onClick.AddListener(TogglePanel);
        }

        if (panel != null) panel.SetActive(false);
        SwitchTab(true);
    }

    private void OnDestroy()
    {
        if (inventory != null)       inventory.OnInventoryChanged         -= RefreshCurrentTab;
        if (playerEquipment != null) playerEquipment.OnEquipmentChanged   -= OnEquipmentChanged;
    }

    private void OnEquipmentChanged(EquipmentSlot slot, EquipmentData data)
    {
        if (!showingUseItems) RefreshEquipment();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current[toggleKey].wasPressedThisFrame)
            TogglePanel();
    }

    public void TogglePanel()
    {
        if (panel == null) return;
        bool next = !panel.activeSelf;
        panel.SetActive(next);
        if (next) RefreshCurrentTab();
    }

    private void SwitchTab(bool toUseItems)
    {
        showingUseItems = toUseItems;
        if (useItemContent  != null) useItemContent.SetActive(toUseItems);
        if (equipmentContent != null) equipmentContent.SetActive(!toUseItems);
        SetTabColor(tabUseItem,   toUseItems);
        SetTabColor(tabEquipment, !toUseItems);
        selectedSlot = null;
        RefreshCurrentTab();
    }

    private void RefreshCurrentTab()
    {
        if (showingUseItems) RefreshUseItems();
        else RefreshEquipment();
    }

    private void RefreshUseItems()
    {
        foreach (var s in useItemSlots) if (s != null) Destroy(s.gameObject);
        useItemSlots.Clear();
        if (inventory == null || useItemGrid == null || itemSlotPrefab == null) return;

        foreach (var entry in inventory.UseItems)
        {
            var go   = Instantiate(itemSlotPrefab, useItemGrid);
            var slot = go.GetComponent<ItemSlotUI>();
            slot.SetUseItem(entry.item, entry.count);
            slot.OnClicked += HandleSlotClicked;
            useItemSlots.Add(slot);
        }
    }

    private void RefreshEquipment()
    {
        foreach (var s in equipmentSlots) if (s != null) Destroy(s.gameObject);
        equipmentSlots.Clear();
        if (inventory == null || equipmentGrid == null || itemSlotPrefab == null) return;

        foreach (var eq in inventory.HeldEquipment)
        {
            var go   = Instantiate(itemSlotPrefab, equipmentGrid);
            var slot = go.GetComponent<ItemSlotUI>();
            slot.SetEquipment(eq);
            slot.SetEquippedBadge(playerEquipment?.GetEquipped(eq.Slot) == eq);
            slot.OnClicked += HandleSlotClicked;
            equipmentSlots.Add(slot);
        }
    }

    private void HandleSlotClicked(ItemSlotUI clicked)
    {
        var equipData = clicked.GetEquipmentData();
        if (equipData != null)
        {
            var target     = playerEquipment;
            bool isEquipped = target != null && target.GetEquipped(equipData.Slot) == equipData;

            if (isEquipped)
                EquipConfirmDialogUI.Instance?.ShowUnequip(equipData, () => target.Unequip(equipData.Slot));
            else
                EquipConfirmDialogUI.Instance?.Show(equipData, () => target?.Equip(equipData));
            return;
        }

        if (selectedSlot == clicked)
        {
            selectedSlot.SetSelected(false);
            selectedSlot = null;
            return;
        }
        selectedSlot?.SetSelected(false);
        selectedSlot = clicked;
        selectedSlot.SetSelected(true);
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
