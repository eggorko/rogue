using UnityEngine;

public class teststingevent : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnStringGameEvent(string value)
    {
        Debug.Log("teststingevent: " + value);
    }
}
