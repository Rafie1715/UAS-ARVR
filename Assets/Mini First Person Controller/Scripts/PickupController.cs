using UnityEngine;
using UnityEngine.UI; // PENTING: Tambahkan ini biar bisa akses UI Image

public class PickupController : MonoBehaviour
{
    [Header("Settings")]
    public Transform holdArea;       
    public LayerMask trashLayer;     
    public float pickupRange = 3.0f; 
    public float throwForce = 15.0f; 
    public float smoothSpeed = 10.0f;

    [Header("UI Crosshair")] // BAGIAN BARU
    public Image crosshairImage;     // Drag gambar Crosshair di sini
    public Color defaultColor = Color.white; // Warna biasa (saat jalan)
    public Color activeColor = Color.red;    // Warna saat lihat sampah

    private GameObject heldObj;      
    private Rigidbody heldObjRb;     

    void Update()
    {
        // Panggil fungsi update warna crosshair setiap frame
        UpdateCrosshair();

        // --- 1. AMBIL (Tekan E) ---
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (heldObj == null) TryPickup();
            else DropObject();
        }

        // --- 2. LEMPAR (Klik Kiri Mouse) ---
        if (Input.GetMouseButtonDown(0) && heldObj != null)
        {
            ThrowObject();
        }

        // --- 3. LOGIKA POSISI BARANG ---
        if (heldObj != null)
        {
            MoveObjectToHoldPos();
        }
    }

    // --- FUNGSI BARU UNTUK UI ---
    void UpdateCrosshair()
    {
        // Kalau script UI belum dipasang, jangan jalankan biar ga error
        if (crosshairImage == null) return;

        // Kalau sedang memegang barang, warnanya default aja
        if (heldObj != null)
        {
            crosshairImage.color = defaultColor;
            return;
        }

        // Cek apakah di depan ada sampah?
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, pickupRange, trashLayer))
        {
            // Kalau kena sampah, ubah jadi MERAH (atau warna aktif)
            crosshairImage.color = activeColor;
        }
        else
        {
            // Kalau liat tembok/kosong, ubah jadi PUTIH (warna default)
            crosshairImage.color = defaultColor;
        }
    }

    void TryPickup()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, pickupRange, trashLayer))
        {
            PickupObject(hit.transform.gameObject);
        }
    }

    void PickupObject(GameObject pickObj)
    {
        heldObj = pickObj;
        heldObjRb = pickObj.GetComponent<Rigidbody>();

        heldObjRb.useGravity = false;
        
        // Setting Fisika Unity 6 (Linear Damping)
        heldObjRb.linearDamping = 10; 
        heldObjRb.angularDamping = 5;

        heldObj.transform.parent = holdArea;
    }

    void DropObject()
    {
        heldObjRb.useGravity = true;
        heldObjRb.linearDamping = 0; 
        heldObjRb.angularDamping = 0.05f;
        
        heldObj.transform.parent = null;
        heldObj = null;
        heldObjRb = null;
    }

    void ThrowObject()
    {
        Rigidbody rb = heldObjRb;
        DropObject();
        rb.AddForce(transform.forward * throwForce, ForceMode.Impulse);
    }

    void MoveObjectToHoldPos()
    {
        if (Vector3.Distance(heldObj.transform.position, holdArea.position) > 0.1f)
        {
            Vector3 moveDir = (holdArea.position - heldObj.transform.position);
            // Unity 6 pakai linearVelocity
            heldObjRb.linearVelocity = moveDir * smoothSpeed;
        }
    }
}
