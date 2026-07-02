using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogSaver : MonoBehaviour
{
    public bool[] firstDialogsSaver;
    public CharacterTest[] characters;
    public bool[] campFiresSaver;
    public CampFire[] campFires;
    // Start is called before the first frame update
    void Start()
    {
        for(byte i = 0; i < characters.Length; i++)
        {
            if (characters[i] != null)
            {
                characters[i].firstDialog = firstDialogsSaver[i];
            }
        }
        for (byte i = 0; i < campFires.Length; i++)
        {
            if (campFires[i] != null)
            {
                campFires[i].teleportTrue = campFiresSaver[i];
                /*
                for (byte c = i; c < campFires[i].teleportTrue.Length + i; c++)
                {
                    Debug.Log("Rjcnh`");
                    campFires[i].teleportTrue[c - i] = campFiresSaver[c];
                }
                */
            }
        }
        foreach(CampFire campfire in campFires)
        {
            //campfire.teleportTrue = firstDialogsSaver[];
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}