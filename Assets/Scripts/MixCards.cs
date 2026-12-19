using DG.Tweening;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System.Security.Cryptography;
using System.Threading.Tasks;

public class MixCards : MonoBehaviour
{
    private List<CardView> _cards;
    private int dice1;
    private int dice2;
    [Header("Настройки движения")]
    [SerializeField] private float duration = 1.5f;
    [SerializeField] private PathType pathType = PathType.Linear; // CatmullRom = плавная дуга, Linear = ломаная линия
    public async void Mix2Cards()
    {
        dice1 = Random.Range(0, _cards.Count);
        dice2 = Random.Range(0, _cards.Count);
        for (int i = 0; dice1 == dice2; i++)
        {
            dice2 = Random.Range(0, _cards.Count);
        }
        float X = (_cards[dice2].transform.position.x + _cards[dice1].transform.position.x)/2;
        //Debug.Log(X);
        //Debug.Log("-");
        //Debug.Log(_cards[dice2].transform.position.x);
        //Debug.Log(_cards[dice1].transform.position.x);
        //Debug.Log("-");
        Vector3 ObjA = new Vector3(X, 4, 0);
        Vector3 ObjB = new Vector3(X, -4, 0);

        Vector3[] pathA = new Vector3[] { ObjA, _cards[dice2].transform.position };
        Vector3[] pathB = new Vector3[] { ObjB, _cards[dice1].transform.position };
        Tween first = _cards[dice1].transform.DOPath(pathA, duration, pathType)
            .SetEase(Ease.InOutQuad);

        Tween second = _cards[dice2].transform.DOPath(pathB, duration, pathType)
            .SetEase(Ease.InOutQuad);
        await Task.WhenAll(first.AsyncWaitForCompletion(), second.AsyncWaitForCompletion());


    }
    public void GetListOfCardViews(List<CardView> cards)
    {
        _cards = cards;
    }
}
