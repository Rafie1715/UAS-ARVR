using UnityEngine;

public class TextureScroller : MonoBehaviour
{
    // Kecepatan geser tekstur (sesuaikan angka ini biar pas dengan kecepatan sampah)
    public float scrollSpeed = 0.5f; 
    
    Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();
    }

    void Update()
    {
        // Menggeser offset texture di sumbu Y (atau X tergantung arah UV map)
        float offset = Time.time * scrollSpeed;
        
        // Kalau arah geraknya salah (menyamping), ganti (0, offset) jadi (offset, 0)
        rend.material.mainTextureOffset = new Vector2(0, offset);
    }
}