using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cameraFixedRotation : MonoBehaviour
{
    void LateUpdate()
    {
        transform.rotation = Quaternion.Euler(30f, 90f, 0f);
    }
}
