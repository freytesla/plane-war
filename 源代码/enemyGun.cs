using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemyGun : MonoBehaviour
{
    // Start is called before the first frame update
        public float Speed;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.y<-12){
            Destroy(gameObject);}
            
        transform.Translate(Vector3.up*Speed*Time.deltaTime);
    }
}
