using System.Collections.Generic;
using UnityEngine;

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

        targetPhrase = SymbolManager.Instance.GeneratePhrase(5); //ToDo: Start with 3 symbols then move to 5?
    }

    public void OnPhrase(Symbol[] phrase)
    {
        //For now, display the recieved phrase- testing
        Symbol[] response = new Symbol[phrase.Length];

        int totalCorrect = 0;
        for (int i = 0; i < phrase.Length; i++)
        {
            Debug.Log($"checking slot {i}");

            response[i] = new Symbol(0, 0);
            if (phrase[i] == targetPhrase[i])
            {
                //Player put the right symbol in, repeat it back
                totalCorrect++;
                response[i] = phrase[i];
            }
            else if (phrase[i].subjectId == targetPhrase[i].subjectId)
            {
                //get something else in the subject and repeat that back (could be the target symbol, should never be what the player put in)
                response[i].subjectId = phrase[i].subjectId;
                response[i].specificId = SymbolManager.Instance.GetRandomSymbolForSubject(phrase[i].subjectId, phrase[i].specificId); //Should prevent it giving a matching symbol if it's wrong.
            }
            else
            {
                //:(
                //frustration++;
                //return a "junk" character that should stand out to the player as wrong
                Debug.Log($"slot {i} is WRONG :(");
                response[i].subjectId = -1; //ToDo: make sure this doesn't break everything lol
            }
        }

        DisplayResponse(response);

        //ToDo: expressions for extra feedback
        //if everything matches, :)
        //count how much matches, if it's less than last time :(
        //else :|
    }

    void DisplayResponse(Symbol[] response)
    {
        for (int i = 0; i < response.Length; i++)
        {
            if (i >= symbolRenderers.Count)
            {
                Debug.LogError("Not enough symbols for the response!");
                break;
            }

            symbolRenderers[i].gameObject.SetActive(true);

            if (response[i].subjectId == -1)
                symbolRenderers[i].sprite = SymbolManager.Instance.GetConfusion();
            else
                symbolRenderers[i].sprite = SymbolManager.Instance.GetSpriteForSymbol(response[i]);
        }
    }
}
