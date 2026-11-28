using UnityEngine;

public class MedkitScript : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject medkit;
    private PlayerScript playerScript;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerScript = player.gameObject.GetComponent<PlayerScript>();
    }

    // Update is called once per frame
    void Update()
    {
        float distanceToPlayer = Vector2.Distance(transform.position, player.transform.position);
        if (distanceToPlayer <= 2f)
        {
            Destroy(gameObject);
            applyHealth();
        }
    }


    public void applyHealth()
    {
        playerScript.playerHealth += 50f;
        if (playerScript.playerHealth > playerScript.playerMaxHealth)
        {
            playerScript.playerHealth = playerScript.playerMaxHealth;
        }
    }

    public void SetPlayer(GameObject playerObject)
    {
        player = playerObject;
        playerScript = player.GetComponent<PlayerScript>();
    }
}
