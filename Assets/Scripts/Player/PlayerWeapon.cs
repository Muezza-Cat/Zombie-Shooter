using TMPro;
using UnityEngine;


public class PlayerWeapon : MonoBehaviour
{
    //Testing
    [SerializeField] private ParticleSystem bulletTrailParticle;

    [Header("Reference")]
    [SerializeField] private WeaponSO weaponTypeSO;
    [SerializeField] private TextMeshProUGUI ammoCountUI;
    [SerializeField] private Transform muzzleTransform;
    private Vector3 shootInput;

    [Header("Settings")]
    private int remainingAmmoInMag;

    private bool isWeaponEmpty = false;


    private void OnEnable()
    {
        ResetAmmo();
    }

    private void Start()
    {
        remainingAmmoInMag = weaponTypeSO.magSize;
        ammoCountUI.text = remainingAmmoInMag.ToString() + " / " + weaponTypeSO.magSize;
    }



    private void Update()
    {
        if (GameManager.Instance.gameState != GameManager.GameState.GamePlaying) return;

        shootInput = new Vector3(InputManager.Instance.GetShootDirection().x, 0f, InputManager.Instance.GetShootDirection().y);

        AmmunitionManager();

        if (shootInput.sqrMagnitude < 0.8f * 0.8f) return;
        Shoot();
    }


    private float shootElapsedTime = 0.05f;
    private void Shoot()
    {
        if (isWeaponEmpty) return;

        //Shooting Rate because no gun fires that unrealistically;
        shootElapsedTime += Time.deltaTime;
        if (shootElapsedTime < (1f / weaponTypeSO.fireRate)) return;
        shootElapsedTime = 0f;

        remainingAmmoInMag--;
        bulletTrailParticle.Emit(1);
        ammoCountUI.text = remainingAmmoInMag.ToString() + " / " + weaponTypeSO.magSize;
        if (Physics.Raycast(muzzleTransform.position, transform.forward, out RaycastHit hitInfo, weaponTypeSO.weaponRange))
        {
            if (hitInfo.collider.TryGetComponent<IDamageable>(out IDamageable damageable))
            {
                damageable.TakeDamage(weaponTypeSO.damageAmount);
            }
        } //else nothing;
    }


    private float weaponReloadElapsedTime = 0f;
    private void AmmunitionManager()
    {
        if (remainingAmmoInMag <= 0)
        {
            isWeaponEmpty = true;
            weaponReloadElapsedTime += Time.deltaTime;
            if (weaponReloadElapsedTime < weaponTypeSO.reloadTime) return;
            weaponReloadElapsedTime = 0f;

            remainingAmmoInMag = weaponTypeSO.magSize;
            ammoCountUI.text = remainingAmmoInMag.ToString() + " / " + weaponTypeSO.magSize;
            isWeaponEmpty = false;
        }
    }

    public void ResetAmmo()
    {
        remainingAmmoInMag = weaponTypeSO.magSize;
        ammoCountUI.text = remainingAmmoInMag.ToString() + " / " + weaponTypeSO.magSize;
        isWeaponEmpty = false;
    }
}
