using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraPlayer : MonoBehaviour
{
    public Transform target; // Masukkan bola Puck ke sini

    public float distance = 8.0f; // Jarak mundur ke belakang (agar tidak nempel)
    public float height = 5.0f;   // Tinggi kamera dari tanah

    public float smoothSpeed = 0.125f; // Semakin kecil semakin halus
    public float rotationSpeed = 5.0f; // Kecepatan putar mouse

    private float currentAngleY; // Sudut putar kiri-kanan
    private float currentAngleX; // Sudut nunduk


    // Start is called before the first frame update
    void Start()
    {
        // Mengambil sudut awal kamera saat game dimulai
        currentAngleY = transform.eulerAngles.y;
        currentAngleX = transform.eulerAngles.x;

    }

    // Update is called once per frame
    void Update()
    {
        if (target == null) return;

        // --- 1. INPUT MOUSE (Orbit) ---
        // Hanya putar jika Klik Kanan ditahan
        if (Input.GetMouseButton(1))
        {
            currentAngleY += Input.GetAxis("Mouse X") * rotationSpeed;
        }

        // --- 2. HITUNG ROTASI ---
        // Kita kunci sudut X (nunduk) sesuai settingan awal, Y (putar) sesuai mouse
        Quaternion rotation = Quaternion.Euler(currentAngleX, currentAngleY, 0);

        // --- 3. HITUNG POSISI KAMERA (PENTING!) ---
        // Rumus: Posisi Bola - (Mundur ke Belakang) + (Naik ke Atas)
        Vector3 desiredPosition = target.position - (rotation * Vector3.forward * distance) + (Vector3.up * height);

        // --- 4. TERAPKAN POSISI & ROTASI ---
        // Gunakan Lerp agar pergerakan mengikuti bola terasa halus
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // Pastikan kamera selalu melihat ke arah bola
        transform.LookAt(target);

    }

}
