using UnityEngine;

public class LapTrigger : MonoBehaviour
{
    public RaceManager raceManager;

    private void OnTriggerEnter(Collider other)
    {
        if (raceManager != null && other.CompareTag("Player"))
        {
            raceManager.CompleteLap();
        }
    }
}
