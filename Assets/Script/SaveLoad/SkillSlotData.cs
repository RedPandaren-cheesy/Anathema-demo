using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SkillSlotData
{
    public string skillID;
    public int currentLevel;
    public bool isUnlocked;

    public SkillSlotData() { }

    // ✅ Конструктор с параметром — используешь для копирования данных
    public SkillSlotData(SkillSlot slot)
    {
        skillID = slot.skillID;
        //skillName = slot.skillSO.name;
        currentLevel = slot.currentLevel;
        isUnlocked = slot.isUnlocked;
    }
    //public SkillSlotData(SkillSlot slot)
    //{
        //skillName = slot.skillSO.name;
        //currentLevel = slot.currentLevel;
        //isUnlocked = slot.isUnlocked;
    //}
}
