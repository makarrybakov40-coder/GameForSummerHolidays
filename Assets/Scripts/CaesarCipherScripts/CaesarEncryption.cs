using System;
using UnityEngine;

public class CaesarEncryption : MonoBehaviour
{
    private string _alphabet = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
    public string WordEncryption( string ChosenWord, int Shift)
    {
        string _caesarWord = "";
        for (int i = 0; i < ChosenWord.Length; i++)
        {
            for (int j = 0; j < _alphabet.Length; j++)
            {
                if (ChosenWord[i] == _alphabet[j])
                {
                    if (j + Shift >= 0 && j + Shift < _alphabet.Length)
                    {
                        _caesarWord += _alphabet[j + Shift];
                    }
                    else if (j + Shift < 0)
                    {
                        _caesarWord += _alphabet[j + Shift + _alphabet.Length];
                    }
                    else if (j + Shift > _alphabet.Length-1)
                    {
                        _caesarWord += _alphabet[j + Shift - _alphabet.Length];
                    }
                }
            }
        }
        return _caesarWord;
    }
}
