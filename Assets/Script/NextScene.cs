using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class NextScene : MonoBehaviour
{
    [TextArea(3, 10)]
    public string stext;
    public bool nextlocation;
    public int id;
    public bool canGo = true;
    public bool nextScene = true;
    public bool giveResourses;
    public int levelResourses = 2;
    public GameObject teleportObject;
    public GameObject hint;
    public Animator anim;
    public Text text;
    public Animator fade;
    public Move player;
    private void Start()
    {
        if (SceneManager.GetActiveScene().buildIndex == 2 && player.fencing == true)
        {
            canGo = true;
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if(canGo)
        {
            text.text = stext;
            if (collision.gameObject.CompareTag("Player"))
            {
                if (Input.GetKey(KeyCode.F))
                {
                    if (nextScene == false)
                    {
                        player.gameObject.transform.position = teleportObject.transform.position;
                    }
                    if (nextlocation)
                    {
                        NextScenee();
                    }
                }
            }
            hint.SetActive(true);
            anim.SetBool("Actvie", true);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(canGo)
        {
            anim.SetTrigger("HintTrigger");
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (nextlocation && collision.gameObject.CompareTag("Player") && canGo)
        {
            //hint.SetActive(false);
            anim.SetTrigger("end");
            anim.SetBool("Active", true);
        }
    }
    public void NextScenee()
    {
        if (id != 5)
        {
            if(giveResourses)
            {
                player.recources += levelResourses;
            }
            fade.SetTrigger("ToFade");
            StartCoroutine(Fade());
        }
        else if (id == 5 && player.Amphibianbag)
        {
            fade.SetTrigger("ToFade");
            StartCoroutine(Fade());
        }
    }
    IEnumerator Fade()
    {
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene(id);
    }
}
