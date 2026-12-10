using UnityEngine;

public class FallingObject : MonoBehaviour
{
    
    private void Update()
    {
        if(transform.position.y < -1f)
        {
            Destroy(gameObject);
        }
    }
}
