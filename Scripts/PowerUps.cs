using UnityEngine;

public class PowerUps : MonoBehaviour 
{
    public static PowerUps Instance { get; private set; }

    public enum PowerUpType
    {
        ClickToDestroy,//dont use
        SpeedBoost,
        Piercing,
        DuplicateBall,
    }

    public class PowerUpNode
    {
        public PowerUpType Type;
        public PowerUpNode Next;
        public PowerUpNode(PowerUpType type)
        {
            Type = type;
            Next = null;
        }
    }

    private PowerUpNode firstNode;
    private PowerUpNode currentNode;
    private float timer = 0f;
    public float cycleInterval = 5f;

    void Awake() // Runs first before Start()
    {
        // lets any script access PowerUps.Instance
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        PowerUpChain();
    }

    void PowerUpChain()
    {
        PowerUpNode SpeedNode = new PowerUpNode(PowerUpType.SpeedBoost);
        PowerUpNode piercingNode = new PowerUpNode(PowerUpType.Piercing);
        PowerUpNode duplicateNode = new PowerUpNode(PowerUpType.DuplicateBall);

        SpeedNode.Next = piercingNode;
        piercingNode.Next = duplicateNode;
        duplicateNode.Next = SpeedNode;

        firstNode = SpeedNode;
        currentNode = firstNode;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= cycleInterval)
        {
            timer = 0f;
            currentNode = currentNode.Next; // advance the list
            Debug.Log("Active powerup is now: " + currentNode.Type);
        }

        if (BlockInteraction.piercingActive)
        {
            BlockInteraction.piercingTimer -= Time.deltaTime;
            if (BlockInteraction.piercingTimer <= 0f)
            {
                BlockInteraction.piercingActive = false;
                Debug.Log("Piercing expired!");
            }
        }
    }

    public PowerUpType GetCurrentType()
    {
        return currentNode.Type;
    }
}