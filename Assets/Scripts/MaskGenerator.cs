using System.Collections.Generic;
using UnityEngine;

public class Mask
{
    public int overId;
    public int underId;
    public int edgeId;
    public int beakId;
}

public class MaskGenerator : MonoBehaviour
{
    // Generates and displays a mask
    [SerializeField] List<Sprite> beakSprites;
    [SerializeField] List<Sprite> edgeSprites;
    [SerializeField] List<Sprite> overSprites;
    [SerializeField] List<Sprite> underSprites;

    [SerializeField] SpriteRenderer beakRenderer;
    [SerializeField] SpriteRenderer edgeRenderer;
    [SerializeField] SpriteRenderer overRenderer;
    [SerializeField] SpriteRenderer underRenderer;
    
    //ToDo: we want to make sure we don't generate two identical masks
    public Mask GenerateMask() 
    {
        //ToDo: Pick a random feature to leave out?
        Mask mask = new Mask();
        mask.beakId = Random.Range(0, beakSprites.Count);
        mask.edgeId = Random.Range(0, edgeSprites.Count);
        mask.overId = Random.Range(0, overSprites.Count);
        mask.underId = Random.Range(0, underSprites.Count);

        return mask;
    }

    void DisplayMask(Mask mask)
    {
        if (mask.beakId == -1)
        {
            beakRenderer.gameObject.SetActive(false);
        }
        else
        {
            beakRenderer.gameObject.SetActive(true);
            beakRenderer.sprite = beakSprites[mask.beakId];
        }

        if (mask.edgeId == -1)
        {
            edgeRenderer.gameObject.SetActive(false);
        }
        else
        {
            edgeRenderer.gameObject.SetActive(true);
            edgeRenderer.sprite = edgeSprites[mask.edgeId];
        }

        if (mask.overId == -1)
        {
            overRenderer.gameObject.SetActive(false);
        }
        else
        {
            overRenderer.gameObject.SetActive(true);
            overRenderer.sprite = overSprites[mask.overId];
        }

        if (mask.underId == -1)
        {
            underRenderer.gameObject.SetActive(false);
        }
        else
        {
            underRenderer.gameObject.SetActive(true);
            underRenderer.sprite = underSprites[mask.underId];
        }
    }

    void Start()
    {
        DisplayMask(GenerateMask()); //Testing
    }
}
