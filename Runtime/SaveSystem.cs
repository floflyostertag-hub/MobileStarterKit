using System;
using System.IO;
using UnityEngine;

namespace MobileStarterKit
{
    /// <summary>Saves [Serializable] classes as JSON in persistentDataPath.</summary>
    public static class SaveSystem
    {
        static string PathFor(string key) =>
            Path.Combine(Application.persistentDataPath, key + ".json");

        public static void Save<T>(string key, T data)
        {
            string path = PathFor(key);
            string temp = path + ".tmp";
            // Write to a temp file first so a crash does not destroy the old save.
            File.WriteAllText(temp, JsonUtility.ToJson(data));
            if (File.Exists(path)) File.Replace(temp, path, null);
            else File.Move(temp, path);
        }

        public static T Load<T>(string key) where T : new()
        {
            string path = PathFor(key);
            if (!File.Exists(path)) return new T();
            try
            {
                T data = JsonUtility.FromJson<T>(File.ReadAllText(path));
                return data == null ? new T() : data;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Could not load '{key}': {e.Message}");
                return new T();
            }
        }
    }
}
