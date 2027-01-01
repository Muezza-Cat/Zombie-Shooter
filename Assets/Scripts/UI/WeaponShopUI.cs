using UnityEngine;
using UnityEngine.UI;


//Initialization, toggle lockState handling, buy handler
public class WeaponShopUI : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] private WeaponTypeSO weaponTypeSO;
    [SerializeField] private GameObject weaponUITemplate;
    [SerializeField] private Transform contentTransform;

    [SerializeField] private Button weaponShopCloseButton;

    private void Awake()
    {
        weaponShopCloseButton = GetComponentInChildren<Button>();

        weaponShopCloseButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });

        InitializeWeaponsInShop();

        gameObject.SetActive(false);
    }

    private void InitializeWeaponsInShop()
    {
        foreach (WeaponSO weaponSO in weaponTypeSO.WeaponSOLst)
        {
            WeaponTemplateUI weaponTemplateUI = Instantiate(weaponUITemplate, contentTransform).GetComponent<WeaponTemplateUI>();
            weaponTemplateUI.gameObject.SetActive(true);
            weaponTemplateUI.Initialize(weaponSO);
        }
    }
}
