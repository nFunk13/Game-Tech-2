using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class AIMovement : MonoBehaviour
{
    [SerializeField] NavMeshAgent agent;
    [SerializeField] Transform activeTarget;
    [SerializeField] PlayerMovement playerMovement;
    private bool canMove = true;

    // Stops the AI from moving when it touches the player
    IEnumerator stopMove()
    {
        yield return new WaitForSeconds(3.0f);
        canMove = true;
    }

    // Update is called once per frame
    void Update()
    {
        // Checks if the AI can move
        if (canMove)
        {
            // Sets the destination to the player's current position
            agent.SetDestination(activeTarget.position);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Damages the player when the AI collides with the player
        if (collision.gameObject.tag == "Player")
        {
            playerMovement.decreaseHealth(1.0f);
            canMove = false;
            StartCoroutine(stopMove());
        }
    }
}
