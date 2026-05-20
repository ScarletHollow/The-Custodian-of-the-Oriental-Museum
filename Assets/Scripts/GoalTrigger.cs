using UnityEngine;
using System.Collections;

public class GoalTrigger : MonoBehaviour
{
    [Header("Set Goal Type")]

    public int requiredTypeID = 1; 

    [Header("VOICES & SFX")]
    public AudioClip scoreSound; 
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        SimpleSteering agent = other.GetComponent<SimpleSteering>();

        if (agent != null)
        {

            if (agent.agentTypeID == requiredTypeID)
            {
                Debug.Log($"GOAL! {agent.agentTypeID}");
                
                if (GameModel.Instance != null) GameModel.Instance.AddScore(1);
                if (scoreSound != null) audioSource.PlayOneShot(scoreSound);
                
                Destroy(other.gameObject);
            }

            else
            {
                Debug.Log("WRONG GOAL!");
                StartCoroutine(BounceAgent(agent));
            }
        }
    }


    IEnumerator BounceAgent(SimpleSteering agent)
    {

        agent.enabled = false; 

        Rigidbody rb = agent.GetComponent<Rigidbody>();
        if (rb != null)
        {

            Vector3 pushDir = (agent.transform.position - transform.position).normalized;
            pushDir.y = 0.2f; 


            #if UNITY_6000_0_OR_NEWER
                rb.linearVelocity = Vector3.zero; 
                rb.AddForce(pushDir * 20.0f, ForceMode.Impulse); 
            #else
                rb.velocity = Vector3.zero;
                rb.AddForce(pushDir * 20.0f, ForceMode.Impulse);
            #endif
        }

        yield return new WaitForSeconds(0.5f);

        if (agent != null) 
        {
            agent.enabled = true;
        }
    }
}