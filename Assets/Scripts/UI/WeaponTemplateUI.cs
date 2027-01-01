using UnityEngine;
using UnityEngine.UI;

public class WeaponTemplateUI : MonoBehaviour
{
    private Image weaponImage;
    

    private void Awake()
    {
        weaponImage = GetComponent<Image>();
    }   

    public void Initialize(WeaponSO weaponSO)
    {
        //weaponImage.sprite = weaponSO.weaponSprite;
    }
}
