using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private Transform playerTransform;

    private Vector3 offset;

    private void Start()
    {   
        if(playerTransform != null)
        {
            offset = transform.position - playerTransform.position;
        }
        
    }

    private void Update()
    {
        if (playerTransform != null)
        {
            transform.position = playerTransform.position + offset;
        }
            
    }
}
