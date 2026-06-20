using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerEquipment : MonoBehaviour
{
    private readonly Dictionary<EquipmentSlot, EquipmentData> equipped = new();

    public event Action<EquipmentSlot, EquipmentData> OnEquipmentChanged;

    public bool Equip(EquipmentData data)
    {
        if (data == null) return false;
        equipped[data.Slot] = data;
        OnEquipmentChanged?.Invoke(data.Slot, data);
        return true;
    }

    public EquipmentData Unequip(EquipmentSlot slot)
    {
        if (!equipped.TryGetValue(slot, out EquipmentData data)) return null;
        equipped.Remove(slot);
        OnEquipmentChanged?.Invoke(slot, null);
        return data;
    }

    public EquipmentData GetEquipped(EquipmentSlot slot)
    {
        equipped.TryGetValue(slot, out EquipmentData data);
        return data;
    }

    public bool IsSlotEmpty(EquipmentSlot slot) => !equipped.ContainsKey(slot);

    public IReadOnlyDictionary<EquipmentSlot, EquipmentData> GetAllEquipped() => equipped;
}
