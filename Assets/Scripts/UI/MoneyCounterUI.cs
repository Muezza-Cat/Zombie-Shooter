using TMPro;
using UnityEngine;

public class MoneyCounterUI : MonoBehaviour
{
    private TextMeshProUGUI moneyText;

    private void Awake()
    {
        moneyText = GetComponent<TextMeshProUGUI>();
    }

    private void Start()
    {
        MoneyManager.Instance.OnMoneyUpdated += MoneyManager_OnMoneyUpdated;
    }

    private void MoneyManager_OnMoneyUpdated(object sender, MoneyManager.OnMoneyUpdatedEventArgs e)
    {
        moneyText.text = e.money.ToString();
    }
}
