using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PortalScript : MonoBehaviour
{

    public string namaSceneTujuan = "SceneVincent";
    public float durasiDelay = 2.0f; 

   
    public GameObject tulisanLevel; 
    public ParticleSystem partikelBintang; 

    private bool sudahMasuk = false; 

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !sudahMasuk)
        {
            sudahMasuk = true; // Kunci agar script cuma jalan sekali

            // 1. Matikan Gerak Bola (Supaya diam saat selebrasi)
            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.velocity = Vector3.zero;
                rb.isKinematic = true; // Kunci total
            }

            // 2. Munculkan Efek
            MulaiSelebrasi();

            // 3. Panggil Timer Pindah Scene
            StartCoroutine(PindahSceneDelay());
        }
    }

    void MulaiSelebrasi()
    {
        // Munculkan Tulisan
        if (tulisanLevel != null)
        {
            tulisanLevel.SetActive(true);
        }

        // Mainkan Partikel
        if (partikelBintang != null)
        {
            partikelBintang.Play();
        }
    }

    // Fungsi Timer (Coroutine)
    IEnumerator PindahSceneDelay()
    {
        Debug.Log("Menunggu " + durasiDelay + " detik...");

        // Tunggu sesuai durasiDelay
        yield return new WaitForSeconds(durasiDelay);

        // Baru pindah scene
        SceneManager.LoadScene(namaSceneTujuan);
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
