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
    public GameObject skilltree;
    public GameObject map;
    public Animator animator;
    //Быстрое перемещение
    public GameObject[] campfireButton;
    public GameObject[] campfireUnActive;
    public CampFire[] CampfirePoint;
    public GameObject[] teleportPoint;
    public bool[] teleportTrue;
    public byte number;
    public void Start()
    {
        sceneKey = SceneManager.GetActiveScene().name + "_AreMark";
        areMarks = PlayerPrefs.GetInt(sceneKey, 0);
        StartCoroutine(WaitForSave());
        animator.SetBool("Active", false);
        battleplayer = FindObjectOfType<Player>();
        player = FindObjectOfType<Move>();
        ccamera = FindObjectOfType<MainCameraa>();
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
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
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
            foreach (var item in CampfirePoint)
            {
                item.teleportTrue[number] = true;
                item.campfireUnActive[number].SetActive(false);
                item.campfireButton[number].SetActive(true);
            }
            animator.SetBool("Active", true);
            player.blocked = true;
            ccamera.zoom = true;
            campFireMenu.SetActive(true);
            //Time.timeScale = 0;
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
        if (teleportTrue[point])
        {
            Map();
            player.gameObject.transform.position = teleportPoint[point].transform.position;
        }
    }
    public void relax()
    {
        if(player.recources >= 1)
        {
            player.recources -= 1;
            battleplayer.dagger = 5;
            battleplayer.potion = battleplayer.potionLimit;
            player.hp = battleplayer.maxhp;
            battleplayer.hp = battleplayer.maxhp;
            battleplayer.stamina = 100;
            battleplayer.arcana = battleplayer.arcanaMax;
        }
    }
    public void exit()
    {
        foreach (CampFire campfire in CampfirePoint)
        {
            campfire.gameObject.SetActive(true);
        }
        playerAnim.SetBool("CampFIRE", false);
        animator.SetBool("Active", false);
        player.blocked = false;
        ccamera.zoom = false;
        campFireMenu.SetActive(false);
        //Time.timeScale = 1;
    }
    public void Map()
    {
        if (map.activeSelf)
        {
            map.SetActive(false);
        }
        else
        {
            skilltree.SetActive(false);
            map.SetActive(true);
        }
    }
    public void skillTree()
    {
        if(skilltree.activeSelf)
        {
            skilltree.SetActive(false);
        }
        else
        {
            map.SetActive(false);
            skilltree.SetActive(true);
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
