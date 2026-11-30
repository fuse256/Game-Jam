using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
public class EnemySpawnScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    
    
    [SerializeField] private GameObject enemy1;
    [SerializeField] private GameObject enemy2;
    [SerializeField] private GameObject enemy3;
    [SerializeField] private GameObject enemies;
    [SerializeField] private GameObject boss;
    [SerializeField] private GameObject myPlayer;
    [SerializeField] private GameObject myProjectile;
    [SerializeField] private GameObject myBossProjectile;
    [SerializeField] private GameObject myWeakBossProjectile;
    [SerializeField] private LogicScript myLog;

    private float spawnRate = 10f;
    private float timer = 0f;
    private int enemySpawnCount;
    private int currentlySpawned = 0;
    private int currentWave;
    private int prevWave = 0;
    private List<GameObject> AllChildren;
    private List<GameObject> AllEnemies;
    private int currentSpawnerIndex = 0;
    private int currentEnemyIndex = 0;

    void Start()
    {
        AllChildren = new List<GameObject> { };
        foreach (Transform child in gameObject.transform)
        {
            AllChildren.Add(child.gameObject);
        }

        AllEnemies = new List<GameObject> {enemy1,enemy2,enemy3};
        
    }

    // Update is called once per frame
    void Update()
    {
        currentWave = myLog.GetCurrentWave();

        if (currentWave > prevWave)
        {
            

            enemySpawnCount = myLog.GetEnemySpawnCount();
            bool isBossFight = myLog.GetIsBossFight();
            if (isBossFight == true)
            {
                enemySpawnCount = myLog.GetNumberOfBosses();
            }

            
            float spawnInterval = spawnRate / enemySpawnCount;
            
            if (currentlySpawned < enemySpawnCount)
            {
                
                timer += Time.deltaTime;
                
                if (timer >= spawnInterval || enemySpawnCount == 1)
                {
                    
                    if (currentSpawnerIndex == AllChildren.Count)
                    {
                        currentSpawnerIndex = 0;
                    }
                    if (currentEnemyIndex == AllEnemies.Count)
                    {
                        currentEnemyIndex = 0;
                    }
                    
                    GameObject spawner = AllChildren[currentSpawnerIndex];
                    GameObject enemy;
                    if (isBossFight == false)
                    {
                        enemy = AllEnemies[currentEnemyIndex];
                    }
                    else
                    {
                        enemy = boss;
                    }

                    GameObject newEnemy = Instantiate(enemy, spawner.transform.position, Quaternion.identity, enemies.transform);
                    
                    EnemyBossScript bossScript;
                    if (isBossFight == true)
                    {
                        
                        bossScript = newEnemy.GetComponent<EnemyBossScript>();
                        bossScript.player = myPlayer;
                        bossScript.minion1 = enemy1;
                        bossScript.minion2 = enemy2;
                        bossScript.minion3 = enemy3;
                        bossScript.minionProjectile = myProjectile;
                        bossScript.bossProjectile = myBossProjectile;
                        bossScript.weakBossProjectile = myWeakBossProjectile;
                        bossScript.enemies = enemies;
                    }
                    else
                    {
                        AttackLogic enemyScript = newEnemy.GetComponent<AttackLogic>();
                        enemyScript.opponent = myPlayer;
                        enemyScript.projectile = myProjectile;
                    }
                        
                    timer = 0f;
                    currentlySpawned += 1;
                    currentSpawnerIndex += 1;
                    currentEnemyIndex += 1;
                }

                if (currentlySpawned == enemySpawnCount)
                {
                    prevWave += 1;
                }
            }
            else
            {
                prevWave += 1;
            }


                
            


        }

        

    }

    public bool AllEnemiesSpawned()
    {
        
        enemySpawnCount = myLog.GetEnemySpawnCount();
        bool isBossFight = myLog.GetIsBossFight();
        if (isBossFight)
        {
            enemySpawnCount = myLog.GetNumberOfBosses();
        }
        if (currentlySpawned == 0)
        {
            return true;
        }
        else
        {
            return (currentlySpawned == enemySpawnCount);
        }
            
    }

    public void ResetSpawnCounter()
    {
        currentlySpawned = 0;
    }
}
