using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemymove : MonoBehaviour
{
    public GameObject enemyGun;
    // Start is called before the first frame update
    public float Speed;
    public float fireInterval;
    private float timer;
    void Start()
    {
        timer = 0;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.up*Speed*Time.deltaTime);

    timer += Time.deltaTime;

    if (timer >= fireInterval)
    {
        Instantiate(enemyGun, transform.position, Quaternion.Euler(0,0,0));
        timer=0;
    }


    }
        private void OnTriggerEnter2D(Collider2D collision){
        if(collision.tag=="myZD"){
            Destroy(gameObject);
            Destroy(collision.gameObject);

             // 通知关卡管理器：普通敌人死亡
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnEnemyKilled(false);
            }
        }
}
}
