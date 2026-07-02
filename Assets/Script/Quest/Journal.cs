using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class Journal : MonoBehaviour
{
    public Text title;
    public Text description;
    public Text reward;
    public Text rewardXP;
    public Text progressText;

    public string progress;
    public string titleText;
    public string descriptionText;
    public int xpReward;
    public int goldReward;
    void Start()
    {
        
    }
    void Update()
    {
        progressText.text = progress;
        title.text = titleText;
        description.text = descriptionText;
        rewardXP.text = xpReward.ToString() + " Опыта";
        reward.text = goldReward.ToString() + " Серебрянных";
    }
}
