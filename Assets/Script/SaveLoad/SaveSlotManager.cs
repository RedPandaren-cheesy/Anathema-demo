using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class SaveSlotManager
{
    public static SaveSlot currentSlot = SaveSlot.Slot1;

    public static void SetSlot(int slotIndex)
    {
        currentSlot = (SaveSlot)slotIndex;
        PlayerPrefs.SetInt("CurrentSlot", slotIndex); // сохраняем выбор
    }

    public static void LoadSelectedSlot()
    {
        currentSlot = (SaveSlot)PlayerPrefs.GetInt("CurrentSlot", 0); // по умолчанию Slot1
    }
}
