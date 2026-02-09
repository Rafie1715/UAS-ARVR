using UnityEngine;

public class TrashBin : MonoBehaviour
{
    [Header("Settings")]
    public string validTag; // Isi: Organik / Anorganik / B3
    
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip correctSound; 
    public AudioClip wrongSound;   

    [Header("Visual Effects")] // --- BAGIAN BARU 1 (Variabel) ---
    public ParticleSystem correctVFX; // Drag Prefab Particle System (Confetti) ke sini

    private void OnTriggerEnter(Collider other)
    {
        // Agar Player Tidak Mati
        if (other.CompareTag("Player")) return; 
        
        // Agar conveyor atau benda lain selain sampah tidak memicu error
        if (!IsTrash(other.tag)) return;

        // --- Logic Benar/Salah ---
        if (other.CompareTag(validTag))
        {
            // JAWABAN BENAR
            Debug.Log("BENAR!");
            
            // 1. Mainkan Audio
            if (audioSource != null && correctSound != null)
                audioSource.PlayOneShot(correctSound);
            
            // 2. Tampilkan Feedback Teks Hijau
            if (FeedbackManager.instance != null)
            {
                FeedbackManager.instance.ShowSuccess(other.name);
            }

            // --- BAGIAN BARU 2 (Munculkan Efek) ---
            // Cek apakah slot VFX sudah diisi di Inspector?
            if (correctVFX != null)
            {
                // Munculkan efek di posisi sampah berada
                Instantiate(correctVFX, other.transform.position, Quaternion.identity);
            }

            // 3. Hapus sampahnya
            Destroy(other.gameObject);
        }
        else 
        {
            // JAWABAN SALAH
            Debug.Log("SALAH!");
            
            if (audioSource != null && wrongSound != null)
                audioSource.PlayOneShot(wrongSound);

            if (FeedbackManager.instance != null)
            {
                FeedbackManager.instance.ShowError(other.name, other.tag);
            }
            
            Destroy(other.gameObject);
        }
    }

    bool IsTrash(string tag)
    {
        return tag == "Organik" || tag == "Anorganik" || tag == "B3";
    }
}