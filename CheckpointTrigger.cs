using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckpointTrigger : MonoBehaviour
{
    public Renderer checkpointRenderer; // Mesh Renderer bendera/tiang
    public Material activeMaterial;     // Warna saat aktif (misal Hijau)
    public Material inactiveMaterial;   // Warna saat mati (misal Merah)

    void Start()
    {
        
    }

    void Update()
    {
        
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Ambil script respawn di bola
            RespawnBola respawnScript = other.GetComponent<RespawnBola>();

            if (respawnScript != null)
            {
                // Update titik respawn ke posisi objek ini
                respawnScript.SetNewRespawn(transform);

                // Ubah warna jadi hijau (tanda aktif)
                if (checkpointRenderer != null && activeMaterial != null)
                {
                    checkpointRenderer.material = activeMaterial;
                }
            }
        }
    }
}
