using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Linq;
using System.IO;

public class Player : Ability
{
    public Vector3 campfire;
    public int currentSaveSlot;

    public SkillSlot[] allSkillslot;
    public int sceneid;
    public int previousSceneid;

    //private int needXp = 50;
    //public int skillPoint;


    public int[] level;
    public Text[] textResources;
    public Text textAcana;
    public Slider[] sliders;
    //public Slider arcanaslider;
    public Move moveplayer;
    public Button[] attackButtons;
    public Button[] arcanaButtons;
    public ParticleSystem[] arcanaParticle;
    private void Awake()
    {
        if (sceneid == 0)
        {
            sceneid = 1;
        }
        currentSaveSlot = PlayerPrefs.GetInt("SaveSlot");
        Debug.Log("CurrentSaveSlot" + currentSaveSlot); 
    }
    public void SavePlayer()
    {
        Debug.Log("Сохранение");
        SaveSystem.SavePlayer(this, currentSaveSlot);

    }
    public void GiveSaveSlotIndex(int saveSlotIndex)
    {
        currentSaveSlot = saveSlotIndex;
        PlayerPrefs.SetInt("SaveSlot", saveSlotIndex);
        Debug.Log("CurrentSaveSlot" + currentSaveSlot);
    }
    public void ResetSave(int slot)
    {
        SaveSystem.SavePlayer(this, slot);
    }
    public void LoadPlayer()
    {
        //moveplayer.MainCameraa.StartFade();
        currentSaveSlot = PlayerPrefs.GetInt("SaveSlot");
        string path = Application.persistentDataPath + $"/player.SaveFile{currentSaveSlot}.save";
        if (SceneManager.GetActiveScene().buildIndex != 0 && File.Exists(path))
        {
            
            PlayerData data = SaveSystem.LoadPlayer(currentSaveSlot);
            sceneid = data.sceneid;
            if (sceneid != SceneManager.GetActiveScene().buildIndex && SceneManager.GetActiveScene().buildIndex != 7)
            {
                SceneManager.LoadScene(sceneid);
            }
            if (sceneid == 7 && previousSceneid != 2)
            {
                sceneid = 2;
            }
            if (sceneid == 0)
            {
                sceneid = 1;
            }
            //События
            moveplayer.firstTime = data.firstTime;
            //Прокачка
            level[0] = data.itemLevel[0];
            level[1] = data.itemLevel[1];
            level[2] = data.itemLevel[2];
            level[3] = data.itemLevel[3];
            level[4] = data.itemLevel[4];
            //Предметы
            moveplayer.Amphibianbag = data.Amphibianbag;
            moveplayer.lizardkey = data.lizardkey;
            moveplayer.maxLight = data.maxLight;
            moveplayer.arcana = data.arcana;
            moveplayer.firstQuestHasPlayed = data.firstQuestHasPlayed;
            //Ресурсы
            moveplayer.storageKey = data.storageKey;
            moveplayer.recources = data.resources;
            dagger = data.dagger;
            potion = data.potion;
            potionLimit = data.potionLimit;
            //Навыки
            moveplayer.skillTreeManager.avaiblePoints = data.skillPoint;
            piercingBlowFinal = data.piercingBlowFinal;
            bluntImpactFinal = data.bluntImpactFinal;
            frostAttackFinal = data.frostAttackFinal;
            poisonedAttackFinal = data.poisonedAttackFinal;
            slashFinal = data.slashFinal;
            effectLevelBleed = data.effectLevelBleed;
            effectLevelPiercingBlow = data.effectLevelPiercingBlow;
            effectLevelDisorentation = data.effectLevelDisorentation;
            effectLevelPoisoned = data.effectLevelPoisoned;

            effectLevelIgnited = data.effectLevelIgnited;
            frozenSkillLevel = data.frozenSkillLevel;
            vampiricSkillLevel = data.vampiricSkillLevel;
            bloodyDischargeLevel = data.bloodyDischargeLevel;

            moveplayer.mainCameraa.firstTime = data.firstTime;
            moveplayer.mainCameraa.secondPhase = data.secondPhase;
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
            //GPT
            foreach (SkillSlotData dataSlot in data.savedSkills)
            {
                SkillSlot slot = allSkillslot.FirstOrDefault(s => s.skillID == dataSlot.skillID);
                if (slot != null)
                {
                    slot.currentLevel = dataSlot.currentLevel;
                    slot.isUnlocked = dataSlot.isUnlocked;
                    slot.UpdateUI(); 
                    slot.SendMessage("Unlock", SendMessageOptions.DontRequireReceiver);
                }
            }
            //Характеристик

            hpHeal += data.hpHeal;
            resistHeal += data.resistHeal;
            moveplayer.level = data.level;
            moveplayer.needXp = data.needXp;
            moveplayer.coin = data.coin;
            xp = data.xp;
            moveplayer.xp = data.xp;
            moveplayer.hp = data.hp;
            maxhp = data.maxhp;
            dmg = data.dmg;
            //Позиция
            previousSceneid = data.previousSceneid;
            if (SceneManager.GetActiveScene().buildIndex == 0)
            {
                campfire.x = 0;
                campfire.y = 0;
                campfire.z = 0;
            }
            else
            {
                campfire.x = data.xCampfire;
                campfire.y = data.yCampfire;
                campfire.z = data.zCampfire;
            }
            //Диалоги
            for (byte i = 0; i < moveplayer.dialogSaver.firstDialogsSaver.Length; i++)
            {
                moveplayer.dialogSaver.firstDialogsSaver[i] = data.firstDialogsSaver[i];
            }
            for (byte i = 0; i < moveplayer.dialogSaver.campFiresSaver.Length; i++)
            {
                moveplayer.dialogSaver.campFiresSaver[i] = data.campFiresSaver[i];
            }
            //moveplayer.lastCampfire = data.lastCampfire;
        }
        else if(File.Exists(path) == false)
        {
            Debug.Log("InPlayer");
            SavePlayer();
        }
    }
    public GameObject bloodSwordMenu;
    public override void unitUpdate()
    {
        if (sceneid == 0)
        {
            sceneid = 1;
        }
        if (targetUnit.hp <= 300 && bloodSwordMenu != null && targetUnit != null)
        {
            bloodSwordMenu.SetActive(true);
        }
        attackButtons[0].interactable = (stamina>= 60 && slashFinal) || (stamina >= 35 && slashFinal == false);
        attackButtons[1].interactable = piercingBlowFinal && final || (stamina >= 25);
        attackButtons[2].interactable = (stamina >= 40 && bluntImpactFinal) || (stamina >= 35 && bluntImpactFinal == false);
        attackButtons[3].interactable = dagger >= 1;
        attackButtons[4].interactable = stamina >= 20;
        attackButtons[5].interactable = potion >= 1;

        switch (arcana)
        {
            case 20:
                arcanaButtons[0].interactable = true;
                arcanaParticle[0].Play();
                if(frostAttackFinal == false)
                {
                    arcanaButtons[1].interactable = true;
                    arcanaParticle[1].Play();
                }
                break;
            case 30:
                arcanaButtons[2].interactable = arcana >= 30;
                arcanaParticle[2].Play();
                break;
            case 35:
                if (frostAttackFinal == true)
                {
                    arcanaButtons[1].interactable = true;
                    arcanaParticle[1].Play();
                }
                break;
            case 40:
                arcanaButtons[3].interactable = arcana >= 30;
                arcanaParticle[3].Play();
                break;
        }

        if (stamina >= 60 && slashFinal)
        {
            attackButtons[0].interactable = true;
        }
        else
        {
            attackButtons[0].interactable = false;
        }
        if (stamina >= 35)
        {
            attackButtons[0].interactable = true;
        }
        else
        {
            attackButtons[0].interactable = false;
        }
        sliders[0].value = stamina;
        sliders[0].maxValue = maxStamina;
        sliders[1].value = arcana;
        sliders[1].maxValue = arcanaMax;
        textResources[0].text = potion.ToString() + "/" + potionLimit.ToString();
        textResources[1].text = dagger.ToString() + "/6";
        textResources[2].text = resist.ToString();
        //textResources[2].text = heart.ToString();
        if (blocked)
        {
            anim.SetBool("ProtectIdle", true);
        }
        else
        {
            anim.SetBool("Idle", true);
        }
        textStamina.text = stamina.ToString();
        textHP.text = hp.ToString();
        textAcana.text = arcana.ToString();
        hpslider.value = hp;
        hpslider.maxValue = maxhp;
        if(effectLevelBleed >= 1)
        {
            attackButtons[0].gameObject.SetActive(true);
        }
        else
        {
            attackButtons[0].gameObject.SetActive(false);
        }
        if (effectLevelPiercingBlow >= 1)
        {
            attackButtons[1].gameObject.SetActive(true);
        }
        else
        {
            attackButtons[1].gameObject.SetActive(false);
        }
        if (effectLevelDisorentation >= 1)
        {
            attackButtons[2].gameObject.SetActive(true);
        }
        else
        {
            attackButtons[2].gameObject.SetActive(false);
        }
        if (effectLevelPoisoned >= 1)
        {
            attackButtons[3].gameObject.SetActive(true);
        }
        else
        {
            attackButtons[3].gameObject.SetActive(false);
        }

        if(effectLevelIgnited >= 1)
        {
            arcanaButtons[0].gameObject.SetActive(true);
        }
        else
        {
            arcanaButtons[0].gameObject.SetActive(false);
        }
        if (frozenSkillLevel >= 1)
        {
            arcanaButtons[1].gameObject.SetActive(true);
        }
        else
        {
            arcanaButtons[1].gameObject.SetActive(false);
        }
        if(vampiricSkillLevel >= 1)
        {
            arcanaButtons[2].gameObject.SetActive(true);
        }
        else
        {
            arcanaButtons[2].gameObject.SetActive(false);
        }
        if(bloodyDischargeLevel >= 1)
        {
            arcanaButtons[3].gameObject.SetActive(true);
        }
        else
        {
            arcanaButtons[3].gameObject.SetActive(false);
        }
        
        if (stamina >= 100)
        {
            stamina = 100;
        }
    }
}