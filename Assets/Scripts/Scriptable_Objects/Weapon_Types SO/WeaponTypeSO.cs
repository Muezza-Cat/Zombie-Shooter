using UnityEngine;

[CreateAssetMenu(fileName = "WeaponTypeSO", menuName = "Scriptable Objects/WeaponTypeSO")]
public class WeaponTypeSO : ScriptableObject
{
    public float damageAmount;
    public float reloadTime;
    public float fireRate;
    public float weaponRange = 50f;
    public int magSize;
    public int gunCount = 1;
}
