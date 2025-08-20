using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class QuestGoalData
{
    public GoalType goalType;
    public int requiredAmount;
    public int currentAmount;

    public QuestGoalData(QuestGoal goal)
    {
        goalType = goal.goalType;
        requiredAmount = goal.requiredAmount;
        currentAmount = goal.currentAmount;
    }
}

[System.Serializable]
public class QuestData
{
    public bool isActive;
    public bool returnQuest;
    public string title;
    public string description;
    public int xpReward;
    public int goldReward;

    public QuestGoalData goalData;

    public QuestData(Quest quest)
    {
        isActive = quest.isActive;
        returnQuest = quest.returnQuest;
        title = quest.title;
        description = quest.description;
        xpReward = quest.xpReward;
        goldReward = quest.goldReward;
        goalData = new QuestGoalData(quest.goal);
    }
}