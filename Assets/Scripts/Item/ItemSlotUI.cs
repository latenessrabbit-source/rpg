using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class ItemSlotUI : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image itemIcon;
    [SerializeField] private Image background;
    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI countText;

    private static readonly Color NormalBg   = new Color(0.18f, 0.18f, 0.18f, 0.90f);
    private static readonly Color SelectedBg = new Color(1.00f, 0.85f, 0.28f, 0.95f);

    private ItemData itemData;
    private EquipmentData equipmentData;
    private GameObject equippedBadge;

    public event Action<ItemSlotUI> OnClicked;

    public ItemData GetItemData() => itemData;
    public EquipmentData GetEquipmentData() => equipmentData;

    public void SetEquippedBadge(bool show)
    {
        if (show && equippedBadge == null)
            equippedBadge = CreateEquippedBadge();
        if (equippedBadge != null)
            equippedBadge.SetActive(show);
    }

    private GameObject CreateEquippedBadge()
    {
        var badge = new GameObject("EquippedBadge", typeof(RectTransform));
        badge.transform.SetParent(transform, false);

        var rt = badge.GetComponent<RectTransform>();
        rt.anchorMin        = new Vector2(1f, 1f);
        rt.anchorMax        = new Vector2(1f, 1f);
        rt.pivot            = new Vector2(1f, 1f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta        = new Vector2(22f, 22f);

        var bg = badge.AddComponent<Image>();
        bg.color = new Color(0.15f, 0.55f, 0.25f, 0.95f);

        var textGO = new GameObject("E", typeof(RectTransform));
        textGO.transform.SetParent(badge.transform, false);
        var trt = textGO.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero;
        trt.offsetMax = Vector2.zero;

        var tmp = textGO.AddComponent<TextMeshProUGUI>();
        tmp.text      = "E";
        tmp.fontSize  = 14f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color     = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;

        return badge;
    }

    public void SetUseItem(ItemData data, int count)
    {
        itemData = data;
        equipmentData = null;
        if (background  == null) background  = transform.Find("Background")?.GetComponent<Image>() ?? GetComponent<Image>();
        if (itemIcon    == null) itemIcon     = transform.Find("ItemIcon")?.GetComponent<Image>();
        if (itemNameText== null) itemNameText = transform.Find("ItemName")?.GetComponent<TextMeshProUGUI>();
        if (countText   == null) countText    = transform.Find("CountText")?.GetComponent<TextMeshProUGUI>();

        if (itemIcon != null)     { itemIcon.sprite = data?.Icon; itemIcon.enabled = data?.Icon != null; }
        if (itemNameText != null) itemNameText.text = data?.ItemName ?? "";
        if (countText != null)    { countText.text = $"x{count}"; countText.gameObject.SetActive(true); }
        SetSelected(false);
    }

    public void SetEquipment(EquipmentData data)
    {
        equipmentData = data;
        itemData = null;
        if (background  == null) background  = transform.Find("Background")?.GetComponent<Image>() ?? GetComponent<Image>();
        if (itemIcon    == null) itemIcon     = transform.Find("ItemIcon")?.GetComponent<Image>();
        if (itemNameText== null) itemNameText = transform.Find("ItemName")?.GetComponent<TextMeshProUGUI>();
        if (countText   == null) countText    = transform.Find("CountText")?.GetComponent<TextMeshProUGUI>();

        if (itemIcon != null)     { itemIcon.sprite = data?.Icon; itemIcon.enabled = data?.Icon != null; }
        if (itemNameText != null) itemNameText.text = data?.ItemName ?? "";
        if (countText != null)    countText.gameObject.SetActive(false);
        SetSelected(false);
    }

    public void SetSelected(bool selected)
    {
        if (background == null) background = transform.Find("Background")?.GetComponent<Image>() ?? GetComponent<Image>();
        if (background != null) background.color = selected ? SelectedBg : NormalBg;
    }

    public void OnPointerClick(PointerEventData eventData) => OnClicked?.Invoke(this);
}
