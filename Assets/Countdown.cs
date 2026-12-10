using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class Countdown : MonoBehaviour
{
    public TextMeshProUGUI countdownText; 
    public float countdownTime = 1.0f; 

    void Start()
    {
        StartCoroutine(StartCountdown());
        GameObject.FindGameObjectWithTag("Player").GetComponent<CarController>().enabled = false;
        GameObject.FindGameObjectWithTag("Player2").GetComponent<CarController>().enabled = false;


    }

    IEnumerator StartCountdown()
    {
        countdownText.text = "3";
        yield return new WaitForSeconds(countdownTime);

        countdownText.text = "2";
        yield return new WaitForSeconds(countdownTime);

        countdownText.text = "1";
        yield return new WaitForSeconds(countdownTime);

        countdownText.text = "GO!";

        StartRace();

        yield return new WaitForSeconds(1f); //display go for one second.
        countdownText.text = ""; // Clear the text
    }

    void StartRace()
    {
        // Add your code here to start the race (e.g., enable car controls, start timers, etc.)
        Debug.Log("Race started!");
        GameObject.FindGameObjectWithTag("Player").GetComponent<CarController>().enabled = true;
        GameObject.FindGameObjectWithTag("Player2").GetComponent<CarController>().enabled = true;

    }
}
