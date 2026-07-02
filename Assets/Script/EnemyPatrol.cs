using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Security.Claims;
using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public AudioSource clash;

    public Enemy enemyPref;
    public Move player;

    public GameObject seeRadius;
    public Transform parent;
    public GameObject enemyspawn;
    public GameObject Location;
    public Animator animator;
    public int position;
    public bool morePositions;
    public BattleManager bm;
    public Collider2D colliderr;
    public MainCameraa cameraa;
    private void Start()
    {
        animator = GetComponent<Animator>();
        colliderr = GetComponent<Collider2D>();
        player = FindObjectOfType<Move>();
        cameraa = FindObjectOfType<MainCameraa>();
        if(morePositions)
        {
            position = Random.Range(1, 4);
            if (position == 1)
            {
                animator.SetBool("Idle1", true);
            }
            if (position == 2)
            {
                animator.SetBool("Idle2", true);
            }
            if (position == 3)
            {
                Debug.Log("Третия позиция");
                animator.SetBool("Idle3", true);
            }
        }
    }
    void Update()
    {
        if (player.hide)
        {
            seeRadius.gameObject.SetActive(true);
        }
        else
        {
            seeRadius.gameObject.SetActive(false);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            StartBattle();
        }
    }
    public void StartBattle()
    {
        if (position == 0 && animator != null)
        {
            animator.gameObject.SetActive(true);
            animator.SetTrigger("OnlyOne");
        }
        if (morePositions)
        {
            if (position == 1)
            {
                animator.SetBool("Idle1", false);
                animator.SetTrigger("Active1");
            }
            if (position == 2)
            {
                animator.SetTrigger("Active2");
            }
            if (position == 3)
            {
                animator.SetTrigger("Active3");
            }
        }
        clash.Play();
        StartCoroutine(WaitForBattle());
        cameraa.fade.gameObject.SetActive(true);
        cameraa.fade.SetTrigger("BattleFade");
    }
    IEnumerator WaitForBattle()
    {
        yield return new WaitForSeconds(2f);
        enemyPref.battleManager = bm;
        bm.gameObject.SetActive(true);
        bm.enemy = Instantiate(enemyPref, enemyspawn.transform.position, enemyspawn.transform.rotation, parent);
        bm.enemy.transform.localPosition = Vector3.zero;
        bm.player.xp = player.xp;
        bm.player.hp = player.hp;
        Location.SetActive(false);
        bm.StartBattle();
        player.gameObject.SetActive(false);
        Destroy(gameObject);
        yield return new WaitForSeconds(3f);
        cameraa.EndFade();
    }
}