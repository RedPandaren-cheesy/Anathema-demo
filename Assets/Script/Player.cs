using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Linq;

public class Player : Unit
{
    public SkillSlot[] allSkillslot;
    public int sceneid;

    public Text actionsText;
    //private int needXp = 50;
    //public int skillPoint;

    public int dagger;
    public int potion;
    public int potionLimit = 3;

    public int[] level;
    public Text[] textResources;
    public Text textAcana;
    public Slider arcanaslider;
    public static int resistAttack = 20;
    public Animator anim;
    public Move moveplayer;
    public GameObject[] attackButtons;
    [SerializeField] public bool final = true;
    public void SavePlayer()
    {
        Debug.Log("Сохранение");
        //SaveSystem.SavePlayerAuto(this);
        SaveSystem.SavePlayer(this);

    }

    public void LoadPlayer()
    {
        Debug.Log("Загрузка");
        PlayerData data = SaveSystem.LoadPlayer();
        //Задания
        List<Quest> loadedQuests = new List<Quest>();
        foreach (QuestData questData in data.savedQuests)
        {
            Quest quest = new Quest();
            quest.isActive = questData.isActive;
            quest.returnQuest = questData.returnQuest;
            quest.title = questData.title;
            quest.description = questData.description;
            quest.xpReward = questData.xpReward;
            quest.goldReward = questData.goldReward;

            // Восстанавливаем цель квеста
            QuestGoal goal = new QuestGoal();
            goal.goalType = questData.goalData.goalType;
            goal.requiredAmount = questData.goalData.requiredAmount;
            goal.currentAmount = questData.goalData.currentAmount;
            quest.goal = goal;

            loadedQuests.Add(quest);
        }
        moveplayer.activeQuests = loadedQuests;

        //PlayerData data = SaveSystem.LoadLastSave();
        sceneid = data.sceneid;//Айди сцены равен айди сохранения
        Debug.Log("Id: " + sceneid);
        if (SceneManager.GetActiveScene().buildIndex == 0)
        {
            Debug.Log("Загрузка сцены");
            SceneManager.LoadScene(sceneid);
        }
        //SceneManager.LoadScene(sceneid);
        //События
        moveplayer.firstTime = data.firstTime;
        //moveplayer.MainCameraa.firstTime = data.firstTime;
        //Прокачка
        level[0] = data.itemLevel[0];
        level[1] = data.itemLevel[1];
        level[2] = data.itemLevel[2];
        level[3] = data.itemLevel[3];
        level[4] = data.itemLevel[4];
        //Предметы
        moveplayer.Amphibianbag = data.Amphibianbag;
        moveplayer.lizardkey = data.lizardkey;
        moveplayer.book = data.book;
        moveplayer.fencing = data.fencing;
        moveplayer.maxLight = data.maxLight;
        moveplayer.arcana = data.arcana;
        //Ресурсы
        moveplayer.recources = data.resources;
        dagger = data.dagger;
        potion = data.potion;
        potionLimit = data.potionLimit;
        //Навыки
        moveplayer.skillTreeManager.avaiblePoints = data.skillPoint;
        piercingBlowFinal = data.piercingBlowFinal;
        effectLevelBleed = data.effectLevelBleed;
        effectLevelPiercingBlow = data.effectLevelPiercingBlow;
        effectLevelDisorentation = data.effectLevelDisorentation;
        effectLevelIgnited = data.effectLevelIgnited;
        effectLevelPoisoned = data.effectLevelPoisoned;

        //GPT
        foreach (SkillSlotData dataSlot in data.savedSkills)
        {
            SkillSlot slot = allSkillslot.FirstOrDefault(s => s.skillID == dataSlot.skillID);
            if (slot != null)
            {
                slot.currentLevel = dataSlot.currentLevel;
                slot.isUnlocked = dataSlot.isUnlocked;
                slot.UpdateUI(); // 🔥 ОБЯЗАТЕЛЕН!
                slot.SendMessage("Unlock", SendMessageOptions.DontRequireReceiver);
            }
        }

        //GPT

        //Характеристика
        moveplayer.level = data.level;
        moveplayer.needXp = data.needXp;
        moveplayer.coin = data.coin;
        xp = data.xp;
        moveplayer.hp = data.hp;
        maxhp = data.maxhp;
        dmg = data.dmg;
        //Позиция
        moveplayer.transform.position = moveplayer.lastCampfire.position;
        //Vector3 position;
        //position.x = data.position[0];
        //position.y = data.position[1];
        //position.z = data.position[2];
    }


