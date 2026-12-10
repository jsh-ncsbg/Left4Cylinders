using UnityEngine;
using UnityEngine.AI;

public class ZmbSpawner : MonoBehaviour
{
    [SerializeField]
    private Health player;

    [SerializeField]
    private Transform[] spawnPoints;

    public GameObject Spawn(GameObject prefab)
    {
        Transform point = spawnPoints[
            Random.Range(0, spawnPoints.Length)
        ];

        if (!NavMesh.SamplePosition(
            point.position, out NavMeshHit hit,
            2.0f, NavMesh.AllAreas
        ))
        {
            return null;
        }

        GameObject zombie = Instantiate(
            prefab,
            hit.position,
            point.rotation
        );

        zombie.GetComponent<ZmbMovement>()
            .SetTarget(player.transform);

        zombie.GetComponent<ZombieAttack>()
            .SetTarget(player);

        return zombie;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
