using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class MazePlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private Vector2 momentum = Vector2.zero;
    [SerializeField] private float slipperyFactor = 0.1f;
    [SerializeField] private int itemsCollected = 0;
    [SerializeField] private TextMeshProUGUI itemsCollectedText;

    [SerializeField] private float totalTime = 60f;
    [SerializeField] private TextMeshProUGUI timerText;

    private float timer = 0f;
    
    public InputActionAsset InputActions;

    private InputAction moveAction;
    
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputActions.FindAction("Move");
        rb = GetComponent<Rigidbody2D>();
        timer = totalTime;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        momentum = new Vector2(
            Mathf.Lerp(momentum.x, moveInput.x * moveSpeed, slipperyFactor), 
            Mathf.Lerp(momentum.y, moveInput.y * moveSpeed, slipperyFactor));
        rb.linearVelocity = momentum;
        timer -= Time.deltaTime;
        timerText.text = "Time Left: " + Mathf.Max(0, Mathf.RoundToInt(timer)) + "s";
        itemsCollectedText.text = "Items Collected: " + itemsCollected;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<CollectableItem>() != null)
        {
            itemsCollected += 1;
            Destroy(collision.gameObject);
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Wall(Clone)")
        {
            timer -= 5f;
        }
    }
}
