using System.Security.Cryptography;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.AI;

public class Enemy_AI : MonoBehaviour
{
    [SerializeField] Transform target;

    [SerializeField] float chaseRange = 5.0f;

    [SerializeField] float turnSpeed = 5.0f;

    float distanceToTarget = Mathf.Infinity;

    private bool isProvoked = false;

    NavMeshAgent nma;

    EnemyHealth health;

    void Start()
    {
        nma = GetComponent<NavMeshAgent>();

        health = GetComponent<EnemyHealth>();
    }

    void Update()
    {
        if (health.isDead)
        {
            enabled = false;

            nma.enabled = false;

            return;
        }

        distanceToTarget = Vector3.Distance(target.position, transform.position);

        if (isProvoked)
        {
            EngageTarget();
        }
        else if (distanceToTarget <= chaseRange && CanSeeTarget())
        {
            isProvoked = true;
        }

    }

    private void EngageTarget()
    {
        FaceTarget();

        if (distanceToTarget >= nma.stoppingDistance)
        {
            ChaseTarget();
        }

        if (distanceToTarget <= nma.stoppingDistance)
        {
            AttackTarget();
        }
    }

    private void ChaseTarget()
    {
        GetComponent<Animator>().SetBool("attack", false);

        GetComponent<Animator>().SetTrigger("run");

        nma.SetDestination(target.position);
    }

    private void AttackTarget()
    {
        GetComponent<Animator>().SetBool("attack", true);
    }

    private void FaceTarget()
    {
        Vector3 direction = (target.position - transform.position).normalized;

        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));

        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * turnSpeed);
    }

    public void OnDamageTaken()
    {
        isProvoked = true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
    }


    //AI Code Help          
    // include Player + terrain/walls, exclude the enemy's own layer
    [SerializeField] float eyeHeight = 1.6f;
    [SerializeField] float targetHeight = 1.0f;

    bool CanSeeTarget()
    {
        Vector3 eyePos = transform.position + Vector3.up * eyeHeight;
        Vector3 targetPos = target.position + Vector3.up * targetHeight;
        Vector3 dir = targetPos - eyePos;

        if (Physics.Raycast(eyePos, dir.normalized, out RaycastHit hit, chaseRange * 1.5f, ~0, QueryTriggerInteraction.Ignore))
        {
            // Only "seen" if the first thing the ray hits is the player
            return hit.collider.CompareTag("Player");
        }
        return false;
    }
}
