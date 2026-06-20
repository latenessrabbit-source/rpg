using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EquipConfirmDialogUI : MonoBehaviour
{
    public static EquipConfirmDialogUI Instance { get; private set; }

    [SerializeField] private GameObject panel;
    [SerializeField] private Image equipmentIcon;
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button cancelButton;

    private TextMeshProUGUI confirmButtonText;
    private Action _onConfirm;

    private void Awake()
    {
        Instance = this;

        if (panel        == null) panel         = FindChildByName(gameObject, "EquipConfirmPanel");
        if (equipmentIcon== null) equipmentIcon = FindChildByName(panel ?? gameObject, "EquipmentIcon")?.GetComponent<Image>();
        if (messageText  == null) messageText   = FindChildByName(panel ?? gameObject, "MessageText")?.GetComponent<TextMeshProUGUI>();
        if (confirmButton== null) confirmButton = FindChildByName(panel ?? gameObject, "ConfirmButton")?.GetComponent<Button>();
        if (cancelButton == null) cancelButton  = FindChildByName(panel ?? gameObject, "CancelButton")?.GetComponent<Button>();

        confirmButton?.onClick.AddListener(OnConfirm);
        cancelButton?.onClick.AddListener(OnCancel);

        if (confirmButton != null)
            confirmButtonText = confirmButton.GetComponentInChildren<TextMeshProUGUI>();

        if (panel != null) panel.SetActive(false);
    }

    public void Show(EquipmentData data, Action onConfirm)
    {
        var slotName = GetSlotName(data?.Slot ?? EquipmentSlot.Weapon);
        ShowInternal(data, $"「{data?.ItemName}」を\n{slotName}スロットに装備しますか？", "装備する", onConfirm);
    }

    public void ShowUnequip(EquipmentData data, Action onConfirm)
    {
        ShowInternal(data, $"「{data?.ItemName}」を\n外しますか？", "外す", onConfirm);
    }

    private void ShowInternal(EquipmentData data, string message, string confirmLabel, Action onConfirm)
    {
        _onConfirm = onConfirm;

        if (equipmentIcon != null)
        {
            equipmentIcon.sprite  = data?.Icon;
            equipmentIcon.enabled = data?.Icon != null;
        }

        if (messageText != null)
            messageText.text = message;

        if (confirmButtonText != null)
            confirmButtonText.text = confirmLabel;

        if (panel != null) panel.SetActive(true);
    }

    private void OnConfirm()
    {
        if (panel != null) panel.SetActive(false);
        _onConfirm?.Invoke();
        _onConfirm = null;
    }

    private void OnCancel()
    {
        if (panel != null) panel.SetActive(false);
        _onConfirm = null;
    }

    private static string GetSlotName(EquipmentSlot slot) => slot switch
    {
        EquipmentSlot.Weapon    => "武器",
        EquipmentSlot.SubWeapon => "サブ武器",
        EquipmentSlot.Head      => "頭",
        EquipmentSlot.Armor     => "鎧",
        EquipmentSlot.Waist     => "腰当",
        EquipmentSlot.Arms      => "腕当て",
        EquipmentSlot.Legs      => "足当て",
        _                       => slot.ToString()
    };

    private static GameObject FindChildByName(GameObject parent, string childName)
    {
        foreach (Transform t in parent.GetComponentsInChildren<Transform>(true))
            if (t.name == childName) return t.gameObject;
        return null;
    }
}
