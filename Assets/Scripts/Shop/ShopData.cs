using UnityEngine;

[CreateAssetMenu(fileName = "NewShop", menuName = "RPG/Shop")]
public class ShopData : ScriptableObject
{
    [SerializeField] private string shopName = "ショップ";
    [SerializeField] private bool canSell = true;
    [SerializeField][Range(0f, 1f)] private float sellRatio = 0.5f;
    [SerializeField] private ShopEntry[] entries = new ShopEntry[0];

    public string ShopName   => shopName;
    public bool CanSell      => canSell;
    public float SellRatio   => sellRatio;
    public ShopEntry[] Entries => entries;

    public void InitializeStock()
    {
        foreach (var entry in entries)
            entry.Initialize();
    }
}
