using UnityEngine;
using UnityEngine.SceneManagement;

public class RaceManager : MonoBehaviour
{
    public int totalLaps = 3;

    private int currentLap;

    public void CompleteLap()
    {
        currentLap++;
        Debug.Log("Lap: " + currentLap);

        if (currentLap >= totalLaps)
        {
            FinishRace();
        }
    }

    private void FinishRace()
    {
        Debug.Log("Race Finished!");

        int nextBuildIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextBuildIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextBuildIndex);
        }
        else
        {
            Debug.Log("No more levels in build settings.");
        }
    }
}
