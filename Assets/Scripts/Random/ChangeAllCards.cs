using UnityEngine;
using System.Collections.Generic;
public class ChangeAllCards : MonoBehaviour
{
    [SerializeField] private List<Sprite> _backSprites;
    private List<Sprite> _faceSprites = new List<Sprite>();
    private List<CardView> _cards;
    private bool isCardFace = true;
    void Start()
    {
        for (int i = 0; i < DontDestroy.cards.Count; i++)
        {
           SetSprites(DontDestroy.cards[i]);
        }
    }
    public void ChangeSpritesToFace()
    {
        isCardFace = true;
        for (int i = 0; i < DontDestroy.cards.Count; i++)
        {
            _cards[i].ChangeAllSprite(_faceSprites[i]);
        }
    }
    public void ChangeSpritesToBack()
    {
        isCardFace = false;
        for (int i = 0; i < DontDestroy.cards.Count; i++)
        {
            _cards[i].ChangeAllSprite(_backSprites[i]);
        }
    }
    public void Swap()
    {
        if(isCardFace == false)
        {
            ChangeSpritesToFace();
            ChangeBool();
        }
        else
        {
            ChangeSpritesToBack();
            ChangeBool();
        }
    }
    public void ChangeBool()
    {
        for(int i = 0; i < DontDestroy.cards.Count; i++)
        {
            _cards[i].ChangeIsFace(isCardFace);
        }
    }
    public void GetListOfCardViews(List<CardView> cards)
    {
        _cards = cards;
    }

    private void SetSprites(CardData cardData)
    {
        _faceSprites.Add(cardData.PlayerSprites);
    }
}
