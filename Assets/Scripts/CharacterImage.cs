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


    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip bakerTheme;
    [SerializeField] private AudioClip barkeepTheme;
    [SerializeField] private AudioClip gamblerTheme;
    [SerializeField] private AudioClip gossipTheme;
    [SerializeField] private AudioClip preistTheme;
    [SerializeField] private AudioClip urchinTheme;
    [SerializeField] private AudioClip wiseWomanTheme;

    

    public void SetCharacter(CharacterTypes characters)
    {
        Debug.Log("SetCharacter called");
        audioSource.loop = true;
        switch(characters)
        {
            case CharacterTypes.Baker:
                characterImage.sprite = bakerSprite;
                audioSource.clip = bakerTheme;
                break;
            
            case CharacterTypes.Barkeep:
                characterImage.sprite = barkeepSprite;
                audioSource.clip = barkeepTheme;
                break;

            case CharacterTypes.Gambler:
                characterImage.sprite = gamblerSprite;
                audioSource.clip = gamblerTheme;
                break;

            case CharacterTypes.Gossip:
                characterImage.sprite = gossipSprite;
                audioSource.clip = gossipTheme;
                break;

            case CharacterTypes.Priest:
                characterImage.sprite = preistSprite;
                audioSource.clip = preistTheme;
                break;

            case CharacterTypes.Urchin:
                characterImage.sprite = urchinSprite;
                audioSource.clip = urchinTheme;
                break;

            case CharacterTypes.WiseWoman:
                characterImage.sprite = wiseWomanSprite;
                audioSource.clip = wiseWomanTheme;
                break;

            default:
                Debug.LogError("Invalid character type has been passed!");
                break;
        }
        if (!audioSource.isPlaying)
            audioSource.Play();
    }
}
