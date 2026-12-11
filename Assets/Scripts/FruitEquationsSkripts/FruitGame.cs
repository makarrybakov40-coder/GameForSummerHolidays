using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(FruitGenerator))]

public class FruitGame : MonoBehaviour
{
    private FruitGenerator _fruitGenerator;
    private void Start()
    {
        _fruitGenerator = GetComponent<FruitGenerator>();
         List<Fruit> list = _fruitGenerator.GetFruitList();
        for (int i = 0; i < list.Count; i++)
        {
            Debug.Log(list[i].FruitName);
            Debug.Log(list[i].FruitValue);
        }

    }


}
