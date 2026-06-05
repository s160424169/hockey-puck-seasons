using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class slingshotMechanic : MonoBehaviour
{
    [Header("Power Settings")]
    public float maxPower = 14f;            // Rekomendasi mini golf
    public float powerStrength = 7f;        // Semakin besar semakin kencang

    [Header("Line Renderer")]
    public LineRenderer aimLine;
    public float aimLengthMultiplier = 0.15f;

    private Rigidbody rb;
    private Vector3 startDragPos;
    private bool isAiming = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Standard mini golf physic feel
        rb.drag = 0.12f;
        rb.angularDrag = 0.08f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
            BeginAim();

        if (Input.GetMouseButton(0) && isAiming)
            UpdateAim();

        if (Input.GetMouseButtonUp(0) && isAiming)
            ReleaseShot();
    }

    void BeginAim()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            startDragPos = hit.point;
            startDragPos.y = transform.position.y;
            aimLine.enabled = true;
            isAiming = true;
        }
    }

    void UpdateAim()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (!Physics.Raycast(ray, out RaycastHit hit))
            return;

        Vector3 dragPos = hit.point;
        dragPos.y = transform.position.y;

        // Direction of shot
        Vector3 direction = startDragPos - dragPos;

        // Calculate final force before clamping
        Vector3 predictedForce = direction * powerStrength;

        // Clamp magnitude (important!)
        Vector3 finalForce = Vector3.ClampMagnitude(predictedForce, maxPower);

        // --- AIM LINE VISUAL ---
        aimLine.SetPosition(0, transform.position);
        aimLine.SetPosition(1, transform.position + (finalForce * aimLengthMultiplier));

        // Optional: dotted effect (texture scale)
        float dist = finalForce.magnitude;
        aimLine.material.mainTextureScale = new Vector2(dist * 1.6f, 1);
    }

    void ReleaseShot()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Vector3 endPos = hit.point;
            endPos.y = transform.position.y;

            Vector3 direction = startDragPos - endPos;

            // Final force calculation with clamp
            Vector3 force = direction * powerStrength;
            force = Vector3.ClampMagnitude(force, maxPower);

            rb.AddForce(force, ForceMode.Impulse);
        }

        aimLine.enabled = false;
        isAiming = false;
    }
}
