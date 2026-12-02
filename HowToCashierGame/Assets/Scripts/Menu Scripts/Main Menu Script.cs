using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScript : MonoBehaviour
{

    public GameObject MainMenuPanel;
    public DayoftheWeek dayoftheWeek;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start()
    {
        MainMenuPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LoadSaveGame()
    {
        if (dayoftheWeek.GetDay() == GameManager.Day.Monday)
        {
            Debug.Log("There is no saved game, please load a new game first");
        }
        else
        {
            SceneManager.LoadScene("Scene 1");
        }
    }



    public void LoadNewGame()
    {
        dayoftheWeek.ResetWeek();
        SceneManager.LoadScene("Opening Mr. Cent Tutorial Text");
    }


    public void CloseGame()
    {
        Application.Quit();
    }


}
