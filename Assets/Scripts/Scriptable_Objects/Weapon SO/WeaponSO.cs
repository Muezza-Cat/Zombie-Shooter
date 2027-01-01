using UnityEngine;

[CreateAssetMenu(fileName = "WeaponSO", menuName = "Scriptable Objects/WeaponSO")]
public class WeaponSO : ScriptableObject
{
    public Sprite weaponSprite;
    public GameObject weaponGameObject;

    public float damageAmount;
    public float reloadTime;
    public float fireRate;
    public float weaponRange = 50f;
    public int magSize;
    public int gunCount = 1; //Not needed till now;

    public int price;
    public bool isUnlocked = true;
}
