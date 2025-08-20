using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;
public class Dialog : MonoBehaviour
{
    public int currentLevel;
    public QuestGiver questGiver;
    public Move player;
    public Player battlePlayer;
    public GameObject[] location;
    public Button yourButton;
    public QuestGiver targetObject;
    public Animator fade;
    //Торговля
    public Text coinText;
    public Text[] textLevel;

    private void Start()
    {
        if(textLevel.Length > 0)
        {
            textLevel[0].text = "Уровень: " + battlePlayer.level[0].ToString();
            textLevel[1].text = "Уровень: " + battlePlayer.level[1].ToString();
            textLevel[2].text = "Уровень: " + battlePlayer.level[2].ToString();
            textLevel[3].text = "Уровень: " + battlePlayer.level[3].ToString();
            textLevel[4].text = "Уровень: " + battlePlayer.level[4].ToString();
        }
    }
    private void Update()
    {
        if(coinText != null)
        {
            coinText.text = "Серебряных: " + player.coin.ToString();    
        }
    }
    public void GiveBook()
    {
        player.book = true;
    }
    public void UpgradeSword()
    {
        if(player.coin >= 70 && battlePlayer.level[0] != 3)
        {
            battlePlayer.level[0] += 1;
            player.coin -= 70;
            battlePlayer.dmg += 5;
            textLevel[0].text = "Уровень: " + battlePlayer.level[0].ToString();
            if (battlePlayer.level[0] == 3)
            {
                textLevel[0].text = "Уровень: максимальный";
            }
        }
    }
    public void UpgradeHeal()
    {
        if (player.coin >= 80 && battlePlayer.level[1] != 3)
        {
            player.coin -= 80;
            battlePlayer.level[1] += 1;
            battlePlayer.potionLimit += 1;
            battlePlayer.hpHeal += 5;
            textLevel[1].text = "Уровень: " + battlePlayer.level[1].ToString();
            if (battlePlayer.level[1] == 3)
            {
                textLevel[1].text = "Уровень: максимальный";
            }
        }
    }
    public void UpgradeArmor()
    {
        if(player.coin >= 70 && battlePlayer.level[4] != 5)
        {
            player.coin -= 70;
            battlePlayer.level[4] += 1;
            if (battlePlayer.level[4] < 5)
            {
                battlePlayer.maxhp += 10;
                textLevel[4].text = "Уровень: " + battlePlayer.level[4].ToString();
            }
            else if (battlePlayer.level[4] >= 5)
            {
                battlePlayer.FinalBlock = true;
                textLevel[4].text = "Уровень: максимальный";
            }
        }
    }
    public void UpgradeShield()
    {
        if (player.coin >= 60 && battlePlayer.level[2] != 5)
        {
            player.coin -= 60;
            battlePlayer.level[2] += 1;
            if (battlePlayer.level[2] < 5)
            {
                battlePlayer.resistHeal += 10;
                textLevel[2].text = "Уровень: " + battlePlayer.level[2].ToString();
            }
            else if (battlePlayer.level[2] >= 5)
            {
                battlePlayer.FinalBlock = true;
                textLevel[2].text = "Уровень: максимальный";
            }
        }
    }
    public void UpgradeLamp()
    {
        if (player.coin >= 100 && player.maxLight == false)
        {
            battlePlayer.level[3] += 1;
            textLevel[3].text = "Уровень: максимальный";
            player.coin -= 100;
            player.maxLight = true;
        }
    }
    void OnButtonClick(QuestGiver obj)
    {
        questGiver.AcceptQuest();
    }
    public void GiveQuest()
    {

        if (yourButton != null)
        {
            yourButton.onClick.AddListener(() => OnButtonClick(targetObject));
        }
        if (questGiver != null)
        {
            questGiver.OpenQuestWindow();
        }
        else
        {
            Debug.LogError("QuestGiver is not assigned.");
        }
    }
    public void GiveFencing()
    {
        player.fencing = true;
    }
    public void GiveSkill()
    {
        if(player.coin >= 100)
        {
            player.skillTreeManager.avaiblePoints += 1;
            player.coin -= 100;
        }
    }
    public void GiveResource()
    {
        if(player.recources <= 0)
        {
            player.recources += 3;
        }
    }
    public void completeQuest()
    {
        player.EndQuest();
    }
    public void GiveKey(int item)
    {
        if(item == 0)
        {
            player.lizardkey = true;
        }
        if(item == 1)
        {
            player.book = true;
        }
    }
    public void StartOfGame()
    {
        Debug.Log("Метод");
        fade.SetTrigger("WhiteFade");
        StartCoroutine(DialogScene());
    }
    public void NextLocation(int id)
    {
        SceneManager.LoadScene(id);
    }
    IEnumerator DialogScene()
    {
        yield return new WaitForSeconds(4f);
        //fade.gameObject.SetActive(false);
        if (location[0] != null)
        {
            location[0].SetActive(false);
            location[1].SetActive(true);
        }
        //player.gameObject.transform.position = teleport.position;
    }
}
