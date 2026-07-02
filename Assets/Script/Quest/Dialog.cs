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
    public EnemyPatrol enemyPatrol;
    public GameObject[] location;
    public QuestGiver targetObject;
    public Animator fade;
    public CharacterTest characterTest;
    public GameObject gameObjecToOn;
    //Торговля
    public Text coinText;
    public Text[] textLevel;

    private void Start()
    {
        if(SceneManager.GetActiveScene().buildIndex == 6 && player.arcana)
        {
            Destroy(gameObject);
        }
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
                textLevel[0].text = "Уровень: МАКС.";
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
            battlePlayer.hpHeal += 20;
            textLevel[1].text = "Уровень: " + battlePlayer.level[1].ToString();
            if (battlePlayer.level[1] == 3)
            {
                textLevel[1].text = "Уровень: МАКС.";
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
               // battlePlayer.FinalBlock = true;
                textLevel[4].text = "Уровень: МАКС.";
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
                battlePlayer.resistHeal += 15;
                textLevel[2].text = "Уровень: " + battlePlayer.level[2].ToString();
            }
            else if (battlePlayer.level[2] >= 5)
            {
                //battlePlayer.FinalBlock = true;
                textLevel[2].text = "Уровень: МАКС.";
            }
        }
    }
    public void UpgradeLamp()
    {
        if (player.coin >= 100 && player.maxLight == false)
        {
            battlePlayer.level[3] += 1;
            textLevel[3].text = "Уровень: МАКС.";
            player.coin -= 100;
            player.maxLight = true;
        }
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
    public void GiveItem(int item)
    {
        if(item == 0)
        {
            player.lizardkey = true;
        }
        if(item == 1)
        {
            player.book = true;
        }
        if (item == 2)
        {
            player.arcana = true;
        }
        if (item == 3)
        {
            player.storageKey = true;
        }
    }
    public void StartOfGame()
    {
        StartCoroutine(DialogScene());
    }
    public void CutScene()
    {
        if (SceneManager.GetActiveScene().buildIndex == 7)
        {
            characterTest.ccamera.zoom = false;
        }
        fade.SetTrigger("BattleFade");
        StartCoroutine(IECutScene());
    }
    public void NextLocation(byte id)
    {
        StartCoroutine(NextLocationEnum(id));
    }
    IEnumerator NextLocationEnum(byte idScene)
    {
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(idScene);
    }
    IEnumerator IECutScene()
    {
        yield return new WaitForSeconds(2f);
        location[2].SetActive(true);
        yield return new WaitForSeconds(0.2f);
        location[0].SetActive(false);
    }
    IEnumerator DialogScene()
    {
        player.mainCameraa.zoom = true;
        fade.SetTrigger("WhiteFade");
        yield return new WaitForSeconds(5f);
        location[1].SetActive(true);
    }
}
