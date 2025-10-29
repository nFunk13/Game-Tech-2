using UnityEngine;

public class CameraTrigger : MonoBehaviour
{
    [SerializeField] GameObject activeCamera;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "AI")
        {
            activeCamera.SetActive(true);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
