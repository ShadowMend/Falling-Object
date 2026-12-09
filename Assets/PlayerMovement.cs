using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] GameObject player;
    [SerializeField] float movementSpeed;
    float bounds = 150;
    GameManager gm;

    void Start()
    {
        gm = GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current[Key.A].isPressed)
            player.transform.Translate(Vector3.left * movementSpeed);
        if (Keyboard.current[Key.D].isPressed)
            player.transform.Translate(Vector3.right * movementSpeed);
        if (player.transform.position.x < -bounds || player.transform.position.x > bounds)
            player.transform.position = Vector3.zero;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Collectible"))
        {
            GetComponent<GameManager>().AddOnePoint();
            Debug.Log("asd");
        }
        if(other.CompareTag("Bad Collectible"))
        {
            gm.AddOnePoint();
            GetComponent<GameManager>().SubtractOneLife();
        }
    }

}
