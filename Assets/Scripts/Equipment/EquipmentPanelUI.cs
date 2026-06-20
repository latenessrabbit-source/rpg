using UnityEngine;
using TMPro;

public class EquipmentPanelUI : MonoBehaviour
{
    private static readonly (EquipmentSlot slot, string label)[] SlotDefs =
    {
        (EquipmentSlot.Weapon,     "武器"),
        (EquipmentSlot.SubWeapon,  "サブ武器"),
        (EquipmentSlot.Head,       "頭"),
        (EquipmentSlot.Armor, "鎧"),
        (EquipmentSlot.Waist, "腰当"),
        (EquipmentSlot.Arms,       "腕当て"),
        (EquipmentSlot.Legs,       "足当て"),
    };

    private PlayerEquipment playerEquipment;
    private PlayerStats playerStats;
    private EquipmentSlotUI[] slots;
    private EquipmentSlotUI selectedSlot;

    private TextMeshProUGUI attackLabel, defenseLabel, magicAttackLabel, magicDefenseLabel, speedLabel;

    private void Start()
    {
        var player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerEquipment = player.GetComponent<PlayerEquipment>();
            playerStats     = player.GetComponent<PlayerStats>();
        }
        else
        {
            Debug.LogWarning("[EquipmentPanelUI] 'Player' タグのオブジェクトが見つかりません。");
        }

        slots = GetComponentsInChildren<EquipmentSlotUI>();

        for (int i = 0; i < slots.Length && i < SlotDefs.Length; i++)
        {
            slots[i].Initialize(SlotDefs[i].slot, SlotDefs[i].label);
            slots[i].OnSlotClicked += HandleSlotClicked;
            slots[i].Refresh(playerEquipment?.GetEquipped(SlotDefs[i].slot));
        }

        attackLabel       = FindDeep("Label_Attack");
        defenseLabel      = FindDeep("Label_Defense");
        magicAttackLabel  = FindDeep("Label_MagicAttack");
        magicDefenseLabel = FindDeep("Label_MagicDefense");
        speedLabel        = FindDeep("Label_Speed");

        if (playerEquipment != null)
            playerEquipment.OnEquipmentChanged += HandleEquipmentChanged;
        if (playerStats != null)
            playerStats.OnStatsChanged += RefreshStats;

        RefreshStats();
    }

    private void OnDestroy()
    {
        if (playerEquipment != null)
            playerEquipment.OnEquipmentChanged -= HandleEquipmentChanged;
        if (playerStats != null)
            playerStats.OnStatsChanged -= RefreshStats;
    }

    private TextMeshProUGUI FindDeep(string childName)
    {
        foreach (var t in GetComponentsInChildren<Transform>(true))
            if (t.name == childName) return t.GetComponent<TextMeshProUGUI>();
        return null;
    }

    private void HandleEquipmentChanged(EquipmentSlot slot, EquipmentData data)
    {
        for (int i = 0; i < slots.Length && i < SlotDefs.Length; i++)
            if (SlotDefs[i].slot == slot) { slots[i].Refresh(data); break; }
    }

    private void HandleSlotClicked(EquipmentSlotUI clicked)
    {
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

    private void RefreshStats()
    {
        if (playerStats == null) return;
        if (attackLabel       != null) attackLabel.text       = $"攻撃  {playerStats.GetStat(StatType.Attack)}";
        if (defenseLabel      != null) defenseLabel.text      = $"防御  {playerStats.GetStat(StatType.Defense)}";
        if (magicAttackLabel  != null) magicAttackLabel.text  = $"魔攻  {playerStats.GetStat(StatType.MagicAttack)}";
        if (magicDefenseLabel != null) magicDefenseLabel.text = $"魔防  {playerStats.GetStat(StatType.MagicDefense)}";
        if (speedLabel        != null) speedLabel.text        = $"速度  {playerStats.GetStat(StatType.Speed)}";
    }
}
