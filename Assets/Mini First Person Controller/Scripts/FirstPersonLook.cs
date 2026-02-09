using UnityEngine;

public class FirstPersonLook : MonoBehaviour
{
    [SerializeField] Transform character; // Ini adalah Badan (Capsule)
    public float sensitivity = 2;
    public float smoothing = 1.5f;

    Vector2 velocity;
    Vector2 frameVelocity;

    void Start()
    {
        // Kunci kursor mouse di tengah layar
        Cursor.lockState = CursorLockMode.Locked;

        // OTOMATISASI: Jika character belum diisi di Inspector, cari di parent
        if (character == null)
        {
            // Mencari parent (Player Capsule)
            character = transform.parent; 
        }
    }

    void Update()
    {
        // Ambil input mouse
        Vector2 mouseDelta = new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y"));
        
        // Hitung smoothing (biar gerakan mouse mulus, tidak patah-patah)
        Vector2 rawFrameVelocity = Vector2.Scale(mouseDelta, Vector2.one * sensitivity);
        frameVelocity = Vector2.Lerp(frameVelocity, rawFrameVelocity, 1 / smoothing);
        velocity += frameVelocity;
        
        // Batasi tengok atas-bawah (biar kepala tidak bisa putar 360 derajat ke belakang)
        velocity.y = Mathf.Clamp(velocity.y, -90, 90);

        // Rotasi Kamera (Atas-Bawah)
        transform.localRotation = Quaternion.AngleAxis(-velocity.y, Vector3.right);
        
        // Rotasi Karakter/Badan (Kiri-Kanan)
        // Ini penting: Kita putar Parent-nya, bukan kameranya saja, supaya kalau jalan (W) arahnya benar.
        if (character != null)
        {
            character.localRotation = Quaternion.AngleAxis(velocity.x, Vector3.up);
        }
    }
}