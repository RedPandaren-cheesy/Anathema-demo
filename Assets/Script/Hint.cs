using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class Hint : MonoBehaviour
{
    [TextArea(3, 10)]
    public string stext;
    public Text text;
    public GameObject hint;
    public GameObject dialogmenu;
    public Animator anim;
    void Update()
    {
        if (dialogmenu.activeSelf)
        {
            hint.SetActive(false);
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            hint.SetActive(true);
            anim.SetTrigger("HintTrigger");
            //anim.SetBool("Actvie", true);
            text.text = stext;
            Debug.Log("Подсказка");
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            //anim.SetBool("Active", false);
            anim.SetTrigger("end");
            StartCoroutine(waitforend());
        }
    }
    IEnumerator waitforend()
    {
        yield return new WaitForSeconds(2f);
        anim.SetBool("Active", true);
        hint.SetActive(false);
        Destroy(gameObject);
    }
}
