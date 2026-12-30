using UnityEngine;
using System.IO;

public sealed class SaveManager
{
    public static SaveManager Instance
    {
        get
        {
            return _instance ??= new SaveManager();
        }
    }
    public SaveData Data { get; private set; } = new SaveData();
    
    private static SaveManager _instance;
    private static string SavePath => Path.Combine(Application.persistentDataPath, "Save.json");
    
    private SaveManager()
    {
        if(File.Exists(SavePath))
            Data = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
    }
    
    public void Save() => File.WriteAllText(SavePath, JsonUtility.ToJson(Data));
}
