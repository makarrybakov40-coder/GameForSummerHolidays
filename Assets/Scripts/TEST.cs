using UnityEngine;
using DG.Tweening; // Обязательно подключаем DOTween

public class SwapWithWaypoints : MonoBehaviour
{
    [Header("Точки старта и финиша")]
    public Transform pointA;
    public Transform pointB;

    [Header("Обязательные промежуточные точки")]
    public Transform waypointForA; // Через эту точку пойдёт объект из A в B
    public Transform waypointForB; // Через эту точку пойдёт объект из B в A

    [Header("Настройки движения")]
    public float duration = 2f;
    public PathType pathType = PathType.CatmullRom; // CatmullRom = плавная дуга, Linear = ломаная линия

    private GameObject objA;
    private GameObject objB;

    private void Start()
    {
        SpawnAndSwap();
    }

    public void SpawnAndSwap()
    {

        // 2. Составляем маршруты (массивы точек)
        Vector3[] pathA = new Vector3[] { waypointForA.position, pointB.position };
        Vector3[] pathB = new Vector3[] { waypointForB.position, pointA.position };

        // 3. Запускаем движение по путям
        // SetEase(Ease.InOutQuad) делает старт и торможение плавными
        objA.transform.DOPath(pathA, duration, pathType)
            .SetEase(Ease.InOutQuad);

        objB.transform.DOPath(pathB, duration, pathType)
            .SetEase(Ease.InOutQuad)
            .OnComplete(OnSwapFinished); // Вызовется, когда движение завершится
    }

    private void OnSwapFinished()
    {
        Debug.Log("Объекты поменялись местами!");
        // Здесь можно удалить объекты, запустить обмен заново или выполнить другую логику
    }
}
