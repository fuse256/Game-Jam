using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    private Rigidbody2D myRb;
    private Animator myAn;
    private AttackLogic myAtLog;
    private float takeDamageRate = 0.2f;
    private float enemyCollisionTimer = 0f;
    private bool isSliding = false;
    private float slideCooldown = 5f;
    private float slideDuration = 1f;
    private float timeSinceAttack = 0f;
    private float attackRange;
    private AudioSource source;
    private float regenTimer = 0f;
    private float regenCooldown = 5f;
   
    public float playerHealth = 100f;
    public float moveSpeed = 5f;
    public float playerMaxHealth = 100f;
    [SerializeField] private bool isDead = false;
    [SerializeField] private float slideDurationTimer = 0f;
    [SerializeField] private float slideCooldownTimer = 5f;
    [SerializeField] private AudioClip slideSound;
    [SerializeField] private AudioClip gunSound;
    [SerializeField] private AudioClip meleeSound;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRb = gameObject.GetComponent<Rigidbody2D>();
        source = gameObject.GetComponent<AudioSource>();
        myAn = gameObject.GetComponent<Animator>();
        myAtLog = gameObject.GetComponent<AttackLogic>();
        attackRange = myAtLog.attackRange;
    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        timeSinceAttack += Time.deltaTime;

        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        if (gameObject.transform.localScale.x < 0 && mousePos.x > transform.position.x)
        {
            myAtLog.Flip(gameObject);
        }
        else if (gameObject.transform.localScale.x > 0 && mousePos.x < transform.position.x)
        {
            myAtLog.Flip(gameObject);
        }

        myRb.linearVelocity = new Vector2(horizontal * moveSpeed, vertical * moveSpeed);
        
        if (Input.GetKeyDown("space") && isSliding == false && slideCooldownTimer >= slideCooldown)
        {
            Slide();
            slideCooldownTimer = 0f;
        }

        if (Input.GetMouseButtonDown(0))
        {
            myAtLog.PlayerMeleeAttack(timeSinceAttack, source, meleeSound);
            timeSinceAttack = myAtLog.ResetAttackTime(timeSinceAttack);
        }

        if (Input.GetMouseButtonDown(1))
        {
            Vector3 mouseGamePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouseGamePos.z = transform.position.z;
            //in the direction of the line from where the mouse clicked to player
            Vector2 direction = (mouseGamePos - transform.position).normalized;
            myAtLog.RangedAttack(direction, timeSinceAttack, true, source, gunSound);
            timeSinceAttack = myAtLog.ResetAttackTime(timeSinceAttack);
        }

        if (isSliding == true)
        {
            slideDurationTimer += Time.deltaTime;
            if (slideDurationTimer >= slideDuration)
            {
                UndoSlide();
                slideDurationTimer = 0f;
            }
        }

        if (isSliding == false)
        {
            slideCooldownTimer += Time.deltaTime;
        }

        regenTimer += Time.deltaTime;
        if (regenTimer >= regenCooldown)
        {
            playerHealth += 2.5f;
            regenTimer = 0f;
            if (playerHealth > playerMaxHealth)
            {
                playerHealth = playerMaxHealth;
            }
        }
    }

    void Slide()
    {
        isSliding = true;
        moveSpeed *= 3;
        source.clip = slideSound;
        source.Play();
        myAn.SetTrigger("isSlide");
    }

    void UndoSlide()
    {
        isSliding = false;
        moveSpeed /= 3;
    }


    // This function can be used for taking damage or for healing (damage should be negative)
    public void ChangeHealth(float amount)
    {
        playerHealth += amount;
        if (playerHealth <= 0)
        {
            myAn.SetTrigger("isDead");
            isDead = true;
            playerHealth = 0;
        }
        else if (amount < 0)
        {
            myAn.SetTrigger("isHurt");
        }

    }

    public bool GetIsSliding()
    {
        return isSliding;
    }

    public float GetSlideDurationTimer()
    {
        return slideDurationTimer;
    }

    public float GetSlideCooldownTimer()
    {
        return slideCooldownTimer;
    }

    public float GetSlideCooldown()
    {
        return slideCooldown;
    }

    public bool GetDead()
    {
        return isDead;
    }

    void OnCollisionStay2D (Collision2D collider) {
        /*
        enemyCollisionTimer += Time.deltaTime;

        if (collider.gameObject.tag == "Enemy" && enemyCollisionTimer >= takeDamageRate)
        {
            ChangeHealth(-10);
            enemyCollisionTimer = 0f;
        }
        */
    }

    public float GetPlayerHealth()
    {
        return playerHealth;
    }

        public float GetPlayerMaxHealth()
    {
        return playerMaxHealth;
    }
}
