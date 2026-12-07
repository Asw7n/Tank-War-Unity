using UnityEngine;
using UnityEngine.AI;

public class EnemyPatrol : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    private Transform target;

    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        target = pointA;
        agent.SetDestination(target.position);
    }

    void Update()
    {
        if (!agent.pathPending && agent.remainingDistance < 0.5f) 
        {
            target = (target == pointA) ? pointB : pointA; 
            agent.SetDestination(target.position);
        }
    }
}
