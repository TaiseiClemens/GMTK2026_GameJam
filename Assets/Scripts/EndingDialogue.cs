using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class EndingDialogue : MonoBehaviour
{
    [SerializeField] private GameObject endTextObject;
    [SerializeField] private TextMeshProUGUI endText;

    public InputActionAsset InputActions;

    private InputAction attackAction;

    private bool endingStarted;
    private bool isGoodEnding;
    private int currentTextIndex = 1;

    private string text1 = "Toward the front gate of the castle, we marched, with the sun setting at our backs. As we neared the entrance to the count’s domain, the tension rose with each step. It was like the very gates of the castle steeled themselves on our approach. But the rest of the town held quiet. The shingles on each roof stuck closely to their tack and the water burbling in the fountain flowed perfectly, without a ripple. Everything laid carefully, so as not to tip the townsfolk’ hand.";

    private string text2 = "I looked at the people gathered with me, some I had got to know at the tavern or at the church, but most I had never even met. It seemed something had filled their bodies with the spirit to be here tonight. Assembled here in spite of one man and in pursuit of one end. K’thunk The battering ram we scavenged from the soldiers' training grounds landed in position, in spitting distance of the oaken doors standing in our way.";

    private string text3 = "One last look back towards the town. It was dark, no lamplights down the streets and no one waltzing about at this hour. All that could be seen was the glint of a lit hearth through each home's window. A beacon of sorts, signaling to those of us gathered that we did, in fact, have something to fight for.";

    private string text4 = "SLAM!, went the battering ram on the impenetrable doors.";

    private string text5 = "SLAM! … ";

    private string text6 = "SLAM!- CRACKLE! BUCKLE! CRASH!, and we were in.";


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
        endingStarted = false;
        isGoodEnding = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (!endingStarted)
            return;

        endTextObject.SetActive(true);

        if (isGoodEnding)
        {
            switch(currentTextIndex)
            {
                case 1:
                    endText.text = text1;
                    break;

                case 2:
                    endText.text = text2;
                    break;

                case 3:
                    endText.text = text3;
                    break;

                case 4:
                    endText.text = text4;
                    break;

                case 5:
                    endText.text = text5;
                    break;

                case 6:
                    endText.text = text6;
                    break;
            }

            if (attackAction.WasPressedThisFrame())
            {
                currentTextIndex += 1;
            }
            if (currentTextIndex > 6)
            {
                SceneManager.LoadScene("MainMenu");
            }
        }
        else
        {
            endText.text = "There are plenty of stories about failure yet this is not one of them.";
            if (attackAction.WasPressedThisFrame())
            {
                SceneManager.LoadScene("MainMenu");
            }
        }
    }

    public void StartEnding(bool goodEnding)
    {
        isGoodEnding = goodEnding;
        endingStarted = true;
    }

}
