using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] GameObject[] prefabs;
    void Start()
    {
        //InvokeRepeating(nameof(SpawnObjects), 0.5f, 0.5f);
    }

    void Update()
    {
        
    }

    public void RestartSpawning()
    {
        InvokeRepeating(nameof(SpawnObjects), 0.5f, 0.5f);
    }

    public void StopSpawning()
    {
        CancelInvoke();
    }

    public void SpawnObjects()
    {
        int random = Random.Range(0, prefabs.Length);
        GameObject objekt = Instantiate(prefabs[random], new Vector3(Random.Range(-6f, 0.5f), 7, 1), transform.rotation);
    }
    
}
