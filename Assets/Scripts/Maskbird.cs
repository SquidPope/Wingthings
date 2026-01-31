using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Maskbird : MonoBehaviour
{
    // Controls an npc's dialogue
    [SerializeField] List<SpriteRenderer> symbolRenderers;
    [SerializeField] Sprite dotsSprite;

    List<Symbol> targetPhrase; //The phrase we're looking for from the player- puzzle solution.

    void Start()
    {
        for(int i = 0; i < symbolRenderers.Count; i++)
        {
            if (i == 0)
                symbolRenderers[i].sprite = dotsSprite;
            else
                symbolRenderers[i].gameObject.SetActive(false);
        }

        targetPhrase = SymbolManager.Instance.GeneratePhrase(3); //ToDo: second target phrase that is this but with two new symbols
    }

    public void OnPhrase(Symbol[] phrase)
    {
        //For now, display the recieved phrase- testing

        for(int i = 0; i < symbolRenderers.Count; i++)
        {
            symbolRenderers[i].gameObject.SetActive(true);

            if (i < phrase.Length)
                symbolRenderers[i].sprite = SymbolManager.Instance.GetSpriteForSymbol(phrase[i]);
            else
                symbolRenderers[i].gameObject.SetActive(false);
        }
    }
}
