using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

public class GameManager : MonoBehaviour
{

    private static GameManager instance;

    [SerializeField] private int totalDays;
    [SerializeField] private List<Character> characters;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI daysLeftText;
    [SerializeField] private TextMeshProUGUI followerCount;
    [SerializeField] private TextMeshProUGUI pillarCount;
    [SerializeField] private TextMeshProUGUI spareDiceCount;

    public InputActionAsset InputActions;

    private InputAction pointAction;
    private InputAction attackAction;

    private int followers;
    private int pillars;
    private int spareDice;
    private int daysLeft;

    private bool inMainArea;
    private bool has_UI;

    private CharacterTypes[] swayedCharacters;
    private CharacterTypes currentCharacter = CharacterTypes.None;



    private void OnEnable()
    {
        InputActions.FindActionMap("Player").Enable();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        InputActions.FindActionMap("Player").Disable();
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Awake()
    {
        if (instance == null) {
            instance = this;
            DontDestroyOnLoad(gameObject);
        } else {
            Destroy(gameObject);
        }

        pointAction = InputActions.FindActionMap("UI").FindAction("Point");
        attackAction = InputActions.FindActionMap("Player").FindAction("Attack");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        swayedCharacters = new CharacterTypes[7];
        followers = 0;
        pillars = 0;
        spareDice = 0;
        daysLeft = totalDays;
        FindUI();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        inMainArea = scene.name == "MainArea";
        has_UI = false;
        if (inMainArea || scene.name == "CharacterInteraction")
        {
            FindUI();
        }
        if (inMainArea)
        {
            currentCharacter = CharacterTypes.None;
        }
        if (scene.name == "CharacterInteraction")
        {
            GameObject.Find("DialogueManager").GetComponent<InteractionManager>().SetCharacter(currentCharacter);
        }
    }

    void FindUI()
    {
        has_UI = true;
        daysLeftText = GameObject.Find("Days Left").GetComponent<TextMeshProUGUI>();
        followerCount = GameObject.Find("Followers").GetComponent<TextMeshProUGUI>();
        pillarCount = GameObject.Find("Pillars").GetComponent<TextMeshProUGUI>();
        spareDiceCount = GameObject.Find("Spare Dice").GetComponent<TextMeshProUGUI>();
    }


    // Update is called once per frame
    void Update()
    {
        
        Vector2 mousePosition = pointAction.ReadValue<Vector2>();
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, 0f));

        if (has_UI)
        {
            daysLeftText.text = "Days Left: " + daysLeft;
            followerCount.text = "Followers: " + followers;
            pillarCount.text = "Pillars: " + pillars;
            spareDiceCount.text = "Spare Dice: " + spareDice;
        }

        // --- Main Area Character Interacting ---

        if (!inMainArea)
            return;

        foreach (Character character in characters)
        {
            character.SetNotHighlighted();
            if (Vector2.Distance(worldPosition, character.GetCharacterWorldPosition()) < character.GetCharacterIconRadius())
            {
                if (attackAction.IsPressed())
                {
                    character.SetClicked();
                    Debug.Log("Character is pressed");
                }
                else if (attackAction.WasReleasedThisFrame())
                {
                    currentCharacter = character.GetCharacterType();
                    SceneManager.LoadScene("CharacterInteraction");
                }
                else
                {
                    Debug.Log("Character is highlighted");
                    character.SetHighlighted();
                }
            }
        }
    }
}
