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

    [SerializeField] SpriteRenderer baseRenderer;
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

    public void HideFeatures()
    {
        baseRenderer.gameObject.SetActive(false);
        beakRenderer.gameObject.SetActive(false);
        edgeRenderer.gameObject.SetActive(false);
        overRenderer.gameObject.SetActive(false);
        underRenderer.gameObject.SetActive(false);
    }

    public void DisplayMaskBase() { baseRenderer.gameObject.SetActive(true); }

    public void DisplayMaskBeak(int beakId)
    {
        beakRenderer.gameObject.SetActive(true);
        beakRenderer.sprite = beakSprites[beakId];
    }

    public void DisplayMaskEdge(int edgeId)
    {
        edgeRenderer.gameObject.SetActive(true);
        edgeRenderer.sprite = edgeSprites[edgeId];
    }

    public void DisplayMaskOver(int overId)
    {
        overRenderer.gameObject.SetActive(true);
        overRenderer.sprite = overSprites[overId];
    }

    public void DisplayMaskUnder(int underId)
    {
        underRenderer.gameObject.SetActive(true);
        underRenderer.sprite = underSprites[underId];
    }

    public void DisplayMask(Mask mask)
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
}
