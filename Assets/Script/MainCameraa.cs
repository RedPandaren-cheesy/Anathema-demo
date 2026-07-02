using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Playables;

public class MainCameraa : MonoBehaviour
{
    public GameObject[] phaseObjectToReplace;
    public PlayableDirector director;
    public Move player;
    public Transform followObject;
    public Camera ccamera;
    public bool zoom;
    public GameObject battle;
    //public Transform ztransform;
    // Update is called once per frame
    public GameObject teleportObject;
    public bool firstTime = true;
    public Animator fade;
    bool hasPlayed;
    public bool secondPhase = false;
    public GameObject destroyObject;
    public void Zoom(bool Zoom)
    {
        zoom = Zoom;
    }
    /*
    public void SecondPhaseOn()
    {
        secondPhase = true;
    }
    */
    public void StartFade()
    {
        fade.gameObject.SetActive(true);
        if(hasPlayed == false)
        {
            fade.SetTrigger("BattleFade");
            hasPlayed = true;
        }
    }
    public void StartCutScene()
    {
        director.Play();
    }
    public void StartMenu()
    {
        SceneManager.LoadScene(0);
    }
    public void EndFade()
    {
        fade.gameObject.SetActive(false);
        hasPlayed = false;
    }
    private void Awake()
    {
        if (firstTime == false && SceneManager.GetActiveScene().buildIndex == 2)
        {
            director.enabled = false;
            Destroy(destroyObject);
            Destroy(teleportObject);
        }
        else if (firstTime && destroyObject != null)
        {
            player.transform.position = destroyObject.transform.position;
        }
    }
    void Start()
    {
        if (firstTime == false && SceneManager.GetActiveScene().buildIndex == 2)
        {
            director.enabled = false;
            Destroy(destroyObject);
            Destroy(teleportObject);
        }
        player = FindObjectOfType<Move>();

        if (SceneManager.GetActiveScene().buildIndex == 2 && firstTime)
        {
            player.transform.position = teleportObject.transform.position;
        }
    }
    public void EndFirstTime()
    {
        firstTime = false;
    }
    void Update()
    {
        if (firstTime == false && SceneManager.GetActiveScene().buildIndex == 2)
        {
            director.enabled = false;
            Destroy(destroyObject);
            Destroy(teleportObject);
        }
        if (player.lizardkey && secondPhase == false && SceneManager.GetActiveScene().buildIndex == 2)
        {
            secondPhase = true;
        }
        if (firstTime == false && SceneManager.GetActiveScene().buildIndex == 2)
        {
            Destroy(destroyObject);
        }
        if (SceneManager.GetActiveScene().buildIndex == 4 && player.arcana)
        {
            destroyObject.SetActive(true);
        }
        if(secondPhase && SceneManager.GetActiveScene().buildIndex == 2)
        {
            phaseObjectToReplace[0].SetActive(false);
            phaseObjectToReplace[1].SetActive(true);
        }
        //transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
        //transform.position = new Vector3(transform.position.x, transform.position.y, ztransform.position.z);
        float distance = Vector2.Distance(player.transform.position, followObject.position);
        //Vector2 vector = new Vector2(player.transform.position.x, player.transform.position.y);
        if(player.gameObject.activeSelf && SceneManager.GetActiveScene().buildIndex != 0)
        {
            if (distance > 1 && zoom == false)
            {
                Vector3 position = transform.position;
                position.x = Mathf.Lerp(transform.position.x, player.transform.position.x, distance++ * Time.deltaTime);
                position.y = Mathf.Lerp(transform.position.y, player.transform.position.y, distance++ * Time.deltaTime);
                followObject.position = position;
                //followObject.transform.Translate(player.position.x, player.position.y, player.transform.position.z * distance* Time.deltaTime);
                //followObject.transform.Translate(player.transform.position * distance * Time.deltaTime);
            }
            else if(zoom)
            {
                followObject.transform.position = player.transform.position;
                transform.position = followObject.transform.position;
            }
            transform.position = new Vector3(followObject.position.x, followObject.position.y, -10);
        }
        if(battle != null && battle.activeSelf)
        {
            ccamera.orthographicSize = 6;
        }
        else
        {
            if (zoom)
            {
                if(SceneManager.GetActiveScene().buildIndex != 5)
                {
                    transform.position = new Vector3(player.transform.position.x, followObject.position.y + 0.5f, -10);
                    ccamera.orthographicSize = 3;
                }
                else
                {
                    ccamera.orthographicSize = 4;
                }
            }
            else
            {
                ccamera.orthographicSize = 8;
            }
        }
    }
    public IEnumerator CreateNewSave()
    {
        yield return new WaitForSeconds(2F);
        SceneManager.LoadScene(1);
    }
}