    //public void LoadFromSave()
    //{
    //SaveSystem.LoadLastSaveAndScene();
    //}

    public void heal()
    {
        if (potion >= 1)
        {
            anim.SetTrigger("Heal");
            actionsText.text = "Игрок:Восстанавливает здоровье";
            hp += hpHeal;
            potion -= 1;
            battleManager.NextTurn();
        }
    }
    public override void unitUpdate()
    {
        textResources[0].text = potion.ToString() + "/" + potionLimit.ToString();
        textResources[1].text = dagger.ToString() + "/5";
        if (hp <= 0)
        {
            StartCoroutine(Death());
            anim.SetTrigger("Death");
        }
        if (blocked)
        {
            anim.SetBool("ProtectIdle", true);
        }
        else
        {
            //anim.SetBool("ProtectIdle", false);
            anim.SetBool("Idle", true);
        }
        textStamina.text = stamina.ToString();
        textHP.text = hp.ToString();
        textAcana.text = arcana.ToString();
        resistSlider.value = resist;
        arcanaslider.value = arcana;
        hpslider.value = hp;
        hpslider.maxValue = maxhp;
        staminaslider.value = stamina;
        if(effectLevelBleed >= 1)
        {
            attackButtons[0].SetActive(true);
        }
        if (effectLevelPiercingBlow >= 0)
        {
            attackButtons[1].SetActive(true);
        }
        if (effectLevelDisorentation >= 0)
        {
            attackButtons[2].SetActive(true);
        }
        if (effectLevelPoisoned >= 1)
        {
            attackButtons[3].SetActive(true);
        }
        if (stamina >= 100)
        {
            stamina = 100;
        }
    }
    public void IgnitedAttack()
    {
        if (arcana >= 20)
        {
            arcana -= 20;
            Miss = Random.Range(0, missMax);
            actionsText.text = "Игрок:Промах";
            if (Miss >= 15)
            {
                actionsText.text = "Игрок:Попадание";
                battleManager.enemy.IncreaseEffect(Effects.IGNITED, effectLevelIgnited++);
            }
            battleManager.NextTurn();
        }
    }
    public void FrostAttack()
    {
        if(arcana >= 20)
        {
            arcana -= 20;
            Miss = Random.Range(0, missMax);
            actionsText.text = "Игрок:Промах";
            if (Miss >= 15)
            {
                actionsText.text = "Игрок:Попадание";
                battleManager.enemy.IncreaseEffect(Effects.FROZEN, 2);
            }
            battleManager.NextTurn();
        }
    }
    public void InfectionAttack()
    {
        if(arcana >= 40)
        {
            arcana -= 40;
            Miss = Random.Range(0, missMax);
            actionsText.text = "Игрок:Промах";
            if (Miss >= 15)
            {
                actionsText.text = "Игрок:Попадание";
                battleManager.enemy.hp -= (int)(battleManager.enemy.maxhp * 0.15f);
            }
            battleManager.NextTurn();
        }
    }
    public void AlternativeInfectionAttack()
    {
        if (arcana >= 50)
        {
            arcana -= 50;
            Miss = Random.Range(0, missMax);
            actionsText.text = "Игрок:Промах";
            if (Miss >= 15)
            {
                actionsText.text = "Игрок:Попадание";
                battleManager.enemy.IncreaseEffect(Effects.INFECTRED, 2);
            }
            battleManager.NextTurn();
        }
    }
    public void VampiricAttack()
    {
        if (arcana >= 30)
        {
            stamina -= 30;
            Miss = Random.Range(0, missMax);
            anim.SetTrigger("VampiricAttack");
            actionsText.text = "Игрок:Промах";
            if (Miss >= 10)
            {
                actionsText.text = "Игрок:Попадание";
                battleManager.enemy.Damage(20);
                hp += 20;
            }
            battleManager.NextTurn();
        }
    }
    public void ArcanicAdrenaline()
    {
        if(arcana >= 10 && healResource)
        {
            arcana -= 10;
            stamina += 40;
            healResource = false;
        }
    }
    public void BloodTransfusion()
    {
        if(hp >= 20 && healResource)
        {
            hp -= 20;
            arcana += 60;
        }
    }
    public void Attack()
    {
        if (stamina >= 20)
        {
            stamina -= 20;
            Miss = Random.Range(0, missMax);
            anim.SetTrigger("DefaultAttack");
            actionsText.text = "Игрок:Промах";
            if (Miss >= 15)
            {
                actionsText.text = "Игрок:Попадание";
                battleManager.enemy.Damage(dmg);
            }
            battleManager.NextTurn();
        }
    }

