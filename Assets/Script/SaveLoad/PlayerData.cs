using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PlayerData
{
    //События
    public bool firstTime;
    //Задания
    public List<QuestData> savedQuests = new List<QuestData>();
    //public QuestGiver questGiver;
    //public Quest[] quest;
    //Предметы
    public int[] itemLevel;
    public bool maxLight;
    public bool book;
    public bool fencing;
    public bool lizardkey;
    public bool Amphibianbag;
    public bool arcana;
    //Ресурсы
    public int resources;
    public int dagger;
    public int potion;
    public int potionLimit;
    //Сцена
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
    public bool piercingBlowFinal = false;
    //Характеристика
    public int dmg;
    public int maxhp;
    public int hp;
    public int xp;
    public int needXp;
    public int coin;
    public int level;
    //Позиция
    public float[] position;
    public PlayerData(Player player)
    {
        firstTime = player.moveplayer.firstTime;
        //Предметы
        itemLevel = new int[5];
        Amphibianbag = player.moveplayer.Amphibianbag;
        lizardkey = player.moveplayer.lizardkey;
        book = player.moveplayer.book;
        fencing = player.moveplayer.fencing;
        maxLight = player.moveplayer.maxLight;
        //Задания
        foreach (Quest quest in player.moveplayer.activeQuests)
        {
            savedQuests.Add(new QuestData(quest));
        }

        //activeQuests = player.moveplayer.activeQuests;
        //Ресурсы
        dagger = player.dagger;
        potion = player.potion;
        potionLimit = player.potionLimit;
        resources = player.moveplayer.recources;
        //Сцена
        sceneid = player.sceneid;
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
        effectLevelBleed = player.effectLevelBleed;
        effectLevelPiercingBlow = player.effectLevelPiercingBlow;
        effectLevelDisorentation = player.effectLevelDisorentation;
        effectLevelIgnited = player.effectLevelIgnited;
        effectLevelPoisoned = player.effectLevelPoisoned;

        //Характеристика
        level = player.moveplayer.level;
        needXp = player.moveplayer.needXp;
        coin = player.moveplayer.coin;
        xp = player.xp;
        hp = player.moveplayer.hp;
        maxhp = player.maxhp;
        dmg = player.dmg;
        //Позиция
        //position = new float[3];
        //position[0] = player.moveplayer.transform.position.x;
        //position[1] = player.moveplayer.transform.position.y;
        //position[2] = player.moveplayer.transform.position.z;
    }
}
