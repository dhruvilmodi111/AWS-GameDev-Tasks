using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public Coin prefab;

    void Start() => InvokeRepeating(nameof(Spawn), 0f, 2f);

    void Spawn()
    {
        for (int i = 0; i < 100; i++)
        {
            Vector3 point = new Vector3(Random.Range(-8.4f, 8.4f), .55f, Random.Range(-4.4f, 4.4f));
            if (Physics.CheckSphere(point, .48f, ~0, QueryTriggerInteraction.Collide)) continue;
            Instantiate(prefab, point, Quaternion.identity);
            return;
        }
    }
}
