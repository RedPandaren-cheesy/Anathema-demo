using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DialogueEditor;
using UnityEngine.SceneManagement;
using System.Linq;

public class CharacterTest : MonoBehaviour
{
    public NPCConversation fisrtConversation;
    public NPCConversation myConversation;
    public NPCConversation[] questConversation;
    public bool tumbler;
    public bool reusable;
    public bool activequest;
    public bool firstDialog;
    public string questTitleToBlockDialog;
    public Move player;
    private MainCameraa ccamera;
    public Animator fade;
    public void Start()
    {
        if (player == null)
        {
            player = FindObjectOfType<Move>();
        }   
        ccamera = FindObjectOfType<MainCameraa>();
    }
    private void OnMouseOver()
    {
        //OnMouseOver работает когда мышка наведена на коллайдер объекта
        if (Input.GetMouseButtonDown(0))
        {
            //ConversationManager.Instance.StartConversation(myConversation);
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            if (firstDialog)
            {
                if (Input.GetKeyDown(KeyCode.F))//Первый диалог
                {
                    ccamera.zoom = true;
                    ConversationManager.Instance.StartConversation(fisrtConversation);
                    player.blocked = true;
                    firstDialog = false;
                }
            }
            else
            {
                if (Input.GetKeyDown(KeyCode.F) && activequest == true && !player.activeQuests.Any(q => q.title == questTitleToBlockDialog))//Квестовый диалог начало
                {
                    ccamera.zoom = true;
                    ConversationManager.Instance.StartConversation(questConversation[0]);
                    player.blocked = true;
                    //activequest = false;
                    return;
                }
                if (Input.GetKeyDown(KeyCode.F) && player.activeQuests.Any(q => q.returnQuest))//Квестовый диалог конец
                {
                    ccamera.zoom = true;
                    ConversationManager.Instance.StartConversation(questConversation[1]);
                    player.blocked = true;
                    return;
                }
                if (Input.GetKeyDown(KeyCode.F) && player.activeQuests.Any(q => q.title == questTitleToBlockDialog))//Обычый диалог если есть квесты
                {
                    ccamera.zoom = true;
                    ConversationManager.Instance.StartConversation(myConversation);
                    player.blocked = true;
                    Debug.Log("Квест уже активен — основной диалог не запускается");
                    return;
                }
                else if (!activequest && Input.GetKeyDown(KeyCode.F)) //Обычный диалог если нету квестов
                {
                    ccamera.zoom = true;
                    ConversationManager.Instance.StartConversation(myConversation);
                    player.blocked = true;
                }
                if (tumbler && reusable && myConversation != null)//одноразовый диалог
                {
                    ccamera.zoom = true;
                    player.blocked = true;
                    ConversationManager.Instance.StartConversation(myConversation);
                    reusable = false;
                    Destroy(gameObject);
                }
            }
        }
    }
    public void Teleport()
    {
        Vector3 место = new Vector3(3f, 0f, 0f);
        player.transform.position = transform.position + место;
    }
    public void StartOfGame()
    {
        SceneManager.LoadScene(2);
        Debug.Log("Метод");
        fade.gameObject.SetActive(true);
        fade.SetTrigger("ToFade");
        StartCoroutine(DialogScene());
    }
    public void QuestDisable()
    {
        activequest = false;
    }
    public void GetActiveQuest()
    {
        activequest = true;
    }
    IEnumerator DialogScene()
    {
        yield return new WaitForSeconds(3f);
        Debug.Log("Корутина");
        SceneManager.LoadScene(2);
    }
}
