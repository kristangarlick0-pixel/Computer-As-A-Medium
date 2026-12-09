
using UnityEngine;
using UnityEngine.AI;

public class EnemySpeedVariation : MonoBehaviour
{
    public float minSpeed = 2f;
    public float maxSpeed = 5f;

    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (agent != null)
        {
            agent.speed = Random.Range(minSpeed, maxSpeed);
        }
    }
}
