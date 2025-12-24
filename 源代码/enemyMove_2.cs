using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemymove_2 : MonoBehaviour
{
    public GameObject enemyGun;
    // Start is called before the first frame update
    public float Speed;
    public float fireInterval;
    public float secondBulletDelay;
    private float timer;  
    public int Life;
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
        StartCoroutine(ShootTwoBullets()); 
        timer=0;
    }

        IEnumerator ShootTwoBullets()
    {
        // 发射第一颗子弹
        Instantiate(enemyGun, transform.position, Quaternion.identity);
        
        // 等待指定延迟（0.2秒）
        yield return new WaitForSeconds(secondBulletDelay);
        
        // 发射第二颗子弹
        Instantiate(enemyGun, transform.position, Quaternion.identity);
    }
    }
        private void OnTriggerEnter2D(Collider2D collision){
        if(collision.tag=="myZD"){
           Life--;
           Destroy(collision.gameObject);
        }

        if (Life < 1)
        {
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
