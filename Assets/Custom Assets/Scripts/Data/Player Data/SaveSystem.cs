using UnityEngine;
using System.IO; 
using System.Runtime.Serialization.Formatters.Binary;

public static class SaveSystem 
{
 public static void SavePlayer(THEPlayer player)
 {
     BinaryFormatter formatter = new BinaryFormatter();
     string path = Application.persistentDataPath + "/player.fun";
     FileStream stream = new FileStream(path, FileMode.Create);

     THEPlayerData data = new THEPlayerData(player);

     formatter.Serialize(stream, data);
     stream.Close();
 }

    public static THEPlayerData LoadPlayer()
    {
        string path = Application.persistentDataPath + "/player.fun";
        if (File.Exists(path))
        {
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream stream = new FileStream(path, FileMode.Open);
    
            THEPlayerData data = formatter.Deserialize(stream) as THEPlayerData;
            stream.Close();
            return data;
        }
        else
        {
            Debug.LogError("Save file not found in " + path);
            return null;
        }
    }

}
