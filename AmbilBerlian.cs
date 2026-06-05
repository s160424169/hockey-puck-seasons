using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AmbilBerlian : MonoBehaviour
{
    // Start is called before the first frame update
    public TextMeshProUGUI textBerlian;
    private Rigidbody rb;
    public int jumlahBerlian = 0;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Berlian"))
        {
            jumlahBerlian++;
            UpdateJumlahBerlian();
            Destroy(other.gameObject);
        }

    }
    void UpdateJumlahBerlian()
    {
        if(textBerlian != null)
        {
            textBerlian.text = "Berlian: " + jumlahBerlian;
        }
    }
    void Start()
    {
        UpdateJumlahBerlian();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
