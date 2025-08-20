using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    public bool[] isFull;
    public GameObject[] slots;
    public GameObject inventory;
    private bool inventoryOn;
    public Text arcrystaltext;
    public Text Ffiotext;
    public Text potionLvl1text;
    public Text potionHtext;
    public static int ArcaneCrystal;
    public static int potionHealth;
    public static int potionLvl1;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("ArcaneCrystal"))
        {
            ArcaneCrystal += 1;
            Destroy(other.gameObject);
        }
    }
    private void Start()
    {
        inventoryOn = false;
    }
    public void Update()
    {
        if(Input.GetKeyUp(KeyCode.I))
        {
            if (inventoryOn == false)
            {
                inventoryOn = true;
                inventory.SetActive(true);
            }
            else if (inventoryOn == true)
            {
                inventoryOn = false;
                inventory.SetActive(false);
            }
        }
        potionHtext.text = potionHealth.ToString();
        potionLvl1text.text = potionLvl1.ToString();
        arcrystaltext.text = ArcaneCrystal.ToString();
    }
}
