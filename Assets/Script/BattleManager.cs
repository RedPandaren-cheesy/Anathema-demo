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
    public GameObject arcanaLocked;
    public GameObject SpellWindow;
    public GameObject attackWindow;
    public GameObject[] windows;//0 - действия, 1 - фехтования, 2 - аркана
    public GameObject Location;
    public GameObject[] arena;
    public int arenaNumber;
    public Text enemyHP;
    public Slider Eslider;
    public Slider EResistSlider;
    public EffectProcessor effectProcessor;
    public MainCameraa mainCamera;
    bool hasFade = true;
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

        if(player.effects[Effects.BLEED] >= 1)
        {
            playerEffectsLevelText[0].text = enemy.effectLevelBleed.ToString() + " ур";
        }
        if (player.effects[Effects.POISONED] >= 1)
        {
            playerEffectsLevelText[1].text = enemy.effectLevelPoisoned.ToString() + " ур";
        }
        if (player.effects[Effects.DISORENTATION] >= 1)
        {
            playerEffectsLevelText[2].text = enemy.effectLevelDisorentation.ToString() + " ур";
        }
        if (player.effects[Effects.IGNITED] >= 1)
        {
            playerEffectsLevelText[3].text = enemy.effectLevelIgnited.ToString() + " ур";
        }
        if(mplayer.arcana)
        {
            arcanaLocked.SetActive(false);
        }
        playerEffectsText[0].text = player.effects[Effects.BLEED].ToString();
        playerEffectsText[1].text = player.effects[Effects.POISONED].ToString();
        playerEffectsText[2].text = player.effects[Effects.DISORENTATION].ToString();
        playerEffectsText[3].text = player.effects[Effects.IGNITED].ToString();

        if (enemy.effects[Effects.BLEED] >= 1)
        {
            enemyEffectsLevelText[0].text = player.effectLevelBleed.ToString() + " ур";
        }
        if (enemy.effects[Effects.POISONED] >= 1)
        {
            enemyEffectsLevelText[1].text = player.effectLevelPoisoned.ToString() + " ур";
        }
        if (enemy.effects[Effects.DISORENTATION] >= 1)
        {
            enemyEffectsLevelText[2].text = player.effectLevelDisorentation.ToString() + " ур";
        }
        if (enemy.effects[Effects.IGNITED] >= 1)
        {
            enemyEffectsLevelText[3].text = player.effectLevelIgnited.ToString() + " ур";
        }
        if (enemy.hp <= 0)
        {
            mplayer.coin += enemy.gold;
            //mainCamera.StartFade();
            if(hasFade)
            {
                mainCamera.fade.SetTrigger("BattleFade");
                hasFade = false;
            }
            Pturn = true;
            Eturn = false;
            StartCoroutine(DeathE());
        }

        EResistSlider.value = enemy.resist;
        if (enemy.blockedSpell || enemy.resist > 0)
        {
            EResistSlider.gameObject.SetActive(true);
        }
        else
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
    }
    public void EffectEnemy()
    {
        effectProcessor.effectLevelBleed = player.effectLevelBleed;
        effectProcessor.effectLevelDisorentation = player.effectLevelDisorentation;
        effectProcessor.effectLevelIgnited = player.effectLevelIgnited;
        effectProcessor.effectLevelPoisoned = player.effectLevelPoisoned;
    }
    public void NextTurn()
    {
        if (Pturn)
        {
            spell1.interactable = false;
            spell2.interactable = false;
            spell3.interactable = false;    
            player.final = true;
            windows[2].SetActive(false);
            windows[1].SetActive(false);
            windows[0].SetActive(false);
            EffectPlayer();
            Pturn = false;
            Eturn = true;
            enemy.healResource = true;
            enemy.blocked = false;
            Debug.Log("NextTurn");
            StartCoroutine(NewTurnWait());
        }
        else
        {
            EffectEnemy();
            player.anim.SetBool("ProtectIdle", false);
            Eturn = false;
            Pturn = true;
            player.healResource = true;
            player.blocked = false;
            spell1.interactable = true;
            spell2.interactable = true;
            spell3.interactable = true;
            //spell3.interactable = true;
            effectProcessor.process(player);
        }
    }
    IEnumerator DeathE()
    {
        yield return new WaitForSeconds(1.5f);
        Debug.Log("Второй раз");
        Destroy(enemy.gameObject);
        spell1.interactable = true;
        spell2.interactable = true;
        spell3.interactable = true;
        player.stamina += 30;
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
        gameObject.SetActive(false);
        Location.SetActive(true);
        enemy = null;
        //mainCamera.EndFade();
        hasFade = true;
    }
    IEnumerator NewTurnWait()
    {
        yield return new WaitForSeconds(1.5f);
        effectProcessor.process(enemy);
        enemy.EnemyTurn();
    }
}
