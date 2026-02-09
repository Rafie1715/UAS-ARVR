using UnityEngine;

public class ConveyorBelt : MonoBehaviour
{
    public float speed = 2.0f;
    public bool isStopped = false; // Ini rem-nya

    void OnCollisionStay(Collision obj)
    {
        // Hanya jalan kalau TIDAK distop
        if (!isStopped)
        {
            // Pastikan arahnya (forward/right/left) sesuai mejamu
            obj.transform.Translate(Vector3.forward * speed * Time.deltaTime);
        }
    }
}
