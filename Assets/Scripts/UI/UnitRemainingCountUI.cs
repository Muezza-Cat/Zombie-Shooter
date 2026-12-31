using TMPro;
using UnityEngine;

public class UnitRemainingCountUI : MonoBehaviour
{
    private TextMeshProUGUI remainingUnitCountText;

    private void Awake()
    {
        remainingUnitCountText = GetComponent<TextMeshProUGUI>();
    }


    //Limit Update Rate
    private float updateRate = 6f; //6 times per second
    private float updateGapElapsedTime = 0f;
    private void Update()
    {
        if (remainingUnitCountText == null)
        {
            Debug.LogError("Missing reference to remainingUnitCountText in : " + this.gameObject.name);
            return;
        }

        updateGapElapsedTime += Time.deltaTime;
        if (updateGapElapsedTime <= 1 / updateRate) return;
        updateGapElapsedTime = 0f;

        remainingUnitCountText.text = $" {WaveManager.Instance.GetRemainingUnitCount().ToString() } / { WaveManager.Instance.GetUnitCountInWave().ToString()}";
    }

    public void RefreshUnitCountUI()
    {
        remainingUnitCountText.text = WaveManager.Instance.GetRemainingUnitCount().ToString();
    }
}
