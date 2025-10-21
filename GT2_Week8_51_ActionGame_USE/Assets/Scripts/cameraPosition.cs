using UnityEngine;

public class cameraPosition : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Transform moveCamera;
    void Start()
    {
        transform.position = moveCamera.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
