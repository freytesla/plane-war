using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bossControl : MonoBehaviour
{
    [Header("基础配置")]
    public GameObject bossBulletPrefab; // Boss子弹预制体
    public float moveSpeed;             // 移动速度
    public float fireInterval = 1f;     // 子弹发射间隔（秒）
    public float bulletOffsetX = 2.6f;  // 子弹X轴偏移量（左右各2.6）
    public int Life;

    [Header("移动路径配置")]
    private Vector3 startPos = new Vector3(0, 8.5f, 0);    // 初始位置
    private Vector3 midPos = new Vector3(0, 3.5f, 0);      // 中间停留位置
    private float leftBoundary = -10f;  // 左边界X值
    private float rightBoundary = 10f;  // 右边界X值
    public float randomMoveRange = 2f;  // 随机移动的位置范围（每次随机生成±2内的目标点）
    public float randomMoveDelay = 0.5f;// 到达随机位置后停留时间（可选）

    private Coroutine moveCoroutine;    // 移动协程引用
    private Coroutine fireCoroutine;    // 射击协程引用
    private bool isAtMidPos = false;    // 是否到达中间位置（解锁射击）

    void Start()
    {
        // 初始化Boss位置到起点
        transform.position = startPos;
        
        // 空引用检查
        if (bossBulletPrefab == null)
        {
            Debug.LogError("Boss子弹预制体未赋值！请在Inspector面板中设置", this);
        }
        
        // 启动移动逻辑
        moveCoroutine = StartCoroutine(BossMoveLogic());
    }

    /// <summary>
    /// Boss核心移动逻辑协程
    /// </summary>
    IEnumerator BossMoveLogic()
    {
        // 第一步：从初始位置(0,8.5,0)移动到中间位置(0,3.5,0)
        yield return MoveToTarget(midPos);
        Debug.Log("Boss到达中间位置，开始射击和随机左右移动");
        
        // 到达中间位置后解锁射击
        isAtMidPos = true;
        if (bossBulletPrefab != null)
        {
            fireCoroutine = StartCoroutine(FireBulletsLoop());
        }

        // 第二步：循环随机左右移动（核心修改点）
        while (true)
        {
            // 生成随机目标X坐标（在左右边界内）
            float randomX = Random.Range(leftBoundary, rightBoundary);
            // 构建随机目标位置（Y轴固定3.5，Z轴0）
            Vector3 randomTargetPos = new Vector3(randomX, midPos.y, 0);
            
            // 移动到随机目标位置
            yield return MoveToTarget(randomTargetPos);
            
            // 到达后可选停留一段时间（增加随机性）
            yield return new WaitForSeconds(randomMoveDelay);
        }
    }

    /// <summary>
    /// 平滑移动到目标位置
    /// </summary>
    IEnumerator MoveToTarget(Vector3 targetPos)
    {
        // 距离大于0.01时持续移动（避免精度问题）
        while (Vector3.Distance(transform.position, targetPos) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position, 
                targetPos, 
                moveSpeed * Time.deltaTime
            );
            yield return null; // 等待下一帧
        }
        // 确保精准到达目标位置
        transform.position = targetPos;
    }

    /// <summary>
    /// 循环发射双子弹协程
    /// </summary>
    IEnumerator FireBulletsLoop()
    {
        // 只有到达中间位置且子弹预制体有效时才发射
        while (isAtMidPos && bossBulletPrefab != null)
        {
            FireDualBullets();
            yield return new WaitForSeconds(fireInterval);
        }
    }

    /// <summary>
    /// 发射双子弹（左右偏移2.6）
    /// </summary>
    void FireDualBullets()
    {
        // 计算左右两个子弹的发射位置
        Vector3 leftBulletPos = transform.position + new Vector3(-bulletOffsetX, 0, 0);
        Vector3 rightBulletPos = transform.position + new Vector3(bulletOffsetX, 0, 0);

        // 生成左子弹
        Instantiate(bossBulletPrefab, leftBulletPos, Quaternion.identity);
        // 生成右子弹
        Instantiate(bossBulletPrefab, rightBulletPos, Quaternion.identity);
    }

        //碰到子弹扣命
        private void OnTriggerEnter2D(Collider2D collision){
        if(collision.tag=="myZD"){
            Life--;
            Destroy(collision.gameObject);
        }
        if (Life < 0)
        {
            Destroy(gameObject);
            
            // 通知关卡管理器：Boss死亡
            if (LevelManager.Instance != null)
            {
               LevelManager.Instance.OnEnemyKilled(true);
            }
        }
    }

    // 对象销毁/禁用时停止协程
    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private void OnDestroy()
    {
        StopAllCoroutines();
    }

}