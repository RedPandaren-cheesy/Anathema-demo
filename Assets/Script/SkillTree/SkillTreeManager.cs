using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class SkillTreeManager : MonoBehaviour
{
    private UIManager uiManager;
    public SkillSlot[] skillSlots;
    public Text pointsText;
    public int avaiblePoints;
    //public SkillSlot[] allSkillSlots;//GPT
    private void OnEnable()
    {
        SkillSlot.OnAbilityPointSpent += HandleAbilityPointsSpent;
        SkillSlot.OnSkillMaxed += HandleSkillMaxed;
    }

    private void OnDisable()
    {
        SkillSlot.OnAbilityPointSpent -= HandleAbilityPointsSpent;
        SkillSlot.OnSkillMaxed -= HandleSkillMaxed;
    }
    private void Update()
    {
        pointsText.text = "Очки навыков: " + avaiblePoints;
    }
    //GPT
    public void RefreshSkills()
    {
        Debug.Log("REFRESH");
        foreach (SkillSlot skillSlot in skillSlots)
        {
            if (skillSlot.currentLevel > 0)
            {
                avaiblePoints += skillSlot.currentLevel;
            }
        }
        foreach (SkillSlot skillSlot in skillSlots)
        {
            skillSlot.currentLevel = 0;
            skillSlot.isUnlocked = false;
            skillSlot.UpdateUI();
        }
        //avaiblePoints += uiManager.player.level;
    }
    /*
    public void LoadSkills(List<SkillSlotData> savedSkills)
    {
        foreach (SkillSlot slot in allSkillSlots)
        {
            slot.currentLevel = 0;
            slot.isUnlocked = false;
        }

        foreach (SkillSlotData data in savedSkills)
        {
            SkillSlot slot = allSkillSlots.FirstOrDefault(s => s.skillSO.name == data.skillID);
            if (slot != null)
            {
                slot.currentLevel = data.currentLevel;
            }
        }

        bool progress;
        do
        {
            progress = false;
            foreach (SkillSlotData data in savedSkills)
            {
                SkillSlot slot = allSkillSlots.FirstOrDefault(s => s.skillSO.name == data.skillID);
                if (slot != null && data.isUnlocked && !slot.isUnlocked)
                {
                    if (!slot.prerequisiteSkillSlots.Any() || slot.CanUnlockSkill())
                    {
                        slot.Unlock();
                        progress = true;
                    }
                }
            }
        } while (progress);
    }
    //GPT
    */
    private void HandleAbilityPointsSpent(SkillSlot skillSlot)
    {
        if(avaiblePoints > 0)
        {
            UpdateAbilityPoints(-1);
        }
    }

    private void HandleSkillMaxed(SkillSlot skillSlot)
    {
        Debug.Log(skillSlots.Length); 
        foreach (SkillSlot slot in skillSlots)
        {
            //slot.Unlock();
            if (!slot.isUnlocked && slot.CanUnlockSkill())
            {
                slot.Unlock();
            }
        }
    }
    private void Start()
    {
        uiManager = GetComponent<UIManager>();
        foreach (SkillSlot slot in skillSlots)
        {
            //slot.skillButton.onClick.AddListener(slot.TryUpgradeSkill);
            slot.skillButton.onClick.AddListener(() => CheckAvaiblePoints(slot));
        }
        UpdateAbilityPoints(0);
    }

    private void CheckAvaiblePoints(SkillSlot slot)
    {
        if (avaiblePoints > 0)
        {
            slot.TryUpgradeSkill();
        }
    }
    public void UpdateAbilityPoints(int amount)
    {
        avaiblePoints += amount;
    }
}
