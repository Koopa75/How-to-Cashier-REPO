using UnityEngine;

public class DayoftheWeek : MonoBehaviour
{
    public void AdvanceDay()
    {
        GameManager.Instance.currentDay++;

        if ((int)GameManager.Instance.currentDay > 3)
        {
            GameManager.Instance.currentDay = GameManager.Day.Monday;
        }

        Debug.Log("Current Day: " + GameManager.Instance.currentDay);
    }

    public GameManager.Day GetDay()
    {
        return GameManager.Instance.currentDay;
    }

    public void ResetWeek()
    {
        GameManager.Instance.currentDay = GameManager.Day.Monday;
    }

    public void SetDay(GameManager.Day day)
    {
        GameManager.Instance.currentDay = day;
    }
}