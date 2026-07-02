using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using UnityEngine.UI;
public abstract class Unit : MonoBehaviour
{
    public string nameUnit;
    public Text actionsText;
    public Unit targetUnit;
    //уровни способностей
    public int effectLevelIgnited;
    public int effectLevelPoisoned;
    public int effectLevelDisorentation;
    public int effectLevelBleed;
    public int effectLevelPiercingBlow;
    public int vampiricSkillLevel;
    public int frozenSkillLevel;
    public int bloodyDischargeLevel;
    public bool blocked = false;
    public bool frostAttackFinal = false;
    public bool piercingBlowFinal = false;
    public bool bluntImpactFinal = false;
    public bool slashFinal = false;
    public bool poisonedAttackFinal;
    //состояния
    public bool stateParry;
    public bool parrySpell;
    public bool parryTrigger;
    public bool canTurn = true;
    //пассивки
    //public bool[] passiveSkils;
    //характеристики
    public bool player;
    public int arcana;
    public int arcanaMax;
    public int xp;
    public int missMax;
    public int Miss;
    public int maxStamina = 100;
    public int stamina;
    public int restoredStamina = 30;
    public int hpHeal;
    public int hp;
    public int maxhp;
    public int dmg;
    public int resist;
    public int resistHeal;
    //public Slider resistSlider;
    public Text textHP;
    public Slider hpslider;
    public Text textStamina;
    //public Slider staminaslider;
    public BattleManager battleManager;

    public SpriteRenderer damageSpriteRender;
    //public GameObject particle;
    public Animator anim;
    public ParticleSystem particleBleed;
    public ParticleSystem particlePoison;
    public GameObject[] effectsSprites;
    
    private bool damaged;
    public bool damagedAC
    {
        get { return damaged; }
        set { damaged = value; }
    }
    public Dictionary<Effects, int> effects = new Dictionary<Effects, int>
    {
        {Effects.IGNITED, 0},
        {Effects.FROZEN, 0},
        {Effects.BLEED, 0},
        {Effects.DISORENTATION, 0},
        {Effects.POISONED, 0},
    };
    public void IncreaseEffect(Effects effect, int amount)
    {
        if (effects.ContainsKey(effect))
        {
            effects[effect] = amount;
        }
    }
    public void Update()
    {
        if(stamina < 0)
        {
            stamina = 0;
        }
        Color color = damageSpriteRender.color;
        if (effects[Effects.IGNITED] == 0)
        {
            effectsSprites[1].SetActive(false);
        }
        else
        {
            effectsSprites[1].SetActive(true);
        }

        if (effects[Effects.FROZEN] == 0)
        {
            effectsSprites[0].SetActive(false);
        }
        else
        {
            effectsSprites[0].SetActive(true);
        }

        if (effects[Effects.BLEED] != 0)
        {
            particleBleed.Play();
        }
        else
        {
            particleBleed.Stop();
        }

        if (effects[Effects.POISONED] != 0)
        {
            particlePoison.Play();
        }
        else
        {
            particlePoison.Stop();
        }

        if (damaged)
        {
            //particle.SetActive(true);
            color.r = 0.8f;
            color.g = 0f;
            color.b = 0f;
            damageSpriteRender.color = color;
        }
        else
        {
            //particle.SetActive(false);
            color.r = 0.7f;
            color.g = 0.7f;
            color.b = 0.7f;
            damageSpriteRender.color = color;
        }
        if (effects[Effects.DISORENTATION] == 0)
        {
            missMax = 100;
        }
        if (effects[Effects.POISONED] == 0)
        {
            hpHeal = 15;
        }
        unitUpdate();
        if(arcana > arcanaMax)
        {
            arcana = arcanaMax;
        }
        if(hpHeal <= 0)
        {
            hpHeal = 0;
        }
        if (hp >= maxhp)
        {
            hp = maxhp;
        }
        if (blocked == false)
        {
            resist = 0;
        }
        if (resist >= 100)
        {
            resist = 100;
        }
    }
    public void Damage(int damage)
    {
        StartCoroutine(WaitForDamage(damage));
    }
    IEnumerator WaitForDamage(int damage)
    {
        yield return new WaitForSeconds(0.65f);
        if (parrySpell)
        {
            Time.timeScale = 0.09f;
            yield return new WaitForSeconds(0.02f);
            Time.timeScale = 1f;
            if (stateParry)
            {
                parryTrigger = true;
                stateParry = false;
                damage = battleManager.player.dmg;
                battleManager.player.hp -= damage * Mathf.Min(100, 100 - resist) / 100;
            }
            else
            {
                damaged = true;
                hp -= damage * Mathf.Min(100, 100 - resist) / 100;
                stamina += 10;
                yield return new WaitForSeconds(1.65f);
                damaged = false;
            }
        }
        else
        {
            Time.timeScale = 0.09f;
            damaged = true;
            yield return new WaitForSeconds(0.02f);
            Time.timeScale = 1f;
            hp -= damage * Mathf.Min(100, 100 - resist) / 100;
            yield return new WaitForSeconds(0.45f);
            damaged = false;
        }
    }
    public abstract void unitUpdate();
}
