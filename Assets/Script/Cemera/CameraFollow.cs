using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    
    [Tooltip("Semakin tinggi angka, semakin cepat kamera mengejar. Rentang ideal: 5 - 15")]
    public float smoothSpeed = 5f; 
    
    // Mengatur jarak kamera (Z = -10 agar kamera tidak menempel di wajah player)
    public Vector3 offset = new Vector3(0f, 0f, -10f);

    // KUNCI UTAMA: Menggunakan LateUpdate, bukan Update
    void LateUpdate()
    {
        // Pengaman agar tidak error jika player belum di-assign atau hancur
        if (player == null) return;

        // 1. Tentukan posisi tujuan kamera
        Vector3 targetPosition = player.position + offset;
        
        // 2. Gunakan Lerp (Linear Interpolation) untuk pergerakan 2D yang smooth
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
    }
}