using UnityEngine;

public class SampahTeleport : MonoBehaviour
{
    public Transform titikMulai; // Drag objek "TitikMulai" ke sini nanti

    void OnTriggerEnter(Collider other)
    {
        // Cek apakah benda itu Sampah? (Biar Player gak ikut teleport kalau iseng)
        // Sesuaikan dengan nama Layer atau Tag kamu
        if (other.gameObject.layer == LayerMask.NameToLayer("Trash") || IsTrashTag(other.tag))
        {
            // 1. Pindahkan posisi sampah ke Titik Mulai
            other.transform.position = titikMulai.position;
            
            // 2. Reset Rotasi biar rapi lagi (Opsional)
            other.transform.rotation = Quaternion.identity;

            // 3. PENTING: Reset Fisika (Momentum)
            // Kalau gak direset, sampah bakal 'terbang' kencang karena sisa dorongan conveyor
            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;  // Stop gerak (Unity 6)
                rb.angularVelocity = Vector3.zero; // Stop putar
            }
        }
    }

    // Fungsi cek Tag (Sesuaikan dengan Tag sampahmu)
    bool IsTrashTag(string t)
    {
        return t == "Organik" || t == "Anorganik" || t == "B3";
    }
}