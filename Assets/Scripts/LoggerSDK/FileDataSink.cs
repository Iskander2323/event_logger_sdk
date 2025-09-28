using System;
using System.IO;
using UnityEngine;

public class FileDataSink : IDataSink
{
    private string filePath;

    public FileDataSink(string customFolderPath = null)
    {
        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string fileName = $"log_{timestamp}.txt";

        if (string.IsNullOrEmpty(customFolderPath))
        {
            customFolderPath = Application.persistentDataPath;
        }

        filePath = Path.Combine(customFolderPath, fileName);

        Directory.CreateDirectory(customFolderPath);

        Debug.Log($"[FileDataSink] Log file will be saved at: {filePath}");
    }

    public void Write(string message)
    {
        File.AppendAllText(filePath, message + "\n");
    }
}
