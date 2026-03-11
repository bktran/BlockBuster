using UnityEngine;

public class BallInitializer : MonoBehaviour
{
    private Rigidbody2D rbBall { get; set; }

    public static float speed = 15f;
    
    void Start() 
    {
        rbBall = GetComponent<Rigidbody2D>();
        Invoke(nameof(SetRandomTrajectory), 1f);// call function after 1 second
    }

    private void SetRandomTrajectory()
    {
        float x = Random.Range(-1f, 1f);
        if (Mathf.Abs(x) < 0.3f) //too close to 0 is almost straight down
        {
            x = Mathf.Sign(x == 0 ? 1 : x) * 0.3f;
        }
        Vector2 direction = new Vector2(x, -1f).normalized;
        
        rbBall.linearVelocity = direction * speed;
    }

    //ball collision with walls
    private void OnCollisionEnter2D(Collision2D collision)//gameover condition
    {
        if (!collision.gameObject.CompareTag("Bottom Wall")) return;

        if (ClickToDestroy2D.godModeActive)
        {
            return;
        }
        Destroy(gameObject);

        GameObject[] remainingBalls = GameObject.FindGameObjectsWithTag("Ball");

        if (remainingBalls.Length <= 1)
        {
            if (ScoreManager.Instance != null)
                ScoreManager.Instance.ShowGameOver();
        }
    }
}
