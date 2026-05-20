using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class SimplePlayerController : MonoBehaviour
{
    [Header("Settings")]
    public float baseSpeed = 8.0f; 
    public float moveSpeed;

    private CharacterController controller;
    private GameObject sweeperBar; 

    void Start()
    {
        controller = GetComponent<CharacterController>();
        moveSpeed = baseSpeed;
        
        // Sync with initial settings
        if (GameSettings.Instance != null) 
            ApplyAgeMode(GameSettings.Instance.currentAgeMode);
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal"); 
        float v = Input.GetAxis("Vertical");   

        Vector3 direction = new Vector3(h, 0, v);

        if (direction.magnitude >= 0.1f)
        {
            direction.Normalize();
            controller.SimpleMove(direction * moveSpeed);
            transform.forward = direction;
        }
    }

    // Physics interaction for pushing agents
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;
        if (body == null || body.isKinematic) return;
        
        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);
        
        // FIX: Check Unity version to use correct property
        #if UNITY_6000_0_OR_NEWER
            body.linearVelocity = pushDir * moveSpeed * 0.5f;
        #else
            body.velocity = pushDir * moveSpeed * 0.5f;
        #endif
    }

    // Called by GameSettings
    public void ApplyAgeMode(AgeMode mode)
    {
        // Reset state
        moveSpeed = baseSpeed;
        if (sweeperBar != null) Destroy(sweeperBar);

        switch (mode)
        {
            case AgeMode.Child:
                moveSpeed = baseSpeed * 0.6f; 
                break;

            case AgeMode.Elderly:
                CreateSweeper(); 
                break;
        }
    }

    void CreateSweeper()
    {
        sweeperBar = GameObject.CreatePrimitive(PrimitiveType.Cube);
        sweeperBar.name = "SweeperAttachment";
        sweeperBar.transform.SetParent(this.transform);
        
        // Position & Size
        sweeperBar.transform.localPosition = new Vector3(0, 0.5f, 1.0f); 
        sweeperBar.transform.localScale = new Vector3(3.0f, 0.8f, 0.5f);
        sweeperBar.transform.localRotation = Quaternion.identity;

        // Visuals
        var renderer = sweeperBar.GetComponent<Renderer>();
        if (renderer != null) renderer.material.color = new Color(0.6f, 0.3f, 0.8f); 
    }
}