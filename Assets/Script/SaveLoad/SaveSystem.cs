using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using JetBrains.Annotations;

public static class SaveSystem
{

    public static void SavePlayer(Player player, int currentSlot)
    {
        BinaryFormatter formatter = new BinaryFormatter();

        string path = Application.persistentDataPath + $"/player.SaveFile{currentSlot}.save";
        FileStream streem = new FileStream(path, FileMode.Create);

        PlayerData data = new PlayerData(player);

        formatter.Serialize(streem, data);
        streem.Close();

    }
    public static PlayerData LoadPlayer(int SaveSlot)
    {
        string path = Application.persistentDataPath + $"/player.SaveFile{SaveSlot}.save"; 
        FileInfo file = new FileInfo(path);
        if (File.Exists(path))
        {
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream stream = new FileStream(path, FileMode.Open);

            PlayerData data = formatter.Deserialize(stream) as PlayerData;
            stream.Close();

            return data;
        }
        else
        {
            Debug.LogError("Save file not found in" + path);
            return null;
        }
    }
}