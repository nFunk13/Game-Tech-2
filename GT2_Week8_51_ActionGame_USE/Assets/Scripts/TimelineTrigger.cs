using UnityEngine;
using UnityEngine.Playables;

public class TimelineTrigger : MonoBehaviour
{
    [SerializeField] GameObject player;
    [SerializeField] PlayableDirector pd;
    [SerializeField] private bool isOpen = false;
    [SerializeField] private Timer timer;
    [SerializeField] private GameObject redLightOne;
    [SerializeField] private GameObject redLightTwo;
    [SerializeField] private GameObject redLightThree;
    [SerializeField] private GameObject redLightFour;
    [SerializeField] private GameObject yellowAreaLight;

    // When the player enters the box collider, the timeline cutscene is played
    private void OnTriggerEnter(Collider other)
    {
        if (!isOpen)
        {
            isOpen = true;
            redLightOne.SetActive(true);
            redLightTwo.SetActive(true);
            redLightThree.SetActive(true);
            redLightFour.SetActive(true);
            yellowAreaLight.SetActive(false);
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
