using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DialogueEditor;
using UnityEngine.SceneManagement;
using System.Linq;

public class CharacterTest : MonoBehaviour
{
    public DialogScript dialogScript;
    public bool disposable;
    public bool requiredDialog;
    public bool activequest;
    public bool firstDialog;
    public string questTitleToBlockDialog;
    public GameObject dialogWindow;
    public Move player;
    [SerializeField]public MainCameraa ccamera;
    public Animator fade;
    private QuestGiver questGiver;
    //public bool testBool;
    public void Start()
    {
        questGiver = GetComponent<QuestGiver>();
        dialogScript = GetComponent<DialogScript>();    
        if (player == null)
        {
            player = FindObjectOfType<Move>();
        }   
        ccamera = FindObjectOfType<MainCameraa>();
    }
    private void OnMouseOver()
    {
        //OnMouseOver работает когда мышка наведена на коллайдер объекта
    }
    private void Update()
    {
        if(questGiver != null)
        {
            if (player.activeQuests.Any(q => q.title == "Поход за провизией" && q.isActive == false)&& questGiver.quest.title == "Жабры в сделку не входили")
            {
                activequest = true;
            }
            if (player.activeQuests.Any(q => q.title == questGiver.quest.title && q.isActive == false))
            {
                activequest = false;
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<Move>())
        {
            if (requiredDialog)
            {
                StartDefaultDialog();
            }
            if (firstDialog && player.dialogSaver.firstDialogsSaver[dialogScript.numberDialog])
            {
                DialogRoutine();
                dialogScript.typeOfDialog[1] = true;
            }
            else
            {
                if (questGiver != null && activequest)
                {
                    if (activequest == true && !player.activeQuests.Any(q => q.title == questGiver.quest.title))//Квестовый диалог начало
                    {
                        DialogRoutine();
                        dialogScript.typeOfDialog[2] = true;
                        //activequest = false;
                        return;
                    }
                    if (player.activeQuests.Any(q => q.returnQuest) && player.activeQuests.Any(q => q.title == questGiver.quest.title))
                    {
                        DialogRoutine();
                        dialogScript.typeOfDialog[3] = true;
                        return;
                    }
                    else if (player.activeQuests.Any(q => q.title == questGiver.quest.title && q.isActive))//Обычый диалог если есть активный квест
                    {
                        DialogRoutine();
                        dialogScript.typeOfDialog[4] = true;
                        return;
                    }
                }
                if (activequest == false) //Обычный диалог если нету квестов
                {
                    StartDefaultDialog();
                }
            }
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.GetComponent<Move>())
        {
            if (requiredDialog)
            {
                StartDefaultDialog();
            }
            else if(Input.GetKeyDown(KeyCode.F))
            {
                if (firstDialog && player.dialogSaver.firstDialogsSaver[dialogScript.numberDialog])
                {
                    DialogRoutine();
                    dialogScript.typeOfDialog[1] = true;
                }
                else
                {
                    if (questGiver != null && activequest)
                    {
                        if (activequest == true && !player.activeQuests.Any(q => q.title == questGiver.quest.title))//Квестовый диалог начало
                        {
                            DialogRoutine();
                            dialogScript.typeOfDialog[2] = true;
                            //activequest = false;
                            return;
                        }
                        if (player.activeQuests.Any(q => q.returnQuest) && player.activeQuests.Any(q => q.title == questGiver.quest.title))
                        {
                            DialogRoutine();
                            dialogScript.typeOfDialog[3] = true;
                            return;
                        }
                        else if (player.activeQuests.Any(q => q.title == questGiver.quest.title && q.isActive))//Обычый диалог если есть активный квест
                        {
                            DialogRoutine();
                            dialogScript.typeOfDialog[4] = true;
                            return;
                        }
                    }
                    if (activequest == false) //Обычный диалог если нету квестов
                    {
                        StartDefaultDialog();
                    }
                }
            }
            
        }
    }
    public void ActivateQuest()
    {
        activequest = true;
    }
    private void DialogRoutine()
    {
        ccamera.zoom = dialogScript.isZoom;
        dialogWindow.SetActive(true);
        dialogScript.activeDialog = true;
        player.blocked = true;
    }
    public void StartDefaultDialog(float waitForNewDialog = 0)
    {
        StartCoroutine(WaitForDialogStart(waitForNewDialog));
    }
    IEnumerator WaitForDialogStart(float u)
    {
        yield return new WaitForSeconds(u);
        dialogWindow.SetActive(true);
        dialogScript.typeOfDialog[0] = true;
        DialogRoutine();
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
        SceneManager.LoadScene(2);
    }
}
