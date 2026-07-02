using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PlayerData
{
    //События
    public bool secondPhase;
    public bool firstTime;
    //Задания
    public List<QuestData> savedQuests = new List<QuestData>();
    //Предметы
    public bool firstQuestHasPlayed;
    public int[] itemLevel;
    public bool maxLight;
    public bool lizardkey;
    public bool Amphibianbag;
    public bool arcana;
    //Ресурсы
    public int resources;
    public int dagger;
    public int potion;
    public int potionLimit;
    //Сцена
    public int previousSceneid;
    public int sceneid;
    //Навыки
    //GPT
    public List<SkillSlotData> skillSlotStates = new List<SkillSlotData>();
    public List<SkillSlotData> savedSkills = new List<SkillSlotData>();
    public SkillSlot[] allSkillslot;

    //GPT
    public int skillPoint;

    public int effectLevelIgnited;
    public int effectLevelPoisoned;
    public int effectLevelDisorentation;
    public int effectLevelBleed;
    public int effectLevelPiercingBlow;
    public int vampiricSkillLevel;
    public int frozenSkillLevel;
    public int bloodyDischargeLevel;
    public bool frostAttackFinal = false;
    public bool piercingBlowFinal = false;
    public bool bluntImpactFinal = false;
    public bool slashFinal = false;
    public bool poisonedAttackFinal;
    //Характеристика
    public int hpHeal;
    public int resistHeal;
    public int dmg;
    public int maxhp;
    public int hp;
    public int xp;
    public int needXp;
    public int coin;
    public int level;
    //Позиция
    public float xCampfire;
    public float yCampfire;
    public float zCampfire;

    public bool storageKey;
    //Диалоги
    public bool[] firstDialogsSaver = new bool[7];
    public bool[] campFiresSaver = new bool[14];
    public PlayerData(Player player)
    {
        //Vector3 vectorPosition = player.moveplayer.transform.position;
        if(player.moveplayer.lastCampfire != null)
        {
            xCampfire = player.moveplayer.lastCampfire.transform.position.x;
            yCampfire = player.moveplayer.lastCampfire.transform.position.y;
            zCampfire = player.moveplayer.lastCampfire.transform.position.z;
        }
        firstTime = player.moveplayer.mainCameraa.firstTime;
        //Предметы
        itemLevel = new int[5];
        itemLevel[0] = player.level[0];
        itemLevel[1] = player.level[1];
        itemLevel[2] = player.level[2];
        itemLevel[3] = player.level[3];
        itemLevel[4] = player.level[4];

        Amphibianbag = player.moveplayer.Amphibianbag;
        lizardkey = player.moveplayer.lizardkey;
        maxLight = player.moveplayer.maxLight;
        storageKey = player.moveplayer.storageKey;
        //Задания
        foreach (Quest quest in player.moveplayer.activeQuests)
        {
            savedQuests.Add(new QuestData(quest));
        }

        //activeQuests = player.moveplayer.activeQuests;
        //Ресурсы
        firstQuestHasPlayed = player.moveplayer.firstQuestHasPlayed;
        arcana = player.moveplayer.arcana;
        dagger = player.dagger;
        potion = player.potion;
        potionLimit = player.potionLimit;
        resources = player.moveplayer.recources;
        //Сцена
        previousSceneid = player.previousSceneid;
        sceneid = player.sceneid;
        secondPhase = player.moveplayer.mainCameraa.secondPhase;
        //Навыки
        //GPT
        foreach (SkillSlot slot in player.allSkillslot)
        {
            savedSkills.Add(new SkillSlotData(slot));
        }

        foreach (SkillSlot slot in player.allSkillslot)
        {
            SkillSlotData slotData = new SkillSlotData
            {
                currentLevel = slot.currentLevel,
                isUnlocked = slot.isUnlocked
            };
            skillSlotStates.Add(slotData);
        }
        //GPT

        //allSkillslot = new SkillSlot[20];
        //for (int i = 0; i < allSkillslot.Length; i++)
        //{
        //allSkillslot[i] = player.allSkillslot[i];
        //if (allSkillslot[i] != null && allSkillslot[i].isUnlocked && player.allSkillslot[i] != null)
        //{
        //allSkillslot[i].currentLevel = player.allSkillslot[i].currentLevel;
        //}
        //}
        skillPoint = player.moveplayer.skillTreeManager.avaiblePoints;

        piercingBlowFinal = player.piercingBlowFinal;
        bluntImpactFinal = player.bluntImpactFinal;
        frostAttackFinal = player.frostAttackFinal;
        poisonedAttackFinal = player.poisonedAttackFinal;
        slashFinal = player.slashFinal;

        effectLevelBleed = player.effectLevelBleed;
        effectLevelPiercingBlow = player.effectLevelPiercingBlow;
        effectLevelDisorentation = player.effectLevelDisorentation;
        effectLevelPoisoned = player.effectLevelPoisoned;

        effectLevelIgnited = player.effectLevelIgnited;
        frozenSkillLevel = player.frozenSkillLevel;
        vampiricSkillLevel = player.vampiricSkillLevel;
        bloodyDischargeLevel = player.bloodyDischargeLevel;

        //Характеристика
        hpHeal = player.hpHeal;
        resistHeal = player.resistHeal;
        level = player.moveplayer.level;
        needXp = player.moveplayer.needXp;
        coin = player.moveplayer.coin;
        xp = player.xp;
        hp = player.moveplayer.hp;
        maxhp = player.maxhp;
        dmg = player.dmg;
        //Диалоги
        for (byte i = 0; i < player.moveplayer.dialogSaver.firstDialogsSaver.Length; i++)
        {
            firstDialogsSaver[i] = player.moveplayer.dialogSaver.firstDialogsSaver[i];
        }
        for (byte i = 0; i < player.moveplayer.dialogSaver.campFiresSaver.Length; i++)
        {
            campFiresSaver[i] = player.moveplayer.dialogSaver.campFiresSaver[i];
        }
    }
}
