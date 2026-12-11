using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] private Transform muzzleTransform;
    private Vector3 shootInput;

    [Header("Settings")]
    [SerializeField] private float shootDistance = 10f;
    [SerializeField] private float damageAmount = 4f;





    private void Update()
    {
        shootInput = new Vector3(InputManager.Instance.GetShootDirection().x, 0f, InputManager.Instance.GetShootDirection().y);

        if (shootInput.sqrMagnitude < 0.4f * 0.4f) return;
        Shoot();
    }


    private float shootRate = 0.05f; //12 shots every 1 sec;
    private float shootElapsedTime = 0.05f;
    private void Shoot()
    {
        //Shooting Rate because no gun fires that unrealistically;
        shootElapsedTime += Time.deltaTime;
        if (shootElapsedTime < shootRate) return;
        shootElapsedTime = 0f;

        if (Physics.Raycast(muzzleTransform.position, transform.forward, out RaycastHit hitInfo, shootDistance))
        {
            if (hitInfo.collider.TryGetComponent<IDamageable>(out IDamageable damageable))
            {
                damageable.TakeDamage(damageAmount);
            }
        } //else nothing;
    }
}
