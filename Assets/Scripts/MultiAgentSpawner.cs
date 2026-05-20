using UnityEngine;

public class MultiAgentSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject[] agentPrefabs; 
    public int totalCount = 40;       
    public Transform playerTransform; 

    [Header("Random Spawn Range")]
    public float rangeX = 9.0f; 
    public float rangeZ = 9.0f;

    void Start()
    {
        SpawnAllAgents();
    }

    void SpawnAllAgents()
    {
        for (int i = 0; i < totalCount; i++)
        {
            int randomIndex = Random.Range(0, agentPrefabs.Length);
            GameObject selectedPrefab = agentPrefabs[randomIndex];


            Vector3 offset = new Vector3(
                Random.Range(-rangeX, rangeX),
                0f, 
                Random.Range(-rangeZ, rangeZ)
            );

            Vector3 finalPos = transform.position + offset;
            
    
            finalPos.y = 1.25f; 

            GameObject newAgent = Instantiate(selectedPrefab, finalPos, Quaternion.identity);

            SimpleSteering logic = newAgent.GetComponent<SimpleSteering>();
            if (logic != null)
            {
                logic.player = playerTransform;
            }
        }
    }
}