using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class Enemy : Unit
{
    public bool blockedSpell;
    public bool healSpell;
    public bool disorintationAttack;
    public bool PoisonedAttack;
    public bool BleedAttack;
    public bool Piercingblow;
    public bool ignititedAttack;
    public bool frozenAttack;
    public bool Arcanainfection;
    public bool ArcanaBloodLightning;
    public bool explosion;
    public string enemyName;
    public int gold;
    public Text actionsText;
    public Animator anim;
    public GameObject battleNote;
    private GameObject[] battleJournal;
    public override void unitUpdate()
    {
        actionsText = battleManager.player.actionsText;
        if(parryTrigger)
        {
            Debug.Log("анимация парирования");
            anim.SetBool("ParryIdle", false);
            anim.SetTrigger("Parry");
            stateParry = false;
            parryTrigger = false;
        }
    }
    public void EnemyTurn()
    {
        if(parrySpell)
        {
            actionsText.text = enemyName + ":парирует";
            anim.SetBool("ParryIdle", false);
        }
        if(blockedSpell)
        {
            anim.SetBool("ProtectIdle", false);
        }
        Debug.Log("EnemyTurn");
        if (battleManager.Eturn == false)
        {
            return;
        }
        //else if (arcana >= 30 && ArcanaBloodLightning)//Аттака с вампиризмом
        //{
        //    arcana -= 30;
        //    battleManager.player.Damage(15);
        //    hp += 15;
        //    StartCoroutine(AttackReload());
        //}
        else if (hp <= 20 && explosion)
        {
            actionsText.text = enemyName + ":взрывается";
            anim.SetTrigger("Explosion");
            StartCoroutine(DestroyTimer());
        }
        else if (healSpell == true && battleManager.player.dmg >= hp)//Отхил
        {
            actionsText.text = enemyName + ":восстанвливает здоровье";
            anim.SetTrigger("Heal");
            hp += hpHeal;
            healSpell = false;
            StartCoroutine(AttackReload());
        }
        else if (arcana >= 50 && Arcanainfection)//Инфекционная атака
        {
            actionsText.text = enemyName + ": заражает инфекцией: промах";
            arcana -= 50;
            //anim.SetTrigger("InfectionAttack");
            Miss = Random.Range(0, missMax);
            if (Miss >= 5)
            {
                actionsText.text = enemyName + ": заражает инфекцией: попадание";
                battleManager.player.hp -= Mathf.Min(battleManager.player.maxhp, battleManager.player.maxhp - battleManager.player.hp) / 20;
            }
            StartCoroutine(AttackReload());
        }

        else if (arcana >= 30 && ArcanaBloodLightning && hp < maxhp - 20)//Аттака с вампиризмом
        {
            actionsText.text = enemyName + ": поглащает оз: промах";
            arcana -= 30;
            //anim.SetTrigger("BloodAttack");
            Miss = Random.Range(0, missMax);
            if (Miss >= 5)
            {
                actionsText.text = enemyName + ": поглащает оз: попадание";
                battleManager.player.Damage(20);
                hp += 20;
            }
            StartCoroutine(AttackReload());
        }

        else if (arcana >= 20 && ignititedAttack && battleManager.player.effects[Effects.IGNITED] == 0)//Эффект воспламенения
        {
            actionsText.text = enemyName + ":стреляет из пушки:Промах";
            arcana -= 20;
            Miss = Random.Range(0, missMax);
            //anim.SetTrigger("FireAttack");
            if (Miss >= 5)
            {
                actionsText.text = ":стреляет из пушки:Попадание";
                battleManager.player.IncreaseEffect(Effects.IGNITED, 2 + effectLevelIgnited);

            }
            StartCoroutine(AttackReload());
        }

        else if (arcana >= 30 && frozenAttack && battleManager.player.effects[Effects.FROZEN] == 0)//Эффект заморозки
        {
            actionsText.text = enemyName + ":замораживает: Промах";
            arcana -= 30;
            //anim.SetTrigger("IceAttack");
            Miss = Random.Range(0, missMax);
            if (Miss >= 5)
            {
                actionsText.text = enemyName + ":замораживает: Попадание";
                battleManager.player.IncreaseEffect(Effects.FROZEN, 2);
            }
            StartCoroutine(AttackReload());
        }

        else if (Piercingblow && stamina >= 30 && battleManager.player.resist >= 1)//Колющий удар
        {
            anim.SetTrigger("DefaultAttack");
            stamina -= 25;
            Miss = Random.Range(0, missMax);
            actionsText.text = enemyName + ":колющий удар"+":промах";
            if (Miss >= 10)
            {
                actionsText.text = enemyName + ":колющий удар" + ":попадание";
                battleManager.player.resist -= 20;
                battleManager.player.Damage(10);
            }
            StartCoroutine(AttackReload());
        }

        else if (BleedAttack && stamina >= 40 && battleManager.player.effects[Effects.BLEED] == 0)//Удар с кровотечением
        {
            anim.SetTrigger("SlashAttack");
            stamina -= 30;
            Miss = Random.Range(0, missMax);
            actionsText.text = enemyName + ":режущий удар" + ":промах";
            if (Miss >= 10)
            {
                battleManager.player.Damage(0);
                actionsText.text = enemyName + ":режущий удар" + ":попадание";
                battleManager.player.IncreaseEffect(Effects.BLEED, 2);
            }
            StartCoroutine(AttackReload());
        }

        else if (disorintationAttack && stamina >= 25 && battleManager.player.effects[Effects.DISORENTATION] == 0)//Дизорентирующий удар
        {
            anim.SetTrigger("disorintationAttack");
            stamina -= 25;
            Miss = Random.Range(0, missMax);
            actionsText.text = enemyName + ":тяжёлый удар" + ":промах";
            if (Miss >= 10)
            {
                battleManager.player.Damage(0);
                actionsText.text = enemyName + ":тяжёлый удар"  + ":попадание";
                battleManager.player.IncreaseEffect(Effects.DISORENTATION, 2);
            }
            StartCoroutine(AttackReload());
        }

        else if (PoisonedAttack && stamina >= 25 && battleManager.player.hp <= 30 && battleManager.player.effects[Effects.POISONED] == 0)//Отравляющий удар
        {
            anim.SetTrigger("PoisonedAttack");
            stamina -= 25;
            Miss = Random.Range(0, missMax);
            if (Miss >= 10)
            {
                battleManager.player.IncreaseEffect(Effects.POISONED, 2);
            }
            StartCoroutine(AttackReload());
        }

        else if(parrySpell)
        {
            actionsText.text = enemyName + ":Готовится к парированию";
            anim.SetBool("ParryIdle", true);
            stateParry = true;
            StartCoroutine(AttackReload());
        }

        else if(stamina >= 20)//Обычный удар
        {
            anim.SetTrigger("DefaultAttack");
            stamina -= 20;
            Miss = Random.Range(0, missMax);
            actionsText.text = enemyName + ":обычный удар"  + ":промах";
            if (Miss >= 10)
            {
                actionsText.text = enemyName + ":обычный удар" + ":попадание";
                battleManager.player.Damage(dmg);
            }
            StartCoroutine(AttackReload());
        }

        else if (blockedSpell == true)//Блок
        {
            actionsText.text = enemyName + ":ставит блок";
            anim.SetTrigger("TakeProtect");
            stamina += 20;
            StartCoroutine(WaitForBlock());
        }

        else//Восстановление стамины
        {
            anim.SetTrigger("Restore");
            actionsText.text = enemyName + ":восстонавливает выносливость";
            stamina += restoredStamina;
            StartCoroutine(AttackReload());
        }

    }
    IEnumerator EDeath()
    {
        yield return new WaitForSeconds(2.5f);
    }
    IEnumerator DestroyTimer()
    {
        yield return new WaitForSeconds(0.5f);
        Debug.Log("Уничтожен");
        hp -= 20;
        battleManager.player.Damage(20);
    }
    IEnumerator WaitForBlock()
    {
        yield return new WaitForSeconds(1f);
        battleManager.NextTurn();
        anim.SetBool("ProtectIdle", true);
        blocked = true;
        resist += 50;
    }
    IEnumerator AttackReload()
    {
        yield return new WaitForSeconds(2f);
        battleManager.NextTurn();
    }
}
