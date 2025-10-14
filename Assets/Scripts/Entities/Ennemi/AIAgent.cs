using UnityEngine;
using Pathfinding;

public class AIAgent : MonoBehaviour
{
    private AIPath path;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private Transform target;
    [SerializeField] private float stopDistanceThreshold = 1f;
    private float distanceToTarget;

    private float distanceDesire = 0;

    private void Start()
    {
        path = GetComponent<AIPath>();
        if (path == null)
            Debug.LogError("Aucun AIPath trouvé sur " + name);
    }

    private void Update()
    {
        if (path == null) return;

        path.maxSpeed = moveSpeed;

        if (target == null)
        {
            path.destination = transform.position; // stop
            return;
        }

        distanceToTarget = Vector2.Distance(transform.position, target.position);
        Vector3 directionToTarget = (target.position - transform.position).normalized; 

        if ((transform.position.x- target.position.x)>0)
        {
            Debug.Log("flip");
        }
        if (distanceToTarget<= stopDistanceThreshold)
        {
            path.destination = transform.position; // stop à proximité
        }
        else
        {
            path.destination = target.position - directionToTarget * distanceDesire; // poursuit la cible
        }
    }

    public void SetTarget(Transform player)
    {
        target = player;
    }

    public void SetDistance(float distance)
    {
        distanceDesire = distance;
    }

    public void ClearTarget()
    {
        target = null;
        if (path != null)
            path.destination = transform.position;
    }
}
