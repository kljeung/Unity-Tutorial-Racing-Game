using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class VehicleController : MonoBehaviour
{
    private float desired_acceleration;
    private float desired_acceleration_turn;
    public CheckpointController target;
    public float impulse;
    public float turn_rate;
    public float start_time;
    public TextMeshProUGUI time_label;
    public int lap_counter = 0;
    public int max_laps = 3;
    private bool race_finished = false;
    private float final_time;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (target != null)
        {
            target.left.materials[0].color = Color.red;
            target.right.materials[0].color = Color.red;
        }
        start_time = Time.time;
    }

    void OnMove(InputValue value)
    {
        var movement = value.Get<Vector2>();
        desired_acceleration = movement.y;
        desired_acceleration_turn = movement.x;

    }

    public void CompleteLap()
    {
        lap_counter++;

        if (lap_counter >= max_laps)
        {
            race_finished = true;
            final_time = Time.time - start_time;
        }
    }

    // Update is called once per frame
    void Update()
    {
         if (!race_finished)
        {
            GetComponent<Rigidbody>().AddRelativeForce(desired_acceleration*impulse,0,desired_acceleration_turn*-impulse);
        }
       if (!race_finished)
        {
            float dx = (Mouse.current.position.x.value - Screen.width / 2f) / turn_rate;
            if (Mathf.Abs(dx) > 0.01f)
            {
                transform.Rotate(0, dx, 0);
            }

            if (time_label != null)
            {
                time_label.text = string.Format(
                    "Lap: {0}/{1} | Time: {2:F2}s",
                    lap_counter,
                    max_laps,
                    Time.time - start_time
                );
            }
        }
        else
        {
            if (time_label != null)
            {
                time_label.text = string.Format(
                    "Finished! Final time: {0:F2}s",
                    final_time
                );
            }
        }
    }
}
