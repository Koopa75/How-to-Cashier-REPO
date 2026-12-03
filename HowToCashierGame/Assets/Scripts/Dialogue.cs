using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class Dialogue : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public GameObject MrCentImage;
    public GameObject HappyMrCentImage;
    public GameObject BasicMrCentImage;
    public GameObject registerScreen;
    public GameObject scanningScreen;
    public GameObject baggingScreen;
    public GameObject checkoutScreen;
    public GameObject settingsScreen;
    public string[] lines;
    public AudioClip[] voiceLines;
    public AudioSource audioSource;
    public float textSpeed;
    public float textCount = 0;

    private int index;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textComponent.text = string.Empty;
        MrCentImage.SetActive(true);
        HappyMrCentImage.SetActive(false);
        BasicMrCentImage.SetActive(false);
        StartDialogue();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.E))
        {
            if(textComponent.text == lines[index])
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                textComponent.text = lines[index];
            }
        }
    }

    void StartDialogue()
    {
        index = 0;

        if (voiceLines.Length > index && voiceLines[index] != null)
        {
            audioSource.clip = voiceLines[index];
            audioSource.Play();
        }
        
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        foreach (char c in lines[index].ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    void NextLine()
    {
        if (index < lines.Length - 1)
        {
            index++;
            textCount++;
            textComponent.text = string.Empty;

            if (voiceLines.Length > index && voiceLines[index] != null)
            {
                audioSource.Stop();
                audioSource.clip = voiceLines[index];
                audioSource.Play();
            }

            if (textCount == 1)
            {
                MrCentImage.SetActive(false);
                HappyMrCentImage.SetActive(true);
            }

            if(textCount == 2)
            {
                MrCentImage.SetActive(true);
                HappyMrCentImage.SetActive(false);
            }

            if(textCount == 3)
            {
                MrCentImage.SetActive(false);
                HappyMrCentImage.SetActive(true);
            }

            if (textCount == 4)
            {
                MrCentImage.SetActive(true);
                HappyMrCentImage.SetActive(false);
            }

            if (textCount == 5)
            {
                MrCentImage.SetActive(false);
                BasicMrCentImage.SetActive(true);
            }

            if (textCount == 6)
            {
                MrCentImage.SetActive(true);
                BasicMrCentImage.SetActive(false);
            }

            if (textCount == 7)
            {
                registerScreen.SetActive(true);
                MrCentImage.SetActive(false);
                BasicMrCentImage.SetActive(true);
                MrCentImage.SetActive(false);
            }
            else if (textCount == 8)
            {
                registerScreen.SetActive(false);
                scanningScreen.SetActive(true);
                BasicMrCentImage.SetActive(false);
                MrCentImage.SetActive(true);
            }
            else if (textCount == 9)
            {
                scanningScreen.SetActive(false);
                baggingScreen.SetActive(true);
                BasicMrCentImage.SetActive(true);
                MrCentImage.SetActive(false);
            }
            else if (textCount == 10)
            {
                baggingScreen.SetActive(false);
                checkoutScreen.SetActive(true);
                BasicMrCentImage.SetActive(false);
                MrCentImage.SetActive(true);
            }
            else if (textCount == 11)
            {
                checkoutScreen.SetActive(false);
                settingsScreen.SetActive(true);
                BasicMrCentImage.SetActive(true);
                MrCentImage.SetActive(false);
            }
            else if (textCount == 12)
            {
                settingsScreen.SetActive(false);
                HappyMrCentImage.SetActive(true);
                BasicMrCentImage.SetActive(false);
            }
            else if (textCount == 13) {
                HappyMrCentImage.SetActive(false);
                MrCentImage.SetActive(true);
            }
            else if (textCount == 14)
            {
                HappyMrCentImage.SetActive(true);
                MrCentImage.SetActive(false);
            }
                StartCoroutine(TypeLine());
        }
        else
        {
            gameObject.SetActive(false);
            SceneManager.LoadScene("Scene 1");
        }
    }
}
