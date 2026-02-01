using System.Collections.Generic;
using UnityEngine;

public enum Expression {Happy, HUH, Neutral, What}
public class Maskbird : MonoBehaviour
{
    // Controls an npc's dialogue
    [SerializeField] List<SpriteRenderer> symbolRenderers;
    [SerializeField] Sprite dotsSprite;

    //Expressions
    Expression currentExpression;
    [SerializeField] SpriteRenderer eyesRenderer;
    [SerializeField] Sprite eyesHappy;
    [SerializeField] Sprite eyesHUH;
    [SerializeField] Sprite eyesNeutral;
    [SerializeField] Sprite eyesWhat;
    //ToDo: set sprite's x scale to -1 periodically to flip it?

    List<Symbol> targetPhrase; //The phrase we're looking for from the player- puzzle solution.

    public Expression CurrentExpression
    {
        get { return currentExpression; }
        set
        {
            currentExpression = value;
            switch (currentExpression)
            {
                case Expression.Happy:
                eyesRenderer.sprite = eyesHappy;
                break;

                case Expression.HUH:
                eyesRenderer.sprite = eyesHUH;
                break;

                case Expression.Neutral:
                eyesRenderer.sprite = eyesNeutral;
                break;

                case Expression.What:
                eyesRenderer.sprite = eyesWhat;
                break;

                default:
                eyesRenderer.sprite = eyesNeutral;
                break;
            }
        }
    }

    void Start()
    {
        for(int i = 0; i < symbolRenderers.Count; i++)
        {
            if (i == 0)
                symbolRenderers[i].sprite = dotsSprite;
            else
                symbolRenderers[i].gameObject.SetActive(false);
        }

        CurrentExpression = Expression.Neutral;
    }

    public void SetTargetPhrase(List<Symbol> phrase) { targetPhrase = phrase; }

    public void DisplayTargetPhrase()
    {
        for(int i = 0; i < symbolRenderers.Count; i++)
        {
            symbolRenderers[i].gameObject.SetActive(true);
            symbolRenderers[i].sprite = SymbolManager.Instance.GetSpriteForSymbol(targetPhrase[i]);
        }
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

            if (phrase[i] == null) //If the symbol is still its initial null value, skip it
            {
                response[i].subjectId = -1;
                totalCorrect--;
                continue;
            }

            if (phrase[i].subjectId == targetPhrase[i].subjectId)
            {
                if (phrase[i].specificId == targetPhrase[i].specificId)
                {
                    //right subject, right symbol
                    totalCorrect++;
                    Debug.Log($"{i} is right :)");
                    response[i] = phrase[i];
                }
                else
                {
                    //right subject, wrong symbol
                    response[i].subjectId = phrase[i].subjectId;
                    response[i].specificId = SymbolManager.Instance.GetRandomSymbolForSubject(phrase[i].subjectId, phrase[i].specificId); //Should prevent it giving a matching symbol if it's wrong.
                }
            }
            else
            {
                //wrong everything
                //:(
                //frustration++;
                //return a "junk" character that should stand out to the player as wrong
                totalCorrect--;
                Debug.Log($"slot {i} is WRONG :(");
                response[i].subjectId = -1;
            }
        }

        if (totalCorrect == phrase.Length)
        {
            CurrentExpression = Expression.Happy;
            MaskbirdManager.Instance.CurrentBirdComplete();
        }
        else if (totalCorrect > 0)
        {
            CurrentExpression = Expression.HUH;
        }
        else if (totalCorrect == -phrase.Length)
        {
            CurrentExpression = Expression.What;
        }
        else
        {
            CurrentExpression = Expression.Neutral;
        }

        DisplayResponse(response);
    }

    public void ClearResponse()
    {
        //For when we switch to an unfinished bird
        foreach (SpriteRenderer renderer in symbolRenderers)
        {
            renderer.gameObject.SetActive(false);
        }

        symbolRenderers[0].gameObject.SetActive(true);
        symbolRenderers[0].sprite = dotsSprite;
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
