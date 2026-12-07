using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    public Transform player; //makes the enemy lock on to the player

    private NavMeshAgent agent; //makes the enemy move with the navmesh
    private Animator animator; //makes the enemy use the walk animation

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        //checks if the enemy can chase something or if it is on the navmesh
        if (player == null || agent == null || !agent.isOnNavMesh)
            return;

        // makes the enemy walk toward the player
        agent.SetDestination(player.position);


        // makes the enemy walk anim play if the animator is there
        if (animator != null)
        {
            animator.SetBool("IsWalking", agent.velocity.magnitude > 0.1f);
        }
    }


    public void StopMoving() //allows the enemyHealth script to use this when the enemy dies
    {
        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }

        if (animator != null)
        {
            animator.SetBool("IsWalking", false);
        }
    }
}
