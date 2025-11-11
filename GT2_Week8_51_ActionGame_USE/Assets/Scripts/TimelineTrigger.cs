using UnityEngine;
using UnityEngine.Playables;

public class TimelineTrigger : MonoBehaviour
{
    [SerializeField] GameObject player;
    [SerializeField] PlayableDirector pd;
    [SerializeField] private bool isOpen = false;
    [SerializeField] private Timer timer;

    private void OnTriggerEnter(Collider other)
    {
        if (!isOpen)
        {
            isOpen = true;
            pd.Play();
            player.GetComponent<PlayerMovement>().enabled = false;
            timer.SetCanRunTimer(true);
        }
        EnablePlayer();
    }

    public void EnablePlayer()
    {
        player.GetComponent<PlayerMovement>().enabled = true;
    }
}
