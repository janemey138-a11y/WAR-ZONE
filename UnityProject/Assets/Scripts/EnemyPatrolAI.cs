using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyPatrolAI : MonoBehaviour
{
    public Transform player;
    public float detectRange = 24f;
    public float attackRange = 13f;
    public float attackCooldown = 1.4f;
    public int damage = 8;

    NavMeshAgent agent;
    float nextAttack;

    void Awake() { agent = GetComponent<NavMeshAgent>(); }

    void Update()
    {
        if (!player) return;
        float distance = Vector3.Distance(transform.position, player.position);
        if (distance <= detectRange)
        {
            agent.isStopped = distance <= attackRange;
            if (!agent.isStopped) agent.SetDestination(player.position);
            Vector3 flat = player.position - transform.position;
            flat.y = 0;
            if (flat.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation,
                    Quaternion.LookRotation(flat), Time.deltaTime * 6f);

            if (distance <= attackRange && Time.time >= nextAttack)
            {
                nextAttack = Time.time + attackCooldown;
                // Connect this event to the player's health component and add
                // projectile/line-of-sight checks in the production combat system.
                SendMessage("OnEnemyAttack", damage, SendMessageOptions.DontRequireReceiver);
            }
        }
        else agent.isStopped = true;
    }
}
