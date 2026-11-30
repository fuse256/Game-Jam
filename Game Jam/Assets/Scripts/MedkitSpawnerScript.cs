using UnityEngine;

public class MedkitSpawnerScript : MonoBehaviour
{



    private float spawnRate = 15f;
    private float timer = 0f;
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject medkits;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player.activeSelf)
        {
            timer += Time.deltaTime;

            if (timer >= spawnRate)
            {
                SpawnMedkit();
                timer = 0f;
            }
        }
    }

    [SerializeField] private GameObject medkit;

    [SerializeField] private float minX;
    [SerializeField] private float maxX;
    [SerializeField] private float minY;
    [SerializeField] private float maxY;

    public void SpawnMedkit()
    {
        Vector2 position = new Vector2(
            Random.Range(minX, maxX),
            Random.Range(minY, maxY)
        );

        GameObject spawnedMedkit =
            Instantiate(medkit, position, Quaternion.identity, medkits.transform);

        MedkitScript medkitScript = spawnedMedkit.GetComponent<MedkitScript>();
        medkitScript.SetPlayer(player);
    }
}
