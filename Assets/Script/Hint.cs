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
    private CharacterTest character;
    private Move player;
    private CampFire campFire;
    private void Start()
    {
        campFire =FindObjectOfType<CampFire>();
        player = FindObjectOfType<Move>();
        character = FindObjectOfType<CharacterTest>();
    }
    void Update()
    {
        if(character.dialogWindow.activeSelf || campFire.campFireMenu.activeSelf)
        {
            player.hint.SetTrigger("End");
        }
    }
}
