using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; 
public class LuncurBola : MonoBehaviour
{
    //public float force = 500f;
    //public float panjangAim = 2.5f;
    //public LineRenderer aimBola;
    //private Rigidbody rb;
    //// Start is called before the first frame update
    //void Start()
    //{
    //    rb = GetComponent<Rigidbody>();
    //    aimBola.positionCount = 2;
    //    aimBola.enabled = true;
    //}

    //// Update is called once per frame
    //void Update()
    //{
    //    if(Input.GetMouseButton(0))
    //    {
    //        aimBola.enabled = true;
    //        Vector3 arah = Aim();
    //        aimBola.SetPosition(0, transform.position);
    //        aimBola.SetPosition(1, transform.position + arah * panjangAim);
    //    }
    //    else if(Input.GetMouseButtonUp(0))
    //    {
    //        Vector3 arah = Aim();
    //        rb.velocity = Vector3.zero;
    //        rb.AddForce(arah * force);
    //        aimBola.enabled = false;
    //    }
    //}
    //public Vector3 Aim()
    //{
    //    Ray camera = Camera.main.ScreenPointToRay(Input.mousePosition);
    //    Vector3 arahBola = camera.direction;
    //    arahBola.y = 0;
    //    return arahBola.normalized;
    //}
    public float maxPower = 30f;       
    public float powerMultiplier = 3f; 

    public LineRenderer lineRenderer;
    public Gradient warnaGaris;       
    public float lebarGaris = 0.5f;

    public TMP_Text powerText;       

    private Rigidbody rb;
    private Vector3 dragStartPos;
    private bool isDragging = false;
    private Camera cam;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        cam = Camera.main;

        // Setup Otomatis Line Renderer
        if (lineRenderer != null)
        {
            lineRenderer.positionCount = 2;
            lineRenderer.enabled = false;
            lineRenderer.startWidth = lebarGaris;
            lineRenderer.endWidth = 0.1f; // Mengecil di ujung (seperti panah)
            lineRenderer.useWorldSpace = true;
        }

        // Setup Default Warna (Hijau ke Merah) jika lupa setting
        if (warnaGaris == null)
        {
            warnaGaris = new Gradient();
            warnaGaris.SetKeys(
                new GradientColorKey[] { new GradientColorKey(Color.green, 0f), new GradientColorKey(Color.red, 1f) },
                new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) }
            );
        }

        // Sembunyikan teks saat awal
        if (powerText != null) powerText.gameObject.SetActive(false);
    }

    void Update()
    {
        // Cegah tembak jika bola masih jalan kencang
        if (rb.velocity.magnitude > 0.1f) return;

        // 1. MULAI TARIK (Klik Kiri)
        if (Input.GetMouseButtonDown(0))
        {
            dragStartPos = GetMouseWorldPoint();
            isDragging = true;

            if (lineRenderer != null) lineRenderer.enabled = true;
            if (powerText != null) powerText.gameObject.SetActive(true);
        }

        // 2. SEDANG MENARIK
        if (isDragging && Input.GetMouseButton(0))
        {
            Vector3 currentPos = GetMouseWorldPoint();

            // Hitung Arah & Jarak
            Vector3 direction = dragStartPos - currentPos;
            Vector3 clampedVector = Vector3.ClampMagnitude(direction, maxPower / powerMultiplier);

            // Hitung Persentase Power (0 - 1)
            float currentForceMag = clampedVector.magnitude * powerMultiplier;
            float powerPercent = currentForceMag / maxPower;

            // --- UPDATE VISUAL GARIS ---
            if (lineRenderer != null)
            {
                Vector3 startLine = transform.position;
                Vector3 endLine = transform.position + (clampedVector * powerMultiplier * 0.2f); // 0.2f faktor panjang visual

                // Angkat dikit biar gak tenggelam (Anti-Z-Fighting)
                startLine.y += 0.1f;
                endLine.y += 0.1f;

                lineRenderer.SetPosition(0, startLine);
                lineRenderer.SetPosition(1, endLine);

                // Ubah Warna Sesuai Power
                Color currentColor = warnaGaris.Evaluate(powerPercent);
                lineRenderer.startColor = currentColor;
                lineRenderer.endColor = currentColor;
            }

            // --- UPDATE TULISAN POWER ---
            if (powerText != null)
            {
                // Ubah angka jadi persen (misal: 0.5 jadi 50%)
                int persen = Mathf.RoundToInt(powerPercent * 100);
                powerText.text = "Power: " + persen + "%";

                // Opsional: Warnai teks sama dengan garis
                powerText.color = warnaGaris.Evaluate(powerPercent);

                // Opsional: Agar teks selalu menghadap kamera (Billboard)
                powerText.transform.rotation = Quaternion.LookRotation(powerText.transform.position - cam.transform.position);
            }
        }

        // 3. LEPAS (TEMBAK)
        if (isDragging && Input.GetMouseButtonUp(0))
        {
            isDragging = false;

            Vector3 dragEndPos = GetMouseWorldPoint();
            Vector3 direction = dragStartPos - dragEndPos;
            Vector3 finalForce = Vector3.ClampMagnitude(direction * powerMultiplier, maxPower);

            rb.AddForce(finalForce, ForceMode.Impulse);

            if (lineRenderer != null) lineRenderer.enabled = false;
            if (powerText != null) powerText.gameObject.SetActive(false);
        }
    }

    Vector3 GetMouseWorldPoint()
    {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);

        // Plane sejajar dengan tinggi bola saat ini
        Plane groundPlane = new Plane(Vector3.up, transform.position);

        float distance;
        if (groundPlane.Raycast(ray, out distance))
        {
            return ray.GetPoint(distance);
        }
        return transform.position;
    }
}
