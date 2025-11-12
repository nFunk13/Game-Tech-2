using UnityEngine;
using TMPro;
public class Timer : MonoBehaviour
{

    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] float remainingTime;
    [SerializeField] private bool canRunTimer = false;

    // Update is called once per frame
    void Update()
    {
        CountdownTimer();
    }

    // A countdown timer
    void CountdownTimer()
    {
        // Checks to make sure that the timer should be running
        if (canRunTimer)
        {
            // When the timer is greater than zero, remaining time is decreased by the deltaTime
            if (remainingTime >= 0)
            {
                remainingTime -= Time.deltaTime;
            }
            // When the timer is less than zero, the timer is equal to zero
            else
            {
                remainingTime = 0;
            }
        }

        // Formats the minutes and seconds for the timer
        int minutes = Mathf.FloorToInt(remainingTime / 60);
        int seconds = Mathf.FloorToInt(remainingTime % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    // Boolean setter so that the timer can run
    public void SetCanRunTimer(bool canRun)
    {
        canRunTimer = canRun;
    }

    // Gets the remaining time on the timer
    public float getRemainingTime()
    {
        return remainingTime;
    }
}
