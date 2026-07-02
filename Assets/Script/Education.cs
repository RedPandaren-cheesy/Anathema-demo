using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Education : MonoBehaviour
{
    public GameObject[] battleEducation;
    public GameObject[] battleEducationBlocked;
    public int index = 0;
    public void Destroy()
    {
        
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyUp(KeyCode.Space))
        {
            if (index >= 9)
            {
                Destroy(gameObject);
            }
            else
            {
                battleEducation[index].SetActive(false);
                battleEducationBlocked[index].SetActive(true);
                index += 1;
                battleEducationBlocked[index].SetActive(false);
                battleEducation[index].SetActive(true);
            }
        }
    }
}
