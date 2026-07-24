using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections.Generic;

public class WheatMinigameManager : MonoBehaviour
{
    [SerializeField] private GameObject wheatPrefab;
    [SerializeField] private TextMeshProUGUI wheatCountText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private float totalTime = 60f;
    [SerializeField] private Vector2 spawnAreaMin = new Vector2(-5f, -3f);
    [SerializeField] private Vector2 spawnAreaMax = new Vector2(5f, 3f);
    public InputActionAsset InputActions;

    private InputAction pointAction;
    private InputAction attackAction;

    private int wheatCount = 0;
    private float timer = 0f;

    private List<GameObject> spawnedWheat = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    private void OnEnable()
    {
        InputActions.FindActionMap("Player").Enable();
    }

    private void OnDisable()
    {
        InputActions.FindActionMap("Player").Disable();
    }

    private void Awake()
    {
        pointAction = InputActions.FindActionMap("UI").FindAction("Point");
        attackAction = InputActions.FindActionMap("Player").FindAction("Attack");
    }
    
    void Start()
    {
        StartMinigame();
    }

    // Update is called once per frame
    void Update()
    {
        if (timer <= 0f)
        {
            // End the minigame
            EndMinigame();
            return;
        }
        if (spawnedWheat.Count < 2)
        {
            SpawnWheat();
        }
        if (attackAction.WasPressedThisFrame())
        {
            Debug.Log("Clicked");
            Vector2 mousePosition = pointAction.ReadValue<Vector2>();
            Vector3 worldPosition = Camera.main.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, 0f));
            worldPosition.z = 0f; 
            Debug.Log("World Position: " + worldPosition);
            foreach (GameObject wheat in spawnedWheat)
            {
                if (wheat != null && Vector2.Distance(worldPosition, wheat.transform.position) < 0.5f) // Adjust the distance threshold as needed
                {
                    wheatCount++;
                    Destroy(wheat);
                    spawnedWheat.Remove(wheat);
                    break; 
                }
            }
        }
        wheatCountText.text = "Wheat Collected: " + wheatCount;
        timer -= Time.deltaTime;
        timerText.text = "Time Left: " + Mathf.Max(0, Mathf.RoundToInt(timer)) + "s";
    }

    public void StartMinigame()
    {
        timer = totalTime;
        wheatCount = 0;
        spawnedWheat.Clear();
        SpawnWheat();
    }

    public void EndMinigame()
    {
        // Handle end of minigame logic here (e.g., show results, reset state)
        Debug.Log("Minigame Ended! Total Wheat Collected: " + wheatCount);
    }

    private void SpawnWheat()
    {
        Vector3 spawnPosition = new Vector3(Random.Range(spawnAreaMin.x, spawnAreaMax.x), Random.Range(spawnAreaMin.y, spawnAreaMax.y), 0);
        GameObject wheat = Instantiate(wheatPrefab, spawnPosition, Quaternion.identity);
        spawnedWheat.Add(wheat);
    }
}
