using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class AttackLogic : MonoBehaviour
{
    public GameObject opponent;
    public float attackRange = 3f;
    public GameObject projectile;
    public bool canFireProjectiles = false;

    private Vector3 opponentPos;
    private Rigidbody2D myRb;
    private Animator myAn;
    private Vector2 direction;
    private Enemy1Script enemyScript;
    private PlayerScript playerScript;


    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] public float damage = 10;
    
    [SerializeField] private float firePositionXOffset = 0.5f;
    [SerializeField] public float attackDuration = 0.3f;

    



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRb = gameObject.GetComponent<Rigidbody2D>();
        myAn = gameObject.GetComponent<Animator>();
        
    }

    // Update is called once per frame
    void Update()
    {
        opponentPos = opponent.transform.position;
        if (myRb.linearVelocity == Vector2.zero)
        {
            myAn.SetBool("isWalking", false);
        }
        else
        {
            myAn.SetBool("isWalking", true);
        }
    }

    public void Flip(GameObject gameObject)
    {
        gameObject.transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
    }

    public Vector2 GetDirection()
    {
        return (opponentPos - transform.position).normalized;
    }

    public float GetDistanceToOpponent()
    {
        return Vector2.Distance(transform.position, opponent.transform.position);
         
    }

    public float ResetAttackTime(float timeSinceAttack)
    {
        if (timeSinceAttack >= attackCooldown)
        {
            timeSinceAttack = 0f;
        }
        return timeSinceAttack;
    }


    public IEnumerator EnemyMeleeAttack(float timeSinceAttack)
    {
        if (timeSinceAttack >= attackCooldown)
        {
            
            if (opponent.TryGetComponent(out PlayerScript playerScript))
            {
                myAn.SetTrigger("isAttack");
                yield return new WaitForSeconds(attackDuration);
                float distanceToOpponent = Vector2.Distance(transform.position, opponent.transform.position);
                if (distanceToOpponent > attackRange)
                {
                    yield break;
                }
                playerScript.ChangeHealth(-damage);
                
            }
        }
    }

    public void PlayerMeleeAttack(float timeSinceAttack, AudioSource src, AudioClip meleeSound)
    {
        if (timeSinceAttack >= attackCooldown)
        {
            myAn.SetTrigger("isMelee");
            src.clip = meleeSound;
            src.Play();
            List<GameObject> AllChildren = new List<GameObject> { };
            foreach (Transform child in opponent.transform)
            {
                AllChildren.Add(child.gameObject);
            }

            foreach (GameObject enemy in AllChildren)
            {
                float newAttackRange = attackRange;
                if (enemy.tag == "Boss")
                {
                    newAttackRange = attackRange + 1.5f;
                }

                float distanceToEnemy = Vector2.Distance(transform.position, enemy.transform.position);
                if (distanceToEnemy <= newAttackRange && enemy.transform.localScale.x != transform.localScale.x)
                {
                    if (enemy.TryGetComponent(out Enemy1Script enemyScript))
                    {
                        enemyScript.ChangeHealth(-damage);
                    }
                    if (enemy.TryGetComponent(out EnemyBossScript bossScript))
                    {
                        bossScript.ChangeHealth(-damage);
                    }

                }
            }
        }
    }


    public void RangedAttack(Vector2 direction, float timeSinceAttack, bool isPlayer,AudioSource src = null, AudioClip gunSound=null)
    {
        if (!canFireProjectiles || projectile == null)
        {
            return;
        }

        


        if (timeSinceAttack >= attackCooldown)
        {
            if (isPlayer == true)
            {
                myAn.SetTrigger("isRangedAttack");
                src.clip = gunSound;
                src.Play();
                
            }
            else
            {
                myAn.SetTrigger("isAttack");
            }
            // Vector3 projectileSpawn = transform.position + new Vector3(facingDirection * firePositionXOffset, transform.position.y);
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion rotation = Quaternion.Euler(0f, 0f, angle);
            
            float x = transform.position.x + 0.5f;
            Vector2 floatPos = new Vector2(x, transform.position.y);
            GameObject proj = Instantiate(projectile, floatPos, rotation);
            Projectile1Script projScript = proj.GetComponent<Projectile1Script>();
            projScript.firedByPlayer = isPlayer;

            
        }
    }
}
