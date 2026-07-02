using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RituaSircle : MonoBehaviour
{
    public Animator anim;
    public Move player;
    public bool active = true;
    public int sircleType;
    // 0 - максимальная стамина
    // 1 - максимальная аркана
    // 2 - очко навыков
    // 3 - пассивный навык
    // 4 - аркана
    public int passiveSkills;
    // 1 - пассивная стамина
    // 2 - второе сердце
    // 3 - второе дыхание
    // 4 - пассивный резист
    // 5 - инициатива(прокачка)
    // 6 - ускоренный метаболизм(прокачка)
    private void Start()
    {
        player = FindObjectOfType<Move>();
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.CompareTag("Player") && Input.GetKeyDown(KeyCode.E) && active)
        {
            anim.SetTrigger("Activate");
            StartCoroutine(WaitForActivate());
        }
    }
    IEnumerator WaitForActivate()
    {
        yield return new WaitForSeconds(2f);
        active = false;
        if (sircleType == 0 || sircleType == 1)
        {
            //player.ritualSircle[sircleType]++;
        }
        if (sircleType == 2)
        {
            player.skillTreeManager.avaiblePoints++;
        }
        if (sircleType == 3)
        {
            //player.player.passiveSkils[sircleType] = true;
        }
        if (sircleType == 4)
        {
            player.arcana = true;
        }
        anim.SetBool("DisActive", true);
    }
}
