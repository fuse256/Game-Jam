using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
public class EnemySpawnScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    //think enemies die delete before the death animation can play in full
    
    [SerializeField] private GameObject enemy1;
    [SerializeField] private GameObject enemy2;
    [SerializeField] private GameObject enemy3;
    [SerializeField] private GameObject enemies;
    [SerializeField] private GameObject boss;
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject myProjectile;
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
            //this is the issue it's going into this code every single frame and updating spawn count etc

            enemySpawnCount = myLog.GetEnemySpawnCount();
            bool isBossFight = myLog.GetIsBossFight();
            if (isBossFight == true)
            {
                enemySpawnCount = myLog.GetNumberOfBosses();
            }

            // just realised this is integer division not regular will fix later
            float spawnInterval = spawnRate / enemySpawnCount; //make sure non zero
            
            if (currentlySpawned < enemySpawnCount)
            {
                
                timer += Time.deltaTime;
                
                if (timer >= spawnInterval)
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
                    AttackLogic enemyScript = newEnemy.GetComponent<AttackLogic>();
                    enemyScript.opponent = player;
                    enemyScript.projectile = myProjectile;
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
        Debug.Log("e" + enemySpawnCount.ToString());
        Debug.Log("f" + currentlySpawned.ToString());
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
