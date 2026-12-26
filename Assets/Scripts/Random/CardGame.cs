using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class CardGame : MonoBehaviour
{
    [SerializeField] private ParentCardGenerator cardGen;
    [SerializeField] private ChangeAllCards changeAll;
    [SerializeField] private MixCards mixxer;
    private List<Vector3> _cardSpawn = new List<Vector3>();
    private List<CardView> _cards = new List<CardView>();
    SaveLoader saveLoader = new SaveLoader();
    private void Awake()
    {

        saveLoader.Load();
        Debug.Log(DontDestroy.lastPlayerID);
        DontDestroy.lastActiveScene = SceneManager.GetActiveScene().buildIndex;
        cardGen.Generate(_cardSpawn, _cards);
        changeAll.GetListOfCardViews(_cards);
        mixxer.GetListOfCardViews(_cards);
        changeAll.GetMixxer(mixxer);
    }

}
