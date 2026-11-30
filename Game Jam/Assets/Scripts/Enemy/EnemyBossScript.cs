using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem.XR.Haptics;
using System.Collections;

public class EnemyBossScript : MonoBehaviour
{
    public GameObject player;
    public GameObject minion1;
    public GameObject minion2;
    public GameObject minion3;
    public GameObject bossProjectile;
    public GameObject weakBossProjectile;
    public GameObject minionProjectile;
    public GameObject enemies;

    [SerializeField] private LayerMask playerLayer;

    private Vector3 playerPos;
    private Rigidbody2D myRb;
    private Animator myAn;
    private AudioSource src;

    //Audio clips
    [SerializeField] private AudioClip smashSound;
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip spellSound;
    [SerializeField] private AudioClip fireBreathSound;
    [SerializeField] private AudioClip cleaveSound;
    [SerializeField] private AudioClip hurtSound;

    // Stats
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth = 100f;
    [SerializeField] private int livesLeft = 3;

    // Attack Cooldowns
    [SerializeField] private float meleeCooldown = 2.5f;
    [SerializeField] private float projectileCooldown = 5f;

    // Attack Damages
    [SerializeField] private float cleaveDamage = 20f;
    [SerializeField] private float smashDamage = 15f;
    [SerializeField] private float fireBreathDamage = 35f;
    [SerializeField] private float spellDamage = 10f;

    // Attack Ranges
    [SerializeField] private float cleaveRange = 7f;
    [SerializeField] private float projectileRange = 15f;
    [SerializeField] private float smashRange = 8f;
    [SerializeField] private float fireBreathRange = 10f;

    // Where the attack hitboxes should spawn from (X direction)
    [SerializeField] private float cleaveOffset = 3f;
    [SerializeField] private float smashOffset = 0f;
    [SerializeField] private float fireBreathOffset = 4.5f;
    [SerializeField] private float spellOffset = 2f;


    // Extra
    
    [SerializeField] private bool transformedYet = false;
    private float timeSinceMeleeAttack = 0f;
    private float timeSinceProjAttack = 0f;

    // Using a state machine for boss (or at least im trying to)
    public enum BossState {Chasing, Attacking, Recovering, Dead};
    private BossState currentState = BossState.Chasing;
    private bool isBusy = false;
    private float facingDirection = -1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRb = gameObject.GetComponent<Rigidbody2D>();
        myAn = gameObject.GetComponent<Animator>();
        src = gameObject.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        playerPos = player.transform.position;
        float distanceToPlayer = Vector2.Distance(transform.position, player.transform.position);

        // 0.1 is a buffer value, sometimes the enemy flipped direction for no reason (likely went beyond the player's x)
        bool playerIsToRight = playerPos.x > (transform.position.x + 0.1);
        timeSinceProjAttack += Time.deltaTime;
        timeSinceMeleeAttack += Time.deltaTime;

        // Don't start doing another action, until the current one is completed.
        if (isBusy)
        {
            return;
        }

        if (playerIsToRight && transform.localScale.x < 0 || !playerIsToRight && transform.localScale.x > 0)
        {
            Flip();
        }

        // If its still a baby slime, do these limited actions
        if (!transformedYet)
        {
            ChasePlayer();

            if (currentHealth <= 0)
            {
                myRb.linearVelocity = Vector2.zero;
                BossTransform();
            }
            else if (timeSinceMeleeAttack >= 7f)
            {
                // Its "attack" will be to spawn 3 random enemies
                SpawnMinion();
                SpawnMinion();
                SpawnMinion();
                timeSinceMeleeAttack = 0f;
            }

            if (myRb.linearVelocity.sqrMagnitude < 0.01f)
            {
                myAn.SetBool("isWalking", false);
            }
            else
            {
                myAn.SetBool("isWalking", true);
            }

            return; // Skip rest of code while baby slime
        }

