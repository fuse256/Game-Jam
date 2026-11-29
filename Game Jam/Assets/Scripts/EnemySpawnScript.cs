using UnityEngine;

public class EnemySpawnScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private GameObject enemy;
    [SerializeField] private GameObject enemies;
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject myProjectile;

    private float spawnRate = 10f;
    private float timer = 0f;
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnRate)
        {
            GameObject newEnemy = Instantiate(enemy,gameObject.transform.position, Quaternion.identity, enemies.transform);
            Debug.Log("Spawned Boss");
            /*
            AttackLogic enemyScript = newEnemy.GetComponent<AttackLogic>();
            enemyScript.opponent = player;
            enemyScript.projectile = myProjectile;
            */
            timer = 0f;
        }

    }
}
