using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections.Generic;

public class MiningMinigameManager : MonoBehaviour
{
    class Rock
    {
        public GameObject rockObject;
        public float spawnTime;
        public Vector2 startPosition;
        public Vector2 endPosition;
        public float speed;
        public float lifetime;
        public Vector2 threshold;
        public bool hasBeenClicked = false;

        public Rock(GameObject obj, float time, Vector2 endPos, float rockSpeed, Vector2 clickThreshold)
        {
            rockObject = obj;
            spawnTime = time;
            startPosition = obj.transform.position;
            endPosition = endPos;
            speed = rockSpeed;
            lifetime = Vector2.Distance(startPosition, endPosition) / speed;
            threshold = clickThreshold;
        }
        public void UpdateRock(float currentTime)
        {
            float elapsedTime = currentTime - spawnTime;
            float t = elapsedTime / (Vector2.Distance(startPosition, endPosition) / speed);
            lifetime = Vector2.Distance(rockObject.transform.position, endPosition) / speed;
            rockObject.transform.position = Vector2.Lerp(startPosition, endPosition, t);

            if (IsGoodTime())
            {
                rockObject.GetComponent<SpriteRenderer>().color = Color.green;
            }
            if (lifetime < threshold.x)
            {
                rockObject.GetComponent<SpriteRenderer>().color = Color.red;
            }
        }
        public bool IsExpired(float currentTime)
        {
            return lifetime <= 0;
        }
        public bool IsGoodTime()
        {
            return threshold.x <= lifetime && lifetime <= threshold.y;
        }
    }

    [SerializeField] private GameObject rockPrefab;
    [SerializeField] private TextMeshProUGUI rockCountText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private int totalRocks = 0;
    [SerializeField] private float beatsPerMinute = 120f;
    [SerializeField] private Transform spawn;
    [SerializeField] private Transform target;
    [SerializeField] private float rockSpeed = 5f;
    [SerializeField] private Vector2 clickThreshold;
    [SerializeField] private float totalTime = 60f;

    public InputActionAsset InputActions;

    private InputAction attackAction;
    private float timeTillNextSpawn = 0f;
    private float timer = 0f;
    private List<Rock> rocks = new List<Rock>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = totalTime;
        attackAction = InputActions.FindAction("Attack");
        timeTillNextSpawn = 60f / beatsPerMinute;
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
        timer -= Time.deltaTime;
        timeTillNextSpawn -= Time.deltaTime;
        if (timeTillNextSpawn <= 0f)
        {
            SpawnRock();
            if (Random.Range(0f, 1f) < 0.5f)
            {
                timeTillNextSpawn = 60f / beatsPerMinute * 0.5f;
            }
            else
            {
                timeTillNextSpawn = 60f / beatsPerMinute;
            }
        }
        foreach (var rock in rocks)
        {
            rock.UpdateRock(Time.time);
            if (rock.IsExpired(Time.time))
            {
                Destroy(rock.rockObject);
            }
        }
        rocks.RemoveAll(rock => rock.IsExpired(Time.time));
        
        if (attackAction.WasPressedThisFrame())
        {
            Debug.Log("Clicked");
            bool wasGoodClick = false;
            foreach (var rock in rocks)
            {
                if (rock.IsGoodTime())
                {
                    Destroy(rock.rockObject);
                    rock.hasBeenClicked = true;
                    wasGoodClick = true;
                    break;
                }
            }
            rocks.RemoveAll(rock => rock.hasBeenClicked);
            if (wasGoodClick)
            {
                Debug.Log("Good click!");
                totalRocks++;
            }
        }

        
        timerText.text = Mathf.Ceil(timer).ToString();
        rockCountText.text = totalRocks.ToString();

        
    }

    void SpawnRock()
    {
        GameObject rock = Instantiate(rockPrefab, spawn.position, Quaternion.identity);
        rocks.Add(new Rock(rock, Time.time, target.position, rockSpeed, clickThreshold));
    }

    void EndMinigame()
    {
        // Handle end of minigame logic here (e.g., show results, reset state)
        Debug.Log("Minigame Ended! Total Rocks Collected: " + totalRocks);
    }
}
