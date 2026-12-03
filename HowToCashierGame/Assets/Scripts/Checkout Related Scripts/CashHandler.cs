using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CashHandler : MonoBehaviour
{
    public CheckoutBag checkoutBag;
    public ChoosePaymentMethod choosePaymentMethod;
    public CustomerSpawner customerSpawner;

    public Transform SpawnPos1;
    public Transform SpawnPos2;
    public Transform SpawnPos3;
    public Transform SpawnPos4;
    public Transform SpawnPos5;
    public Transform CashHolder;

    private Transform[] SpawnPositions = new Transform[5];

    private List<GameObject> CashObjects = new List<GameObject>();

    public Button grabCashButton;
    public Button grabChangeButton;
    public Button giveChangeButton;
    public Button enterChangeButton;

    public TextMeshPro givenCashText;
    public TextMeshProUGUI dueCashText;
    public TextMeshProUGUI currentChangeAmount;
    public TextMeshProUGUI baseChangeAmount;

    public GameObject Cash;
    public GameObject ChangePanel;

    private bool HasNotCreatedStack = true;
    private bool hasGrabbedCash = false;
    private bool canGetChange = false;
    private bool gettingChange = false;
    private bool isChangeAmountCorrect = false;
    private bool customerReadyForCheckout = false;
    private bool hasGivenChange = false;

    private int enteredCents = 0;

    float totalPrice;
    float givenPrice;
    float ChangeDue;

    void Start()
    {
        SpawnPositions[0] = SpawnPos1;
        SpawnPositions[1] = SpawnPos2;
        SpawnPositions[2] = SpawnPos3;
        SpawnPositions[3] = SpawnPos4;
        SpawnPositions[4] = SpawnPos5;

        ChangePanel.SetActive(false);

        givenCashText.gameObject.SetActive(false);
        currentChangeAmount.gameObject.SetActive(false);

        baseChangeAmount.text = "$0.00";
        dueCashText.text = "$0.00";

        grabCashButton.gameObject.SetActive(false);
        grabCashButton.interactable = false;

        grabChangeButton.gameObject.SetActive(false);
        grabChangeButton.interactable = false;

        giveChangeButton.gameObject.SetActive(false);
        giveChangeButton.interactable = false;

        ChangeDue = 0;
        givenPrice = 0;
        totalPrice = 0;
    }

    void Update()
    {
        CheckCanGrabCashStatus();

        if (hasGrabbedCash)
        {
            grabCashButton.gameObject.SetActive(false);
            grabCashButton.interactable = false;
        }

        if (canGetChange)
        {
            grabChangeButton.gameObject.SetActive(true);
            grabChangeButton.interactable = true;
        }
        if (gettingChange)
        {
            grabChangeButton.gameObject.SetActive(false);
            grabChangeButton.interactable = false;
        }
        if (hasGivenChange)
        {
            giveChangeButton.gameObject.SetActive(false);
            giveChangeButton.interactable = false;
        }
        if (isChangeAmountCorrect)
        {
            giveChangeButton.gameObject.SetActive(true);
            giveChangeButton.interactable = true;

            ChangePanel.SetActive(false);
        }
    }

    public void SetTotalPrice(float Total)
    {
        totalPrice = Total;
    }

    public void CheckCanGrabCashStatus()
    {
        GameObject currentCustomer = customerSpawner.GetCurrentCustomer();

        if (currentCustomer == null)
            return;

        CustomerBehavior customerBehavior =
            currentCustomer.GetComponent<CustomerBehavior>();

        if (checkoutBag.GetCustomerReadyToPay()
            && customerBehavior.paymentMethod == PaymentMethod.Cash)
        {
            if (HasNotCreatedStack)
            {
                if (customerSpawner.GetCurrentCustomerValidity() == CustomerValidity.Valid) {
                    CreateCashStack(0);
                }
                else
                {
                    CreateCashStack(GetInvalidVariable());
                }

            }

            grabCashButton.interactable = true;
            grabCashButton.gameObject.SetActive(true);
        }
    }

    public float GetInvalidVariable()
    {
        float invalidVariable = UnityEngine.Random.Range(11, 20);
        if(invalidVariable - totalPrice < 0)
        {
            while (invalidVariable - totalPrice < 0)
            {
                invalidVariable += 1;
            }
        }
        return invalidVariable;
    }
    public void CreateCashStack(float InvalidChanger)
    {
        if (totalPrice < 10)
        {
            GameObject cashItem = Instantiate(
                Cash,
                SpawnPositions[0].position,
                SpawnPositions[0].rotation,
                CashHolder);

            CashObjects.Add(cashItem);
            givenPrice = 10f - InvalidChanger;
        }
        else if (totalPrice >= 10 && totalPrice < 20)
        {
            for (int i = 0; i < 2; i++)
            {
                GameObject cashItem = Instantiate(
                    Cash,
                    SpawnPositions[i].position,
                    SpawnPositions[i].rotation,
                    CashHolder);

                CashObjects.Add(cashItem);
            }

            givenPrice = 20f - InvalidChanger;
        }
        else if (totalPrice >= 20 && totalPrice < 30)
        {
            for (int i = 0; i < 3; i++)
            {
                GameObject cashItem = Instantiate(
                    Cash,
                    SpawnPositions[i].position,
                    SpawnPositions[i].rotation,
                    CashHolder);

                CashObjects.Add(cashItem);
            }

            givenPrice = 30f - InvalidChanger;
        }
        else if (totalPrice >= 30 && totalPrice < 40)
        {
            for (int i = 0; i < 4; i++)
            {
                GameObject cashItem = Instantiate(
                    Cash,
                    SpawnPositions[i].position,
                    SpawnPositions[i].rotation,
                    CashHolder);

                CashObjects.Add(cashItem);
            }

            givenPrice = 40f - InvalidChanger;
        }
        else if (totalPrice >= 40 && totalPrice < 50)
        {
            for (int i = 0; i < SpawnPositions.Length; i++)
            {
                GameObject cashItem = Instantiate(
                    Cash,
                    SpawnPositions[i].position,
                    SpawnPositions[i].rotation,
                    CashHolder);

                CashObjects.Add(cashItem);
            }

            givenPrice = 50f - InvalidChanger;
        }
        else
        {
            for (int i = 0; i < SpawnPositions.Length; i++)
            {
                GameObject cashItem = Instantiate(
                    Cash,
                    SpawnPositions[i].position,
                    SpawnPositions[i].rotation,
                    CashHolder);

                CashObjects.Add(cashItem);
            }

            givenPrice = totalPrice + 10f - InvalidChanger;
        }
        Debug.Log("Total Price: " + givenPrice);
        givenCashText.gameObject.SetActive(true);
        givenCashText.text = "$" + givenPrice.ToString("F2");

        ChangeDue = (float)Math.Round(givenPrice - totalPrice, 2);
        dueCashText.text = "$" + ChangeDue.ToString("F2");
        Debug.Log("Change Due: $" + ChangeDue.ToString("F2"));

        HasNotCreatedStack = false;
    }



    public void RemoveCashStack()
    {
        givenCashText.gameObject.SetActive(false);

        foreach (GameObject cashObject in CashObjects)
        {
            Destroy(cashObject);
        }

        CashObjects.Clear();

        hasGrabbedCash = true;
        canGetChange = true;
    }

    public void OpenChangePanel()
    {
        ChangePanel.SetActive(true);

        gettingChange = true;

        ClearChange();
    }

    public void ChangeCalculatorMethod(string number)
    {
        int digit = int.Parse(number);

        enteredCents = (enteredCents * 10) + digit;

        float displayAmount = enteredCents / 100f;

        baseChangeAmount.gameObject.SetActive(false);
        currentChangeAmount.gameObject.SetActive(true);

        currentChangeAmount.text = "$" + displayAmount.ToString("F2");

        Debug.Log("Current Change Entered: " + displayAmount.ToString("F2"));
    }

    public void CheckCorrectChange()
    {
        float enteredAmount = enteredCents / 100f;

        if (Mathf.Abs(enteredAmount - ChangeDue) < 0.01f)
        {
            isChangeAmountCorrect = true;

            Debug.Log("Correct Change");
        }
        else
        {
            Debug.Log(
                $"Incorrect Change. Entered: {enteredAmount:F2} Expected: {ChangeDue:F2}"
            );
        }
    }

    public void ClearChange()
    {
        enteredCents = 0;

        currentChangeAmount.text = "";
        currentChangeAmount.gameObject.SetActive(false);

        baseChangeAmount.text = "$0.00";
        baseChangeAmount.gameObject.SetActive(true);
    }

    public void GiveChangeBack()
    {
        hasGivenChange = true;
        customerReadyForCheckout = true;

        InteractionController.instance.UpdateCost();
    }

    public bool GetGettingChange()
    {
        return gettingChange;
    }

    public bool GetIsCustomerReady()
    {

        return customerReadyForCheckout;
    }

    public void ResetAll()
    {
        HasNotCreatedStack = true;
        hasGrabbedCash = false;
        canGetChange = false;
        gettingChange = false;
        isChangeAmountCorrect = false;
        customerReadyForCheckout = false;
        hasGivenChange = false;

        ChangePanel.SetActive(false);

        givenCashText.gameObject.SetActive(false);
        currentChangeAmount.gameObject.SetActive(false);

        baseChangeAmount.text = "$0.00";

        grabCashButton.gameObject.SetActive(false);
        grabCashButton.interactable = false;

        grabChangeButton.gameObject.SetActive(false);
        grabChangeButton.interactable = false;

        giveChangeButton.gameObject.SetActive(false);
        giveChangeButton.interactable = false;

        ChangeDue = 0;
        givenPrice = 0;
        totalPrice = 0;
    }
}