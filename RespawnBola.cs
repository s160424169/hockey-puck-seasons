using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RespawnBola : MonoBehaviour
{
    public Transform currentRespawnPoint;
    public float batasanJatuh = -10f;

    public GameObject shieldEffect; // Drag objek partikel Shield (anaknya Puck) kesini
    public float durasiShield = 3.0f; // Shield nyala berapa detik?

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Safety: Matikan shield saat game mulai
        if (shieldEffect != null)
            shieldEffect.SetActive(false);

        if (currentRespawnPoint == null)
        {
            GameObject tempSpawn = new GameObject("StartPoint_Auto");
            tempSpawn.transform.position = transform.position;
            currentRespawnPoint = tempSpawn.transform;
        }
    }

    void Update()
    {
        if (transform.position.y < batasanJatuh)
        {
            Respawn();
        }
    }

    public void Respawn()
    {
        // 1. Reset Posisi ke Checkpoint
        transform.position = currentRespawnPoint.position;

        // 2. RESET ROTASI (INI SOLUSINYA!)
        // Quaternion.identity artinya rotasi (0, 0, 0).
        // Bola dipaksa tegak lurus, otomatis Shield juga ikut tegak.
        transform.rotation = Quaternion.identity;

        // 3. Reset Fisika (Biar diam)
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        Debug.Log("Bola Respawn & Rotasi Direset!");

        // 4. Nyalakan Shield
        if (shieldEffect != null)
        {
            StopAllCoroutines();
            StartCoroutine(AktifkanShield());
        }
    }

    public void SetNewRespawn(Transform newPoint)
    {
        currentRespawnPoint = newPoint;
        Debug.Log("Checkpoint Baru Tersimpan!");
    }

    IEnumerator AktifkanShield()
    {
        // Munculkan Shield
        shieldEffect.SetActive(true);

        // Jika partikelnya punya komponen ParticleSystem, kita Play manual biar aman
        ParticleSystem ps = shieldEffect.GetComponent<ParticleSystem>();
        if (ps != null) ps.Play();

        // Tunggu sekian detik
        yield return new WaitForSeconds(durasiShield);

        // Matikan Shield
        if (ps != null) ps.Stop(); // Stop partikel biar smooth
        shieldEffect.SetActive(false); // Hilangkan objeknya
    }
}
