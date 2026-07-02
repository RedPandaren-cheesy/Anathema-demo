using DialogueEditor;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Quest
{
    public bool isActive;
    public bool returnQuest;

    public string title;
    [TextArea(1, 6)] public string description;
    public int xpReward;
    public int goldReward;

    public QuestGoal goal;

    public void Complete()
    {
        isActive = false;
        Debug.Log(title + "Was completed");
    }
}
