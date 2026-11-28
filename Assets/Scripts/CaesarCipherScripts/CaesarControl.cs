using UnityEngine;
using TMPro;
using System.Net.Sockets;

[RequireComponent(typeof(CaesarEncryption))]
[RequireComponent(typeof(CaesarUI))]

public class CaesarControl : MonoBehaviour
{
    private CaesarEncryption _caesarEncryption;
    private CaesarUI _caesarUI;
    public int Shift = 0;
    public int MaxAttempts = 1;
    public string ChosenWord;
    private int _numberAttempts = 0;
    private string TaskText;
    private string _caesarWord = "";
    private string _resultAnswer;
    private void Awake()
    {
        _caesarEncryption = GetComponent<CaesarEncryption>();
        _caesarUI = GetComponent<CaesarUI>();
        _caesarWord = _caesarEncryption.WordEncryption(ChosenWord, Shift);
        if (Shift < 0)
        {
            TaskText = "Используется шифр Цезаря со сдвигом " + Shift + " (каждая буква заменена на ту, что находится за " + -Shift + " до нее в алфавите). Какое было исходное слово? Ваше зашифрованное слово: ";
        }
        else
        {
            TaskText = "Используется шифр Цезаря со сдвигом " + Shift + " (каждая буква заменена на ту, что идет через " + Shift + " после нее в алфавите). Какое было исходное слово? Ваше зашифрованное слово: ";
        }
        UpdateUI();
    }

    public void UpdateUI() 
    {
        _caesarUI.SetTaskText(TaskText + _caesarWord);
    }
    public void OnInputEndEdit()
    {
        _numberAttempts++;
        if (ChosenWord == _caesarUI.GetInputWord())
        {
            _resultAnswer = "Все верно.";
            _caesarUI.DisableInput();
        }
        else
        {
            if(MaxAttempts > _numberAttempts)
            {
                _resultAnswer = "Ошибка, неверно. Попыток осталось: " + (MaxAttempts - _numberAttempts);
            }
            else if (MaxAttempts == _numberAttempts)
            {
                _resultAnswer = "Ошибка, неверно. Попытки закончились.";
                _caesarUI.DisableInput();
            }
        }
        _caesarUI.InspectorCorrectWrong(_resultAnswer);
    }



}

