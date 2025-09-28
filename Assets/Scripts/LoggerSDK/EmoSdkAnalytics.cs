using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public enum GameEventType{ game, ui, audio, other }

public class EmoSdkAnalytics : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    private string uid;
    private static EmoSdkAnalytics _instance;
    private IDataSink dataSink;
    public static EmoSdkAnalytics Instance
    {
        get
        {
            if (_instance == null)
            {

                GameObject go = new GameObject("EmoSdkAnalytics");
                _instance = go.AddComponent<EmoSdkAnalytics>();
                DontDestroyOnLoad(go);
            }
            return _instance;
        }
    }
    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(this.gameObject);
    }

    public void Init(IDataSink sink)
    {
        dataSink = sink;
    }



    public string InitialSession(Dictionary<string, object> sessionData)
    {
        string randomUid = Guid.NewGuid().ToString();

        uid = randomUid;

        foreach (var pair in sessionData)
        {
            Debug.Log($"Key: {pair.Key}, Value: {pair.Value}");
        }

        Debug.Log($"[Analytics] Session started with uid={uid}");
        return randomUid;
    }
    public string GetUid()
    {
        return uid;
    }

    public void LogGameEvent(GameEventType type, string eventName, Dictionary<string, object> data)
    {
        var logMessage = $"EventType={type}, EventName={eventName}";
        dataSink?.Write(logMessage);
        if (data != null)
        {
            foreach (var pair in data)
            {
                dataSink?.Write($"   Param: {pair.Key} = {pair.Value}");
            }
        }
    }


      public void LogPlayerEvent(string eventName, Dictionary<string, object> data)
    {

        Debug.Log($"[Analytics] EventName={eventName}");
        if (data != null)
        {
            foreach (var pair in data)
            {
                Debug.Log($"   Param: {pair.Key} = {pair.Value}");
            }
        }
    }





}
