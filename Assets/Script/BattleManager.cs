using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Xml.XPath;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BattleManager : MonoBehaviour
{
    public Button spell1;
    public Button spell2;
    public Button spell3;
    public Enemy enemy;
    public Player player;
    public Move mplayer;
    public Text[] playerEffectsText;
    public Text[] enemyEffectsText;
    public Text[] playerEffectsLevelText;
    public Text[] enemyEffectsLevelText;
    public bool Pturn;
    public bool Eturn;
    public GameObject[] arcanaLocked;
    public GameObject SpellWindow;
    public GameObject attackWindow;
    public GameObject[] windows;//0 - действия, 1 - фехтования, 2 - аркана
    public GameObject Location;
    public GameObject[] arena;
    public int arenaNumber;
    public Text enemyHP;
    public Slider Eslider;
    public Text EResistText;
    public Slider EResistSlider;
    public EffectProcessor effectProcessor;
    public MainCameraa mainCamera;
    bool hasFade = true;
    public GameObject objectt;
    void Update()
    {
        for (int i = 0; i < arena.Length; i++)
        {
            arena[i].SetActive(i == arenaNumber);
        }
        enemyEffectsText[0].text = enemy.effects[Effects.BLEED].ToString();
        enemyEffectsText[1].text = enemy.effects[Effects.POISONED].ToString();
        enemyEffectsText[2].text = enemy.effects[Effects.DISORENTATION].ToString();
        enemyEffectsText[3].text = enemy.effects[Effects.IGNITED].ToString();
        enemyEffectsText[4].text = enemy.effects[Effects.FROZEN].ToString();
        
        if(player.hp <= 0)
        {
            player.hp = 1;
            mainCamera.fade.SetTrigger("ToFade");
            StartCoroutine(PlayerDeath());
        }
        if (player.effects[Effects.BLEED] >= 1)
        {
            playerEffectsLevelText[0].text = enemy.effectLevelBleed.ToString() + " ур";
        }
        else
        {
            playerEffectsLevelText[0].text = 0 + " ур";
        }
        if (player.effects[Effects.POISONED] >= 1)
        {
            playerEffectsLevelText[1].text = enemy.effectLevelPoisoned.ToString() + " ур";
        }
        else
        {
            playerEffectsLevelText[1].text = 0 + " ур";
        }
        if (player.effects[Effects.DISORENTATION] >= 1)
        {
            playerEffectsLevelText[2].text = enemy.effectLevelDisorentation.ToString() + " ур";
        }
        else
        {
            playerEffectsLevelText[2].text = 0 + " ур";
        }
        if (player.effects[Effects.IGNITED] >= 1)
        {
            playerEffectsLevelText[3].text = enemy.effectLevelIgnited.ToString() + " ур";
        }
        else
        {
            playerEffectsLevelText[3].text = 0 + " ур";
        }
        if (player.effects[Effects.FROZEN] >= 1)
        {
            playerEffectsLevelText[4].text = enemy.effectLevelIgnited.ToString() + " ур";
        }
        else
        {
            playerEffectsLevelText[4].text = 0 + " ур";
        }
        if (mplayer.arcana)
        {
            arcanaLocked[0].SetActive(true);
            arcanaLocked[1].SetActive(false);
        }
        playerEffectsText[0].text = player.effects[Effects.BLEED].ToString();
        playerEffectsText[1].text = player.effects[Effects.POISONED].ToString();
        playerEffectsText[2].text = player.effects[Effects.DISORENTATION].ToString();
        playerEffectsText[3].text = player.effects[Effects.IGNITED].ToString();
        playerEffectsText[4].text = player.effects[Effects.FROZEN].ToString();

        if (enemy.effects[Effects.BLEED] >= 1)
        {
            enemyEffectsLevelText[0].text = player.effectLevelBleed.ToString() + " ур";
        }
        else
        {
            enemyEffectsLevelText[0].text = 0 + " ур";
        }
        if (enemy.effects[Effects.POISONED] >= 1)
        {
            enemyEffectsLevelText[1].text = player.effectLevelPoisoned.ToString() + " ур";
        }
        else
        {
            enemyEffectsLevelText[1].text = 0 + " ур";
        }
        if (enemy.effects[Effects.DISORENTATION] >= 1)
        {
            enemyEffectsLevelText[2].text = player.effectLevelDisorentation.ToString() + " ур";
        }
        else
        {
            enemyEffectsLevelText[2].text = 0 + " ур";
        }
        if (enemy.effects[Effects.IGNITED] >= 1)
        {
            enemyEffectsLevelText[3].text = player.effectLevelIgnited.ToString() + " ур";
        }
        else
        {
            enemyEffectsLevelText[3].text = 0 + " ур";
        }
        if (enemy.effects[Effects.FROZEN] >= 1)
        {
            enemyEffectsLevelText[4].text = player.effectLevelIgnited.ToString() + " ур";
        }
        else
        {
            enemyEffectsLevelText[4].text = 0 + " ур";
        }
        if (enemy.hp <= 0)
        {

            enemy.damagedAC = true;
            enemy.hp = 1;
            player.effects[Effects.BLEED] = 0;
            player.effects[Effects.POISONED] = 0;
            player.effects[Effects.DISORENTATION] = 0;
            player.effects[Effects.IGNITED] = 0;
            player.effects[Effects.FROZEN] = 0;
            if (objectt != null && enemy.ArcanaBloodLightning)
            {
                objectt.SetActive(true);
            }
            if (SceneManager.GetActiveScene().buildIndex == 7)
            {
                mainCamera.StartCutScene();
            }
            else if(hasFade && SceneManager.GetActiveScene().buildIndex != 7)
            {
                mainCamera.fade.SetTrigger("BattleFade");
                hasFade = false;
            }
            //player.heart += 1;
            mplayer.coin += enemy.gold;
            //mainCamera.StartFade();
            Pturn = false;
            Eturn = false;
            StartCoroutine(DeathE());
        }

        EResistSlider.value = enemy.resist;
        if (enemy.resist > 0)
        {
            EResistText.text = enemy.resist.ToString() + " ОБ";
            EResistSlider.gameObject.SetActive(true);
        }
        else if(enemy.resist <= 0)
        {
            EResistSlider.gameObject.SetActive(false);
        }
        enemyHP.text = enemy.hp.ToString();
        EResistSlider.value = enemy.resist;
        Eslider.value = enemy.hp;
        Eslider.maxValue = enemy.maxhp;
    }
    public void OpenActionWindow()
    {
        windows[0].SetActive(true);
        windows[2].SetActive(false);
        windows[1].SetActive(false);
    }
    public void OpenAttackWindow()
    {
        windows[1].SetActive(true);
        windows[2].SetActive(false);
        windows[0].SetActive(false);
    }
    public void OpenArcanaWindow()
    {
        windows[2].SetActive(true);
        windows[1].SetActive(false);
        windows[0].SetActive(false);
    }
    public void EffectPlayer()
    {
        effectProcessor.effectLevelBleed = enemy.effectLevelBleed;
        effectProcessor.effectLevelDisorentation = enemy.effectLevelDisorentation;
        effectProcessor.effectLevelIgnited = enemy.effectLevelIgnited;
        effectProcessor.effectLevelPoisoned = enemy.effectLevelPoisoned;
        effectProcessor.effectLevelFrozen = enemy.frozenSkillLevel;
    }
    public void EffectEnemy()
    {
        //Debug.Log("EnemyEffect");
        effectProcessor.effectLevelBleed = player.effectLevelBleed;
        effectProcessor.effectLevelDisorentation = player.effectLevelDisorentation;
        effectProcessor.effectLevelIgnited = player.effectLevelIgnited;
        effectProcessor.effectLevelPoisoned = player.effectLevelPoisoned;
        effectProcessor.effectLevelFrozen = player.frozenSkillLevel;
    }
    public void StartBattle()
    {
        enemyHP.text = enemy.hp.ToString();
        EResistSlider.value = enemy.resist;
        Eslider.value = enemy.hp;
        Eslider.maxValue = enemy.maxhp;

        effectProcessor.enemy = enemy;
        player.targetUnit = enemy;
        enemy.targetUnit = player;
        Pturn = true;
        Eturn = false;
    }
    public void NextTurn()
    {
        if (Pturn)
        {
            enemy.anim.SetBool("ParryIdle", false);
            EffectEnemy();
            spell1.interactable = false;
            spell2.interactable = false;
            spell3.interactable = false;
            windows[2].SetActive(false);
            windows[1].SetActive(false);
            windows[0].SetActive(false);
            player.final = true;
            StartCoroutine(NewTurnWait());
        }
        else if (Eturn)
        {
            EffectPlayer();
            player.anim.SetBool("ProtectIdle", false);
            enemy.final = true;
            windows[2].SetActive(false);
            windows[1].SetActive(false);
            windows[0].SetActive(false);
            StartCoroutine(NewTurnWait());
        }
    }
    IEnumerator DeathE()
    {
        yield return new WaitForSeconds(1.5f);
        Destroy(enemy.gameObject);
        spell1.interactable = true;
        spell2.interactable = true;
        spell3.interactable = true;
        player.stamina = player.maxStamina;
        player.xp += enemy.xp;
        mplayer.hp = player.hp;
        mplayer.coin += 5;
        mplayer.xp = player.xp;
        foreach (Quest quest in mplayer.activeQuests)
        {
            if (quest.isActive)
            {
                quest.goal.EnemyKiled();
            }
        }
        mplayer.gameObject.SetActive(true);
        gameObject.SetActive(false);
        Location.SetActive(true);
        enemy = null;
        //mainCamera.EndFade();
        hasFade = true;
        player.SavePlayer();
    }
    IEnumerator PlayerDeath()
    {
        yield return new WaitForSeconds(3f);
        mplayer.deathMenu.SetActive(true);
    }
    IEnumerator NewTurnWait()
    {
        spell1.interactable = false;
        spell2.interactable = false;
        spell3.interactable = false;
        yield return new WaitForSeconds(1.5f);//Переход в ход врага
        if (Pturn)
        {
            Pturn = false;
            Eturn = true;
            enemy.stateParry = false;
            enemy.parryTrigger = false;
            if (enemy.effects[Effects.FROZEN] == 0)
            {
                enemy.canTurn = true;
            }
            effectProcessor.process(enemy);
            if (enemy.canTurn == false)
            {
                Debug.Log("Пропуск хода у врага");
                NextTurn();
            }
            else
            {
                enemy.EnemyTurn();
            }
            enemy.blocked = false;
        }
        else if(Eturn)//Переход в ход игрока
        {
            Debug.Log("Eturn");
            if (player.effects[Effects.FROZEN] == 0)
            {
                player.canTurn = true;
            }
            effectProcessor.process(player);
            if (player.canTurn == false)
            {
                Debug.Log("Пропуск хода у игрока");
                NextTurn();
            }
            else
            {
                spell1.interactable = true;
                spell2.interactable = true;
                spell3.interactable = true;
            }
            Eturn = false;
            Pturn = true;
            player.blocked = false;
        }
    }
}
