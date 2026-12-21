using UnityEngine;

public class EntryZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerMovement>(out _))
            Debug.Log("Player entered the green trigger zone!", this);
    }
}
