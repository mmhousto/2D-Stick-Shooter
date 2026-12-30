using System;
using System.IO;
using UnityEngine;

// Small files with what the player did. In a browser there is no such folder, so they go where the settings are.
// What comes back can be broken or changed by somebody, so whoever reads it has to check the numbers.
public static class SaveFiles
{
    // Ours are far below that
    private const int MOST_LETTERS = 1000000;

#if UNITY_WEBGL && !UNITY_EDITOR
    private static string Read(string name) => PlayerPrefs.GetString(name, "");

    private static void Write(string name, string text)
    {
        PlayerPrefs.SetString(name, text);
        PlayerPrefs.Save();
    }

    private static void Remove(string name)
    {
        PlayerPrefs.DeleteKey(name);
        PlayerPrefs.Save();
    }
#else
    private static string PathOf(string name) => Path.Combine(Application.persistentDataPath, name + ".json");

    private static string Read(string name)
    {
        FileInfo file = new FileInfo(PathOf(name));
        return !file.Exists || file.Length > MOST_LETTERS ? "" : File.ReadAllText(file.FullName);
    }

    // First next to it, so there is always a whole file even if the game stops in the middle of this
    private static void Write(string name, string text)
    {
        string path = PathOf(name), fresh = path + ".new";
        File.WriteAllText(fresh, text);
        if (File.Exists(path)) File.Replace(fresh, path, null);
        else File.Move(fresh, path);
    }

    private static void Remove(string name) => File.Delete(PathOf(name));
#endif

    // Null when there is none, or it cannot be read
    public static T Load<T>(string name) where T : class
    {
        try
        {
            string text = Read(name);
            return string.IsNullOrEmpty(text) || text.Length > MOST_LETTERS ? null : JsonUtility.FromJson<T>(text);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Could not read {name}: {e.Message}");
            return null;
        }
    }

    // False when it did not work, a disk can be full
    public static bool Save(string name, object what)
    {
        try
        {
            Write(name, JsonUtility.ToJson(what));
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"Could not write {name}: {e.Message}");
            return false;
        }
    }

    public static void Delete(string name)
    {
        try
        {
            Remove(name);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Could not delete {name}: {e.Message}");
        }
    }
}
