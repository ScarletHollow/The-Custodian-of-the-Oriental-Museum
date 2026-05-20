using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    public GameObject itemPrefab; 
    public float spawnInterval = 3.0f; 
    public int maxItems = 2; 

    [Header("Random Spawn Range")]
    public float rangeX = 8.0f;
    public float rangeZ = 8.0f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {

            if (transform.childCount < maxItems)
            {
                SpawnItem();
            }
            timer = 0; 
        }
    }

    void SpawnItem()
    {
       
        Vector3 randomPos = new Vector3(
            Random.Range(-rangeX, rangeX),
            0.5f, 
            Random.Range(-rangeZ, rangeZ)
        );


        Vector3 finalPos = transform.position + randomPos;


        Instantiate(itemPrefab, finalPos, Quaternion.identity, transform);
    }
}