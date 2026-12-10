using TMPro;
using UnityEngine;

public class LapManager : MonoBehaviour
{
    public int totalCheckpoints = 3; 
    private int currentCheckpoint = 0;
    private int lapCount = 0;

    public TextMeshProUGUI finishText;
    public TextMeshProUGUI lapCounterText; 

    private void Start()
    {
        UpdateLapUI();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("checkpoint"))
        {
            int checkpointIndex = other.GetComponent<Checkpoint>().index;
            if (checkpointIndex == currentCheckpoint + 1)
            {
                currentCheckpoint = checkpointIndex;
            }
        }
        else if (other.CompareTag("finishline") && currentCheckpoint == totalCheckpoints)
        {
            lapCount++;
            currentCheckpoint = 0; // Reset for next lap
           
            UpdateLapUI();
            Debug.Log("Lap Completed! Total Laps: " + lapCount);
            if (lapCount == 3)
            {
                finishText.text = "You win!";
            }
        }
    }

    void UpdateLapUI()
    {
        if (lapCounterText != null)
        {
            lapCounterText.text = "Lap: " + lapCount;
        }
    }
}
