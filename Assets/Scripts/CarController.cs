using UnityEngine;

public class CarController : MonoBehaviour
{
    public float speed = 20f;
    public float turnSpeed = 100f;

    private bool isRaceStarted;

    private void Update()
    {
        if (!isRaceStarted)
        {
            return;
        }

        float move = Input.GetAxis("Vertical") * speed * Time.deltaTime;
        float turn = Input.GetAxis("Horizontal") * turnSpeed * Time.deltaTime;

        transform.Translate(0f, 0f, move);
        transform.Rotate(0f, turn, 0f);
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
