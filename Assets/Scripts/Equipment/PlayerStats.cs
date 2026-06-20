using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerEquipment))]
public class PlayerStats : MonoBehaviour
{
    [Header("Base Stats")]
    [SerializeField] private int baseAttack       = 10;
    [SerializeField] private int baseDefense      = 5;
    [SerializeField] private int baseMagicAttack  = 5;
    [SerializeField] private int baseMagicDefense = 5;
    [SerializeField] private int baseSpeed        = 10;

    private PlayerEquipment equipment;
    private readonly Dictionary<StatType, int> stats = new();

    public event Action OnStatsChanged;

    private void Awake()
    {
        equipment = GetComponent<PlayerEquipment>();
        equipment.OnEquipmentChanged += HandleEquipmentChanged;
        RecalculateStats();
    }

    private void OnDestroy()
    {
        if (equipment != null)
            equipment.OnEquipmentChanged -= HandleEquipmentChanged;
    }

    private void HandleEquipmentChanged(EquipmentSlot slot, EquipmentData data) => RecalculateStats();

    private void RecalculateStats()
    {
        stats[StatType.Attack]       = baseAttack;
        stats[StatType.Defense]      = baseDefense;
        stats[StatType.MagicAttack]  = baseMagicAttack;
        stats[StatType.MagicDefense] = baseMagicDefense;
        stats[StatType.Speed]        = baseSpeed;

        foreach (var kvp in equipment.GetAllEquipped())
        {
            if (kvp.Value == null) continue;
            foreach (var mod in kvp.Value.StatModifiers)
                stats[mod.type] += mod.value;
        }

        OnStatsChanged?.Invoke();
    }

    public int GetStat(StatType type) =>
        stats.TryGetValue(type, out int v) ? v : 0;
}
