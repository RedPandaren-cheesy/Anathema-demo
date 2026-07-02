using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class Enemy : Ability
{
    public bool blockedSpell;
    public bool healSpell;
    public bool disorintationAttack;
    public bool poisonedAttack;
    public bool BleedAttack;
    public bool piercingblow;
    public bool ignititedAttack;
    public bool frozenAttack;
    public bool Arcanainfection;
    public bool ArcanaBloodLightning;
    public bool explosion;
    public string enemyName;
    public int gold;
    public GameObject battleNote;
    public bool finalBoss;
    private void Start()
    {
        if(SceneManager.GetActiveScene().buildIndex == 1)
        {
            maxhp -= 10;
            dmg -= 5;
        }
        else if (SceneManager.GetActiveScene().buildIndex == 4)
        {
            maxhp += 40;
            hp += 40;
            dmg += 5;
            maxStamina += 15;
            stamina += 15;
            xp += 30;
        }
        hp = maxhp;
    }
    public override void unitUpdate()
    {
        actionsText = battleManager.player.actionsText;
        if(parryTrigger)
        {
            Debug.Log("HasParry");
            anim.SetBool("ParryIdle", false);
            anim.SetTrigger("Parry");
            stateParry = false;
            parryTrigger = false;
        }
    }
    public void EnemyTurn()
    {
        Debug.Log("enemyturn");
        nameUnit = enemyName;
        if(parrySpell && stateParry)
        {
            actionsText.text = enemyName + ":парирует";
            anim.SetBool("ParryIdle", false);
        }
        if (blockedSpell)
        {
            anim.SetBool("ProtectIdle", false);
        }
        if (battleManager.Eturn == false)
        {
            return;
        }
        else if (hp <= 20 && explosion)
        {
            actionsText.text = enemyName + ":взрывается";
            anim.SetTrigger("Explosion");
            StartCoroutine(DestroyTimer());
        }
        else if (healSpell == true && battleManager.player.dmg >= hp && potion > 0)//Отхил
        {
            heal();
        }
        else if (poisonedAttack && dagger > 0 && battleManager.player.effects[Effects.POISONED] == 0)//Отравляющий удар
        {
            PoisonedAttack();
        }
        else if (arcana >= 40 && Arcanainfection)//Инфекционная атака
        {
            InfectionAttack();
        }

        else if (arcana >= 30 && ArcanaBloodLightning && hp < maxhp - 20)//Аттака с вампиризмом
        {
            VampiricAttack();
        }

        else if (arcana >= 20 && ignititedAttack && battleManager.player.effects[Effects.IGNITED] == 0)//Эффект воспламенения
        {
            Debug.Log("ignite");
            IgnitedAttack();
        }

        else if (arcana >= 45 && frostAttackFinal && battleManager.player.effects[Effects.FROZEN] == 0 || arcana >= 40 && frozenAttack && battleManager.player.effects[Effects.FROZEN] == 0)//Эффект заморозки
        {
            Debug.Log("frozen");
            FrostAttack();
        }

        else if (piercingblow && stamina >= 25 && battleManager.player.resist > 10 || piercingBlowFinal && targetUnit.resist > 10)//Колющий удар
        {
            Piercingblow();
        }

        else if (BleedAttack && stamina >= 45 && battleManager.player.effects[Effects.BLEED] == 0 || stamina >= 60 && slashFinal)//Удар с кровотечением
        {
            Slash();
        }

        else if (disorintationAttack && stamina >= 35 && battleManager.player.effects[Effects.DISORENTATION] == 0 || bluntImpactFinal && stamina >= 35 && battleManager.player.effects[Effects.DISORENTATION] == 0)//Дизорентирующий удар
        {
            BluntImpact();
        }

        else if(stamina >= 20)//Обычный удар
        {
            Attack();
        }

        else//Восстановление стамины
        {
            if (blockedSpell == true)//Блок
            {
                Block();
            }
            else if (parrySpell)
            {
                stamina += restoredStamina;
                actionsText.text = enemyName + ":Готовится к парированию";
                anim.SetBool("ParryIdle", true);
                stateParry = true;
                StartCoroutine(AttackReload());
            }
            else
            {
                Restorestamina();
            }
        }

    }
    IEnumerator DestroyTimer()
    {
        yield return new WaitForSeconds(0.5f);
        hp -= 20;
        battleManager.player.Damage(20);
    }
    IEnumerator AttackReload()
    {
        yield return new WaitForSeconds(2f);
        battleManager.NextTurn();
    }
}
