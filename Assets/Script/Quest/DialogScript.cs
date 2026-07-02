using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[System.Serializable]
public struct DialogNodee
{
    public string namee;
    [TextArea(1, 6)] public string speech;
    public UnityEvent[] events;
}
public class DialogScript : MonoBehaviour
{
    public bool activeDialog = false;
    public DialogNodee[] lineDefault;
    public DialogNodee[] lineFirst;
    public DialogNodee[] lineQuestStart;
    public DialogNodee[] lineQuestDialog;
    public DialogNodee[] lineQuestEnd;
    public bool[] typeOfDialog = new bool[5];
    public byte sceneId;
    public GameObject dialogWindow;
    public Text text;
    public Text nameText;
    public Dialog dialog;
    private CharacterTest characterTest;

    private MainCameraa ccamera;
    private Move player;

    public float timerToDestroy;
    public byte numberDialog;
    public bool isZoom = true;
    void Start()
    {
        characterTest = GetComponent<CharacterTest>();
        player = FindObjectOfType<Move>();
        ccamera = FindObjectOfType<MainCameraa>();
        dialogWindow.SetActive(false);
    }
    byte i = 0;
    void Update()
    {
        if(activeDialog)
        {
            if(dialogWindow.activeSelf == false)
            {
                dialogWindow.SetActive(true);
            }
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Mouse0))
            {
                i++;
            }
            if (typeOfDialog[0])
            {
                if (i >= lineDefault.Length)
                {
                    EndDialog();
                }
                nameText.text = lineDefault[i].namee;
                for(byte n = 0; n < lineDefault[i].events.Length; n++)
                {
                    lineDefault[i].events[n]?.Invoke();
                }
            }
            if (typeOfDialog[1])
            {
                if (i >= lineFirst.Length)
                {
                    EndDialog();
                }
                for (byte n = 0; n < lineFirst[i].events.Length; n++)
                {
                    lineFirst[i].events[n]?.Invoke();
                }
                nameText.text = lineFirst[i].namee;
            }
            if (typeOfDialog[2])
            {
                if (i >= lineQuestStart.Length)
                {
                    EndDialog();
                }
                for (byte n = 0; n < lineQuestStart[i].events.Length; n++)
                {
                    lineQuestStart[i].events[n]?.Invoke();
                }
                nameText.text = lineQuestStart[i].namee;
            }
            if (typeOfDialog[3])
            {
                if (i >= lineQuestEnd.Length)
                {
                    EndDialog();
                }
                for (byte n = 0; n < lineQuestEnd[i].events.Length; n++)
                {
                    lineQuestEnd[i].events[n]?.Invoke();
                }
                nameText.text = lineQuestEnd[i].namee;
            }
            if (typeOfDialog[4])
            {
                if (i >= lineQuestDialog.Length)
                {
                    EndDialog();
                }
                for (byte n = 0; n < lineQuestDialog[i].events.Length; n++)
                {
                    lineDefault[i].events[n]?.Invoke();
                }
                nameText.text = lineQuestDialog[i].namee;
            }
            if (dialogWindow.activeSelf)
            {
                if (typeOfDialog[0])
                {
                    text.text = lineDefault[i].speech;
                }
                if (typeOfDialog[1])
                {
                    text.text = lineFirst[i].speech;
                }
                if (typeOfDialog[2])
                {
                    text.text = lineQuestStart[i].speech;
                }
                if (typeOfDialog[3])
                {
                    text.text = lineQuestEnd[i].speech;
                }
                if (typeOfDialog[4])
                {
                    text.text = lineQuestDialog[i].speech;
                }
            }
        }
    }
    public void EndDialog()
    {
        ccamera.zoom = false;
        player.blocked = false;
        dialogWindow.SetActive(false);
        i = 0;
        activeDialog = false;
        if (typeOfDialog[1])
        {
            characterTest.firstDialog = false;
            player.dialogSaver.firstDialogsSaver[numberDialog] = false;
            typeOfDialog[1] = false;
        }
        if (typeOfDialog[2])
        {
            typeOfDialog[2] = false;
        }
        if (typeOfDialog[3])
        {
            activeDialog = false;
            typeOfDialog[3] = false;
        }
        if (typeOfDialog[4])
        {
            typeOfDialog[4] = false;
        }
        if (characterTest.disposable)
        {
            StartCoroutine(WaitingForDestroyDialog());
        }
    }
    IEnumerator WaitingForDestroyDialog()
    {
        yield return new WaitForSeconds(timerToDestroy);
        Destroy(gameObject);
    }
    public void TestDialog()
    {
        activeDialog = true;
        if (i >= lineDefault.Length)
        {
            EndDialog();
        }
        if (dialogWindow.activeSelf)
        {
            text.text = lineDefault[i].speech;
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            i++;
        }
    }
    public void EndDialogWithTimerMethod(float timerr)
    {
        StartCoroutine(EndDialogWithTimer(timerr));
    }
    IEnumerator EndDialogWithTimer(float timer)
    {
        yield return new WaitForSeconds(timer);
        EndDialog();
    }
}
