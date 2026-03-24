using UnityEngine;

public class AIBotController : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 15f;
    public float turnSmoothness = 5f;
    public float waypointReachDistance = 2f;

    private int currentWaypoint;
    private bool isRaceStarted;

    private void Update()
    {
        if (!isRaceStarted || waypoints == null || waypoints.Length == 0)
        {
            return;
        }

        Transform target = waypoints[currentWaypoint];
        Vector3 direction = (target.position - transform.position).normalized;

        transform.Translate(Vector3.forward * speed * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            Quaternion.LookRotation(direction),
            turnSmoothness * Time.deltaTime);

        if (Vector3.Distance(transform.position, target.position) < waypointReachDistance)
        {
            currentWaypoint = (currentWaypoint + 1) % waypoints.Length;
        }
    }

    public void StartRace()
    {
        isRaceStarted = true;
    }

    public void StopRace()
    {
        isRaceStarted = false;
    }
}
