using UnityEngine;
using UnityEngine.UI;

public class Character : MonoBehaviour
{
    [SerializeField] private Sprite characterSprite;
    [SerializeField] private Sprite characterSilhouetteSprite;
    [SerializeField] private CharacterTypes character;
    [SerializeField] private float characterIconRadius = 0.5f;
    [SerializeField] private float characterHighlightScale = 1.3f;
    [SerializeField] private float characterClickScale = 1.5f;
    private SpriteRenderer characterImage;
    private bool isSwayed;

    private Vector3 originalScale;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterImage = GetComponent<SpriteRenderer>();
        characterImage.sprite = characterSilhouetteSprite;
        originalScale = transform.localScale;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool GetSwayed()
    {
        return isSwayed;
    }

    public void SetSwayed(bool swayed)
    {
        isSwayed = swayed;
        if (isSwayed)
        {
            characterImage.sprite = characterSprite;
        }
        else
        {
            characterImage.sprite = characterSilhouetteSprite;
        }
    }

    public Vector3 GetCharacterWorldPosition()
    {
        return transform.position;
    }

    public float GetCharacterIconRadius()
    {
        return characterIconRadius;
    }

    public void SetHighlighted()
    {
        transform.localScale = originalScale * characterHighlightScale;
    }

    public void SetNotHighlighted()
    {
        transform.localScale = originalScale;
    }

    public void SetClicked()
    {
        transform.localScale = originalScale * characterClickScale;
    }

    public CharacterTypes GetCharacterType()
    {
        return character;
    }
}
