using TMPro;
using UnityEngine;
using System;

public class UnitCounterUI : MonoBehaviour
{
    private TextMeshProUGUI remainingUnitCountText;

    private void Awake()
    {
        remainingUnitCountText = GetComponent<TextMeshProUGUI>();
    }

    private void Start()
    {
        if (WaveManager.Instance != null) WaveManager.Instance.OnUnitCountChanged += WaveManager_OnUnitCountChanged;
        else Debug.LogWarning("Null reference to WaveManager in UnitCounterUI");
    }


    private void WaveManager_OnUnitCountChanged(object sender, EventArgs e)
    {
        remainingUnitCountText.text = $"{WaveManager.Instance.GetRemainingUnitCountInWave()} / {WaveManager.Instance.GetTotalUnitCountInWave()}";
    }
}
