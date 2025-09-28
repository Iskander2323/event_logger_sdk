using System;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    void Start()
    {
        IDataSink fileSink = new FileDataSink("C:\\Users\\iska2\\MyLogs");

        // WebSocket
        var ws = "wss://ws.postman-echo.com/raw";
        IDataSink wsSink = new WebSocketDataSink(ws);

        IDataSink inMemorySink = new InMemoryDataSink();

        // Composite
        IDataSink composite = new CompositeDataSink(fileSink, wsSink, inMemorySink);

        // Analytics-ке интеграциялау
        EmoSdkAnalytics.Instance.Init(composite);

        // Session бастау
        var sessionData = new Dictionary<string, object>()
    {
        { "level", 1 },
        { "playerName", "Iskander" }
    };
        EmoSdkAnalytics.Instance.InitialSession(sessionData);

        EmoSdkAnalytics.Instance.LogGameEvent(GameEventType.game, "test_event", sessionData);
    }
}
