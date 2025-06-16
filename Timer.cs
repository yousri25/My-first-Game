using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    public TextMeshProUGUI timerText; // Reference to the UI Text element to display the timer
    public coincollector coinCollector; // Reference to your coincollector script

    private float startTime; // Time when the timer starts
    private bool timerRunning = true; // Flag to check if the timer is running

    void Start()
    {
        startTime = Time.time; // Record the start time when the game begins
    }

    void Update()
    {
        if (timerRunning)
        {
            float elapsedTime = Time.time - startTime; // Calculate elapsed time
            UpdateTimerDisplay(elapsedTime); // Update the timer display

            // Stop the timer if the coin count reaches 5
            if (coinCollector.coin >= 5)
            {
                timerRunning = false;
            }
        }
    }

    void UpdateTimerDisplay(float timeInSeconds)
    {
        // Convert the time to minutes and seconds
        int minutes = (int)(timeInSeconds / 60);
        int seconds = (int)(timeInSeconds % 60);

        // Update the UI Text element with the formatted time
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}