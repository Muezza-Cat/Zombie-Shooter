using UnityEngine;

//Fixed Independent Class;
public class LookAtCamera : MonoBehaviour
{

    //Limit Update Rate
    private float updateRate = 6f; //6 times per second
    private float updateGapElapsedTime = 0f;

    private void Update()
    {
        updateGapElapsedTime += Time.deltaTime;
        if (updateGapElapsedTime <= 1 / updateRate) return;
        updateGapElapsedTime = 0f;

        transform.LookAt(Camera.main.transform);
    }
}
