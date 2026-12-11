using UnityEngine;

public class FallingObject : MonoBehaviour
{
    [SerializeField] float rotationSpeed;
    
    private void Update()
    {
        transform.Rotate(Vector3.right, rotationSpeed * Time.deltaTime, Space.World);
        if(transform.position.y < -1f)
        {
            Destroy(gameObject);
        }
    }
}
