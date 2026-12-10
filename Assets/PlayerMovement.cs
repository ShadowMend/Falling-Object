using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float movementSpeed;
    [SerializeField] GameManager gm;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current[Key.A].isPressed)
            transform.Translate(Vector3.right * movementSpeed * Time.deltaTime);
        if (Keyboard.current[Key.D].isPressed)
            transform.Translate(Vector3.left * movementSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Bad"))
        {
            gm.SubtractOneLife();
            Destroy(other.gameObject);
        }
        if(other.CompareTag("Good"))
        {
            gm.AddOnePoint();
            Destroy(other.gameObject);
        }
    }

}
