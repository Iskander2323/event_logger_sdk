using NativeWebSocket;
using UnityEngine;
using System.Threading.Tasks;

[System.Serializable]
public class PlayerMessage
{
    public string type;
    public string playerId;
    public int score;
}

public class TestWebSocket : MonoBehaviour
{
    WebSocket ws;



    async void Start()
    {
        ws = new WebSocket("wss://ws.postman-echo.com/raw");

        ws.OnOpen += () =>
        {
            Debug.Log("Connection open!");
        };

        ws.OnError += (e) =>
        {
            Debug.Log("Error! " + e);
        };

        ws.OnClose += (e) =>
        {
            Debug.Log("Connection closed!");
        };

        ws.OnMessage += (bytes) =>
        {
            var message = System.Text.Encoding.UTF8.GetString(bytes);
            Debug.Log("OnMessage! " + message);
        };

        // Keep sending messages every 0.3s
        InvokeRepeating(nameof(SendWebSocketMessage), 1.0f, 0.3f);

        await ws.Connect();
    }

    async void SendWebSocketMessage()
    {
        if (ws != null && ws.State == WebSocketState.Open)
        {
            PlayerMessage msg = new PlayerMessage
            {
                type = "update",
                playerId = "player123",
                score = 42
            };

            string json = JsonUtility.ToJson(msg);
            await ws.SendText(json);

            Debug.Log("JSON sent: " + json);
        }
    }


    void Update()
    {
#if !UNITY_WEBGL || UNITY_EDITOR
        ws?.DispatchMessageQueue();
#endif
    }

    async void OnDestroy()
    {
        await ws.Close();
    }
}
