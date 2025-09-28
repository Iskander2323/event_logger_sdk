using System.Collections.Generic;
using UnityEngine;

public class InMemoryDataSink : IDataSink
{
    private List<string> logs = new List<string>();

    public void Write(string message)
    {

        logs.Add(message);
        Debug.Log("Added message to list");
    }

    public IEnumerable<string> GetLogs()
    {
        return logs;
    }
}
