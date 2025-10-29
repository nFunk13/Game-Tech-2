using UnityEngine;
using UnityEngine.Playables;

public class TimelineTrigger : MonoBehaviour
{
    [SerializeField] GameObject player;
    [SerializeField] PlayableDirector pd;
    [SerializeField] private bool isOpen = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!isOpen)
        {
            isOpen = true;
            pd.Play();
            player.GetComponent<playerMovement>().enabled = false;
        }
    }

    public void EnablePlayer()
    {
        player.GetComponent<playerMovement>().enabled = true;
    }
}
