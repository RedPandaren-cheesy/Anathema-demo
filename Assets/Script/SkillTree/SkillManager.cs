using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillManager : MonoBehaviour
{
    public Player player;
    //public GameObject[] playespells;
    private void OnEnable()
    {
        SkillSlot.OnAbilityPointSpent += HandleAbilityPointSpent;
    }
    private void OnDisable()
    {
        SkillSlot.OnAbilityPointSpent -= HandleAbilityPointSpent;
    }
    
    private void HandleAbilityPointSpent(SkillSlot slot)
    {
        string skillName = slot.skillSO.skillName;

        switch (skillName)
        {
            case "Slash":
                player.effectLevelBleed += 1;
                break;
            case "PiercingBlow":
                player.effectLevelPiercingBlow += 1;
                break;
            case "BluntImpact":
                player.effectLevelDisorentation += 1;
                break;
            case "PoisonedAttack":
                player.effectLevelPoisoned += 1;
                break;
                //Upgrades
            case "UpgradeSlash":
                player.effectLevelBleed += 1;
                break;
            case "UpgradePiercingBlow":
                player.effectLevelPiercingBlow += 1;
                break;
            case "UpgradeBluntImpact":
                player.effectLevelDisorentation += 1;
                break;
            case "UpgradePoisonedAttack":
               player.effectLevelPoisoned += 1;
                break;
                //finalUpgrades
            case "FinalUpgradeSlash":
                player.slashFinal = true;
                break;
            case "FinalUpgradePiercingBlow":
                player.piercingBlowFinal = true;
                break;
            case "FinalUpgradeBluntImpact":
                player.bluntImpactFinal = true;
                break;
            case "FinalUpgradePoisonedAttack":
                player.poisonedAttackFinal = true;
                break;
            default:
                Debug.LogWarning("Unknown skill:" + skillName);
                break;
        }
    }
}
