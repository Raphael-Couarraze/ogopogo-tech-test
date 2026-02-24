using System;
using TMPro;
using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    //Singleton
    public static MoneyManager Instance;

    //---- Script Variables ----//

    // Total money
    [SerializeField]
    private double Money;

    // Generated money per Second
    [SerializeField]
    private double BaseMoneyPerSecond = 1.0;

    // Temporary money bonus default value
    [SerializeField]
    private double TemporaryBonusPerSecond_Default = 0.5;

    // Temporary money bonus current value
    [SerializeField]
    private double TemporaryBonusPerSecond_Current = 0.0;

    // Time left for temporary bonus
    [SerializeField]
    private double temporaryBonusDuration = 2.0;

    // Time left for temporary bonus
    private double temporaryBonusTimeLeft = 0.0;

    // To optimize string change
    private float timer;
    private float updateRate = 0.1f;

    //---- UI ----//

    // Current owned money text
    [SerializeField]
    private TextMeshProUGUI currentMoney_Text;

    // Current money per second text
    [SerializeField]
    private TextMeshProUGUI currentMoneyPerSecond_Text;


    //---- Scene Objects ----//
    [SerializeField]
    private BuildingJuice mainBuilding;

    private void Awake()
    {
        Instance = this;
        Application.targetFrameRate = 60;
        ScalableBufferManager.ResizeBuffers(0.8f, 0.8f);
    }

    // Calling every frame
    public void Update()
    {
        if (Input.GetMouseButtonDown(0)) { 
            PointerClick();
        }

        // Reduces duration of temporary bonus (if activated)
        if (temporaryBonusTimeLeft > 0.0)
        {
            temporaryBonusTimeLeft -= Time.deltaTime;
            TemporaryBonusPerSecond_Current -= Time.deltaTime;
            if (temporaryBonusTimeLeft <= 0.0 || TemporaryBonusPerSecond_Current <= 0.0)
            {
                temporaryBonusTimeLeft = 0.0;
                TemporaryBonusPerSecond_Current = 0.0;
            }
        }

        // Total gain per second calculation (base + temp bonus)
        double totalPerSecond = BaseMoneyPerSecond + TemporaryBonusPerSecond_Current;

        // Adding money (according to time passed)
        Money += totalPerSecond * Time.deltaTime;

        // Only changes text at a certain rate
        timer += Time.deltaTime;
        if (timer >= updateRate)
        {
            currentMoneyPerSecond_Text.SetText("${0} / sec", +(float)Math.Round(totalPerSecond, 2));
            currentMoney_Text.SetText("${0}", (float)Math.Round(Money, 0));
        }
    }
    /// <summary>
    /// Activates when player clicks the screen
    /// </summary>
    public void PointerClick()
    {
        ClickBoost();
        mainBuilding.Bounce();
    }

    /// <summary>
    /// Increases the amount of money generated per second permanently.
    /// Exemple : UpgradeMoneyPerSecond(2.0) -> +2 extra money/second.
    /// </summary>
    public void UpgradeMoneyPerSecond(double valueAdded)
    {
        BaseMoneyPerSecond += valueAdded;
    }

    /// <summary>
    /// Called when clicked: temporarily increases money gain.
    /// </summary>
    public void ClickBoost()
    {
        TemporaryBonusPerSecond_Current = TemporaryBonusPerSecond_Default;
        temporaryBonusTimeLeft = temporaryBonusDuration;
    }

    /// <summary>
    /// Indicates if player can buy an object of given price, with its current amount of money.
    /// </summary>
    /// <param name="price"> The price of the object to buy.</param>
    /// <returns></returns>
    public bool canBuyItemOfPrice(float price)
    {
        return Money >= price;
    }

    /// <summary>
    /// Buy an item of given price.
    /// </summary>
    /// <param name="price">The price of the object to buy.</param>
    public void BuyingItem(float price)
    {
        Money -= price;
        BaseMoneyPerSecond = BaseMoneyPerSecond * 1.4f;
        TemporaryBonusPerSecond_Default = TemporaryBonusPerSecond_Default * 1.5f;
    }
}
