using UnityEngine;

public class CheckpointController : MonoBehaviour
{
    public CheckpointController next;
    public MeshRenderer right;
    public MeshRenderer left;
    public bool is_finish;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        VehicleController vehicle = other.gameObject.GetComponent<VehicleController>();
        if (vehicle!=null && vehicle.target == this)
        {
            left.materials[0].color = Color.white;
            right.materials[0].color = Color.white;
            if (is_finish)
            {
                vehicle.CompleteLap();
            }
            vehicle.target = next;
             if (next != null)
            {
                next.left.materials[0].color = Color.red;
                next.right.materials[0].color = Color.red;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
