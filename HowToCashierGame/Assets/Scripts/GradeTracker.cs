using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GradeTracker : MonoBehaviour
{
    public List<TextMeshProUGUI> grades = new List<TextMeshProUGUI>();

    public TextMeshProUGUI day1Grade;
    public TextMeshProUGUI day2Grade;
    public TextMeshProUGUI day3Grade;

    public DayoftheWeek getDay;

    public static GradeTracker Instance;
   
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void addDayGrade(string letter)
    {
        if (getDay.GetDay() == GameManager.Day.Tuesday)
        {
            day1Grade.SetText(letter);
        }
        else if (getDay.GetDay() == GameManager.Day.Wednesday)
        {
            day2Grade.SetText(letter);
        }
        else if (getDay.GetDay() == GameManager.Day.Thursday)
        {
            day3Grade.SetText(letter);
        }
    }

    private void clearList()
    {
        grades.Clear();
    }

    public void finalGrade()
    {
        day1Grade.SetText("Day 1 Grade: " + day1Grade.text);
        day2Grade.SetText("Day 2 Grade: " + day2Grade.text);
        day3Grade.SetText("Day 3 Grade: " + day3Grade.text);
    }
}
