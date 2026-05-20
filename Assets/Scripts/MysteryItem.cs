using UnityEngine;
using System.Collections;

public class MysteryItem : MonoBehaviour
{
    [Header("DURATION OF EFFECT")]
    public float duration = 5.0f;
    
    [Header("STRENGTH OF BLACK HOLE VACUUM")]
    public float vacuumForce = 25.0f; 

    // Detect player interaction
    private void OnTriggerEnter(Collider other)
    {
        SimplePlayerController player = other.GetComponent<SimplePlayerController>();
        if (player != null)
        {
            StartCoroutine(ApplyRandomEffect(player));
        }
    }

    IEnumerator ApplyRandomEffect(SimplePlayerController player)
    {
        // Hide object immediately to simulate "collection"
        GetComponent<MeshRenderer>().enabled = false;
        GetComponent<Collider>().enabled = false;

        // Roll a 4-sided dice
        int dice = Random.Range(0, 4);

        switch (dice)
        {
            case 0: 
                // Effect: Speed Boost
                Debug.Log("SPEED UP!");
                player.moveSpeed *= 2.0f; 
                yield return new WaitForSeconds(duration);
                player.moveSpeed /= 2.0f; // Reset
                break;

            case 1: 
                // Effect: Slow Motion
                Debug.Log("SLOW DOWN!");
                player.moveSpeed *= 0.5f; 
                yield return new WaitForSeconds(duration);
                player.moveSpeed /= 0.5f; // Reset
                break;

            case 2: 
                // Effect: Giant Mode (Scale all agents up)
                Debug.Log("GROW BIGGER!");
                SimpleSteering[] agentsToScale = FindObjectsByType<SimpleSteering>(FindObjectsSortMode.None);
                
                foreach (var agent in agentsToScale) {
                    if(agent != null) agent.transform.localScale *= 2.0f;
                }
                
                yield return new WaitForSeconds(duration);
                
                // Reset scale. Re-fetch list in case agents were destroyed during wait.
                agentsToScale = FindObjectsByType<SimpleSteering>(FindObjectsSortMode.None);
                foreach (var agent in agentsToScale) {
                    if (agent != null) {
                        agent.transform.localScale /= 2.0f;
                        ResetAgentHeight(agent); // Ensure they don't clip through floor
                    }
                }
                break;

            case 3: 
                // Effect: Vacuum (Suck agents towards a random goal)
                Debug.Log("BLACK HOLE VACUUM!");
                GoalTrigger[] allGoals = FindObjectsByType<GoalTrigger>(FindObjectsSortMode.None);
                
                if (allGoals.Length > 0)
                {
                    Transform randomGoal = allGoals[Random.Range(0, allGoals.Length)].transform;
                    SimpleSteering[] agentsToSuck = FindObjectsByType<SimpleSteering>(FindObjectsSortMode.None);

                    foreach (var agent in agentsToSuck)
                    {
                        if (agent != null)
                        {
                            agent.enabled = false; // Disable AI navigation
                            Rigidbody rb = agent.GetComponent<Rigidbody>();
                            if (rb != null)
                            {
                                Vector3 direction = (randomGoal.position - agent.transform.position).normalized;
                                direction.y = 0.05f; // Add slight lift to reduce friction
                                
                                // Apply velocity (Unity 6 compatibility)
                                #if UNITY_6000_0_OR_NEWER
                                    rb.linearVelocity = direction * vacuumForce;
                                #else
                                    rb.velocity = direction * vacuumForce;
                                #endif
                            }
                        }
                    }

                    yield return new WaitForSeconds(3.0f); 

                    // Restore agents state
                    agentsToSuck = FindObjectsByType<SimpleSteering>(FindObjectsSortMode.None);
                    foreach (var agent in agentsToSuck)
                    {
                        if (agent != null)
                        {
                            Rigidbody rb = agent.GetComponent<Rigidbody>();
                            if (rb != null)
                            {
                                // Kill momentum
                                #if UNITY_6000_0_OR_NEWER
                                    rb.linearVelocity = Vector3.zero;
                                #else
                                    rb.velocity = Vector3.zero;
                                #endif
                            }
                            
                            ResetAgentHeight(agent); // Snap back to ground
                            agent.enabled = true;    // Re-enable AI
                        }
                    }
                }
                break;
        }

        Destroy(gameObject); // Cleanup
    }

    // Helper to fix Y-position bugs after physics manipulation
    void ResetAgentHeight(SimpleSteering agent)
    {
        Vector3 pos = agent.transform.position;
        pos.y = 1.25f; 
        agent.transform.position = pos;
    }
}