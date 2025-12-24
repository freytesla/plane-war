using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class playercontrol : MonoBehaviour{
public GameObject Projectile;
private Coroutine flashCoroutine;


    public float Speed;
    public float fireInterval;
    public int Life;
    public Text lifetext;
    private float timer;
    // Start is called before the first frame update
    void Start()
    {
        timer = 0;
        Life=5;
        lifetext.text="生命:"+Life+"/5";
    }

    // Update is called once per frame
    void Update()
    {
        //控制左右
        float h=Input.GetAxis("Horizontal");
        Vector3 NextPos=transform.position+new Vector3(h,0,0)*Speed*Time.deltaTime;
        transform.position=NextPos;

        //运动边缘
        if (transform.position.x >= 10f)

            transform.position = new Vector3(10f, transform.position.y, transform.position.z);

        if (transform.position.x <= -10f)

            transform.position = new Vector3(-10f, transform.position.y, transform.position.z);

        //发射子弹
        timer += Time.deltaTime;
         if (timer >= fireInterval)
        {
            Instantiate(Projectile, transform.position, Quaternion.Euler(0,0,0));
            timer=0;
        }


    }
            //碰到子弹扣命
        private void OnTriggerEnter2D(Collider2D collision){
          if(collision.tag=="enmZD"){
            Life=Life-1;
            Destroy(collision.gameObject);
            lifetext.text="生命:"+Life+"/5";

        }

        //死了的时候
        if (Life == 0)
        {
                // 通知关卡管理器我死了
                if (LevelManager.Instance != null)
                {
                    LevelManager.Instance.OnPlayerDead();
                }
                Destroy(gameObject);
        }


}
}