using System;
using UnityEngine;

public class PlayerWallet : MonoBehaviour
{
    [SerializeField] private int initialGold = 1000;

    private int gold;

    public int Gold => gold;
    public event Action OnGoldChanged;

    private void Awake()
    {
        gold = initialGold;
    }

    public bool Spend(int amount)
    {
        if (amount <= 0 || gold < amount) return false;
        gold -= amount;
        OnGoldChanged?.Invoke();
        return true;
    }

    public void Earn(int amount)
    {
        if (amount <= 0) return;
        gold += amount;
        OnGoldChanged?.Invoke();
    }
}
