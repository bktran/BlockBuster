using UnityEngine;

public class BlockInteraction : MonoBehaviour 
{
    public GameObject powerupPickupPrefab;

    [Range(0f, 1f)]
    public float powerupDropChance = 0.3f;

    public static bool piercingActive;
    public static float piercingTimer;
    private bool wasPiercing = false;

    public GameObject explosionPrefab;

    void Start()
    {
        piercingActive = false;
        piercingTimer = 0f;
    }
    void Update()
    {
        if (piercingActive != wasPiercing)//handle piercing collider state change
        {
            GetComponent<Collider2D>().isTrigger = piercingActive;
            wasPiercing = piercingActive;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Ball")) return;
        SpawnPowerUp();
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Ball")) return;
        SpawnPowerUp();
        Destroy(gameObject);
    }
    void SpawnPowerUp()
    {

        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore();
        }

        float roll = Random.value;
        if (roll < powerupDropChance && powerupPickupPrefab != null)
        {
            //Spawn the powerup at the block's position
            GameObject spawned = Instantiate(powerupPickupPrefab, new Vector3(transform.position.x, transform.position.y, 0f), Quaternion.identity);

            //Get the PowerUpPickup component from the spawned object
            PowerUpPickup pickup = spawned.GetComponent<PowerUpPickup>();

            //Stamp the current type from the linked list onto it
            if (pickup != null && PowerUps.Instance != null)
            {
                pickup.powerUpType = PowerUps.Instance.GetCurrentType();
                Debug.Log("Stamped type: " + pickup.powerUpType);
                pickup.UpdateVisual();
            }
            else
            {
                Debug.Log("pickup null: " + (pickup == null) + " | PowerUps.Instance null: " + (PowerUps.Instance == null));
            }
        }
    }

    public static void ActivatePiercing()
    {
        piercingActive = true;
        piercingTimer = 10f;
        Debug.Log("Piercing active");

    }
}
