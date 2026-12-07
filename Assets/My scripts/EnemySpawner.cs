// this script was partially made with the help of Claude https://claude.ai/share/1175bb4f-e335-444d-a4aa-ce8ff0a27378

using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab; // makes the enemy spawn in
    public Transform[] spawnPoints; // allows the enemy to be spawned in different locations
    public Transform player; // who the enemy will chase

    void Start()
    {
        // allows the enemy to spawn in the first 2 seconds of the and then later it will keep spawing after every 5 seconds
        InvokeRepeating("Spawn", 2f, 5f);
    }

    void Spawn()
    {

        // makes enemy pick random spawnpoint and then chases the player
        Transform p = spawnPoints[Random.Range(0, spawnPoints.Length)];
        GameObject enemy = Instantiate(enemyPrefab, p.position, p.rotation);
        enemy.GetComponent<EnemyMovement>().player = player; 
    }
}
