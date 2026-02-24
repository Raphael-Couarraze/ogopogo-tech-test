using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class BuyableItem : MonoBehaviour
{
    //---- Variables ----//
    private MoneyManager _moneyManager;
    
    [SerializeField]
    private float baseCost;

    //---- UI ----//
    [SerializeField]
    private Image buyButton_Image;
    [SerializeField]
    private TextMeshProUGUI buyButton_Text;

    // Car object to clone when player buys this item
    [SerializeField]
    private GameObject clonableCar;

    private void Start()
    {
        _moneyManager = MoneyManager.Instance;
        buyButton_Text.text = "BUY $" + baseCost.ToString("N2");
    }

    // Calling every frame
    private void Update()
    {
        if (_moneyManager.canBuyItemOfPrice(baseCost))
        {
            buyButton_Image.color = Color.green;
        }
        else
        {
            buyButton_Image.color= Color.grey;
        }
    }

    /// <summary>
    /// Buy this item, if player's money is enough to cover the price.
    /// </summary>
    public void BuyItem()
    {
        if (_moneyManager.canBuyItemOfPrice(baseCost))
        {
            _moneyManager.BuyingItem(baseCost);
            baseCost = baseCost * 1.25f;
            buyButton_Text.text = "BUY $" + baseCost.ToString("N2");

            // Spawning new car
            Instantiate(clonableCar, new Vector3(0f, 1f, 32f), Quaternion.identity);
        }
    }

}
