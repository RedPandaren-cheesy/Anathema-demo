using DialogueEditor;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CampFire : MonoBehaviour
{
    private string sceneKey;
    public int areMarks;
    public GameObject[] marks;
    private Move player;
    private Player battleplayer;
    public Animator playerAnim;
    private MainCameraa ccamera;
    public GameObject campFireMenu;
    public GameObject map;
    public Animator animator;
    //Быстрое перемещение
    public GameObject[] campfireButton;
    public GameObject[] campfireUnActive;
    public CampFire[] CampfirePoint;
    public GameObject[] teleportPoint;
    public bool teleportTrue;
    public byte number;
    public byte saveNumber;
    public void Start()
    {
        player = FindObjectOfType<Move>();
        ccamera = FindObjectOfType<MainCameraa>();
        sceneKey = SceneManager.GetActiveScene().name + "_AreMark";
        areMarks = PlayerPrefs.GetInt(sceneKey, 0);
        animator.SetBool("Active", false);
        battleplayer = player.player;
        StartCoroutine(WaitForSave());
        if (SceneManager.GetActiveScene().buildIndex == 2)
        {
            relax();
        }
    }
    public void Update()
    {
        if (areMarks == 1)
        {
            marks[0].SetActive(true);
            marks[1].SetActive(true);
        }
        if(campFireMenu.activeSelf)
        {
            player.gameObject.transform.position = teleportPoint[number].transform.position;
            player.interaction.SetActive(false);
        }
        if(teleportTrue)
        {
            foreach (var item in CampfirePoint)
            {
                item.campfireUnActive[number].SetActive(false);
                item.campfireButton[number].SetActive(true);
            }
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if(SceneManager.GetActiveScene().buildIndex == 2)
            {
                player.recources = 4;
            }
            player.dialogSaver.campFiresSaver[saveNumber] = true;
            player.player.previousSceneid = 0;
            player.lastCampfire = teleportPoint[number].gameObject.transform;
            player.player.SavePlayer();
            foreach (CampFire campfire in CampfirePoint)
            {
                // Сравниваем gameObject компонента CampFire с текущим костром
                bool isThisCampfire = campfire.gameObject == this.gameObject;
                campfire.gameObject.SetActive(isThisCampfire);
            }
            playerAnim.SetBool("PRunUP", false);
            playerAnim.SetBool("PRunDOWN", false);
            playerAnim.SetBool("PRunRIGHT", false);
            playerAnim.SetBool("CampFIRE", true);
            teleportTrue = true;
            animator.SetBool("Active", true);
            player.blocked = true;
            ccamera.zoom = true;
            campFireMenu.SetActive(true);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            animator.SetBool("Active", false);
        }
    }
    public void OnMarks()
    {
        areMarks = 1;
        PlayerPrefs.SetInt(sceneKey, areMarks);
        PlayerPrefs.Save();
    }
    public void Teleport(int point)
    {
        foreach (CampFire campfire in CampfirePoint)
        {
            campfire.gameObject.SetActive(true);
        }
        exit();
        if (teleportTrue)
        {
            Map();
            player.gameObject.transform.position = teleportPoint[point].transform.position;
        }
    }
    public void relax()
    {
        battleplayer.dagger = 6;
        battleplayer.potion = battleplayer.potionLimit;
        player.hp = battleplayer.maxhp;
        battleplayer.hp = battleplayer.maxhp;
        battleplayer.stamina = battleplayer.maxStamina;
        battleplayer.arcana = battleplayer.arcanaMax;
        /*
        if(player.recources >= 1)
        {
            player.recources -= 1;
            battleplayer.dagger = 5;
            battleplayer.potion = battleplayer.potionLimit;
            player.hp = battleplayer.maxhp;
            battleplayer.hp = battleplayer.maxhp;
            battleplayer.stamina = battleplayer.maxStamina;
            battleplayer.arcana = battleplayer.arcanaMax;
        }
        */
    }
    public void exit()
    {
        foreach (CampFire campfire in CampfirePoint)
        {
            campfire.gameObject.SetActive(true);
        }
        playerAnim.SetBool("CampFIRE", false);
        player.blocked = false;
        ccamera.zoom = false;
        campFireMenu.SetActive(false);
    }
    public void Map()
    {
        if (map.activeSelf)
        {
            map.SetActive(false);
        }
        else
        {
            map.SetActive(true);
        }
    }
    IEnumerator WaitForSave()
    {
        while (true)
        {
            yield return new WaitForSeconds(60f);
            PlayerPrefs.SetInt(sceneKey, areMarks);
            PlayerPrefs.Save();
        }
    }
}
