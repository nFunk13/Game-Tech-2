using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class AIMovement : MonoBehaviour
{
    [SerializeField] NavMeshAgent agent;
    [SerializeField] Transform activeTarget;
    [SerializeField] PlayerMovement playerMovement;
    private bool canMove = true;

    IEnumerator stopMove()
    {
        yield return new WaitForSeconds(3.0f);
        canMove = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (canMove)
        {
            agent.SetDestination(activeTarget.position);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            playerMovement.decreaseHealth(1.0f);
            canMove = false;
            StartCoroutine(stopMove());
        }
    }
}
