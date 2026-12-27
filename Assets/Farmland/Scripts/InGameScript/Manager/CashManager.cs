using System;
using UnityEngine;

public class CashManager : MonoBehaviour
{
    public static CashManager Instance;

    public static Action<int> updateCoinUI;

    public int totalCoin;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Start()
    {
        LoadCoin();
    }

    public int GetCoin()
    {
        return totalCoin;
    }

    public void AddCoin(int amount)
    {
        AudioManager.Instance?.PlayCoinCollectSound();
        totalCoin += amount;
        updateCoinUI?.Invoke(totalCoin);
        SaveCoin();
    }

    [NaughtyAttributes.Button]
    public void Add500Coin()
    {
        AddCoin(500);
    }

    public void ReduceCoin(int amount)
    {
        AddCoin(-amount);
    }

    private void LoadCoin()
    {
        totalCoin = SaveManager.Instance.gameData.coins;
        updateCoinUI?.Invoke(totalCoin);
    }

    private void SaveCoin()
    {
        SaveManager.Instance.gameData.coins = totalCoin;
    }
}
