using System.IO;
using UnityEngine;

public class FileUtility
{
    // Write an object to a desired file
    public static bool WriteObjectToFile(object obj, string filename)
    {
        // Validate parameters
        if (obj == null)
        {
            Debug.LogError("Failed to write object to file; obj is null");
            return false;
        }
        else if (filename == null || filename == "")
        {
            Debug.LogError("Failed to write object to file; filename is null");
            return false;
        }

        // JSONify object
        string jsonObjString = JsonUtility.ToJson(obj);
        if (jsonObjString == null || jsonObjString == "")
        {
            Debug.LogError("Failed to write object to file; json string is null");
            return false;
        }

        // Create filepath
        string filePath = Path.Join(Application.persistentDataPath, filename);
        if (filePath == null || filePath == "")
        {
            Debug.LogError("Failed to write object to file; file path is null");
            return false;
        }

        // Write object JSON string to file
        File.WriteAllText(filePath, jsonObjString);
        return true;
    }

    // Read an object from a desired file
    public static T ReadObjectFromFile<T>(string filename)
    {
        // Validate parameters
        if (filename == null)
        {
            Debug.LogError("Failed to read object from file; filename is null");
            return default;
        }

        // Create filepath
        string filePath = Path.Join(Application.persistentDataPath, filename);
        if (filePath == null || filePath == "")
        {
            Debug.LogError("Failed to read object from file; file path is null");
            return default;
        }

        // Check if file exists
        if (!File.Exists(filePath))
        {
            Debug.LogError("Failed to read object from file; file does not exist");
            return default;
        }

        // Read object JSON string from file
        string jsonObjString = File.ReadAllText(filePath);
        if (jsonObjString == null || jsonObjString == "")
        {
            Debug.LogError("Failed to read object from file; json string is null");
            return default;
        }

        // Create an object from the JSON string
        T obj = JsonUtility.FromJson<T>(jsonObjString);
        if (obj == null)
        {
            Debug.LogError("Failed to read object from file; object is null");
            return default;
        }

        return obj;
    }
}
