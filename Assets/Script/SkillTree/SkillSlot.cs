using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Linq;

public class SkillSlot : MonoBehaviour
{
    public List<SkillSlot> prerequisiteSkillSlots;
    public SkillSO skillSO;

    public int currentLevel;
    public bool isUnlocked;
    public string skillID;
    public Button skillButton;
    public Image skillIcon;
    public TMP_Text skillLevelText;

    public static event Action<SkillSlot> OnAbilityPointSpent;
    public static event Action<SkillSlot> OnSkillMaxed;
    private SkillTreeManager skillManager;
    private void OnValidate()
    {
        if(skillSO != null && skillLevelText != null)
        {
            UpdateUI(); 
        }
    }
    private void Update()
    {
        if (prerequisiteSkillSlots.Count == 0)
        {
            Unlock();
        }
    }
    private void Start()
    {
        skillManager = FindObjectOfType<SkillTreeManager>();
    }

    public void TryUpgradeSkill()
    {
        if(isUnlocked && skillManager.avaiblePoints >= skillSO.maxlevel)//условие
        {
            Debug.Log("TryUpgrade ");
            currentLevel++;//Повышение уровня?
            //NotTested
            OnAbilityPointSpent?.Invoke(this);

            if (currentLevel >= skillSO.maxlevel)//условие
            {
                 OnSkillMaxed?.Invoke(this);
            }
            //NotTested
            UpdateUI();//сылка на метод для обновления интерфейса
        }
    }

    public bool CanUnlockSkill()
    {
        if (!prerequisiteSkillSlots.Any())
        {
            return false;
        }
        foreach (SkillSlot slot in prerequisiteSkillSlots)
        {
            if (!slot.isUnlocked || slot.currentLevel < slot.skillSO.maxlevel)
            {
                return false;
            }
        }
        return true;
    }

    public void Unlock()
    {
        isUnlocked = true;
        UpdateUI();
    }

    public void UpdateUI()//ИЗНАЧАЛЬНО PRIVATE
    {
        skillIcon.sprite = skillSO.skillIcon;
        if(isUnlocked)
        {
            skillButton.interactable = true;
            skillLevelText.text = "Нужно: " + skillSO.maxlevel.ToString();
            skillIcon.color = Color.white;
        }
        else if(currentLevel == skillSO.maxlevel && isUnlocked)
        {
            skillLevelText.text = "Изучено" + skillSO.maxlevel.ToString();
        }
        else
        {
            skillButton.interactable = false;
            skillLevelText.text = "";
            skillIcon.color = Color.grey;
        }
    }
}
