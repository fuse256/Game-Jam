using System.Diagnostics;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy1Script : MonoBehaviour
{

    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float health = 100f;

    private Vector3 opponentPos;
    private Rigidbody2D myRb;
    private Animator myAn;
    private AttackLogic myAtLog;
    private float attackRange;
    private bool canFireProjectiles;
    private float timeSinceAttack = 0f;
    private GameObject opponent;
    [SerializeField] private bool spriteFacesRight = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRb = gameObject.GetComponent<Rigidbody2D>();
        myAn = gameObject.GetComponent<Animator>();
        myAtLog = gameObject.GetComponent<AttackLogic>();
        attackRange = myAtLog.attackRange;
        opponent = myAtLog.opponent;
        canFireProjectiles = myAtLog.canFireProjectiles;
    }

    // Update is called once per frame
    void Update()
    {
        opponentPos = opponent.transform.position;
        Vector3 currentPos = gameObject.transform.position;
        Vector2 direction = (opponentPos - transform.position).normalized;
        float distanceToOpponent = Vector2.Distance(transform.position, opponent.transform.position);

        bool opponentIsToRight = opponentPos.x > transform.position.x;

        timeSinceAttack += Time.deltaTime;

        if ((spriteFacesRight && (opponentIsToRight && transform.localScale.x < 0 || !opponentIsToRight && transform.localScale.x > 0)) ||
             (!spriteFacesRight && (opponentIsToRight && transform.localScale.x > 0 || !opponentIsToRight && transform.localScale.x < 0)))
        {
            myAtLog.Flip(gameObject);
        }

        
        direction = myAtLog.GetDirection();

        if (myAtLog.GetDistanceToOpponent() <= attackRange)
        {
            
            myRb.linearVelocity = Vector2.zero;

            if (canFireProjectiles)
            {
                
                myAtLog.RangedAttack(direction, timeSinceAttack, false);
                timeSinceAttack = myAtLog.ResetAttackTime(timeSinceAttack);

            }
            else
            {
                StartCoroutine(myAtLog.EnemyMeleeAttack(timeSinceAttack));
                timeSinceAttack = myAtLog.ResetAttackTime(timeSinceAttack);

            }
        }
        else
        {
            ChasePlayer(direction);
        }

        EnemySeperation();
    }

 

    private void ChasePlayer(Vector2 direction)
    {
        myRb.linearVelocity = direction * moveSpeed;
    }

    private void EnemySeperation()
    {
        Collider2D[] nearbyHitboxes = Physics2D.OverlapCircleAll(transform.position, 2f);
        foreach (Collider2D col in nearbyHitboxes)
        {
            if (col.gameObject != gameObject)
            {
                Vector2 difference = (transform.position - col.transform.position);
                Vector2 pushDir = difference.normalized;
                float distance = difference.magnitude;

                float pushFactor = (2f - distance) * 2.5f;
                if(pushFactor < 0)
                {
                    pushFactor = 0;
                }

                myRb.linearVelocity += pushDir * pushFactor;
            }
        }
    }
    
    public void ChangeHealth(float amount)
    {
        
        health += amount;
        if (health <= 0)
        {
            myAn.SetTrigger("isDead");
            Destroy(gameObject);
        }

        else if (amount < 0)
            {
                myAn.SetTrigger("isHurt");
            }
    }
}
