using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class QuestGoal
{
    public GoalType goalType;

    public int requiredAmount;
    public int currentAmount;
    
    public bool IsReached()
    {
        return(currentAmount >= requiredAmount);
    }
    public void EnemyKiled()
    {
        if(goalType == GoalType.Kill)
        {
            Debug.Log("КВЕСТ НА КИЛЫ");
            currentAmount++;
        }
    }
    public void ItemKiled()
    {
        if (goalType == GoalType.Gathering)
        {
            currentAmount++;
        }
    }
    public void ArtifactFound()
    {
        if (goalType == GoalType.Artifact)
        {
            currentAmount++;
        }
    }
    public void FindLocation()
    {
        if(goalType == GoalType.Find)
        {
            currentAmount++;
        }
    }
}
public enum GoalType
{
    Kill,
    Gathering,
    Artifact,
    Find
}