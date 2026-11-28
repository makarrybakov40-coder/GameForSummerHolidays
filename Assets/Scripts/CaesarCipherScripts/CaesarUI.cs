using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CaesarUI : MonoBehaviour
{

    [SerializeField] private TMP_Text _taskText;
    [SerializeField] private TMP_Text _resultAnswerText;
    [SerializeField] private TMP_InputField _inputWord;
    [SerializeField] private Button _checkButton;
    public void SetTaskText(string taskText)
    {
        _taskText.text = taskText; 
    }
    public void InspectorCorrectWrong(string result)
    {
        _resultAnswerText.text = result;
    }
    public string GetInputWord() 
    {
        return _inputWord.text;
    }

    public void DisableInput()
    {
        _inputWord.interactable = false;
        _checkButton.interactable = false;
    }

}
