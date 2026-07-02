using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ability : Unit
{
    public int dagger;
    public int potionLimit = 3;
    public int potion;
    [SerializeField] public bool final = true;
    public static int resistAttack = 20;
    public void Attack()
    {
        if (stamina >= 20)
        {
            stamina -= 20;
            Miss = Random.Range(0, missMax);
            anim.SetTrigger("DefaultAttack");
            actionsText.text = nameUnit + " Атакует:Промах";
            if (Miss >= 5)
            {
                actionsText.text = nameUnit + " Атакует:Попадание";
                targetUnit.Damage(dmg);
            }
            battleManager.NextTurn();
        }
    }
    public override void unitUpdate()
    {

    }
    public void Block()
    {
        stamina += 15;
        actionsText.text = nameUnit + " :Ставит блок";
        anim.SetTrigger("TakeProtect");
        battleManager.NextTurn();
        StartCoroutine(WaitForBlock());
    }
    IEnumerator WaitForBlock()
    {
        yield return new WaitForSeconds(1f);
        blocked = true;
        resist += resistHeal;
        anim.SetBool("ProtectIdle", true);
    }

    public void Restorestamina()
    {
        anim.SetTrigger("Rest");
        actionsText.text = nameUnit + " :Переводит дух";
        stamina += restoredStamina;
        arcana += 5;
        battleManager.NextTurn();
    }
    public void heal()
    {
        if (potion >= 1)
        {
            anim.SetTrigger("Heal");
            stamina += 15;
            actionsText.text = nameUnit + " :Восстанавливает здоровье";
            hp += hpHeal;
            potion -= 1;
            arcana += 10;
            battleManager.NextTurn();
        }
    }
    public void IgnitedAttack()
    {
        if (arcana >= 20)
        {
            anim.SetTrigger("FireAttack");
            arcana -= 20;
            Miss = Random.Range(0, missMax);
            actionsText.text = nameUnit + " Огнненая атака:Промах";
            if (Miss >= 5)
            {
                targetUnit.Damage(0);
                actionsText.text = nameUnit + " Огнненая атака:Попадание";
                targetUnit.IncreaseEffect(Effects.IGNITED, effectLevelIgnited + 1);
            }
            battleManager.NextTurn();
        }
    }
    public void FrostAttack()
    {
        if (frostAttackFinal && arcana >= 35)
        {
            anim.SetTrigger("IceAttack");
            arcana -= 35;
            Miss = Random.Range(0, missMax);
            actionsText.text = nameUnit + " Замораживающая атака:Промах";
            if (Miss >= 5)
            {
                targetUnit.resist -= 100;
                targetUnit.Damage(0);
                actionsText.text = nameUnit + " Замораживающая атака:Попадание";
                targetUnit.IncreaseEffect(Effects.FROZEN, 3);
            }
        }
        else if (arcana >= 35)
        {
            anim.SetTrigger("IceAttack");
            arcana -= 30;
            Miss = Random.Range(0, missMax);
            actionsText.text = nameUnit + " Замораживающая атка:Промах";
            if (Miss >= 5)
            {
                targetUnit.resist -= 15 * frozenSkillLevel;
                targetUnit.Damage(0);
                actionsText.text = nameUnit + " Замораживающая атака:Попадание";
                targetUnit.IncreaseEffect(Effects.FROZEN, 2);
            }
            battleManager.NextTurn();
        }
    }
    public void InfectionAttack()
    {
        if (arcana >= 40)
        {
            anim.SetTrigger("PercentAttack");
            arcana -= 40;
            Miss = Random.Range(0, missMax);
            actionsText.text = nameUnit + " Кровавая атака:Промах";
            if (Miss >= 20)
            {
                targetUnit.Damage(0);
                actionsText.text = nameUnit + " Кровавая атака:Попадание";
                targetUnit.hp -= (int)(battleManager.enemy.maxhp * 0.10f * bloodyDischargeLevel);
            }
            battleManager.NextTurn();
        }
    }
    /*public void AlternativeInfectionAttack()
    {
        if (arcana >= 50)
        {
            arcana -= 50;
            Miss = Random.Range(0, missMax);
            actionsText.text = nameUnit + ":Промах";
            if (Miss >= 10)
            {
                targetUnit.Damage(0);
                actionsText.text = nameUnit + ":Попадание";
                targetUnit.IncreaseEffect(Effects.INFECTRED, 2);
            }
            battleManager.NextTurn();
        }
    }*/
    public void VampiricAttack()
    {
        if (arcana >= 30)
        {
            anim.SetTrigger("VampiricAttack");
            arcana -= 30;
            Miss = Random.Range(0, missMax);
            actionsText.text = nameUnit + " Вампирская атака:Промах";
            if (Miss >= 5)
            {
                targetUnit.Damage(0);
                actionsText.text = nameUnit + " Вампирская атака:Попадание";
                targetUnit.Damage(10 * vampiricSkillLevel);
                hp += 10 * vampiricSkillLevel;
            }
            battleManager.NextTurn();
        }
    }
    /*
    public void ArcanicAdrenaline()
    {
        if (arcana >= 10 && heart >= 1)
        {
            arcana -= 10;
            stamina += 50;
            heart -= 1;
        }
    }
    public void BloodTransfusion()
    {
        if (hp >= 20 && heart >= 1)
        {
            hp -= 20;
            arcana += 60;
            heart -= 1;
        }
    }
    */
    

    public void Slash()
    {
        if (stamina >= 60 && slashFinal)
        {
            actionsText.text = nameUnit + " Рубящий удар:Промах";
            anim.SetTrigger("SlashAttack");
            stamina -= 60;
            Miss = Random.Range(0, missMax);
            int d20 = Random.Range(0, 20);
            if (Miss >= 5)
            {
                actionsText.text = nameUnit + "Рубящий удар:Попадание ";
                targetUnit.Damage(60);
            }
            battleManager.NextTurn();
        }
        else if (stamina >= 45 && slashFinal == false)
        {
            actionsText.text = nameUnit + " Рубящий удар:Промах";
            anim.SetTrigger("SlashAttack");
            stamina -= 45;
            Miss = Random.Range(0, missMax);
            if (Miss >= 10) //&& battleManager.enemy)
            {
                //battleManager.enemy.Damage(0);
                targetUnit.Damage(0);
                actionsText.text = nameUnit + " Рубящий удар:Попадание";
                targetUnit.IncreaseEffect(Effects.BLEED, 2);
            }
            battleManager.NextTurn();
        }
    }

    public void Piercingblow()
    {
        if (piercingBlowFinal && final)
        {
            anim.SetTrigger("DefaultAttack");
            Miss = Random.Range(0, missMax);
            actionsText.text = nameUnit + " Колющий удар:Промах";
            if (Miss >= 21)
            {
                actionsText.text = nameUnit + " Колющий удар:Попадание";
                targetUnit.resist -= resistAttack * effectLevelPiercingBlow;
                targetUnit.Damage(dmg);
            }
            final = false;
        }
        else if (stamina >= 25)
        {
            Miss = Random.Range(0, missMax);
            actionsText.text = nameUnit + " Колющий удар:Промах";
            stamina -= 25;
            if (Miss >= 21)
            {
                actionsText.text = nameUnit + " Колющий удар:Попадание";
                anim.SetTrigger("DefaultAttack");
                battleManager.enemy.resist -= resistAttack * effectLevelPiercingBlow;
                targetUnit.Damage(dmg);
            }
            battleManager.NextTurn();
        }
    }

    public void PoisonedAttack()
    {
        if (poisonedAttackFinal && dagger >= 1)
        {
            anim.SetTrigger("PoisonedAttack");
            Miss = Random.Range(0, missMax);
            if (Miss >= 10)
            {
                targetUnit.Damage(15);
                actionsText.text = nameUnit + " Отравленная атака:Попадание";
                targetUnit.IncreaseEffect(Effects.POISONED, 4);
            }
            battleManager.NextTurn();
        }
        else if (dagger >= 1 && poisonedAttackFinal == false)
        {
            dagger -= 1;
            anim.SetTrigger("PoisonedAttack");
            actionsText.text = nameUnit + " Отравленная атака:Промах";
            //stamina -= 25;
            Miss = Random.Range(0, missMax);
            if (Miss >= 20)
            {
                targetUnit.Damage(10);
                actionsText.text = nameUnit + " Отравленная атака:Попадание";
                targetUnit.IncreaseEffect(Effects.POISONED, 2);
            }
            battleManager.NextTurn();
        }
    }

    public void BluntImpact()
    {
        if (bluntImpactFinal && stamina >= 35)
        {
            anim.SetTrigger("BluntImpact");
                actionsText.text = nameUnit + " Тяжёлый удар:Промах";
                stamina -= 30;
                Miss = Random.Range(0, missMax);
                if (Miss >= 10)
                {
                    targetUnit.Damage(20);
                    actionsText.text = nameUnit + " Тяжёлый удар:Попадание";
                    targetUnit.IncreaseEffect(Effects.DISORENTATION, 4);
                }
            battleManager.NextTurn();
        }
        if (stamina >= 35)
        {
            anim.SetTrigger("BluntImpact");
            actionsText.text = nameUnit + " Тяжёлый удар:Промах";
            stamina -= 30;
            Miss = Random.Range(0, missMax);
            if (Miss >= 10)
            {
                targetUnit.Damage(10);
                actionsText.text = nameUnit + " Тяжёлый удар:Попадание";
                targetUnit.IncreaseEffect(Effects.DISORENTATION, 2);
            }
            battleManager.NextTurn();
        }
    }
}
