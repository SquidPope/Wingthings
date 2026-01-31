using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Phrasebook : MonoBehaviour
{
    // Tracks the player's inputs, ideally should have a log of recent interactions
    [SerializeField] List<Image> inputImages;

    int inputId = 0; //current digit being entered

    Symbol lastPressed;

    void Start()
    {
        lastPressed = new Symbol(0, 0);
    }

    public void OnSymbolButtonPush(int id)
    {
        //get symbol based on id
        lastPressed.subjectId = id / 10; //10s digit is subject
        lastPressed.specificId = id % 10; //1s digit is specific symbol

        UpdateDisplay();
    }

    public void OnAskPush()
    {
        //ToDo: Submit the current phrase to the maskbird so it can respond
        Debug.Log("???");
    }

    void UpdateDisplay()
    {
        inputImages[inputId].sprite = SymbolManager.Instance.GetSpriteForSymbol(lastPressed);

        inputId++;
        if (inputId >= inputImages.Count) //Cycles around- might get tedious if we're trying to change a specific symbol...
            inputId = 0;
    }
}
