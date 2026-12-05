using UnityEngine;
using System.Collections.Generic;

public class ParentCardGenerator : MonoBehaviour
{
    [SerializeField] private CardView _cardView;
    public void Generate(List<Vector3> cardSpawn, List<CardView> cardView)
    {
        Camera cam = Camera.main;
        Vector3 worldPosition = Camera.main.transform.position;
        Vector3 centerPos = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);
        Vector3 plusPos = new Vector3(cam.orthographicSize * 2 * cam.aspect / DontDestroy.cards.Count, 0f , 0f);
        Vector3 tempworldPos = Camera.main.ScreenToWorldPoint(centerPos);

        Vector3 worldPos = new Vector3(tempworldPos.x, tempworldPos.y, 0f);
        for (int i = 1; i <= Mathf.FloorToInt(DontDestroy.cards.Count/2); i++)
        {
            if (DontDestroy.cards.Count % 2 != 0 && i == 1)
            {
                cardSpawn.Add(worldPos);
            }
            cardSpawn.Add(worldPos + plusPos * i);
            cardSpawn.Add(worldPos + plusPos * -i);
        }
              
        for (int i = 0; i < DontDestroy.cards.Count; i++)
        {
            AddCardView(i, cardSpawn[i], cardView);
        }
    }
    private void AddCardView(int ID, Vector3 cardSpawn, List<CardView> cardView)
    {
        var view = Instantiate(_cardView, cardSpawn, Quaternion.identity);
        Debug.Log(view);
        view.SetCardData(DontDestroy.cards[ID]);
        cardView.Add(view);
        
    }
}
