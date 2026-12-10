using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class ZmbMovement : MonoBehaviour
{
    [SerializeField]
    private Transform target;

    private NavMeshAgent agent;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!agent.isOnNavMesh)
            return;

        if (target != null)
        {
            agent.SetDestination(target.position);
        }
        else if (agent.hasPath)
        {
            agent.ResetPath();
        }
    }
}
