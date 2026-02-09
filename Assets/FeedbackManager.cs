using UnityEngine;
using TMPro;
using System.Collections;

public class FeedbackManager : MonoBehaviour
{
    public static FeedbackManager instance;
    public TextMeshProUGUI feedbackText;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        if (feedbackText != null) feedbackText.text = "";
    }

    // --- FUNGSI BARU: KALAU BENAR ---
    public void ShowSuccess(string namaBenda)
    {
        string namaBersih = namaBenda.Replace("(Clone)", "");
        
        // Ubah warna teks jadi HIJAU
        feedbackText.color = Color.green;
        feedbackText.text = $"BENAR! <b>{namaBersih}</b> sudah sesuai.";

        StopAllCoroutines();
        StartCoroutine(HideTextDelay());
    }

    // --- FUNGSI LAMA: KALAU SALAH ---
    public void ShowError(string namaBenda, string jenisSampah)
    {
        string tongBenar = "";
        if (jenisSampah == "Organik") tongBenar = "HIJAU";
        else if (jenisSampah == "Anorganik") tongBenar = "KUNING";
        else if (jenisSampah == "B3") tongBenar = "MERAH";

        string namaBersih = namaBenda.Replace("(Clone)", "");
        
        // Ubah warna teks jadi MERAH
        feedbackText.color = Color.red;
        string pesan = $"SALAH! <b>{namaBersih}</b> itu sampah <b>{jenisSampah}</b>.\nHarusnya di Tong <b>{tongBenar}</b>.";
        
        feedbackText.text = pesan;

        StopAllCoroutines();
        StartCoroutine(HideTextDelay());
    }

    IEnumerator HideTextDelay()
    {
        yield return new WaitForSeconds(3f);
        feedbackText.text = "";
    }
}