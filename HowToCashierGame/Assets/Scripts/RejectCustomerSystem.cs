using NUnit.Framework.Constraints;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RejectCustomerSystem : MonoBehaviour
{
    public CustomerSpawner customerSpawner;
    public CashHandler cashHandler;
    public InteractionController interactionController;
    public DayoftheWeek dayoftheWeek;

    public Button rejectButton;

    public AudioSource rejectedCustomerSoundEffect;
    public SoundSystem soundSystem;

    int wronglyRejectedCustomers = 0;
    int correctlyRejectedCustomers = 0;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rejectButton.interactable = false;
        rejectButton.gameObject.SetActive(false);
        if (!(dayoftheWeek.GetDay() == GameManager.Day.Monday))
        {
            StartCoroutine(EnableRejectButton());
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CustomerRejected()
    {
        CustomerValidity customerValid = customerSpawner.GetCurrentCustomerValidity();
        if(customerValid == CustomerValidity.Valid)
        {
            wronglyRejectedCustomers++;
        }
        else
        {
            correctlyRejectedCustomers++;
        }
        Debug.Log("Correctly Rejected Customers: " +  correctlyRejectedCustomers + "\nWrongly Rejected Customer: " + wronglyRejectedCustomers);
        interactionController.CheckoutInvalidCustomer();
        rejectButton.interactable = false;
        rejectButton.gameObject.SetActive(false);

        rejectedCustomerSoundEffect.volume = soundSystem.CheckDialougeSliderValue() * soundSystem.CheckMasterSliderValue();

        float randomPitch = UnityEngine.Random.Range(-10, 26);
        randomPitch /= 10;
        rejectedCustomerSoundEffect.pitch = randomPitch;
        rejectedCustomerSoundEffect.Play();

        cashHandler.RemoveCashStack();
        cashHandler.ResetAll();

        StartCoroutine(EnableRejectButton());

    }

    IEnumerator EnableRejectButton()
    {
        yield return new WaitForSeconds(1.5f);
        rejectButton.interactable = true;
        rejectButton.gameObject.SetActive(true);
    }

    public int GetWronglyRejected()
    {
        return wronglyRejectedCustomers;
    }
    public int GetCorrectlyRejected()
    {
        return correctlyRejectedCustomers;
    }

    public void SetRejectButtonState(bool state)
    {
        rejectButton.interactable = state;
        rejectButton.gameObject.SetActive(state);
        StartCoroutine(EnableRejectButton());
    }

}
