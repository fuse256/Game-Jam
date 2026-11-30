using TMPro;
using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class LogicScript : MonoBehaviour
{
    [SerializeField] private GameObject startGame;
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject enemies;
    [SerializeField] private GameObject projectiles;
    [SerializeField] private GameObject endGame;
    [SerializeField] private GameObject playerHealthUI;
    [SerializeField] private TextMeshProUGUI playerHealthText;
    [SerializeField] private GameObject enemySpawners;
    [SerializeField] private GameObject waveUI;
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private TextMeshProUGUI gameOverWaveText;
    [SerializeField] private GameObject background;
    [SerializeField] private TextMeshProUGUI slideText;
    [SerializeField] private GameObject slideUI;
    [SerializeField] private AudioClip backgroundMusic;
    [SerializeField] private AudioClip bossFightMusic;
    [SerializeField] private AudioClip startGameMusic;
    [SerializeField] private AudioClip gameOverMusic;
    [SerializeField] private GameObject musicManager;
    [SerializeField] private GameObject keybindsScreen;
    [SerializeField] private GameObject medkits;


    [SerializeField] private GameObject selectionPanel;
    [SerializeField] private PowerUpCard[] cards;
    [SerializeField] private List<PowerUp> availablePowerUps;

    private PlayerScript playerScript;
    private AttackLogic attackLogic;
    private EnemySpawnScript enemySpawnScript;
    private HealthBarScript healthBarScript;
    private int waveCount = 1;
    private int lastWaveCount;
    private int enemiesToSpawn = 5;
    private int defaultEnemies = 5;
    private bool justMadeNewWave = true;
    private AudioSource soundSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerScript = player.GetComponent<PlayerScript>();
        attackLogic = player.GetComponent<AttackLogic>();
        enemySpawnScript = enemySpawners.GetComponent<EnemySpawnScript>();
        healthBarScript = playerHealthUI.GetComponentInChildren<HealthBarScript>(true);
        soundSource = musicManager.GetComponent<AudioSource>();
        lastWaveCount = waveCount;
        healthBarScript.SetMaxHealth(playerScript.playerMaxHealth);
    }

    // Update is called once per frame
    void Update()
    {
        if (!(startGame.activeSelf) && soundSource.clip == startGameMusic && !(keybindsScreen.activeSelf))
        {
            soundSource.clip = backgroundMusic;
            soundSource.Play();
        }

        if ((endGame.activeSelf) && soundSource.clip == backgroundMusic) 
        {
            soundSource.clip = gameOverMusic;
            soundSource.Play();
        }

        
        if (waveCount % 5 == 0 && soundSource.clip != bossFightMusic)
        {
            soundSource.clip = bossFightMusic;
            soundSource.Play();
        }
        else if (waveCount % 5 != 0 && soundSource.clip == bossFightMusic)
        {
            soundSource.clip = backgroundMusic;
            soundSource.Play();
        }

        if (playerScript.GetDead() == true)
        {
            endGame.SetActive(true);
            player.SetActive(false);
            enemies.SetActive(false);
            projectiles.SetActive(false);
            enemySpawners.SetActive(false);
            slideUI.SetActive(false);
            waveUI.SetActive(false);
            playerHealthUI.SetActive(false);
            background.SetActive(false);
            medkits.SetActive(false);
        }
        float currentPlayerHealth = playerScript.GetPlayerHealth();
        float currentPlayerMaxHealth = playerScript.GetPlayerMaxHealth();
        playerHealthText.text = "Health: " + currentPlayerHealth.ToString() + "/" + currentPlayerMaxHealth.ToString();
        
        if (enemies.transform.childCount == 0 && playerScript.GetDead() == false && enemySpawnScript.AllEnemiesSpawned() == true && justMadeNewWave == false)
        {
            waveCount += 1;
            enemySpawnScript.ResetSpawnCounter();
            UpdateEnemySpawnCount();
            if ((waveCount - 1) % 5 == 0)
            {
                UpdateDefaultEnemies();
            }
            justMadeNewWave = true;
            waveText.text = "Wave: " + waveCount.ToString();
            gameOverWaveText.text = "You made it to wave " + waveCount.ToString();
        }

        if (justMadeNewWave == true)
        {
            if (enemies.transform.childCount > 0)
            {
                justMadeNewWave = false;
            }
        }

        if (playerScript.GetIsSliding() == false && startGame.activeSelf == false)
        {
            float slideCooldownTimer = playerScript.GetSlideCooldownTimer();
            float slideCooldown = playerScript.GetSlideCooldown();
            if (slideCooldownTimer < slideCooldown)
            {
                slideUI.SetActive(true);
                slideText.text = (((int) (slideCooldown - slideCooldownTimer) + 1)).ToString();
            }
            else
            {
                slideUI.SetActive(false);
            }
        }
        else
        {
            slideUI.SetActive(false);
        }


        if (waveCount == lastWaveCount + 1)
        {
            lastWaveCount = waveCount;
            ShowSelection();
        }


        healthBarScript.SetHealth(playerScript.playerHealth);
        healthBarScript.MaxHealth(playerScript.playerMaxHealth);

    }

    public void OnKeybindsClick()
    {
        keybindsScreen.SetActive(true);
        startGame.SetActive(false);
    }

    public void OnKeybindsExitClick()
    {
        keybindsScreen.SetActive(false);
        startGame.SetActive(true);
    }

    public void OnPlayAgainClick()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void OnStartClick()
    {
        startGame.SetActive(false);
        player.SetActive(true);
        enemies.SetActive(true);
        projectiles.SetActive(true);
        playerHealthUI.SetActive(true);
        enemySpawners.SetActive(true);
        waveUI.SetActive(true);
        background.SetActive(true);
        
    }

 private Action onChoiceMade;


