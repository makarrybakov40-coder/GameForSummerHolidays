using UnityEngine;
using System.Collections.Generic;
using System.Threading.Tasks;
public class ChangeAllCards : MonoBehaviour
{
    [SerializeField] private List<Sprite> _backSprites;
    private List<Sprite> _faceSprites = new List<Sprite>();
    private List<CardView> _cards;
    private bool isCardFace = true;
    private MixCards mix;
    public bool isFace { get { return isCardFace; } }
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
    public async void Swap()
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
            for(int i = 0; i < 20; i++)
            {
                mix.Mix2Cards();
                await Task.Delay(2000);
            }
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
    public void GetMixxer(MixCards mixxer)
    {
        mix = mixxer;
    }

    private void SetSprites(CardData cardData)
    {
        _faceSprites.Add(cardData.PlayerSprites);
    }
}
