using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] GameObject coinPrefab, bombPrefab;
    void Start()
    {
        InvokeRepeating(nameof(SpawnObjects), 1f, 2f);
    }

    void Update()
    {
        
    }

    void SpawnCoin()
    {
        GameObject coin = Instantiate(coinPrefab, new Vector3(Random.Range(-10, 10), Random.Range(5, 8), 0), Quaternion.identity);
    }

    void SpawnCannonball()
    {
        GameObject bomb = Instantiate(bombPrefab, new Vector3(Random.Range(-10, 10), Random.Range(5, 8), 0), Quaternion.identity);
    }

    void SpawnObjects()
    {
        int random = Random.Range(1, 30);
        if (random % 5 == 0)
            SpawnCannonball();
        else
            SpawnCoin();
    }
    
}
