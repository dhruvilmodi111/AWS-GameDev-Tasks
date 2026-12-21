using UnityEngine;

public class MoveObject : MonoBehaviour
{
    // Public variables appear in the Unity Inspector
    public float speed = 5f;

    void Update()
    {
        // Moves the object to the right every frame
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }
}