using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectProcessor : MonoBehaviour
{
    public int effectLevelIgnited;
    public int effectLevelPoisoned;
    public int effectLevelDisorentation;
    public int effectLevelBleed;
    public Unit player;
    public Unit enemy;
    public void process(Unit unit)
    {
        // Создаем временный список ключей, которые нужно обработать
        List<Effects> keys = new List<Effects>(unit.effects.Keys);

        foreach (var effect in keys)
        {
            int count = unit.effects[effect];
            Debug.Log(effect + ": " + count);

            if (count > 0)
            {
                affect(effect, unit);
                unit.effects[effect] = count - 1;
            }
        }
    }

    private void affect(Effects effect, Unit unit)
    {
        switch (effect)
        { 
            case Effects.IGNITED:
                unit.hp -= 10;
                Debug.Log("Горит");
                break;
            case Effects.FROZEN:
                unit.battleManager.NextTurn();
                break;
            case Effects.DISORENTATION:
                unit.missMax = 90 - effectLevelDisorentation * 10;
                break;
            case Effects.INFECTRED:
                unit.hp -= (int)(unit.maxhp * 0.05f);
                break;
            case Effects.POISONED:
                unit.stamina -= 10 * effectLevelPoisoned;
                break;
            case Effects.BLEED:
                Debug.Log("WASBLEED");
                unit.hp -= 10 * effectLevelBleed;
                break;
            default:
                break;
        }
    }
}