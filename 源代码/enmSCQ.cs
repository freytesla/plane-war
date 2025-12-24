using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enmSCQ : MonoBehaviour
{
    public Transform ENM;
    public float gap;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(enumerator());
    }

    // Update is called once per frame
    void Update()
    {

    }

    IEnumerator enumerator(){
        while (true)
        {
            for (int i = 0; i < 3; i++)
            {
                Transform Transform1=Instantiate(ENM);
                float B=Random.Range(-10,10);
                float H=Random.Range(7,9);

                Transform1.position=new Vector3(B,H,0);

            }
            yield return new WaitForSeconds(gap);
        }

    }
}
