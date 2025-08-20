using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class House : MonoBehaviour
{
    public GameObject location;
    public GameObject room;
    public GameObject house;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            house.SetActive(false);
            location.SetActive(false);
            room.SetActive(true);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            house.SetActive(true);
            location.SetActive(true);
            room.SetActive(false);
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
