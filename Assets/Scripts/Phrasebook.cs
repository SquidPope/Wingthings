using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Phrasebook : MonoBehaviour
{
    // Tracks the player's inputs, ideally should have a log of recent interactions
    [SerializeField] List<Image> inputImages;
    [SerializeField] Maskbird birb; //Eventually we'll get the current bird from a manager when there are multiple
    [SerializeField] GameObject seletionSymbol;

    Symbol[] currentPhrase;

    int inputId = 0; //current digit being entered

    void Start()
    {
        currentPhrase = new Symbol[inputImages.Count];
        seletionSymbol.gameObject.transform.position = inputImages[inputId].gameObject.transform.position;
    }

    public void OnSymbolButtonPush(int id)
    {
        //get symbol based on id
        int subjectId = id / 10; //10s digit is subject
        int specificId = id % 10; //1s digit is specific symbol

        currentPhrase[inputId] = new Symbol(subjectId, specificId);

        UpdateDisplay();
    }

    public void OnInputButtonPush(int id)
    {
        //ToDo: highlight the input so the player knows which one they're changing
        inputId = id;
        seletionSymbol.gameObject.transform.position = inputImages[inputId].gameObject.transform.position;
    }

    public void OnAskPush()
    {
        //ToDo: Submit the current phrase to the maskbird so it can respond
        birb.OnPhrase(currentPhrase);
    }

    void UpdateDisplay()
    {
        inputImages[inputId].sprite = SymbolManager.Instance.GetSpriteForSymbol(currentPhrase[inputId]);
    }
}
