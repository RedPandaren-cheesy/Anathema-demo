using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class Journal : MonoBehaviour
{
    public Text title;
    public Text description;
    public Text reward;

    public string titleText;
    public string descriptionText;
    public int xpReward;
    public int goldReward;
    void Start()
    {
        
    }
    void Update()
    {
        title.text = titleText;
        description.text = descriptionText;
        reward.text = xpReward + goldReward.ToString();
    }
}
