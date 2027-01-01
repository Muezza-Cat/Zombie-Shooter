using UnityEngine;

//Fixed Independent Class;
public class LookAtCamera : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;

    private void Awake()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }
    }


    private void LateUpdate()
    {
        if (targetCamera == null) return;

        transform.LookAt(targetCamera.transform);
    }
}
