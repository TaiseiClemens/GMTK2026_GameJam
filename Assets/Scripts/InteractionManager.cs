using System.Collections.Generic;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;
using System.IO;

public class InteractionManager : MonoBehaviour
{
    public enum DialogueState
    {
        Talking,
        WaitToContinue,
        WaitingForResponse,
        Exited
    }
    [SerializeField] private CharacterTypes situationCharacter;

    [SerializeField] private List<Sprite> characterImages;
    [SerializeField] private List<Sprite> characterBackground;

    [SerializeField] private TextMeshProUGUI characterDialogueField;
    [SerializeField] private TextMeshProUGUI playerIndicatorField;
    [SerializeField] private GameObject playerResponse_1;
    [SerializeField] private GameObject playerResponse_2;

    private DialogueData data;

    public InputActionAsset InputActions;

    private InputAction attackAction;

    private TextMeshProUGUI playerResponseField_1;
    private TextMeshProUGUI playerResponseField_2;

    private bool response1_pressed = false;
    private bool response2_pressed = false;

    private SpriteRenderer characterImage;
    private SpriteRenderer characterBackgroundImage;

    private List<Dialogue> currentCharacterDialogue;
    private Dialogue currentDialogue;
    private DialogueState currentState;
    
    private void OnEnable() => InputActions.FindActionMap("Player").Enable();
    private void OnDisable() => InputActions.FindActionMap("Player").Disable();
    private void Awake() => attackAction = InputActions.FindActionMap("Player").FindAction("Attack");

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        data = ParseYamlFile();
        playerResponseField_1 = playerResponse_1.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        playerResponseField_2 = playerResponse_2.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        playerResponse_1.SetActive(false);
        playerResponse_2.SetActive(false);
        playerIndicatorField.text = "";

        if (GameObject.Find("GameManager") == null)
        {
            SetCharacter(CharacterTypes.Baker);
        }
        // Else the Game Manager should be setting the character type.
    }

    // Update is called once per frame
    void Update()
    {
        
        if (currentState == DialogueState.Talking)
        {
            characterDialogueField.text = currentDialogue.Text;
            if (currentDialogue.Replies.Length != 0)
            {
                currentState = DialogueState.WaitingForResponse;
            }
            else
            {
                currentState = DialogueState.WaitToContinue;
            }
        }
        else if (currentState == DialogueState.WaitingForResponse)
        {
            playerResponse_1.SetActive(true);
            playerResponse_2.SetActive(true);
            playerResponseField_1.text = currentDialogue.Replies[0].Text;
            playerResponseField_2.text = currentDialogue.Replies[1].Text;

            if (response1_pressed)
            {
                currentDialogue = GetDialogueFromCharacterDialogueName(currentDialogue.Replies[0].NextDialogue, currentCharacterDialogue);
                currentState = DialogueState.Talking;
                playerResponse_1.SetActive(false);
                playerResponse_2.SetActive(false);
                response1_pressed = false;
                response2_pressed = false;
            }
            if (response2_pressed)
            {
                currentDialogue = GetDialogueFromCharacterDialogueName(currentDialogue.Replies[1].NextDialogue, currentCharacterDialogue);
                currentState = DialogueState.Talking;
                playerResponse_1.SetActive(false);
                playerResponse_2.SetActive(false);
                response1_pressed = false;
                response2_pressed = false;
            }
        }
        else if (currentState == DialogueState.WaitToContinue)
        {
            playerIndicatorField.text = "Press to continue";
            if (attackAction.WasPressedThisFrame())
            {
                if (currentDialogue.NextDialogue == null)
                {
                    currentState = DialogueState.Exited;
                    playerIndicatorField.text = "";
                }
                else
                {
                    currentDialogue = GetDialogueFromCharacterDialogueName(currentDialogue.NextDialogue, currentCharacterDialogue);
                    currentState = DialogueState.Talking;
                    playerIndicatorField.text = "";
                }
            }
            
        }
        else if (currentState == DialogueState.Exited)
        {
            
        }
    }

    public void SetCharacter(CharacterTypes character)
    {
        situationCharacter = character;
        //characterImage.sprite = characterImages[(int)situationCharacter];
        //characterBackgroundImage.sprite = characterBackground[(int)situationCharacter];
        currentCharacterDialogue = GetCharacterDialogue(situationCharacter, data);
        currentDialogue = currentCharacterDialogue[0];
        currentState = DialogueState.Talking;
    }

    List<Dialogue> GetCharacterDialogue(CharacterTypes characterType, DialogueData data)
    {
        switch(characterType)
        {
            case CharacterTypes.Barkeep:
                return data.Interactions["Barkeep"];

            case CharacterTypes.Baker:
                return data.Interactions["Baker"];

            case CharacterTypes.Preist:
                return data.Interactions["Preist"];

            default:
                Debug.LogError("Character not yet added or does not exist.");
                return null;
        }
    }

    Dialogue GetDialogueFromCharacterDialogueName(string dialogueName, List<Dialogue> dialogues)
    {
        foreach (Dialogue dialogue in dialogues)
        {
            if (dialogue.DialogueName == dialogueName)
                return dialogue;
        }
        Debug.LogError($"Dialogue of name {dialogueName} was not found.");
        return null;
    }

    DialogueData ParseYamlFile()
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, "CharacterDialogue.yaml");
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(PascalCaseNamingConvention.Instance)
            .Build();


        return deserializer.Deserialize<DialogueData>(File.ReadAllText(filePath));
    }

    public void OnResponseOnePressed()
    {
        response1_pressed = true;
    }

    public void OnResponseTwoPressed()
    {
        response2_pressed = true;
    }
}
