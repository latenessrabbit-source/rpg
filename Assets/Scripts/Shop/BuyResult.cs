public enum BuyResult
{
    Success,
    NotEnoughGold,
    OutOfStock,
    InvalidEntry,
    NoWallet,
}

public enum SellResult
{
    Success,
    CannotSell,
    ItemNotOwned,
    ItemEquipped,
    InvalidItem,
    NoWallet,
}
