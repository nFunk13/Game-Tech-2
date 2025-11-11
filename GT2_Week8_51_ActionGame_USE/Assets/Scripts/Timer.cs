using UnityEngine;
using TMPro;
public class Timer : MonoBehaviour
{

    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] float remainingTime;
    [SerializeField] private bool canRunTimer = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        CountdownTimer();
    }

    void CountdownTimer()
    {
        if (canRunTimer)
        {
            if (remainingTime >= 0)
            {
                remainingTime -= Time.deltaTime;
            }
            else
            {
                remainingTime = 0;
            }
        }

        int minutes = Mathf.FloorToInt(remainingTime / 60);
        int seconds = Mathf.FloorToInt(remainingTime % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void SetCanRunTimer(bool canRun)
    {
        canRunTimer = canRun;
    }

    public float getRemainingTime()
    {
        return remainingTime;
    }
}