public int GetCurrentWave()
    {
        return waveCount;
    }

private void UpdateEnemySpawnCount()
    {
        enemiesToSpawn += 5;
    }
public int GetEnemySpawnCount()
    {
        if ((waveCount - 1) % 5 == 0)
        {
            enemiesToSpawn = defaultEnemies;
        }
        return enemiesToSpawn;
    }

public bool GetIsBossFight()
    {
        if (waveCount % 5 == 0)
        {
            return true;
        }
        return false;
    }

public void UpdateDefaultEnemies()
    {
        defaultEnemies += 5;
    }

public int GetNumberOfBosses()
    {
        return (waveCount / 5);
    }
public void ShowSelection(Action completed = null)
{
    if (player.activeSelf)
    {
        player.SetActive(false);
        if (availablePowerUps == null || availablePowerUps.Count < cards.Length)
        {
            Debug.LogError("Add at least as many power-ups as there are cards.");
            return;
        }

        onChoiceMade = completed;
        selectionPanel.SetActive(true);
        Time.timeScale = 0f;

        var remaining = new List<PowerUp>(availablePowerUps);

        foreach (PowerUpCard card in cards)
        {
            PowerUp choice = GetRandomPowerUp(remaining);
            card.SetUp(choice, Choose);
        }

    }

}

    private void Choose(PowerUp selected)
    {
        ApplyPowerUp(selected);

        selectionPanel.SetActive(false);
        player.SetActive(true);
        Time.timeScale = 1f;

        onChoiceMade?.Invoke();
        onChoiceMade = null;
    }

    private void ApplyPowerUp(PowerUp selected)
    {
        switch (selected.effect)
        {
            case PowerUpEffect.IncreaseDamage:
                attackLogic.damage *= selected.amount;
                break;

            case PowerUpEffect.IncreaseHealth:
                playerScript.playerMaxHealth += selected.amount;
                break;

            case PowerUpEffect.IncreaseMoveSpeed:
                playerScript.moveSpeed *= selected.amount;
                break;
        }
    }
    private PowerUp GetRandomPowerUp(List<PowerUp> remaining)
{
    float roll = UnityEngine.Random.Range(0f, 100f);

    Rarity chosenRarity =
        roll < 50f ? Rarity.Common :
        roll < 75f ? Rarity.Rare :
        roll < 90f ? Rarity.Epic :
                     Rarity.Legendary;

    List<PowerUp> matching = remaining.FindAll(
        powerUp => powerUp.rarity == chosenRarity
    );

    List<PowerUp> pool = matching.Count > 0 ? matching : remaining;

    int index = UnityEngine.Random.Range(0, pool.Count);
    PowerUp choice = pool[index];

    remaining.Remove(choice);
    return choice;
}

}
