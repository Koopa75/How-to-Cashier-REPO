using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public enum Day
    {
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday
    }

    public Day currentDay = Day.Monday;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
}
