using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class FruitGenerator : MonoBehaviour
{
    private List<string> _fruitsNames = new List<string> { "Банан", "Груша", "Яблоко", "Лимон", "Апельсин" };
    public List<Fruit> GetFruitList()
    {
        List<Fruit> listFruits = new List<Fruit>();

        int numberFruits = Random.Range(3, _fruitsNames.Count+1);

        for (int i = 0; i < numberFruits; i++)
        {
            int fruitRandomCount = Random.Range(0, _fruitsNames.Count);

            listFruits.Add(new Fruit(_fruitsNames[fruitRandomCount],0));

            _fruitsNames.RemoveAt(fruitRandomCount);           
          

        }
        for (int i = 0; i < listFruits.Count; i++)
        {
            int fruitRandomValue = Random.Range(0, 100);
            int a = 0;
            for (int j = 0; j < listFruits.Count; j++)
            {
                if(fruitRandomValue != listFruits[j].FruitValue)
                {
                    a++;
                }
            }
            if(a == listFruits.Count)
            {
                listFruits[i].FruitValue = fruitRandomValue;
            }
            else 
            {
                i -= 1;
            }
        }
        

        return listFruits;
    }
}
