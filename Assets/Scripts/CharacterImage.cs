using System.Collections.Generic;
using UnityEngine;

public class CharacterImage : MonoBehaviour
{
    [SerializeField] private SpriteRenderer characterImage;
    [SerializeField] private Sprite bakerSprite;
    [SerializeField] private Sprite barkeepSprite;
    [SerializeField] private Sprite gamblerSprite;
    [SerializeField] private Sprite gossipSprite;
    [SerializeField] private Sprite preistSprite;
    [SerializeField] private Sprite urchinSprite;
    [SerializeField] private Sprite wiseWomanSprite;


    public void SetCharacter(CharacterTypes characters)
    {
        switch(characters)
        {
            case CharacterTypes.Baker:
                characterImage.sprite = bakerSprite;
                break;
            
            case CharacterTypes.Barkeep:
                characterImage.sprite = barkeepSprite;
                break;

            case CharacterTypes.Gambler:
                characterImage.sprite = gamblerSprite;
                break;

            case CharacterTypes.Gossip:
                characterImage.sprite = gossipSprite;
                break;

            case CharacterTypes.Priest:
                characterImage.sprite = preistSprite;
                break;

            case CharacterTypes.Urchin:
                characterImage.sprite = urchinSprite;
                break;

            case CharacterTypes.WiseWoman:
                characterImage.sprite = wiseWomanSprite;
                break;

            default:
                Debug.LogError("Invalid character type has been passed!");
                break;
        }
    }
}
