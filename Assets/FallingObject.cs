using UnityEngine;

public class FallingObject : MonoBehaviour
{
    /*[SerializeField] GameManager gm;

    private void Start()
    {
        gm = GetComponent<GameManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && this.gameObject.tag == "Collectible")
        {
            GetComponent<GameManager>().AddOnePoint();
            Destroy(gameObject, 0.5f);
            Debug.Log("What");
        }
        if(other.CompareTag("Player") && gameObject.tag == "Bad Collectible")
        {
            gm.SubtractOneLife();
            Destroy(gameObject, 0.5f);
        }
    } */

    private void Update()
    {
        if(transform.position.y < -1f)
        {
            Destroy(gameObject);
        }
    }
}
