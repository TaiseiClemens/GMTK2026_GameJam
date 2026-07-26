using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class ActionManager : MonoBehaviour
{
    [SerializeField] private GameObject rollButton;
    [SerializeField] private GameObject noButton;
    [SerializeField] private GameObject chatWithPasserby;
    [SerializeField] private GameObject campaignAtTheTavern;
    [SerializeField] private GameObject canvassDoorToDoor;
    [SerializeField] private GameObject giveARallyingSpeech;
    [SerializeField] private GameObject leadAMarchAroundTown;

    [SerializeField] private GameObject clickToContinueText;
    [SerializeField] private GameObject rollAgainText;
    [SerializeField] private GameObject Row1;
    [SerializeField] private GameObject Row2;
    [SerializeField] private GameObject Row3;
    [SerializeField] private GameObject Row4;
    [SerializeField] private GameObject Row5;
    [SerializeField] private GameObject total;
    private GameManager gameManager;
    public InputActionAsset InputActions;

    private InputAction attackAction;

    private void OnEnable()
    {
        InputActions.FindActionMap("Player").Enable();
    }

    private void OnDisable()
    {
        InputActions.FindActionMap("Player").Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        attackAction = InputActions.FindActionMap("Player").FindAction("Attack");
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        clickToContinueText.SetActive(false);
        rollAgainText.SetActive(false);
        EnableButtons();
    }

    void Update()
    {
        DiceState diceState = gameManager.GetDiceState();
        if (diceState == DiceState.WaitingOnPlayer)
        {
            clickToContinueText.SetActive(false);
            rollButton.SetActive(true);
            noButton.SetActive(false);
            total.SetActive(true);
        }
        else if (diceState == DiceState.Exit)
        {
            clickToContinueText.SetActive(true);
            rollButton.SetActive(false);
            rollAgainText.SetActive(false);
            noButton.SetActive(false);
            total.SetActive(true);
            if (attackAction.WasPressedThisFrame())
            {
                EnableButtons();
                gameManager.SetDiceState(DiceState.Defualt);
            }
        }
        else if (diceState == DiceState.WaitingOnPlayerTwo)
        {
            rollButton.SetActive(true);
            noButton.SetActive(true);
            rollAgainText.SetActive(true);
            total.SetActive(true);
        }
        else if (diceState == DiceState.Defualt)
        {
            clickToContinueText.SetActive(false);
            rollButton.SetActive(false);
            noButton.SetActive(false);
            rollAgainText.SetActive(false);
            total.SetActive(false);

            
            EnableButtons();
        }
        
        if (gameManager.GetPlayerState() == GameManager.PlayerState.RollingDice)
        {
            DisableButtons();
        }
    }


    public void ChatWithPasserby()
    {
        DisableButtons();
        gameManager.ChatWithPasserby();
    }

    public void CampaignAtTheTavern()
    {
        DisableButtons();
        gameManager.CampaignAtTheTavern();
    }

    public void CanvassDoorToDoor()
    {
        DisableButtons();
        gameManager.CanvassDoorToDoor();
    }

    public void GiveARallyingSpeech()
    {
        DisableButtons();
        gameManager.GiveARallyingSpeech();
    }

    public void LeadAMarchAroundTown()
    {
        DisableButtons();
        gameManager.LeadAMarchAroundTown();
    }

    void DisableButtons()
    {
        Row1.SetActive(true);
        Row2.SetActive(true);
        Row3.SetActive(true);
        Row4.SetActive(true);
        Row5.SetActive(true);

        chatWithPasserby.SetActive(false);
        campaignAtTheTavern.SetActive(false);
        canvassDoorToDoor.SetActive(false);
        giveARallyingSpeech.SetActive(false);
        leadAMarchAroundTown.SetActive(false);
    }

    void EnableButtons()
    {
        Row1.SetActive(false);
        Row2.SetActive(false);
        Row3.SetActive(false);
        Row4.SetActive(false);
        Row5.SetActive(false);


        chatWithPasserby.SetActive(true);
        campaignAtTheTavern.SetActive(true);
        canvassDoorToDoor.SetActive(true);
        giveARallyingSpeech.SetActive(true);
        leadAMarchAroundTown.SetActive(true);
    }

    public void SetReadyToRoll()
    {
        if (gameManager.GetDiceState() == DiceState.WaitingOnPlayer)
            gameManager.SetDiceState(DiceState.IsReady);
        else if (gameManager.GetDiceState() == DiceState.WaitingOnPlayerTwo)
            gameManager.SetDiceState(DiceState.IsReadyTwo);
    }

    public void SetDiceStatusExit() // If No is pressed on second time
    {
        gameManager.SetDiceState(DiceState.Exit);
    }

}
