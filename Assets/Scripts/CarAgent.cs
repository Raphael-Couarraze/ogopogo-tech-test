using UnityEngine;
using UnityEngine.AI;

public class CarAgent : MonoBehaviour
{

    //---- Variables ----//

    // Navmesh Agent
    private NavMeshAgent agent;

    // Destination to go to
    private Transform currentDestination;
    
    // List of all destinations
    [SerializeField]
    private Transform[] destinations;

    //Current index of current destination
    private int currentDestIndex = 0;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        currentDestination = destinations[0];
        agent.SetDestination(currentDestination.transform.position);
    }

    // Calling every frame
    private void Update()
    {
        if (EqualXZ(transform.position, currentDestination.transform.position)) //(transform.position == currentDestination.transform.position)
        {
            currentDestIndex = (currentDestIndex + 1) % destinations.Length;
            currentDestination = destinations[currentDestIndex];
            agent.SetDestination(currentDestination.transform.position);
        }
    }

    /// <summary>
    /// Indicates if first given position is equal to second given position, ignoring Y axis.
    /// </summary>
    /// <param name="a">The first position to compare.</param>
    /// <param name="b">The second position to compare.</param>
    /// <returns></returns>
    bool EqualXZ(Vector3 a, Vector3 b) { 
        return (Mathf.Abs(a.x - b.x) == 0) && (Mathf.Abs(a.z - b.z) == 0); 
    }

}