    public void Block()
    {
        anim.SetTrigger("TakeProtect");
        actionsText.text = "Герой: Ставит блок";
        battleManager.NextTurn();
        stamina += 15;
        StartCoroutine(WaitForBlock());
    }

    public void Restorestamina()
    {
        anim.SetTrigger("Rest");
        actionsText.text = "Игрок:Переводит дух";
        stamina += restoredStamina;
        battleManager.NextTurn();
    }

    public void Slash()
    {
        if (stamina >= 60 && slashFinal)
        {
            actionsText.text = "Игрок:Промах";
            anim.SetTrigger("SlashAttack");
            stamina -= 35;
            Miss = Random.Range(0, missMax);
            int d20 = Random.Range(0, 20);
            if (Miss >= 5)
            {
                actionsText.text = "Игрок:Попадание " + d20;
                battleManager.enemy.Damage(80 + d20);
            }
            battleManager.NextTurn();
        }
        else if (stamina >= 35)
        {
            actionsText.text = "Игрок:Промах";
            anim.SetTrigger("SlashAttack");
            stamina -= 35;
            Miss = Random.Range(0, missMax);
            if (Miss >= 15) //&& battleManager.enemy)
            {
                battleManager.enemy.Damage(0);
                actionsText.text = "Игрок:Попадание";
                battleManager.enemy.IncreaseEffect(Effects.BLEED, 2);
            }
            battleManager.NextTurn();
        }
    }

    public void Piercingblow()
    {
        if (piercingBlowFinal && final)
        {
            Miss = Random.Range(0, missMax);
            actionsText.text = "Игрок:Промах";
            if (Miss >= 21)
            {
                actionsText.text = "Игрок:Попадание";
                battleManager.enemy.resist -= resistAttack * effectLevelPiercingBlow;
                battleManager.enemy.Damage(dmg);
            }
            final = false;
        }
        else if (stamina >= 25)
        {
            Miss = Random.Range(0, missMax);
            actionsText.text = "Игрок:Промах";
            stamina -= 25;
            if (Miss >= 21)
            {
                actionsText.text = "Игрок:Попадание";
                anim.SetTrigger("DefaultAttack");
                battleManager.enemy.resist -= resistAttack * effectLevelPiercingBlow;
                battleManager.enemy.Damage(dmg);
            }
            battleManager.NextTurn();
        }
    }

    public void PoisonedAttack()
    {
        if(poisonedAttackFinal && dagger == 1)
        {
            Miss = Random.Range(0, missMax);
            if (Miss >= 10)
            {
                actionsText.text = "Игрок:Попадание";
                battleManager.enemy.IncreaseEffect(Effects.POISONED, 4);
            }
            battleManager.NextTurn();
        }
        if (dagger == 1)
        {
            anim.SetTrigger("PoisonedAttack");
            actionsText.text = "Игрок:Промах";
            stamina -= 25;
            Miss = Random.Range(0, missMax);
            if (Miss >= 20)
            {
                actionsText.text = "Игрок:Попадание";
                battleManager.enemy.IncreaseEffect(Effects.POISONED, 2);
            }
            battleManager.NextTurn();
        }
    }

    public void BluntImpact()
    {
        if(bluntImpactFinal && stamina == 40)
        {
            anim.SetTrigger("BluntImpact");
            actionsText.text = "Игрок:Промах";
            stamina -= 30;
            Miss = Random.Range(0, missMax);
            if (Miss >= 10)
            {
                actionsText.text = "Игрок:Попадание";
                battleManager.enemy.IncreaseEffect(Effects.DISORENTATION, 4);
            }
            battleManager.NextTurn();
        }
        if (stamina >= 30)
        {
            anim.SetTrigger("BluntImpact");
            actionsText.text = "Игрок:Промах";
            stamina -= 30;
            Miss = Random.Range(0, missMax);
            if (Miss >= 10)
            {
                actionsText.text = "Игрок:Попадание";
                battleManager.enemy.IncreaseEffect(Effects.DISORENTATION, 2);
            }
            battleManager.NextTurn();
        }
    }
    IEnumerator Death()
    {
        yield return new WaitForSeconds(3f);
        moveplayer.deathMenu.SetActive(true);
    }
    IEnumerator WaitForBlock()
    {
        yield return new WaitForSeconds(1f);
        anim.SetBool("Idle",false);
        anim.SetBool("ProtectIdle", true);
        blocked = true;
        resist += resistHeal;
    }
    IEnumerator AttackReload()
    {
        yield return new WaitForSeconds(2f);
        battleManager.NextTurn();
    }
}