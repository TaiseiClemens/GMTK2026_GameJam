using System.Collections.Generic;
using System.Collections;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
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
    [SerializeField] private TextMeshProUGUI swayedIndicatorField;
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

    private string yamlText;
    private bool hasDialogue = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        attackAction = InputActions.FindActionMap("Player").FindAction("Attack");
        StartCoroutine(LoadYaml());
        

    }

    IEnumerator LoadYaml()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "CharacterDialogue.yaml");

#if UNITY_WEBGL && !UNITY_EDITOR
        using (UnityWebRequest req = UnityWebRequest.Get(path))
        {
            yield return req.SendWebRequest();
            if (req.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"Failed to load YAML: {req.error}");
                yield break;
            }
            yamlText = req.downloadHandler.text;
        }
#else
        yamlText = File.ReadAllText(path);
        yield return null;
#endif

        data = ParseYamlFile(yamlText);
    }


    void Start()
    {
        playerResponseField_1 = playerResponse_1.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        playerResponseField_2 = playerResponse_2.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        playerResponse_1.SetActive(false);
        playerResponse_2.SetActive(false);
        swayedIndicatorField.text = "";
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
        if (!hasDialogue)
        {
            SetCharacter(situationCharacter);
            return;
        }
        if (currentState == DialogueState.Talking)
        {
            if (currentDialogue.Text != "")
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
            Debug.Log("Conversation Ended");
            characterDialogueField.text = "";
            if (currentDialogue.Swayed)
            {
                GameObject.Find("GameManager").GetComponent<GameManager>().SetSwayed(situationCharacter);
                swayedIndicatorField.text = "Swayed!";
            }
        }
    }

    public void SetCharacter(CharacterTypes character)
    {

        situationCharacter = character;
        //characterImage.sprite = characterImages[(int)situationCharacter];
        //characterBackgroundImage.sprite = characterBackground[(int)situationCharacter];
        currentCharacterDialogue = GetCharacterDialogue(situationCharacter, data);
        hasDialogue = true;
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

            case CharacterTypes.Priest:
                return data.Interactions["Priest"];

            case CharacterTypes.Gambler:
                return data.Interactions["Gambler"];

            case CharacterTypes.Gossip:
                return data.Interactions["Gossip"];

            case CharacterTypes.Urchin:
                return data.Interactions["Urchin"];

            case CharacterTypes.WiseWoman:
                return data.Interactions["WiseWoman"];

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

    DialogueData ParseYamlFile(string content)
    {
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(PascalCaseNamingConvention.Instance)
            .Build();

        return deserializer.Deserialize<DialogueData>(content);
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
