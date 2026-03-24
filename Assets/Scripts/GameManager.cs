using UnityEngine;

public class GameManager : MonoBehaviour
{
    public CarController player;
    public AIBotController[] bots;

    public void StartRace()
    {
        if (player != null)
        {
            player.StartRace();
        }

        foreach (AIBotController bot in bots)
        {
            if (bot != null)
            {
                bot.StartRace();
            }
        }

        Debug.Log("Race Started!");
    }

    public void StopRace()
    {
        if (player != null)
        {
            player.StopRace();
        }

        foreach (AIBotController bot in bots)
        {
            if (bot != null)
            {
                bot.StopRace();
            }
        }

        Debug.Log("Race Stopped!");
    }
}
