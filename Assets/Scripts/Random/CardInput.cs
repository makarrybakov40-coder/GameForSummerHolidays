using UnityEngine;

public class CardInput : MonoBehaviour
{
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            MouseCLickAction();
        }
    }

    private void MouseCLickAction()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction);

        if (hit.collider == null)
        {
            return;
        }
        if (hit.collider.TryGetComponent(out ChangeAllCards ChangeAllCards)) 
        {
            ChangeAllCards.Swap();
        }
        if (hit.collider.TryGetComponent(out CardView change))
        {
            change.Flip();
            change.IsWinner();
        }


    }
}
