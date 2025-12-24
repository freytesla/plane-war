using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 单例关卡管理器，全局控制关卡流程
public class LevelManager : MonoBehaviour
{
    // 单例实例（全局唯一）
    public static LevelManager Instance;

    [Header("预制体配置")]
    public GameObject startUI;       // 开始界面预制体（start）
    public GameObject s1UI;          // 第一关说明界面（新增）
    public GameObject enemySCQ;      // 第一关敌人生成器
    public GameObject s2UI;         // 第二关说明界面（s2）
    public GameObject enemySCQ_2;   // 第二关敌人生成器
    public GameObject s3UI;         // 第三关说明界面（s3）
    public GameObject bossPrefab;   // Boss预制体
    public GameObject winUI;        // 胜利界面 
    public GameObject failUI;       // 失败界面

    [Header("关卡配置")]
    private int currentLevel = 0;   // 当前关卡（0=未开始，1=s1界面，2=第一关，3=第二关说明，4=第二关，5=第三关说明，6=第三关）
    public int deadNum = 0;         // 击杀数（全局共享）
    private bool isGameOver = false;// 游戏是否结束（胜利/失败）

    void Awake()
    {
        // 单例初始化（确保全局唯一）
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // 跨场景保留
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // 游戏开始：显示开始界面，隐藏其他所有
        ShowUI(startUI);
        HideAllOthers(startUI);
    }

    void Update()
    {
        // 游戏未结束时，响应空格切换界面/开始游戏
        if (!isGameOver && Input.GetKeyDown(KeyCode.Space))
        {
            switch (currentLevel)
            {
                case 0: // 未开始：隐藏start，显示s1UI
                    HideUI(startUI);
                    ShowUI(s1UI);
                    currentLevel = 1;
                    break;
                case 1: // s1界面：隐藏s1UI，启动第一关
                    HideUI(s1UI);
                    SpawnEnemyGenerator(enemySCQ);
                    currentLevel = 2;
                    break;
                case 3: // 第二关说明界面：隐藏s2，启动第二关
                    HideUI(s2UI);
                    SpawnEnemyGenerator(enemySCQ_2);
                    currentLevel = 4;
                    break;
                case 5: // 第三关说明界面：隐藏s3，生成Boss
                    HideUI(s3UI);
                    SpawnBoss();
                    currentLevel = 6;
                    break;
            }
        }

        // 游戏结束（胜利/失败）时，空格重启游戏
        if (isGameOver && Input.GetKeyDown(KeyCode.Space))
        {
            RestartGame();
        }

        // 关卡计数检测
        CheckLevelProgress();
    }

    /// <summary>
    /// 检测关卡进度（击杀数达标切换关卡）
    /// </summary>
    void CheckLevelProgress()
    {
        if (isGameOver) return;

        // 第一关：击杀10个敌人，切换到第二关说明界面
        if (currentLevel == 2 && deadNum >= 10)
        {
            DestroyEnemyGenerator(enemySCQ);
            ClearAllEnemies(); // 清空enmZD标签的敌人
            ShowUI(s2UI);
            currentLevel = 3;
            deadNum = 0; // 重置击杀数
        }

        // 第二关：击杀7个敌人，切换到第三关说明界面
        if (currentLevel == 4 && deadNum >= 7)
        {
            DestroyEnemyGenerator(enemySCQ_2);
            ClearAllEnemies(); // 清空enmZD标签的敌人
            ShowUI(s3UI);
            currentLevel = 5; // 更新为第三关说明界面状态
            deadNum = 0; // 重置击杀数
        }
    }

    /// <summary>
    /// 清空所有tag为enmZD的敌人
    /// </summary>
    void ClearAllEnemies()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("enmZD");
        foreach (var e in enemies)
        {
            Destroy(e);
        }
    }

    /// <summary>
    /// 生成敌人生成器（第一/二关）
    /// </summary>
    void SpawnEnemyGenerator(GameObject generatorPrefab)
    {
        if (generatorPrefab != null)
        {
            Instantiate(generatorPrefab, Vector3.zero, Quaternion.identity);
        }
    }

    /// <summary>
    /// 销毁敌人生成器
    /// </summary>
    void DestroyEnemyGenerator(GameObject generatorPrefab)
    {
        if (generatorPrefab == null) return;
        
        GameObject[] generators = GameObject.FindGameObjectsWithTag(generatorPrefab.tag);
        foreach (var gen in generators)
        {
            Destroy(gen);
        }
    }

    /// <summary>
    /// 生成Boss（第三关）
    /// </summary>
    void SpawnBoss()
    {
        if (bossPrefab != null)
        {
            Instantiate(bossPrefab, new Vector3(0, 8.5f, 0), Quaternion.identity);
        }
    }

    /// <summary>
    /// 敌人死亡时调用（由敌人脚本触发）
    /// </summary>
    public void OnEnemyKilled(bool isBoss = false)
    {
        if (isGameOver) return;

        // 普通敌人：累加击杀数
        if (!isBoss)
        {
            deadNum++;
            Debug.Log($"当前击杀数：{deadNum}");
        }
        // Boss死亡：通关
        else
        {
            isGameOver = true;
            ShowUI(winUI);
            HideAllOthers(winUI);
        }
    }

    /// <summary>
    /// 玩家死亡时调用（由玩家脚本触发）
    /// </summary>
    public void OnPlayerDead()
    {
        if (isGameOver) return;

        isGameOver = true;
        ShowUI(failUI);
        HideAllOthers(failUI);
        // 销毁所有敌人/生成器
        DestroyAllEnemiesAndGenerators();
    }

    /// <summary>
    /// 显示指定UI
    /// </summary>
    void ShowUI(GameObject uiPrefab)
    {
        if (uiPrefab != null)
        {
            Instantiate(uiPrefab, Vector3.zero, Quaternion.identity);
        }
    }

    /// <summary>
    /// 隐藏指定UI
    /// </summary>
    void HideUI(GameObject uiPrefab)
    {
        if (uiPrefab == null) return;
        
        GameObject[] uiObjects = GameObject.FindGameObjectsWithTag(uiPrefab.tag);
        foreach (var ui in uiObjects)
        {
            Destroy(ui);
        }
    }

    /// <summary>
    /// 隐藏除了指定UI外的所有UI（兼容clone后缀）
    /// </summary>
    void HideAllOthers(GameObject targetUI)
    {
        if (targetUI == null) return;
        // 延迟1帧执行，避免刚生成就销毁
        StartCoroutine(DelayHideAllOthers(targetUI));
    }

    IEnumerator DelayHideAllOthers(GameObject targetUI)
    {
        yield return null;
        GameObject[] allUI = GameObject.FindGameObjectsWithTag("UI");
        foreach (var ui in allUI)
        {
            // 判断实例名称是否包含预制体名（忽略clone后缀）
            if (!ui.name.Contains(targetUI.name))
            {
                Destroy(ui);
            }
        }
    }

    /// <summary>
    /// 销毁所有敌人和生成器
    /// </summary>
    void DestroyAllEnemiesAndGenerators()
    {
        // 假设敌人标签是Enemy，生成器标签是EnemyGenerator
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("enmZD");
        GameObject[] generators = GameObject.FindGameObjectsWithTag("EnemyGenerator");
        foreach (var e in enemies) Destroy(e);
        foreach (var g in generators) Destroy(g);
    }

    /// <summary>
    /// 重启游戏
    /// </summary>
    void RestartGame()
    {
        // 重新加载当前场景（重置所有状态）
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        // 重置全局状态
        currentLevel = 0;
        deadNum = 0;
        isGameOver = false;
    }
}