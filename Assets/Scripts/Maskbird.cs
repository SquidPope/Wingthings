using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Maskbird : MonoBehaviour
{
    // Controls an npc's dialogue
    [SerializeField] List<SpriteRenderer> symbolRenderers;
    [SerializeField] Sprite dotsSprite;

    List<Symbol> targetPhrase; //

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

    void OnPhrase(List<Symbol> phrase) //ToDo: should be a listener hooked into the phrasebook- will take an argument that is the phrase being presented (List<Symbol>)
    {
        //For now, display the target phrase - checking symbol display

        for(int i = 0; i < symbolRenderers.Count; i++)
        {
            symbolRenderers[i].gameObject.SetActive(true);

            if (i < phrase.Count)
                symbolRenderers[i].sprite = SymbolManager.Instance.GetSpriteForSymbol(phrase[i]);
            else
                symbolRenderers[i].gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (InputSystem.actions.FindAction("Attack").ReadValue<float>() != 0f)
        {
            OnPhrase(targetPhrase);
        }
    }
}
