using UnityEngine;

public class PowerUpPickup : MonoBehaviour
{
    public float fallSpeed = 3f;
    public PowerUps.PowerUpType powerUpType;

    [Header("Sprites per type")]
    public Sprite SpeedBoostSprite;
    public Sprite piercingSprite;
    public Sprite duplicateBall;

    private SpriteRenderer sr;

    void Start()
    {
        UpdateVisual();
    }

    public void UpdateVisual() 
    {
        sr = GetComponent<SpriteRenderer>();
        switch (powerUpType)
        {
            case (PowerUps.PowerUpType.SpeedBoost):
                sr.sprite = SpeedBoostSprite;
                sr.color = Color.white;
                break;
            case (PowerUps.PowerUpType.Piercing):
                sr.sprite = piercingSprite;
                sr.color = Color.white;
                break;
            case (PowerUps.PowerUpType.DuplicateBall):
                sr.sprite = duplicateBall;
                sr.color = Color.white;
                break;

        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.down * fallSpeed * Time.deltaTime);
        
        if (transform.position.y < -10f)
        {
            Destroy(gameObject);
        }

    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Paddle")) return;

        switch (powerUpType)
        {
            case PowerUps.PowerUpType.DuplicateBall:
                ActivateDuplicateBall();
                break;
            case PowerUps.PowerUpType.SpeedBoost:
                GameObject paddle = GameObject.FindWithTag("Paddle");
                paddle.GetComponent<PaddleController>().ActivateSpeedBoost();
                break;
            case PowerUps.PowerUpType.Piercing:
                BlockInteraction.ActivatePiercing();
                break;
        }
        Destroy(gameObject);
    }

    void ActivateDuplicateBall()
    {
        GameObject existingBall = GameObject.FindGameObjectWithTag("Ball");
        if (existingBall == null)
        {
            Debug.Log("Ball or prefab missing");
            return;
        }

        Rigidbody2D existingRb = existingBall.GetComponent<Rigidbody2D>();
        Vector2 currentVelocity = existingRb.linearVelocity;

        GameObject newBall = Instantiate(existingBall, existingBall.transform.position, Quaternion.identity);
        Rigidbody2D newRb = newBall.GetComponent<Rigidbody2D>();
        newRb.linearVelocity = new Vector2(-currentVelocity.x, currentVelocity.y);
    }

    
}
