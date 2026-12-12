using DG.Tweening;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System.Security.Cryptography;

public class MixCards : MonoBehaviour
{
    private List<CardView> _cards;
    int dice1;
    int dice2;
    [Header("Настройки движения")]
    public float duration = 2f;
    public PathType pathType = PathType.CatmullRom; // CatmullRom = плавная дуга, Linear = ломаная линия
    public Transform waypointForA;
    public Transform waypointForB;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dice1 = Random.Range(0, _cards.Count);
        dice2 = Random.Range(0, _cards.Count);
        for (int i = 0; dice1 == dice2; i++)
        {
            dice2 = Random.Range(0, _cards.Count);
            Debug.Log(dice1);
            Debug.Log(dice2);
        }

        Vector3[] pathA = new Vector3[] { waypointForA.position, _cards[dice2].transform.position };
        Vector3[] pathB = new Vector3[] { waypointForB.position, _cards[dice1].transform.position };
        _cards[dice1].transform.DOPath(pathA, duration, pathType)
            .SetEase(Ease.InOutQuad);

        _cards[dice2].transform.DOPath(pathB, duration, pathType)
            .SetEase(Ease.InOutQuad);
        DG.Tweening.Sequence mySequence = DOTween.Sequence();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void GetListOfCardViews(List<CardView> cards)
    {
        _cards = cards;
    }
}
