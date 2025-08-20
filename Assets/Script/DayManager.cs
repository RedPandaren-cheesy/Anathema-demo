using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class DayManager : MonoBehaviour
{
    public int day;
    public Text text;
    public Animator hint;
    public int eventNumber;
    public bool[] eventTrue;
    void Start()
    {

        eventTrue[eventNumber] = true;
    }
    public void StardOfDay()
    {
        eventNumber = Random.Range(1, 10);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
