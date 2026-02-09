using UnityEngine;

public class ConveyorStopper : MonoBehaviour
{
    public ConveyorBelt targetConveyor; // Drag script meja conveyor ke sini
    
    // Hitung berapa sampah yang nyangkut (biar gak bug kalau ada 2 sampah sekaligus)
    private int trashCount = 0; 

    void OnTriggerEnter(Collider other)
    {
        // Cek apakah yang masuk itu sampah? (Cek Layer atau Tag)
        // Ganti "Trash" dengan nama Layer sampahmu, atau pakai CompareTag
        if (other.gameObject.layer == LayerMask.NameToLayer("Trash") || IsTrashTag(other.tag))
        {
            trashCount++;
            CheckConveyorStatus();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Trash") || IsTrashTag(other.tag))
        {
            trashCount--;
            CheckConveyorStatus();
        }
    }

    void CheckConveyorStatus()
    {
        // Kalau ada minimal 1 sampah di area sensor, STOP meja.
        if (trashCount > 0)
        {
            targetConveyor.isStopped = true;
        }
        else
        {
            // Kalau kosong (sudah diambil), JALAN lagi.
            targetConveyor.isStopped = false;
        }
    }

    // Fungsi bantuan cek Tag (sesuaikan dengan tag kamu)
    bool IsTrashTag(string t)
    {
        return t == "Organik" || t == "Anorganik" || t == "B3";
    }
}
