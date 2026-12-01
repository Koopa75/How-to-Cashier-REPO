using UnityEngine;

public class DayoftheWeek : MonoBehaviour
{
    public enum Day
    {
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday
    }

    public Day currentDay = Day.Monday;

    public void AdvanceDay()
    {
        currentDay++;

        if ((int)currentDay > 4)
        {
            currentDay = Day.Monday;
        }

        Debug.Log("Current Day: " + currentDay);
    }
}