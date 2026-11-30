using System.Collections;
using TMPro;
using UnityEngine;

public class CustomerDialougeScript : MonoBehaviour
{
    public CustomerSpawner getPaymentOption;

    public TextMeshPro customerDialouge;

    public void Start()
    {
        customerDialouge.gameObject.SetActive(false);
    }

    public void updateText()
    {
        PaymentMethod thePaymentOption = getPaymentOption.GetCurrentCustomerPaymentMethod();

        if(thePaymentOption == PaymentMethod.Card)
        {
            customerDialouge.text = "Hello! I'll be paying with card today.";
        }

        else
        {
            customerDialouge.text = "Hello! I'll be paying with cash today.";
        }

        customerDialouge.gameObject.SetActive(true);

    }

    IEnumerator closeTextBox (float countDown){
        yield return new WaitForSeconds(countDown);
        customerDialouge.gameObject.SetActive(false);
    }

    public void CallCoroutine()
    {
        StartCoroutine(closeTextBox(3f));
    }
}
