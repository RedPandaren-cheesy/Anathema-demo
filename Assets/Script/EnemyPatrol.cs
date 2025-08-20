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
    //public bool run;
    public int position;
    //public bool goLeft = true;
    public bool morePositions;
    //public Transform left;
    //public Transform right;
    //public SpriteRenderer sr;
    public BattleManager bm;
    public Collider2D colliderr;
    public MainCameraa cameraa;
    //[SerializeField] public GameObject battlestart;
    private void Start()
    {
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
        //if (run)
        {
            //if (goLeft == true)
            {
                //transform.Translate(Vector2.left * Time.deltaTime * speed);
                //sr.flipX = true;
            }
            //if (goLeft == false)
            {
                //transform.Translate(Vector2.right * Time.deltaTime * speed);
                //sr.flipX = false;
            }
            //if (transform.position.x < left.position.x)
            {
                //goLeft = false;
            }
            //if (transform.position.x > right.position.x)
            {
                //goLeft = true;
            }
        }
        //else
        {
            //UnityEngine.Color color = UnityEngine.Color.black;
            //color.a = 0.2f;
            //sr.color = color;
        }
    }
    public void DialogStart()
    {
        Vector2 offset = colliderr.offset;
        offset.x = -5;
        colliderr.offset = offset;
        //run = true;
        //speed = 6;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (position == 0)
            {
                animator.SetTrigger("Active");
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
            Debug.Log("Косание");
            StartCoroutine(WaitForBattle());
            cameraa.StartFade();
        }
    }
    IEnumerator WaitForBattle()
    {
        yield return new WaitForSeconds(1.5f);
        enemyPref.battleManager = bm;
        bm.gameObject.SetActive(true);
        bm.enemy = Instantiate(enemyPref, enemyspawn.transform.position, enemyspawn.transform.rotation, parent);
        bm.enemy.transform.localPosition = Vector3.zero;
        bm.player.xp = player.xp;
        bm.player.hp = player.hp;
        Location.SetActive(false);
        Destroy(gameObject);
        yield return new WaitForSeconds(3f);
        cameraa.EndFade();
    }
}