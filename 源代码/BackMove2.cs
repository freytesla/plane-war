using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackMove2 : MonoBehaviour
{
    public float kuansize;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.y<-kuansize){

            transform.position=new Vector3(transform.position.x,kuansize,transform.position.z);

        }
    }
}
