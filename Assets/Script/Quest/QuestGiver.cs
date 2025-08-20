using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QuestGiver : MonoBehaviour
{
    public Quest quest;

    public Move player;

    public GameObject questWindow;
    public Text titleText;
    public Text decriptionText;
    public Text experienceText;
    public Text goldText;

    public Journal[] note;
    private int numberNote;
    //0 - title
    //1 - description
    //2 - 

    public QuestGiver questgiver;
    public void OpenQuestWindow()
    {

        questWindow.SetActive(true);
        titleText.text = quest.title;
        decriptionText.text = quest.description;
        experienceText.text = quest.xpReward.ToString() + " Опыт";
        goldText.text = quest.goldReward.ToString() + " Серебрянные";
    }

    public void AcceptQuest()
    {
        note[numberNote].titleText = quest.title;
        note[numberNote].descriptionText = quest.description;
        note[numberNote].reward.text = quest.goldReward.ToString();
        numberNote += 1;
        Dialog buttonHandler = GetComponent<Dialog>();
        if (buttonHandler != null)
        {
            buttonHandler.targetObject = questgiver;
        }

        if (!player.activeQuests.Contains(quest))
        {
            player.activeQuests.Add(quest);
            quest.isActive = true;

            //GPT Сохраняем состояние по названию квеста
            if (!QuestStateManager.questActivity.ContainsKey(quest.title))
            {
                QuestStateManager.questActivity.Add(quest.title, true);
            }
            else
            {
                QuestStateManager.questActivity[quest.title] = true;
            }
            //GPT
        }

        questWindow.SetActive(false);
    }

}
