using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;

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

    public UnityEngine.UI.Button grabCashButton;
    public UnityEngine.UI.Button grabChangeButton;
    public UnityEngine.UI.Button giveChangeButton;
    public UnityEngine.UI.Button enterChangeButton;

    public TextMeshPro givenCashText;
    public TextMeshProUGUI currentChangeAmount;

    public GameObject Cash;
    public GameObject ChangePanel;

    private bool HasNotCreatedStack = true;
    private bool hasGrabbedCash = false;
    private bool canGetChange = false;
    private bool gettingChange = false;
    private bool isChangeAmountCorrect = false;
    private bool customerReadyForCheckout = false;


    float totalPrice;
    float givenPrice;
    // Start is called once before the first execution of Update after the MonoBehaviour is created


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

        grabCashButton.gameObject.SetActive(false);
        grabCashButton.interactable = false;

        grabChangeButton.gameObject.SetActive(false);
        grabChangeButton.interactable = false;

        giveChangeButton.gameObject.SetActive(false);
        giveChangeButton.interactable = false;

        givenPrice = 0;
        totalPrice = 0;
    }

    // Update is called once per frame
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
        if (isChangeAmountCorrect)
        {
            giveChangeButton.gameObject.SetActive(true);
            giveChangeButton.interactable = true;
        }
    }

    public void SetTotalPrice(float Total)
    {
        totalPrice = Total;
        //Debug.Log("Total Price To Pay: " + (float)InteractionController.instance.Total / 100);
    }



    public void CheckCanGrabCashStatus()
    {
        GameObject currentCustomer = customerSpawner.GetCurrentCustomer();

        if (currentCustomer == null)
            return;

        CustomerBehavior customerBehavior = currentCustomer.GetComponent<CustomerBehavior>();

        if (checkoutBag.GetCustomerReadyToPay() && customerBehavior.paymentMethod == PaymentMethod.Cash)
        {
            if (HasNotCreatedStack)
            {
                CreateCashStack();
            }
            grabCashButton.interactable = true;
            grabCashButton.gameObject.SetActive(true);

        }
    }

    public void CreateCashStack()
    {
        if (totalPrice < 10)
        {
            Debug.Log("A Cash Object has Been Added");
            GameObject CashItem = Instantiate(Cash, SpawnPositions[0].position, SpawnPositions[0].rotation, CashHolder);
            CashObjects.Add(CashItem);
            givenPrice = 10f;

        }
        else if (totalPrice >= 10 && totalPrice < 20)
        {
            for (int i = 0; i < 2; i++)
            {
                GameObject CashItem = Instantiate(Cash, SpawnPositions[i].position, SpawnPositions[i].rotation, CashHolder);
                CashObjects.Add(CashItem);
            }
            Debug.Log("2 Cash Objects has Been Added");
            givenPrice = 20f;
        }
        else if (totalPrice >= 20 && totalPrice < 30)
        {
            for (int i = 0; i < 3; i++)
            {
                GameObject CashItem = Instantiate(Cash, SpawnPositions[i].position, SpawnPositions[i].rotation, CashHolder);
                CashObjects.Add(CashItem);
            }
            Debug.Log("3 Cash Objects has Been Added");
            givenPrice = 30f;
        }
        else if (totalPrice >= 30 && totalPrice < 40)
        {
            for (int i = 0; i < 4; i++)
            {
                GameObject CashItem = Instantiate(Cash, SpawnPositions[i].position, SpawnPositions[i].rotation, CashHolder);
                CashObjects.Add(CashItem);
            }
            Debug.Log("4 Cash Objects has Been Added");
            givenPrice = 40f;
        }
        else if (totalPrice >= 40 && totalPrice < 50)
        {
            for (int i = 0; i < SpawnPositions.Length; i++)
            {
                GameObject CashItem = Instantiate(Cash, SpawnPositions[i].position, SpawnPositions[i].rotation, CashHolder);
                CashObjects.Add(CashItem);
            }
            Debug.Log("5 Cash Objects has Been Added");
            givenPrice = 50f;
        }
        else
        {
            for (int i = 0; i < SpawnPositions.Length; i++)
            {
                GameObject CashItem = Instantiate(Cash, SpawnPositions[i].position, SpawnPositions[i].rotation, CashHolder);
                CashObjects.Add(CashItem);
            }
            givenPrice = totalPrice + 10f;
        }

        givenCashText.gameObject.SetActive(true);
        givenCashText.SetText("$" + givenPrice);

        HasNotCreatedStack = false;
    }



    public void RemoveCashStack()
    {
        givenCashText.gameObject.SetActive(false);
        for(int i = 0; i < CashObjects.Count; i++)
        {
            Destroy(CashObjects[i]);
        }
        CashObjects.Clear();
        hasGrabbedCash = true;
        canGetChange = true;
    }


    public void OpenChangePanel()
    {
        ChangePanel.SetActive(true);
        gettingChange = true;

        grabChangeButton.gameObject.SetActive(false);
        grabChangeButton.interactable = false;
    }



    public void CheckCorrectChange()
    {
        /*
        if (currentChangeAmount.text.Equals(givenCashText.text))
        {
            //Play Sound Effect
            isChangeAmountCorrect = true;
        }
        */
        isChangeAmountCorrect = true; //Just For testing
        ChangePanel.SetActive(false);
    }
    public void ClearChange()
    {
        currentChangeAmount.SetText("0.00");
    }


    public void GiveChangeBack()
    {
        customerReadyForCheckout = true;
    }

    public bool GetGettingChange()
    {
        return gettingChange;
    }

    public bool GetIsCustomerReady()
    {
        return customerReadyForCheckout;
    }
}
