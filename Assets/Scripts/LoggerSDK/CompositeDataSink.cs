using System.Collections.Generic;
using UnityEngine;

public class CompositeDataSink : IDataSink
{
    private readonly List<IDataSink> sinks = new List<IDataSink>();

    public CompositeDataSink(params IDataSink[] sinks)
    {
        this.sinks.AddRange(sinks);
    }

    public void Write(string message)
    {
        foreach (var sink in sinks)
        {
            sink.Write(message);
        }
    }
}

