using UnityEngine;

public class HelloWorld : MonoBehaviour
{
    private float timer = 0f;
    private int count = 0;

    void Start()
    {
        // Step 1: Change this message to anything you like
        Debug.Log("Hello, World! Game Started!");
    }

    void Update()
    {
        // Step 2: Count time and print a number every 1 second
        timer += Time.deltaTime;

        if (timer >= 1f)
        {
            count++;
            Debug.Log("Seconds passed: " + count);
            timer = 0f;
        }
    }
}