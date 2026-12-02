using UnityEngine;

public class ChooseCustomerValidity : MonoBehaviour
{
    private CustomerSpawner currentCustomerValidity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public CustomerValidity ChooseValidity()
    {

        int validOrNot = Random.Range(0, 10);
        if(validOrNot < 2)
        {
            return CustomerValidity.Valid;
        }
        else
        {
            return CustomerValidity.Invalid;
        }
    }

    public CustomerValidity SetCustomerValid()
    {
        return CustomerValidity.Valid;
    }
}
