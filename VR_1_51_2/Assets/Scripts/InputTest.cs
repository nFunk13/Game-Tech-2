using UnityEngine;
using UnityEngine.InputSystem;

public class InputTest : MonoBehaviour
{
    [SerializeField] InputActionProperty actionProperty;
    [SerializeField] InputActionProperty actionButtonProperty;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float value = actionProperty.action.ReadValue<float>();
        bool boolValue = actionButtonProperty.action.IsPressed();
        Debug.Log(value);
        Debug.Log(boolValue);
    }
}
