using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerAxis : MonoBehaviour
{
    //float speed=10;
    float speed_maju = 10;//5
    float speed_putar = 100;//60

    private void Update()
    {
        float hor = Input.GetAxis("Horizontal");
        float ver = Input.GetAxis("Vertical");

        //1. ROLL
        //Vector3 arah = new Vector3(hor,0,ver);
        //GetComponent<Rigidbody>().AddForce(arah*speed*Time.deltaTime,ForceMode.VelocityChange);//ROLL

        //2. BELOK
        transform.Rotate(0, hor * speed_putar * Time.deltaTime, 0);//belok kiri-kanan           
        transform.Translate(0, 0, ver * speed_maju * Time.deltaTime);//keyboard atas-bawah => MAJU MUNDUR     
    }


    // Start is called before the first frame update
    void Start() { }

}
