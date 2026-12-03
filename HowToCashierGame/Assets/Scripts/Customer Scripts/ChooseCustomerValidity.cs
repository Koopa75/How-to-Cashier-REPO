using UnityEngine;

public class ChooseCustomerValidity : MonoBehaviour
{
    private CustomerSpawner currentCustomerValidity;
    public DayoftheWeek dayoftheWeek;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public CustomerValidity ChooseValidity()
    {

        int validOrNot = Random.Range(0, 10);
        if (dayoftheWeek.GetDay() != GameManager.Day.Wednesday)
        {
            if (validOrNot < 7)
            {
                return CustomerValidity.Valid;
            }
            else
            {
                return CustomerValidity.Invalid;
            }
        }
        else
        {
            if (validOrNot < 5)
            {
                return CustomerValidity.Valid;
            }
            else
            {
                return CustomerValidity.Invalid;
            }
        }
    }

    public CustomerValidity SetCustomerValid()
    {
        return CustomerValidity.Valid;
    }
}
