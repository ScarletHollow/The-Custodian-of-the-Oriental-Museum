using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SimpleSteering : MonoBehaviour
{
    public int agentTypeID = 1; 
    public Transform player;
    public float baseSpeed = 4.0f;
    
    [Header("AI Logic")]
    public float panicDistance = 6.0f;   
    public float safeDistance = 10.0f;   
    public float wanderRadius = 5.0f;

    private float currentSpeed;
    private Rigidbody rb;
    private bool isFleeing = false; 
    
    // Wander state
    private float wanderTimer = 2.0f;
    private float timer;
    private Vector3 wanderTarget;

    // Visual modifications
    private GameObject catEarsRoot;
    private float originalScale = 1.0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if(rb == null) rb = gameObject.AddComponent<Rigidbody>();

        rb.isKinematic = false;
        rb.useGravity = false; 
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        originalScale = transform.localScale.x;
        currentSpeed = baseSpeed;
        timer = wanderTimer;
        
        // Link to GameModel events
        if (GameModel.Instance != null)
        {
            GameModel.Instance.OnDifficultyChanged += UpdateDifficulty;
            // Apply current difficulty
            UpdateDifficulty(GameModel.Instance.DifficultyMultiplier);
        }
        
        GetNewWanderTarget();
    }

    void OnDestroy()
    {
        if (GameModel.Instance != null) 
        {
            GameModel.Instance.OnDifficultyChanged -= UpdateDifficulty;
        }
    }

    // Called by GameModel event
    void UpdateDifficulty(float multi)
    {
        currentSpeed = baseSpeed * multi;
        
        // Re-apply age modifiers if needed
        if (GameSettings.Instance != null && GameSettings.Instance.currentAgeMode == AgeMode.Child)
        {
            currentSpeed *= 0.5f; // Keep them slow in Child mode
        }
    }

    // Called by GameSettings
    public void ApplyAgeMode(AgeMode mode)
    {
        // Cleanup visuals
        if (catEarsRoot != null) Destroy(catEarsRoot);
        transform.localScale = Vector3.one * originalScale; 

        // Reset speed to base calculation
        if (GameModel.Instance != null) 
            UpdateDifficulty(GameModel.Instance.DifficultyMultiplier);

        switch (mode)
        {
            case AgeMode.Child:
                // Make bigger and slower
                transform.localScale = Vector3.one * (originalScale * 1.5f);
                currentSpeed *= 0.5f; 
                CreateCatEars();
                break;
                
            case AgeMode.Elderly:
                // No changes for agents in Elderly mode
                break;
        }
    }

void CreateCatEars()
    {
        catEarsRoot = new GameObject("CatEars_Visual");
        catEarsRoot.transform.SetParent(this.transform);
        catEarsRoot.transform.localPosition = Vector3.zero;
        catEarsRoot.transform.localRotation = Quaternion.identity;
        catEarsRoot.transform.localScale = Vector3.one;

        // Left Ear
        GameObject lEar = GameObject.CreatePrimitive(PrimitiveType.Cube);
        lEar.transform.SetParent(catEarsRoot.transform);
        
        lEar.transform.localPosition = new Vector3(-0.3f, 1.21f, 0f); 
        lEar.transform.localScale = new Vector3(0.2f, 0.3f, 0.1f);
        lEar.transform.localRotation = Quaternion.Euler(0, 0, 20);
        Destroy(lEar.GetComponent<Collider>());
        lEar.GetComponent<Renderer>().material.color = Color.pink;

        // Right Ear
        GameObject rEar = GameObject.CreatePrimitive(PrimitiveType.Cube);
        rEar.transform.SetParent(catEarsRoot.transform);
        
        rEar.transform.localPosition = new Vector3(0.3f, 1.21f, 0f); 
        rEar.transform.localScale = new Vector3(0.2f, 0.3f, 0.1f);
        rEar.transform.localRotation = Quaternion.Euler(0, 0, -20);
        Destroy(rEar.GetComponent<Collider>());
        rEar.GetComponent<Renderer>().material.color = Color.pink;
    }

    void FixedUpdate()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);

        if (isFleeing)
        {
            if (dist > safeDistance)
            {
                isFleeing = false;
                GetNewWanderTarget();
            }
            else
            {
                FleeFromPlayer();
            }
        }
        else
        {
            if (dist < panicDistance) isFleeing = true;
            else WanderAround();
        }
    }

    void FleeFromPlayer()
    {
        Vector3 dir = transform.position - player.position;
        dir.y = 0; 
        dir.Normalize();
        Move(dir, currentSpeed * 1.5f);
    }

    void WanderAround()
    {
        timer += Time.deltaTime;
        if (timer >= wanderTimer)
        {
            GetNewWanderTarget();
            timer = 0;
        }

        Vector3 dir = (wanderTarget - transform.position).normalized;
        dir.y = 0;
        Move(dir, currentSpeed * 0.5f);
    }

    void Move(Vector3 dir, float spd)
    {
        #if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = dir * spd;
        #else
            rb.velocity = dir * spd;
        #endif

        if (dir != Vector3.zero)
        {
            Quaternion look = Quaternion.LookRotation(dir);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, look, Time.deltaTime * 5f));
        }
    }

    void GetNewWanderTarget()
    {
        Vector3 rnd = Random.insideUnitSphere * wanderRadius;
        rnd += transform.position;
        wanderTarget = rnd;
    }
}