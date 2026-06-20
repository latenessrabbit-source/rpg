using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class EquipmentSlotUI : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image itemIcon;
    [SerializeField] private Image background;
    [SerializeField] private TextMeshProUGUI slotNameText;

    private static readonly Color NormalBg   = new Color(0.18f, 0.18f, 0.18f, 0.95f);
    private static readonly Color SelectedBg = new Color(1.00f, 0.85f, 0.28f, 0.95f);

    private EquipmentSlot slot;

    public EquipmentSlot Slot => slot;
    public event Action<EquipmentSlotUI> OnSlotClicked;

public void Initialize(EquipmentSlot equipmentSlot, string displayName)
    {
        slot = equipmentSlot;

        if (background   == null) background   = transform.Find("Background")?.GetComponent<Image>() ?? GetComponent<Image>();
        if (itemIcon     == null) itemIcon      = transform.Find("ItemIcon")?.GetComponent<Image>();
        if (slotNameText == null) slotNameText  = transform.Find("SlotName")?.GetComponent<TextMeshProUGUI>();

        if (slotNameText != null) slotNameText.text = displayName;
        Refresh(null);
        SetSelected(false);
    }

    public void Refresh(EquipmentData data)
    {
        if (itemIcon == null) return;
        itemIcon.sprite  = data?.Icon;
        itemIcon.enabled = data?.Icon != null;
    }

    public void SetSelected(bool selected)
    {
        if (background != null)
            background.color = selected ? SelectedBg : NormalBg;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        OnSlotClicked?.Invoke(this);
    }
}
