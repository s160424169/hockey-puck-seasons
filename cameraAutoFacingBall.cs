using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cameraAutoFacingBall : MonoBehaviour
{
    public Rigidbody ballRb;        // Rigidbody bola
    public float rotateSpeed = 5f;  // Kecepatan rotasi pivot
    public float minVelocity = 0.1f; // Batas minimal untuk mulai rotasi

    void LateUpdate()
    {
        if (ballRb == null) return;

        Vector3 vel = ballRb.velocity;

        // Jika bola tidak bergerak, jangan ubah arah kamera
        if (vel.magnitude < minVelocity)
            return;

        // Arah gerakan bola diambil dari velocity
        Vector3 direction = new Vector3(vel.x, 0f, vel.z);

        // Hitung rotasi berdasarkan arah gerak bola
        Quaternion targetRotation = Quaternion.LookRotation(direction);

        // Lerp supaya halus
        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * rotateSpeed
        );
    }
}
