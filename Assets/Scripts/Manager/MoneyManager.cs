using System;
using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    #region Singleton
    public static MoneyManager Instance { get; private set; }
    #endregion

    #region Events
    public event EventHandler<OnMoneyUpdatedEventArgs> OnMoneyUpdated;
    #endregion

    [Serializable]
    public class OnMoneyUpdatedEventArgs : EventArgs
    {
        public int money;
    }


    private int money;


    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        GameManager.Instance.OnGameWin += GameManager_OnGameWin;
        GameManager.Instance.OnGameLose += GameManager_OnGameLose;
    }


    public void CollectMoney(int amount)
    {
        money += amount;
        OnMoneyUpdated?.Invoke(this, new OnMoneyUpdatedEventArgs { money = money });
    }
    public void DeductMoney(int amount)
    {
        money -= amount;
        OnMoneyUpdated?.Invoke(this, new OnMoneyUpdatedEventArgs { money = money });
    }


    #region Event_Subscriptions
    private void GameManager_OnGameWin(object sender, GameManager.OnGameWinEventArgs e)
    {
        if (e.money < 0)
        {
            Debug.LogWarning("Money on win cannot be negative");
            return;
        }

        CollectMoney(e.money);
    }

    private void GameManager_OnGameLose(object sender, GameManager.OnGameLoseEventArgs e)
    {
        if (e.money < 0)
        {
            Debug.LogWarning("Money on win cannot be negative");
            return;
        }

        CollectMoney(e.money);
    }
    #endregion

}
