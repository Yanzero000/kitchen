using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class RecipeUI : MonoBehaviour
{

    [SerializeField] private TextMeshProUGUI recipeNameText;
    [SerializeField] private Transform kitchenObjectParent;
    [SerializeField] private Image iconUITemplate;

    private void Start()
    {
        iconUITemplate.gameObject.SetActive(false);
    }

    public void UpdateUI( RecipeSO recipeSO )
    {
        recipeNameText.text = recipeSO.recipleName;
        foreach(KitchenObjectSO kitchenObjectSo in recipeSO.kitchenObjectSOList)
        {
            Image newIcon = GameObject.Instantiate(iconUITemplate);
            newIcon.transform .SetParent(kitchenObjectParent);
            newIcon.sprite = kitchenObjectSo.sprite;
            newIcon.gameObject.SetActive(true);
        }
    }
}
