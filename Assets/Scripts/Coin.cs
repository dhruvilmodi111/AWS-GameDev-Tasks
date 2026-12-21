using UnityEngine;

public class Coin : MonoBehaviour
{
    void Update() => transform.Rotate(Vector3.up, 100 * Time.deltaTime);

    void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<PlayerMovement>(out _)) return;
        Debug.Log("Coin collected!");
        Destroy(gameObject);
    }
}
