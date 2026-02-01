using System.Collections.Generic;
using UnityEngine;

public class Bird
{
    public Mask mask;
    public int id;
    public bool isCompleted;
    public List<Symbol> targetPhrase;
}

public class MaskbirdManager : MonoBehaviour
{
    // Stores the states of multiple distinct maskbirds
    //A maskbird should have its mask and whether its puzzle is complete or not
    //clear entries when swapping birds
    //make it hard to accidentally click away from the current puzzle, progress is not saved if incomplete currently
    [SerializeField] MaskGenerator maskGenerator;
    [SerializeField] Maskbird maskbird; //ToDo: should rename this to puzzle manager or something

    [SerializeField] MaskGenerator goalMaskGenerator;

    List<Bird> birds;
    int totalBirds = 5; 
    int currentBirdId = 0;
    int completedBirds = 0;

    Mask goalMask;

    static MaskbirdManager instance;
    public static MaskbirdManager Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject go = GameObject.FindGameObjectWithTag("MaskbirdManager");
                instance = go.GetComponent<MaskbirdManager>();
            }

            return instance;
        }
    }

    void Start()
    {
        birds = new List<Bird>();
        //create birds
        for(int i = 0; i < totalBirds; i++)
        {
            Bird bird = new Bird();
            bird.mask = maskGenerator.GenerateMask();
            bird.targetPhrase = SymbolManager.Instance.GeneratePhrase(5); //ToDo: hardcoded!
            bird.isCompleted = false;
            bird.id = i;

            birds.Add(bird);
        }

        UpdateBirdSelection();
        goalMask = goalMaskGenerator.GenerateMask();
        goalMaskGenerator.HideFeatures();
    }

    public void OnLeftPush()
    {
        currentBirdId++;
        if (currentBirdId >= totalBirds)
            currentBirdId = 0;

        UpdateBirdSelection();
    }

    public void OnRightPush()
    {
        currentBirdId--;
        if (currentBirdId < 0)
            currentBirdId = totalBirds - 1;

        UpdateBirdSelection();

    }

    public void CurrentBirdComplete()
    {
        if (!birds[currentBirdId].isCompleted)
            completedBirds++;

        birds[currentBirdId].isCompleted = true;
        
        UpdateGoalMask();
    }

    void UpdateGoalMask()
    {
        //Should run once per completed puzzle, resulting in one new feature revealed.
        switch (completedBirds)
        {
            case 0:
            goalMaskGenerator.HideFeatures();
            break;

            case 1:
            goalMaskGenerator.DisplayMaskBase();
            break;

            case 2:
            goalMaskGenerator.DisplayMaskBeak(goalMask.beakId);
            break;

            case 3:
            goalMaskGenerator.DisplayMaskOver(goalMask.overId);
            break;

            case 4:
            goalMaskGenerator.DisplayMaskUnder(goalMask.underId);
            break;

            case 5:
            goalMaskGenerator.DisplayMaskEdge(goalMask.edgeId);
            break;

            default:
            break;
        }
    }

    void UpdateBirdSelection()
    {
        maskGenerator.DisplayMask(birds[currentBirdId].mask);
        maskbird.SetTargetPhrase(birds[currentBirdId].targetPhrase);
        if (birds[currentBirdId].isCompleted)
        {
            maskbird.CurrentExpression = Expression.Happy;
            maskbird.DisplayTargetPhrase();
        }
        else
        {
            maskbird.CurrentExpression = Expression.Neutral;
            maskbird.ClearResponse();
        }
    }
}
