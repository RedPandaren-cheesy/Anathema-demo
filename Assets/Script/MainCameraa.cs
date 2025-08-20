using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainCameraa : MonoBehaviour
{
    public Transform player;
    public Camera ccamera;
    public bool zoom;
    public GameObject battle;
    //public Transform ztransform;
    // Update is called once per frame
    public GameObject teleportObject;
    public bool firstTime = true;
    public Animator fade;
    bool hasPlayed;
    public void StartFade()
    {
        Debug.Log("fade");
        fade.gameObject.SetActive(true);
        if(hasPlayed == false)
        {
            fade.SetTrigger("BattleFade");
            hasPlayed = true;
        }
    }
    public void EndFade()
    {
        fade.gameObject.SetActive(false);
        hasPlayed = false;
    }   
    void Start()
    {
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;

        if (sceneIndex == 2 && firstTime)
        {
            Debug.Log("Первый раз в сцене 2 — делаем событие");
            player.transform.position = teleportObject.transform.position;
            firstTime = false;
        }
    }
    void Update()
    {
        //transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
        //transform.position = new Vector3(transform.position.x, transform.position.y, ztransform.position.z);
        transform.position = new Vector3(player.position.x, player.position.y, -10);
        if(battle != null && battle.activeSelf)
        {
            ccamera.orthographicSize = 6;
        }
        else
        {
            if (zoom)
            {
                ccamera.orthographicSize = 3;
            }
            else
            {
                Debug.Log("Zoom не работает");
                ccamera.orthographicSize = 7;
            }
        }
    }
}
