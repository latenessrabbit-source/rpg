using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NewEquipment", menuName = "RPG/Equipment")]
public class EquipmentData : ScriptableObject
{
    [SerializeField] private string itemName;
    [SerializeField] private int price;
    [SerializeField] private EquipmentSlot slot;
    [SerializeField] private Sprite icon;
    [SerializeField] private string equipmentMesh;
    [SerializeField][TextArea] private string description;
    [SerializeField] private StatModifier[] statModifiers = Array.Empty<StatModifier>();

    public string ItemName                  => itemName;
    public int Price                        => price;
    public EquipmentSlot Slot               => slot;
    public Sprite Icon                      => icon;
    public string EquipmentMesh             => equipmentMesh;
    public string Description               => description;
    public StatModifier[] StatModifiers     => statModifiers;
}
