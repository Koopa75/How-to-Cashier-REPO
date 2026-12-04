using System;
using System.Collections;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.Hierarchy;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class DayScript : MonoBehaviour
{
    public PlayerController atRegisterChecker;
    public InteractionController customerCountRetrieve;
    public RejectCustomerSystem getWrongRejectCount;
    public GradeTracker sendGrade;
    public DayoftheWeek advancingDay;
    public CardHandler cardHandler;
    public CashHandler cashHandler;

    public TextMeshProUGUI day2Text;
    public TextMeshProUGUI day3Text;
    public TextMeshProUGUI dayTime;
    public TextMeshProUGUI dayTellerText;
    
    public TextMeshProUGUI overallLetterGrade;
    public TextMeshProUGUI customerRankCount;
    public TextMeshProUGUI customerRankLetter;
    public TextMeshProUGUI averageCustomerTime;
    public TextMeshProUGUI averageRankLetter;
    public TextMeshProUGUI wrongRejectCount;
    public TextMeshProUGUI wrongRejectsGrade;
    
    public TextMeshProUGUI MrCentMessage;
    public GameObject GameOverPanel;
    public GameObject Day2Panel;
    public GameObject Day3Panel;

    public GameObject nextDayButton;
    public GameObject viewReportButton;

    public RawImage MrCentReactionImage;
    public int dayTimer = 300;

    public string[] lines;
    public float textSpeed;
    private int index;

    private bool hasAdvancedDay = false;

    public Texture coolImage;
    public Texture proudImage;


    public AudioClip[] voiceLines;
    public AudioSource audioSource;

    public AudioSource musicSource;

    public bool hasGottenReport = false;

    private float Timer = 0;
    public bool isDayOver = false;
    public bool atRegister = false;
    public int finalCustomerCount = 0;
    public float customerAverage = 0;
    public int rejectedGoodCustomers = 0;
    public int sCount = 0;
    public int aCount = 0;
    public int bCount = 0;
    public int cCount = 0;
    public int dCount = 0;
    public int fCount = 0;



    public static DayScript instance;


    // Update is called once per frame

    public void Start()
    {
        day2Text.text = string.Empty;
        day3Text.text = string.Empty;
        GameOverPanel.SetActive(false);
        Day2Panel.SetActive(false);
        Day3Panel.SetActive(false);
        sCount = 0;
        aCount = 0;
        bCount = 0;
        cCount = 0;
        dCount = 0;
        fCount = 0;
        finalCustomerCount = 0;
        rejectedGoodCustomers = 0;
        customerAverage = 0;

    dayTellerText.text = "Current Day: " + advancingDay.GetDay();
        if(advancingDay.GetDay() == GameManager.Day.Tuesday)
        {
            Day2Panel.SetActive(true);
            StartDay2Text();
        }

        else if(advancingDay.GetDay() == GameManager.Day.Wednesday)
        {
            Day3Panel.SetActive(true);
            Day2Panel.SetActive(false);
            StartDay3Text();
        }

        StartCoroutine(FadeOutDayTellerText());
    }


    void Update()
    {
        if (atRegister)
        {
            if (GameState.InDialogue)
                return;

            Timer += Time.deltaTime;

            if (Timer >= 1)
            {
                dayTimer--;
                CalcTime();
                Timer = 0;
            }

            CheckIfDayIsOver();
        }

        atRegister = atRegisterChecker.getIsAtRegister();

    }

    IEnumerator FadeOutDayTellerText()
    {
        float fadeTime = 3f;
        float currentTextAlpha = dayTellerText.alpha;
        float desiredAlpha = 0f;
        float totalTime = 0f;

        while (totalTime < fadeTime)
        {
            float current = Mathf.Lerp(currentTextAlpha, desiredAlpha, totalTime / fadeTime);
            dayTellerText.alpha = current;
            yield return new WaitForSeconds(0.02f);
            totalTime += 0.02f;
        }
    }

    void NextLine()
    {
        if (Day2Panel.activeSelf)
        {
            if(index < 5)
            {
                index++;
                day2Text.text = string.Empty;
                StartCoroutine(TypeLine());
            }
            else
            {
                Day2Panel.SetActive(false);
            }
        }

        else if (Day3Panel.activeSelf)
        {
            if(index < 9)
            {
                index++;
                day3Text.text = string.Empty;
                StartCoroutine(TypeLine());
            }
            else
            {
                Day3Panel.SetActive(false);
            }
        }
    }

    void StartDay2Text()
    {
        index = 0;

        StartCoroutine(TypeLine());
    }

    void StartDay3Text()
    {
        index = 6;
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        if (Day2Panel.activeSelf)
        {
            foreach (char c in lines[index].ToCharArray())
            {
                day2Text.text += c;
                yield return new WaitForSeconds(textSpeed);
            }
        }

        else if (Day3Panel.activeSelf)
        {
            foreach (char c in lines[index].ToCharArray())
            {
                day3Text.text += c;
                yield return new WaitForSeconds(textSpeed);
            }
        }
        yield return new WaitForSeconds(2f);
        NextLine();
    }

    public void CalcTime()
    {
        if (!isDayOver)
        {
            int minutes = dayTimer / 60;
            int seconds = dayTimer % 60;

            if (seconds < 10)
            {
                dayTime.SetText("Time Before Day Ends: " + minutes + ":0" + seconds);

            }
            else
            {
                dayTime.SetText("Time Before Day Ends: " + minutes + ":" + seconds);
            }
        }
    }

    
    public void CheckIfDayIsOver()
    {
        if (dayTimer == 0)
        {
            dayTime.gameObject.SetActive(false);
            GameOverPanel.SetActive(true);
            if(advancingDay.GetDay() == GameManager.Day.Thursday)
            {
                nextDayButton.gameObject.SetActive(false);
            }
            else
            {
                nextDayButton.gameObject.SetActive(true);
                viewReportButton.gameObject.SetActive(false);
            }

            isDayOver = true;
            cardHandler.ResetAll();
            cashHandler.ResetAll();
            if (!hasGottenReport)
            {
                GetReport();
                hasGottenReport = true;
            }
            if (!hasAdvancedDay)
            {

                NextDay();
                hasAdvancedDay = true;
            }
        }
    }

    public void NextDay()
    {
        advancingDay.AdvanceDay();
        Debug.Log(advancingDay.GetDay());
    }

    public void GetReport()
    {
        musicSource.Stop();
        finalCustomerCount = customerCountRetrieve.CustomersServed;
        StartCoroutine(UpdateReport());
    }

    private IEnumerator UpdateReport()
    {
        rejectedGoodCustomers = getWrongRejectCount.GetWronglyRejected();
        for (int i = 1; i <= finalCustomerCount; i++)
        {
            customerRankCount.SetText("Customers Served: " + i);
            yield return new WaitForSeconds(0.3f);
        }
        if (finalCustomerCount == 0)
        {
            customerRankLetter.SetText("F");
            fCount++;
        }
        else if (finalCustomerCount >= 1 && finalCustomerCount <= 2)
        {
            customerRankLetter.SetText("D");
            dCount++;
        }
        else if (finalCustomerCount >= 3 && finalCustomerCount <= 4)
        {
            customerRankLetter.SetText("C");
            cCount++;
        }
        else if (finalCustomerCount >= 5 && finalCustomerCount <= 7)
        {
            customerRankLetter.SetText("B");
            bCount++;
        }
        else if (finalCustomerCount >= 8 && finalCustomerCount <= 10)
        {
            customerRankLetter.SetText("A");
            aCount++;
        }
        else
        {
            customerRankLetter.SetText("S");
            sCount++;
        }

        averageCustomerTime.SetText("Average Time Per Customer: ");

        if (finalCustomerCount == 0)
        {
            averageCustomerTime.SetText("Average Time Per Customer: 0");
            averageRankLetter.SetText("F");
            fCount++;
        }
        else
        {
            customerAverage = ((float) dayTimer / (float)finalCustomerCount);
            if (customerAverage == 300f)
            {
                averageCustomerTime.SetText("Average Time Per Customer: " + customerAverage);
                averageRankLetter.SetText("D");
                dCount++;

            }
            else if (customerAverage < 300f && customerAverage > 75f)
            {
                averageCustomerTime.SetText("Average Time Per Customer: " + customerAverage);
                averageRankLetter.SetText("C");
                cCount++;
            }
            else if (customerAverage < 75f && customerAverage > 42.9f)
            {
                averageCustomerTime.SetText("Average Time Per Customer: " + customerAverage);
                averageRankLetter.SetText("B");
                bCount++;
            }
            else if (customerAverage == 30f)
            {
                averageCustomerTime.SetText("Average Time Per Customer: " + customerAverage);
                averageRankLetter.SetText("A");
                aCount++;
            }
            else
            {
                averageCustomerTime.SetText("Average Time Per Customer: " + customerAverage);
                averageRankLetter.SetText("S");
                sCount++;
            }
        }

        if (finalCustomerCount == 0)
        {
            wrongRejectCount.SetText("Paying Customers Rejected: " + rejectedGoodCustomers);
            wrongRejectsGrade.SetText("F");
        }

        else
        {
            for (int i = 1; i <= rejectedGoodCustomers; i++)
            {
                wrongRejectCount.SetText("Paying Customers Rejected: " + i);
                yield return new WaitForSeconds(0.3f);
            }
        }

        if(rejectedGoodCustomers > 4 || finalCustomerCount == 0)
        {
            wrongRejectCount.SetText("Paying Customers Rejected: " + rejectedGoodCustomers);
            wrongRejectsGrade.SetText("F");
            fCount++;
        }

        else if (finalCustomerCount == 1 || rejectedGoodCustomers == 4)
        {
            wrongRejectsGrade.SetText("D");
            dCount++;
        }

        else if (rejectedGoodCustomers == 3)
        {
            wrongRejectsGrade.SetText("C");
            cCount++;
        }

        else if (rejectedGoodCustomers == 2)
        {
            wrongRejectsGrade.SetText("B");
            bCount++;
        }

        else if (rejectedGoodCustomers == 1)
        {
            wrongRejectsGrade.SetText("A");
            aCount++;
        }

        else
        {
            wrongRejectsGrade.SetText("S");
            sCount++;
        }

        overallLetterGrade.SetText("Rank:");
        Debug.Log(fCount);

        if(fCount == 3)
        {
            overallLetterGrade.SetText("Rank: F");
        }

        else if (dCount == 3)
        {
            overallLetterGrade.SetText("Rank: D+");
        }

        else if (dCount == 2)
        {
            overallLetterGrade.SetText("Rank: D");
        }

        else if (cCount == 2)
        {
            overallLetterGrade.SetText("Rank: C");
        }

        else if (cCount == 3)
        {
            overallLetterGrade.SetText("Rank: C+");
        }

        else if (bCount == 2)
        {
            overallLetterGrade.SetText("Rank: B");
        }

        else if (bCount == 3)
        {
            overallLetterGrade.SetText("Rank: B+");
        }

        else if (aCount == 2)
        {
            overallLetterGrade.SetText("Rank: A");
        }

        else if(aCount == 3)
        {
            overallLetterGrade.SetText("Rank: A+");
        }

        else if (sCount == 2)
        {
            overallLetterGrade.SetText("Rank: S");
        }

        else if (sCount == 3)
        {
            overallLetterGrade.SetText("Rank: S+");
        }

        if (overallLetterGrade.text == "Rank: F")
        {
            MrCentMessage.SetText("Not even one customer served? Ouch.");
            audioSource.clip = voiceLines[0];
            audioSource.Play();
        }

        else if (overallLetterGrade.text == "Rank: D" || overallLetterGrade.text == "Rank: D+")
        {
            MrCentMessage.SetText("Not a great day.");
            audioSource.clip = voiceLines[1];
            audioSource.Play();
        }

        else if (overallLetterGrade.text == "Rank: C" || overallLetterGrade.text == "Rank: B" || overallLetterGrade.text == "Rank: C+" || overallLetterGrade.text == "B+")
        {
            MrCentReactionImage.texture = coolImage;
            if (overallLetterGrade.text == "Rank: C" || overallLetterGrade.text == "Rank: C+")
            {
                MrCentMessage.SetText("Not bad! Not bad at all!");
                audioSource.clip = voiceLines[2];
                audioSource.Play();
            }
            else
            {
                MrCentMessage.SetText("Good going employee!");
                audioSource.clip = voiceLines[3];
                audioSource.Play();
            }
        }

        else if (overallLetterGrade.text == "Rank: A" || overallLetterGrade.text == "Rank: S" || overallLetterGrade.text == "Rank: A+" || overallLetterGrade.text == "S+")
        {
            MrCentReactionImage.texture = proudImage;
            if (overallLetterGrade.text == "Rank: A")
            {
                MrCentMessage.SetText("Way to go superstar!");
                audioSource.clip = voiceLines[4];
                audioSource.Play();
            }
            else
            {
                audioSource.clip = voiceLines[5];
                audioSource.Play();
                MrCentMessage.SetText("You've made this currency so proud!");
            }
        }
        sendGrade.addDayGrade(overallLetterGrade.text);

    }

    public bool GetIsDayOver()
    {
        return isDayOver;
    }

    public void finalResults()
    {
        sendGrade.finalGrade();
    }
}
