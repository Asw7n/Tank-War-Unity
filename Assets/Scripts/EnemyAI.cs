using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float chaseRange = 10f;
    [SerializeField] float attackRange = 20f;
    [SerializeField] float turnSpeed = 5f;
    public ParticleSystem BulletParticle;
    public ParticleSystem MuzzleFlashParticle;
    [SerializeField] EnemyHealth enemyHealth;
    public AudioSource shootSound; 

    private NavMeshAgent navMeshAgent;
    private bool isProvoked = false;

    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (target == null || !navMeshAgent.isOnNavMesh) return;

        float distanceToTarget = Vector3.Distance(transform.position, target.position);

        if (isProvoked || enemyHealth.isDamageHappen)
        {
            EngageTarget(distanceToTarget);
        }
        else if (distanceToTarget <= chaseRange)
        {
            isProvoked = true;
        }
    }

    private void EngageTarget(float distanceToTarget)
    {
        FaceTarget();

        if (distanceToTarget > attackRange)
        {
            ChaseTarget();
        }
        else
        {
            AttackTarget();
        }
    }

    private void ChaseTarget()//To chase player
    {
        navMeshAgent.SetDestination(target.position);
    }

    private void AttackTarget()//To attack player
    {
        if (BulletParticle != null && !BulletParticle.isPlaying)
        {
            BulletParticle.Play(); 
            MuzzleFlashParticle.Play();

            if (shootSound != null)
            {
                shootSound.PlayOneShot(shootSound.clip); 
            }
        }
    }

    private void FaceTarget()//TO look at player
    {
        Vector3 direction = (target.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * turnSpeed);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
    }
}
