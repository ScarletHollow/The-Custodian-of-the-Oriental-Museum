using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;       
    public float smoothSpeed = 0.125f; 
    
    private Vector3 offset; 

    void Start()
    {
        if (player != null)
        {
            offset = transform.position - player.position;
        }
    }

    void LateUpdate()
    {
        if (player == null) return;

        Vector3 desiredPosition = player.position + offset;
        transform.position = desiredPosition;


    }
}