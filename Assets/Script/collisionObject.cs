using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class collisionObject : MonoBehaviour
{
    public BattleManager battleManager;
    public GameObject[] mapObject;
    public Animator anim;
    public Move player;
    public bool explosion;
    public bool healing;
    public bool map = false;
    public bool location = false;
    public int locationType;
    public int heal;
    public int dmg;
    public byte itemIndex;
    //1 - амфибийная маска
    //2 - ключ ящеров
    //3 - дневник Адрина
    private void Start()
    {
        player = FindObjectOfType<Move>();
        if (player.Amphibianbag && itemIndex == 1)
        {
            Destroy(gameObject);
        }
        if(player.lizardkey && itemIndex == 2)
        {
            Destroy(gameObject);
        }
    }
    public void LocationSwip()
    {
        battleManager.arenaNumber = locationType;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.GetComponent<Move>() != null)
        {
            if(location)
            {
                LocationSwip();
            }
            if(map)
            {
                Destroy(mapObject[0]);
                Destroy(mapObject[1]);
                Destroy(gameObject);
            }
            if(itemIndex == 1)
            {
                player.Amphibianbag = true;
            }
            if(itemIndex == 2)
            {
                player.lizardkey = true;
            }
            if(explosion)
            {
                player.hp -= dmg;
                anim.SetTrigger("Explosion");
                StartCoroutine(CollisionObject());
            }
            if (healing)
            {
                anim.SetTrigger("Explosion");
                player.hp += heal;
                StartCoroutine(CollisionObject());
            }
            if (explosion == false && healing == false)
            {
                Destroy(gameObject);
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.GetComponent<collisionObject>() && explosion)
        {
            Debug.Log("Взрыв");
            anim.SetTrigger("Explosion");
            StartCoroutine(CollisionObject());
        }
    }
    IEnumerator CollisionObject()
    {
        yield return new WaitForSeconds(1.2f);
        Destroy(gameObject);
    }
}
