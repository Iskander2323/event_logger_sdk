using NativeWebSocket;
using UnityEngine;
using System.Text;

public class WebSocketDataSink : IDataSink
{
    private WebSocket ws;

    public WebSocketDataSink(string url)
    {
        ws = new WebSocket(url);

  
        ws.OnOpen += () =>
        {
            Debug.Log("[WebSocket] Connection open!");
        };

        
        ws.OnError += (e) =>
        {
            Debug.LogError("[WebSocket] Error: " + e);
        };


        ws.OnClose += (e) =>
        {
            Debug.Log("[WebSocket] Connection closed with code: " + e);
        };

       
        ws.OnMessage += (bytes) =>
        {
            string msg = Encoding.UTF8.GetString(bytes);
            Debug.Log("[WebSocket] Message received: " + msg);
        };
    }

    public async void Connect()
    {
        await ws.Connect();
    }

  
    public async void Write(string message)
    {
        if (ws != null && ws.State == WebSocketState.Open)
        {
            await ws.SendText(message);
            Debug.Log("[WebSocket] Sent: " + message);
        }
        else
        {
            Debug.LogWarning("[WebSocket] Can't send, connection not open!");
        }
    }

    public void DispatchMessageQueue()
    {
#if !UNITY_WEBGL || UNITY_EDITOR
        ws.DispatchMessageQueue();
#endif
    }


    public async void Close()
    {
        if (ws != null)
        {
            await ws.Close();
            Debug.Log("[WebSocket] Connection closed manually.");
        }
    }
}

