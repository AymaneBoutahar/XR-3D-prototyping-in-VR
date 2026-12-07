using UnityEngine;
using UnityEngine.AI;

public class Nextbot : MonoBehaviour
{
    public Transform player;   // drag the Main Camera here
    public float speed = 6f;   // how fast it runs

    NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = speed;
        agent.updateRotation = false;   // we turn it ourselves
    }

    void Update()
    {
        // Run toward the player
        agent.SetDestination(player.position);

        // Turn the picture to face the player
        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0;
        if (toPlayer != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(-toPlayer);
    }
}