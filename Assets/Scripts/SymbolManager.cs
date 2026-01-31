using System.Collections.Generic;
using UnityEngine;

public class Symbol
{
    public int subjectId;
    public int specificId;

    public Symbol(int subject, int specific)
    {
        subjectId = subject;
        specificId = specific;
    }
}

public class SymbolManager : MonoBehaviour
{
    // Keeps track of symbols- identified by a subject id and specific id, can retrieve the correct sprite for a given symbol
    [SerializeField] List<Sprite> abstractSprites;
    [SerializeField] List<Sprite> geometricSprites;
    [SerializeField] List<Sprite> natureSprites;
    [SerializeField] List<Sprite> weatherSprites;

    [SerializeField] List<Sprite> generalSprites; //These don't count as puzzle symbols, they're mostly just ? and ...



    static SymbolManager instance;
    public static SymbolManager Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject go = GameObject.FindGameObjectWithTag("SymbolManager");
                instance = go.GetComponent<SymbolManager>();
            }

            return instance;
        }
    }

    public List<Sprite> GetSubject(int subjectId)
    {
        List<Sprite> subject;
        switch (subjectId)
        {
            case 0:
            subject = abstractSprites;
            break;

            case 1:
            subject = geometricSprites;
            break;

            case 2:
            subject = natureSprites;
            break;

            case 3:
            subject = weatherSprites;
            break;

            default:
            subject = abstractSprites;
            break;
        }

        return subject;
    }

    public Sprite GetSpriteForSymbol(Symbol symbol) { return GetSubject(symbol.subjectId)[symbol.specificId]; }

    public List<Symbol> GeneratePhrase(int length) //ToDo: ensure the phrase is never all the same symbol? prevent duplicates altogether?
    {
        List<Symbol> phrase = new List<Symbol>();
        for(int i = 0; i < length; i++)
        {
            int subject = Random.Range(0, 4); //ToDo: unhardcode
            int specific = Random.Range(0, GetSubject(subject).Count);
            phrase.Add(new Symbol(subject, specific));
        }

        return phrase;
    }
}
