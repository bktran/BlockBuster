using UnityEngine;
using static UnityEngine.RectTransform;

public class PaddleController : MonoBehaviour
{
    private Rigidbody2D paddleRb;
    public float baseSpeed = 20f;//normal speed
    public float boostedSpeed = 50f;//speed when holding 
    public float maxBounceX = 0.9f;

    private bool speedBoostActive = false;
    private float speedBoostTimer = 0f;

    void Start()
    {
        paddleRb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        //count down speed boost timer
        if (speedBoostActive)
        {
            speedBoostTimer -= Time.deltaTime;
            if (speedBoostTimer <= 0f)
            {
                speedBoostActive = false;
                Debug.Log("Speed boost expired!");
            }
        }
    }

    void FixedUpdate()
    {
        float direction = 0f;

        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
        {
            direction = -1f;
        }
        else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
        { 
            direction = 1f;
        }


        if (speedBoostActive && Input.GetKey(KeyCode.Space))
        {
            paddleRb.linearVelocity = new Vector2(direction * boostedSpeed, 0f);
        }
        else
        {
            paddleRb.linearVelocity = new Vector2(direction * baseSpeed, 0f);
        }
    }

    public void ActivateSpeedBoost() 
    {
        // Reset timer if already active
        if (speedBoostActive)
        {
            speedBoostTimer = 10f;
            return;
        }

        speedBoostActive = true;
        speedBoostTimer = 10f;
    }

    //direction of ball on paddle hit
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Return early if ball doesn't hit paddle
        if (!collision.collider.CompareTag("Ball")) return;

        // get the ball's physics component so we can change its speed
        Rigidbody2D ballRb = collision.rigidbody;
        if (ballRb == null) return;

        // find the center of the paddle
        float paddleCenter = transform.position.x;

        // Find where the ball hit
        float ballHitPosition = collision.transform.position.x;

        // calculate how far from the center the ball hit (-1 = far left, 0 = center, 1 = far right)
        float hitOffset = ballHitPosition - paddleCenter;

        // normalize the offset based on paddle size so it's always between -1 and 1
        float paddleHalfWidth = collision.otherCollider.bounds.extents.x;
        float normalizedOffset = hitOffset / paddleHalfWidth;

        // make sure offset never goes beyond -1 or 1
        normalizedOffset = Mathf.Clamp(normalizedOffset, -1f, 1f);

        // calculate horizontal direction based on where ball hit
        // maxBounceX controls how extreme the angle can get
        float horizontalDirection = normalizedOffset * maxBounceX;

        Vector2 bounceDirection = new Vector2(horizontalDirection, 1f).normalized;

        // apply the new velocity
        ballRb.linearVelocity = bounceDirection * BallInitializer.speed;
    }
}