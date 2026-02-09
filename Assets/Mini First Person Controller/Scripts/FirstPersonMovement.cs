using System.Collections.Generic;
using UnityEngine;

public class FirstPersonMovement : MonoBehaviour
{
    public float speed = 5;

    [Header("Running")]
    public bool canRun = true;
    public bool IsRunning { get; private set; }
    public float runSpeed = 9;
    public KeyCode runningKey = KeyCode.LeftShift;

    Rigidbody rigidbody;
    
    // List untuk override speed (bawaan script kamu sebelumnya)
    public List<System.Func<float>> speedOverrides = new List<System.Func<float>>();

    void Awake()
    {
        rigidbody = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // 1. Cek status lari
        IsRunning = canRun && Input.GetKey(runningKey);

        // 2. Tentukan kecepatan saat ini
        float targetMovingSpeed = IsRunning ? runSpeed : speed;
        if (speedOverrides.Count > 0)
        {
            targetMovingSpeed = speedOverrides[speedOverrides.Count - 1]();
        }

        // 3. Ambil Input WASD
        float inputX = Input.GetAxis("Horizontal");
        float inputY = Input.GetAxis("Vertical");

        // 4. Hitung arah gerak (Movement)
        // PENTING: Kita gunakan transform.right/forward agar geraknya mengikuti arah hadap kamera/badan
        Vector2 targetVelocity = new Vector2(inputX * targetMovingSpeed, inputY * targetMovingSpeed);

        // Menghitung gerak relatif terhadap arah hadap pemain
        Vector3 moveDirection = transform.right * inputX + transform.forward * inputY;
        moveDirection *= targetMovingSpeed;

        // 5. Terapkan ke Rigidbody
        // Kita pakai moveDirection.x dan z, tapi biarkan y (gravitasi) apa adanya
        rigidbody.linearVelocity = new Vector3(moveDirection.x, rigidbody.linearVelocity.y, moveDirection.z);
    }
}