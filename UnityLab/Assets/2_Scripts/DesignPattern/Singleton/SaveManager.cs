using UnityEngine;
using System.IO;

public class SaveManager
{
    private static string SavePath => Path.Combine(Application.persistentDataPath, "Save.json");

    public SaveData Data { get; private set; } = new SaveData();

    public SaveManager()
    {
        if(File.Exists(SavePath))
            Data = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
    }
    
    public void Save() => File.WriteAllText(SavePath, JsonUtility.ToJson(Data));
}
