using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "RPG/Item")]
public class ItemData : ScriptableObject
{
    [SerializeField] private string itemName;
    [SerializeField] private Sprite icon;
    [SerializeField][TextArea] private string description;
    [SerializeField] private int price;
    [SerializeField] private int healHp;
    [SerializeField] private int healMp;

    public string ItemName    => itemName;
    public Sprite Icon        => icon;
    public string Description => description;
    public int Price          => price;
    public int HealHp         => healHp;
    public int HealMp         => healMp;
}
