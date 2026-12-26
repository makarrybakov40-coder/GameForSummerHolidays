using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardView : MonoBehaviour
{
    [SerializeField] private Sprite _playerBack;
    [SerializeField] private SpriteRenderer _playerFaceRender;
    private Sprite _playerFace;
    private int _playerID;
    private bool isCardFace;
    private bool isWinner = false;
    private void ChangeToFace()
    {
        isCardFace = true;
        _playerFaceRender.sprite = _playerFace;
    }
    private void ChangeToBack()
    {
        isCardFace = false;
        _playerFaceRender.sprite = _playerBack;
    }
    public void Flip()
    {
        if (isCardFace == false)
        {
            ChangeToFace();
        }
        else
        {
            ChangeToBack();
        }
    }
    public void ChangeIsFace(bool isface)
    {
        isCardFace = isface;
    }

    public void ChangeAllSprite(Sprite sprite)
    {
        _playerFaceRender.sprite = sprite;
    }
    public void SetCardData(CardData cardData)
    {
        _playerFace = cardData.PlayerSprites;
        _playerID = cardData.PlayerID;
        ChangeToFace();
    }
    public void IsWinner()
    {
        if (_playerID == DontDestroy.lastPlayerID)
        {
            isWinner = true;
            DontDestroy.isWinnerCard = isWinner;
        }
        else
        {
            isWinner = false;
            DontDestroy.isWinnerCard = isWinner;
        }
    }

}
