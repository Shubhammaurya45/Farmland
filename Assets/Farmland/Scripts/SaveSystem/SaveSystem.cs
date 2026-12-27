using System.IO;
using UnityEngine;

public static class SaveSystem
{
    private static string SaveFolder => Application.persistentDataPath + "/Saves/";

    private static string GetSavePath(string fileName)
    {
        return Path.Combine(SaveFolder, fileName + ".json");
    }

    public static void Save<T>(T data, string fileName)
    {
        try
        {
            if (!Directory.Exists(SaveFolder))
            {
                Directory.CreateDirectory(SaveFolder);
            }

            string json = JsonUtility.ToJson(data, true);

            string path = GetSavePath(fileName);
            string tempPath = path + ".tmp";

            File.WriteAllText(tempPath, json);

            if (File.Exists(path))
            {
                File.Delete(path);
            }

            File.Move(tempPath, path);

            Debug.Log("Game Saved Successfully!");
        }
        catch (System.Exception e)
        {
            Debug.LogError("Save Failed: " + e.Message);
        }
    }

    public static T Load<T>(string fileName)
        where T : new()
    {
        try
        {
            string path = GetSavePath(fileName);

            if (!File.Exists(path))
            {
                Debug.LogWarning("Save File Not Found!");
                return new T();
            }

            string json = File.ReadAllText(path);

            T data = JsonUtility.FromJson<T>(json);

            if (data == null)
                return new T();

            Debug.Log("Game Loaded Successfully!");

            return data;
        }
        catch (System.Exception e)
        {
            Debug.LogError("Load Failed: " + e.Message);
            return new T();
        }
    }

    public static bool HasSave(string fileName)
    {
        return File.Exists(GetSavePath(fileName));
    }

    public static void DeleteSave(string fileName)
    {
        string path = GetSavePath(fileName);

        if (File.Exists(path))
        {
            File.Delete(path);
            Debug.Log("Save Deleted!");
        }
    }
}
