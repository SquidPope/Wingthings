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
    // Generates a mask
    [SerializeField] Sprite baseMaskSprite; //ToDo: may want a few different ones with different eyes?

    [SerializeField] List<Sprite> beakSprites;
    [SerializeField] List<Sprite> edgeSprites;
    [SerializeField] List<Sprite> overSprites;
    [SerializeField] List<Sprite> underSprites;
    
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
}