        // The rest of this code is for its actual boss mode
        // Choose next action
        ChooseState(distanceToPlayer);
        if (currentState == BossState.Chasing)
        {
            ChasePlayer();
            myAn.SetBool("isWalking", true);
        }
        else if (currentState == BossState.Attacking)
        {
            ChooseAttack(distanceToPlayer, playerIsToRight);
            myAn.SetBool("isWalking", false);
        }
        else if (currentState == BossState.Recovering)
        {
            // Heal boss to full and remove a life
            myAn.SetBool("isWalking", false);
        }
        else if (currentState == BossState.Dead)
        {
            DeathSequence();
        }
        
    }
    private void Flip()
    {
        transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
    }

    private void PlayClip(AudioClip sfx)
    {
        src.clip = sfx;
        src.Play();
    }

    private void PlayDelayedClip(AudioClip sfx, float x)
    {
        src.clip = sfx;
        src.PlayDelayed(x);
    }


    private void ChooseState(float distanceToPlayer)
    {
        if (currentHealth <= 0 && livesLeft <= 0)
        {
            currentState = BossState.Dead;
        }
        else if (currentHealth / maxHealth < 0.25 && livesLeft > 0)
        {
            currentState = BossState.Recovering;
            StartCoroutine(Recover());
        }
        else if (distanceToPlayer <= cleaveRange || (distanceToPlayer < projectileRange && projectileCooldown <= timeSinceProjAttack))
        {
            currentState = BossState.Attacking;
        }
        else
        {
            currentState = BossState.Chasing;
        }
        
    }
    private void DeathSequence()
    {
        isBusy = true;
        PlayClip(deathSound);
        myAn.SetTrigger("isDead");
    }
    private IEnumerator Recover()
    {
        // Play a healing animation, make boss immune to damage and heal it to full and reduce 1 life
        isBusy = true;
        myRb.linearVelocity = Vector2.zero;
        
        // Spawn some minions too cuz why not
        SpawnMinion();
        SpawnMinion();
        SpawnMinion();

        while (currentHealth < maxHealth)
        {
            BossRecoverHeal(5f);
            yield return new WaitForSeconds(0.05f);
        }

        livesLeft -= 1;
        isBusy = false;
    }

    private void ChasePlayer()
    {
        Vector2 direction = (player.transform.position - transform.position).normalized;
        if (transformedYet)
        {
            myRb.linearVelocity = direction * moveSpeed;
        }
        else
        {
            // Run away
            myRb.linearVelocity = -direction * moveSpeed;
        }
    }

    private void ChooseAttack(float distanceToPlayer, bool playerIsToRight)
    {
        int chosenAttack = Random.Range(1, 6);  // Chooses from 4 attacks, 1-4

        bool canMelee = (distanceToPlayer <= 5 && timeSinceMeleeAttack >= meleeCooldown);
        bool canFireBreath = (distanceToPlayer <= 7.5 && timeSinceMeleeAttack >= meleeCooldown);
        bool canProjectile = (distanceToPlayer <= projectileRange && timeSinceProjAttack >= meleeCooldown);

        if (playerIsToRight)
        {
            facingDirection = -1;
        }
        else
        {
            facingDirection = 1;
        }

        // I made it 1 or 5 to give it a higher priority, not the best way tho
        if ((chosenAttack == 1 || chosenAttack == 5) && canMelee)
        {
            PlayDelayedClip(cleaveSound, 0.35f);
            myAn.SetTrigger("isCleave");
            
        }
        else if (chosenAttack == 2 && (canMelee || canProjectile))
        {
            StartCoroutine(DashAndSmash());
            
        }
        else if (chosenAttack == 3 && canFireBreath)
        {
            PlayDelayedClip(cleaveSound, 0.25f);
            myAn.SetTrigger("isFireBreath");
            
        }
        else if (chosenAttack == 4 && canProjectile)
        {
            PlayClip(spellSound);
            SpellAttack();   
        }
        else
        {
            // No available attacks
            return;
        }

        // If there was an attack, toggle isBusy
        myRb.linearVelocity = Vector2.zero;
        isBusy = true;
    }

    // ---------------- Baby Slime Spawn "Attack" ----------------
    private void SpawnMinion()
    {
        int randomChoice = Random.Range(1, 4);
        GameObject minion;

        if (randomChoice == 1)
        {
            minion = minion1;
        }
        else if (randomChoice == 2)
        {
            minion = minion2;
        }
        else
        {
            minion = minion3;
        }

        GameObject enemy = Instantiate(minion, transform.position, Quaternion.identity, enemies.transform);
        AttackLogic enemyScript = enemy.GetComponent<AttackLogic>();
        enemyScript.opponent = player;
        enemyScript.projectile = minionProjectile;
    }

    // ---------------- All 4 Boss attacks ---------------
    public void CleaveAttack()
    {
        AttackWithHitbox(cleaveRange, cleaveDamage, cleaveOffset);
    }

    private IEnumerator DashAndSmash()
    {
        myAn.SetBool("isWalking", true);
        moveSpeed *= 3;
        while (Vector3.Distance(player.transform.position, transform.position) > (smashRange * 0.25f))
        {
            ChasePlayer();
            yield return null;
        }
        moveSpeed /= 3;
        myRb.linearVelocity = Vector2.zero;
        myAn.SetBool("isWalking", false);

        timeSinceMeleeAttack = 0f;
        timeSinceProjAttack = timeSinceProjAttack % timeSinceMeleeAttack;
        myAn.SetTrigger("isSmash");
    }

    public void SmashAttack()
    {
        AttackWithHitbox(smashRange, smashDamage, smashOffset);
        isBusy = true;
        StartCoroutine(SpellSpiral());
        
    }

    public void FireBreathAttack()
    {
        AttackWithHitbox(fireBreathRange, fireBreathDamage, fireBreathOffset);
    }

    public void SpellAttack()
    {
        if (bossProjectile == null)
        {
            return;
        }

        isBusy = true;
        myAn.SetTrigger("isDemonSpell");
        StartCoroutine(SpellShotgun());
        timeSinceMeleeAttack = 0f;
        timeSinceProjAttack = 0f;
    }

    // ----------------- Cool projectile attacks -------------------
    private IEnumerator SpellShotgun()
    {
        myRb.linearVelocity = Vector2.zero;
        PlayClip(spellSound);
        for (int shot = 0; shot < 4; shot++)
        {
            Vector3 projectileSpawn = new Vector3(transform.position.x + spellOffset * -facingDirection, transform.position.y, transform.position.z);
            Vector2 direction = new Vector2(player.transform.position.x - projectileSpawn.x, player.transform.position.y - projectileSpawn.y);
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;


            float[] spreadAngles1 = { -30f, -15f, 0f, 15f, 30f };
            float[] spreadAngles2 = {-15f, 0f, 15f};
            float[] spreadAngles3 = { -7.5f, 7.5f };
            float[] spreadAngles4 = { 0f };

            float[] spreadAngles;
            if(shot == 0)
            {
                spreadAngles = spreadAngles1;
            }
            else if(shot == 1)
            {
                spreadAngles = spreadAngles2;
            }
            else if(shot == 2)
            {
                spreadAngles = spreadAngles3;
            }
            else
            {
                spreadAngles = spreadAngles4;
            }

            foreach (float offSetAngle in spreadAngles)
            {
                Quaternion rotation = Quaternion.Euler(0f, 0f, angle + offSetAngle);
                Instantiate(bossProjectile, projectileSpawn, rotation);
            }

            yield return new WaitForSeconds(0.20f);
        }

        timeSinceProjAttack = 0f;
        timeSinceMeleeAttack = 0f;
        isBusy = false;
    }

    private IEnumerator SpellSpiral()
    {
        myRb.linearVelocity = Vector2.zero;
        float angle = 0f;
        float numberOfProjectiles = 10f;
        float numOfSpirals = 6f;
        for (int shot = 0; shot < numberOfProjectiles; shot++)
        {
            Vector3 projectileSpawn = transform.position;
            angle = shot * ((720f / numOfSpirals) / numberOfProjectiles);

            for (int i = 0; i < numOfSpirals; i++)
            {
                angle += (360 / numOfSpirals);
                Quaternion rotation = Quaternion.Euler(0f, 0f, angle);
                Instantiate(weakBossProjectile, projectileSpawn, rotation);
            }

            yield return new WaitForSeconds(0.12f);
        }
        timeSinceProjAttack = 0f;
        timeSinceMeleeAttack = 0f;
        isBusy = false;
    }

    // ------------- Reusable function for creating an attack hitbox and applying damage if player was within it ----------------
    private void AttackWithHitbox(float hitboxRadius, float damage, float offset)
    {
        Vector2 hitboxCenter = new Vector2(transform.position.x + offset * -facingDirection, transform.position.y - 2);
        float nerfedRadius = hitboxRadius * 0.75f;
        Collider2D hitPlayer = Physics2D.OverlapCircle(hitboxCenter, nerfedRadius, playerLayer);

        if (hitPlayer != null && hitPlayer.TryGetComponent(out PlayerScript playerScript))
        {
            playerScript.ChangeHealth(-damage);
        }
    }

    // --------- Public functions that are called at the end of animations -----------
    public void OnAttackAnimFinished()
    {
        isBusy = false;
        timeSinceMeleeAttack = 0f;
        if (timeSinceMeleeAttack == 0f)
        {
            return;
        }
        timeSinceProjAttack %= timeSinceMeleeAttack;
    }

    public void OnHurtAnimFinished()
    {
        isBusy = false;
        
    }

    public void OnDeathAnimFinished()
    {
        
        Destroy(gameObject);
    }

    // ------------ Public health updater func ------------
    private void BossRecoverHeal(float amount)
    {
        currentHealth += amount;
        if (currentHealth >= maxHealth)
        {
            currentHealth = maxHealth;
        }
    }
    public void ChangeHealth(float amount)
    {
        // Boss is immune while animated
        if (isBusy)
        {
            return;
        }

        if (amount < 0)
        {
            // Tiny stun so animation is played fully
            if (transformedYet)
            {
                myAn.SetTrigger("isDemonHurt");
            }
            else
            {
                myAn.SetTrigger("isSlimeHurt");
            }
            isBusy = true;
        }
        PlayClip(hurtSound);
        currentHealth += amount;

        // Cap its health to its max
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }
    // -------------- Transforms baby to big boss ------------------
    private void BossTransform()
    {
        isBusy = true;
        myAn.SetTrigger("Transform");
        currentHealth = 300f;
        maxHealth = 300f;
        transformedYet = true;
    }

    // Draw hitboxes in the Scene view when the boss is selected
    // Draw hitboxes in the Scene view when the boss is selected
    private void OnDrawGizmosSelected()
    {
        float currentFacing = (Application.isPlaying) ? -facingDirection : 1f;

        // 1. Cleave Hitbox (Red) - multiplied by 0.75f to match nerfed radius
        Gizmos.color = Color.red;
        Vector2 cleaveCenter = new Vector2(transform.position.x + cleaveOffset * currentFacing, transform.position.y - 2f);
        Gizmos.DrawWireSphere(cleaveCenter, cleaveRange * 0.75f);

        // 2. Smash Hitbox (Yellow) - multiplied by 0.75f
        Gizmos.color = Color.yellow;
        Vector2 smashCenter = new Vector2(transform.position.x + smashOffset * currentFacing, transform.position.y - 2f);
        Gizmos.DrawWireSphere(smashCenter, smashRange * 0.75f);

        // 3. Fire Breath Hitbox (Cyan) - multiplied by 0.75f
        Gizmos.color = Color.cyan;
        Vector2 fireCenter = new Vector2(transform.position.x + fireBreathOffset * currentFacing, transform.position.y - 2f);
        Gizmos.DrawWireSphere(fireCenter, fireBreathRange * 0.75f);

        // 4. Spell Offset Position (Green sphere)
        Gizmos.color = Color.green;
        Vector3 spellSpawn = new Vector3(transform.position.x + spellOffset * -facingDirection, transform.position.y, transform.position.z);
        Gizmos.DrawWireSphere(spellSpawn, 0.5f);
    }
}
