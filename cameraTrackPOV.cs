using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cameraTrackPOV : MonoBehaviour
{
    public Transform ball;
    public Transform[] cameraNodes;
    public float rotateSpeed = 5f;

    private Transform currentNode;

    void Start()
    {
        // default ke node pertama
        if (cameraNodes.Length > 0)
            currentNode = cameraNodes[0];
    }

    void LateUpdate()
    {
        if (ball == null || cameraNodes.Length == 0)
            return;

        // Cari node terdekat dari bola
        float minDist = Mathf.Infinity;

        foreach (Transform node in cameraNodes)
        {
            float dist = Vector3.Distance(ball.position, node.position);
            if (dist < minDist)
            {
                minDist = dist;
                currentNode = node;
            }
        }

        // Arahkan CameraPivot ke arah node
        Vector3 dir = (currentNode.position - transform.position).normalized;
        Quaternion targetRot = Quaternion.LookRotation(dir, Vector3.up);

        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotateSpeed * Time.deltaTime);
    }
}
