using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;
using System.Linq;
using Unity.VisualScripting;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public enum DayTime
    {
        Morning,
        Noon,
        Evening,
        Night,
        NewDay
    }

    public enum PlayerState
    {
        RollingDice,
        Talking,
        Idle
    }
    private static GameManager instance;

    [SerializeField] private int totalDays;
    [SerializeField] private List<Character> characters;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI t_daysLeftText;
    [SerializeField] private TextMeshProUGUI t_followerCount;
    [SerializeField] private TextMeshProUGUI t_pillarCount;
    [SerializeField] private TextMeshProUGUI t_diceCount;
    [SerializeField] private TextMeshProUGUI t_dayTime;

    [SerializeField] private int startDiceCount;
    [SerializeField] private int startActionCount;

    [SerializeField] private List<GameObject> interactables;


    public InputActionAsset InputActions;

    private InputAction pointAction;
    private InputAction attackAction;

    private NotificationManager notificationManager;
    private DiceManager diceManager;
    
    private bool inMainArea;
    private bool has_UI;

    // --- INFO ---
    private bool[] swayedCharacters;
    private CharacterTypes currentCharacter = CharacterTypes.None;

    // --- STATS --- 
    private int followers;
    private int pillars;
    private int dice;
    private int daysLeft;

    // --- GAMEPLAY ---
    private int actionsLeft;
    private DayTime currentTime;
    private PlayerState playerState;
    private bool hasSwayedToday; 

    private bool doubleFollowersInMorning; // Baker
    private bool canSwayMultiplePillarsPerDay; // Bartender
    private bool highRollReward; // Gambler (16> become 30)
    private bool extraActionPerDay; // Gossip
    private bool pityRoll; // Priest (<10 become 10)
    private bool pillarsGive2Dice; // Urchin
    private bool allowOneReroll; // Wise Woman

    // --- SPECIFIC ---
    private DiceState diceState;


    private void OnEnable()
    {
        InputActions.FindActionMap("UI").Enable();
        InputActions.FindActionMap("Player").Enable();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        InputActions.FindActionMap("UI").Disable();
        InputActions.FindActionMap("Player").Disable();
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        instance = this;
        DontDestroyOnLoad(gameObject);
        
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        diceState = DiceState.Defualt;
        playerState = PlayerState.Idle;
        swayedCharacters = new bool[7];
        followers = 0;
        pillars = 0;
        dice = startDiceCount;

        pointAction = InputActions.FindActionMap("UI").FindAction("Point");
        attackAction = InputActions.FindActionMap("Player").FindAction("Attack");

        daysLeft = totalDays;
        FindUI();
        FindCharacters();
        notificationManager = GameObject.Find("NotificationManager").GetComponent<NotificationManager>();
        diceManager = GameObject.Find("DiceManager").GetComponent<DiceManager>();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        inMainArea = scene.name == "MainArea";
        has_UI = false;
        if (inMainArea || scene.name == "CharacterInteraction")
        {
            FindUI();
            notificationManager = GameObject.Find("NotificationManager").GetComponent<NotificationManager>();
        }
        if (inMainArea)
        {
            currentCharacter = CharacterTypes.None;
            playerState = PlayerState.Idle;
            diceManager = GameObject.Find("DiceManager").GetComponent<DiceManager>();
            FindCharacters();
        }
        if (scene.name == "CharacterInteraction")
        {
            GameObject.Find("DialogueManager").GetComponent<InteractionManager>().SetCharacter(currentCharacter);
            GameObject.Find("CharacterImage").GetComponent<CharacterImage>().SetCharacter(currentCharacter);
        }
        InputActions.FindActionMap("UI").Enable();
        InputActions.FindActionMap("Player").Enable();
    }

    void FindUI()
    {
        has_UI = true;
        t_daysLeftText = GameObject.Find("Days Left").GetComponent<TextMeshProUGUI>();
        t_followerCount = GameObject.Find("Followers").GetComponent<TextMeshProUGUI>();
        t_pillarCount = GameObject.Find("Pillars").GetComponent<TextMeshProUGUI>();
        t_diceCount = GameObject.Find("DiceText").GetComponent<TextMeshProUGUI>();
        t_dayTime = GameObject.Find("Actions").GetComponent<TextMeshProUGUI>();
    }

    void FindCharacters()
    {
        if (GameObject.Find("--- CHARACTERS ---") == null)
        {
            return;
        }
        characters.Clear();
        characters.Add(GameObject.Find("Baker").GetComponent<Character>());
        characters.Add(GameObject.Find("Barkeep").GetComponent<Character>());
        characters.Add(GameObject.Find("Gambler").GetComponent<Character>());
        characters.Add(GameObject.Find("Gossip").GetComponent<Character>());
        characters.Add(GameObject.Find("Priest").GetComponent<Character>());
        characters.Add(GameObject.Find("Urchin").GetComponent<Character>());
        characters.Add(GameObject.Find("WiseWoman").GetComponent<Character>());
    }

    void Update()
    {
        Vector2 mousePosition = pointAction.ReadValue<Vector2>();
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, 0f));

        switch (actionsLeft)
        {
            case 4:
                currentTime = DayTime.Morning;
                break;

            case 3:
                currentTime = DayTime.Noon;
                break;

            case 2:
                currentTime = DayTime.Evening;
                break;

            case 1:
                currentTime = DayTime.Night;
                break;
            
            case 0:
                currentTime = DayTime.NewDay;
                break;

            default:
                Debug.LogError("Cannot have negative actions");
                break;
        }

        if (((currentTime == DayTime.Night && !extraActionPerDay) || (currentTime == DayTime.NewDay)) && playerState == PlayerState.Idle) 
            NewDay();

        if (has_UI)
        {
            t_daysLeftText.text = "Days Left: " + daysLeft;
            t_followerCount.text = "Followers: " + followers;
            t_pillarCount.text = "Pillars: " + pillars;
            t_diceCount.text = "Dice: " + dice;
            
            switch(currentTime)
            {
                case DayTime.Morning:
                    t_dayTime.text = "Time: Morning";
                    break;

                case DayTime.Noon:
                    t_dayTime.text = "Time: Noon";
                    break;

                case DayTime.Evening:
                    t_dayTime.text = "Time: Evening";
                    break;

                case DayTime.Night:
                    t_dayTime.text = "Time: Night";
                    break;

                case DayTime.NewDay:
                    t_dayTime.text = "Time: New Day";
                    break;
            }
        }

        pillars = 0;
        foreach(bool swayed in swayedCharacters)
        {
            if (swayed)
            {
                pillars += 1;
            }
        }

        SetPillarBoosts();

        // --- Main Area Character Interacting ---

        if (!inMainArea)
            return;

        foreach (Character character in characters)
        {
            character.SetNotHighlighted();
            if (Vector2.Distance(worldPosition, character.GetCharacterWorldPosition()) < character.GetCharacterIconRadius())
            {
                if (attackAction.WasReleasedThisFrame())
                {
                    if (!hasSwayedToday || canSwayMultiplePillarsPerDay)
                    {
                        currentCharacter = character.GetCharacterType();
                        SceneManager.LoadScene("CharacterInteraction");
                        InputActions.FindActionMap("UI").Disable();
                        InputActions.FindActionMap("Player").Disable();
                        playerState = PlayerState.Talking;
                        actionsLeft--;
                    }
                    else
                    {
                        notificationManager.DisplayNotification("You have already swayed today.");
                    }
                }
                else if (attackAction.IsPressed())
                {
                    if (!hasSwayedToday || canSwayMultiplePillarsPerDay)
                    {
                        character.SetClicked();
                        Debug.Log("Character is pressed");
                    }
                }
                else
                {
                    if (!hasSwayedToday || canSwayMultiplePillarsPerDay)
                    {
                        Debug.Log("Character is highlighted");
                        character.SetHighlighted();
                    }
                }
            }
            character.SetSwayed(swayedCharacters[(int)character.GetCharacterType()]);
        }
    }

    public void SetSwayed(CharacterTypes characterType)
    {
        swayedCharacters[(int)characterType] = true;
        hasSwayedToday = true;
    }

    public bool IsSwayed(CharacterTypes characterType)
    {
        return swayedCharacters[(int)characterType];
    }

    void SetPillarBoosts()
    {
        doubleFollowersInMorning = swayedCharacters[0];
        canSwayMultiplePillarsPerDay = swayedCharacters[1];
        highRollReward = swayedCharacters[2];
        extraActionPerDay = swayedCharacters[3]; 
        pityRoll = swayedCharacters[4];
        pillarsGive2Dice = swayedCharacters[5]; 
        allowOneReroll = swayedCharacters[6]; 

        if (pillarsGive2Dice)
        {
            dice = startDiceCount + pillars * 2;
        }
        else
        {
            dice = startDiceCount + pillars;
        }
    }

    // --- ACTIONS --- 

    public void ChatWithPasserby()
    {
        actionsLeft -= 1;
        StartCoroutine(EvaluateSkillCheck(25, 40, 2, 4));
    }

    public void CampaignAtTheTavern()
    {
        if (!HasActionsLeft()) {return;}
        if (followers < 10)
        {
            Debug.Log("Not enough followers");
            notificationManager.DisplayNotification("You need 10 followers");
            return;
        }
        actionsLeft -= 1;
        StartCoroutine(EvaluateSkillCheck(35, 60, 4, 7));
    }

    public void CanvassDoorToDoor()
    {
        if (!HasActionsLeft()) {return;}
        if (followers < 30)
        {
            Debug.Log("Not enough followers");
            notificationManager.DisplayNotification("You need 30 followers");
            return;
        }
        actionsLeft -= 1;
        StartCoroutine(EvaluateSkillCheck(70, 90, 10, 15));
    }

    public void GiveARallyingSpeech()
    {
        if (!HasActionsLeft()) {return;}
        if (followers < 50)
        {
            Debug.Log("Not enough followers");
            notificationManager.DisplayNotification("You need 50 followers");
            return;
        }
        actionsLeft -= 1;
        StartCoroutine(EvaluateSkillCheck(80, 120, 20, 30));
    }

    public void LeadAMarchAroundTown()
    {
        if (!HasActionsLeft()) {return;}
        if (followers < 100)
        {
            Debug.Log("Not enough followers");
            notificationManager.DisplayNotification("You need 100 followers");
            return;
        }
        actionsLeft -= 1;
        StartCoroutine(EvaluateSkillCheck(160, 220, 45, 70));
    }

    int[] RollDice(int numDice, int sides=20)
    {
        int[] result = new int[numDice];
        for (int i = 0; i < numDice; i++)
        {
            result[i] = Mathf.FloorToInt(UnityEngine.Random.Range(1, 21));
            if (highRollReward && result[i] > 16) 
                result[i] = 30;
            if (pityRoll && result[i] < 10)
                result[i] = 10;
        }
        return result;
    }

    IEnumerator EvaluateSkillCheck(int SC, int EC, int SC_followers, int EC_followers)
    {
        playerState = PlayerState.RollingDice;
        diceState = DiceState.WaitingOnPlayer;
        Debug.Log("Waiting For Button Press");
        yield return new WaitUntil(() => diceState == DiceState.IsReady);
        Debug.Log("Button Pressed!");

        int addedFollowers = 0;

        int rollSum = diceManager.RollTheDice(dice, highRollReward, pityRoll);

        if (allowOneReroll)
        {
            diceState = DiceState.WaitingOnPlayerTwo;
            yield return new WaitUntil(() => diceState == DiceState.IsReadyTwo || diceState == DiceState.Exit);
            if (diceState == DiceState.IsReadyTwo)
            {
                rollSum = diceManager.RollTheDice(dice, highRollReward, pityRoll);
                
            }
        }

        diceState = DiceState.Exit;
        


        if (rollSum > EC-1)
        {
            addedFollowers += EC_followers;
            notificationManager.DisplayNotification($"You gained {EC_followers} followers!");
        }
        else if (rollSum > SC-1)
        {
            addedFollowers += SC_followers;
            notificationManager.DisplayNotification($"You gained {SC_followers} followers!");
        }
        else
        {
            notificationManager.DisplayNotification("You gained no followers.");
        }

        if (doubleFollowersInMorning && currentTime == DayTime.Morning)
            addedFollowers *= 2;
        followers += addedFollowers;

        yield return new WaitUntil(() => diceState == DiceState.Defualt);
        Debug.Log("Roll Complete");
        playerState = PlayerState.Idle;
    }

    bool HasActionsLeft()
    {
        if ((!extraActionPerDay && actionsLeft < 2) || (extraActionPerDay && actionsLeft < 1))
        {
            notificationManager.DisplayNotification("You don't have enough actions.");
            return false;
        }
        else
        {
            return true;
        }
    }

    void NewDay()
    {
        daysLeft--;
        //currentTime = DayTime.Morning;
        if (daysLeft == 0)
            StartCoroutine(FinalDaySkillCheck());
        hasSwayedToday = false;
        actionsLeft = startActionCount;
        notificationManager.DisplayNotification("New Day!");
        StartCoroutine(NextDayAnim());

    }

    IEnumerator FinalDaySkillCheck()
    {
        DisableAllInteractables();
        playerState = PlayerState.RollingDice;
        diceState = DiceState.WaitingOnPlayer;
        Debug.Log("Waiting For Button Press");
        yield return new WaitUntil(() => diceState == DiceState.IsReady);
        Debug.Log("Button Pressed!");

        int rollSum = diceManager.RollTheDice(dice, highRollReward, pityRoll);

        if (allowOneReroll)
        {
            diceState = DiceState.WaitingOnPlayerTwo;
            yield return new WaitUntil(() => diceState == DiceState.IsReadyTwo || diceState == DiceState.Exit);
            if (diceState == DiceState.IsReadyTwo)
            {
                rollSum = diceManager.RollTheDice(dice, highRollReward, pityRoll);
                
            }
        }

        diceState = DiceState.Exit;

        if (rollSum > 500-followers)
        {
            // Win
            GameObject.Find("EndText").GetComponent<TextMeshProUGUI>().text = "You and your followers have sucessfully taken down the count!";
        }
        else
        {
            GameObject.Find("EndText").GetComponent<TextMeshProUGUI>().text = "The count proceedes to invade the neighboring village. Citizens continue to struggle.";
        }

        yield return new WaitUntil(() => diceState == DiceState.Defualt);
        Debug.Log("Roll Complete");
    }

    IEnumerator NextDayAnim()
    {
        GameObject.Find("NextDay").GetComponent<TextMeshProUGUI>().text = $"{daysLeft} Days Left";
        yield return new WaitForSeconds(1f);
        GameObject.Find("NextDay").GetComponent<TextMeshProUGUI>().text = "";
        currentTime = DayTime.Morning;
    }

    public void SetDiceState(DiceState val)
    {
        diceState = val;
    }

    public DiceState GetDiceState()
    {
        return diceState;
    }

    void DisableAllInteractables()
    {
        foreach (GameObject interactable in interactables)
        {
            interactable.SetActive(false);
        }
    }
}
