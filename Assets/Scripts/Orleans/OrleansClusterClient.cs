using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

[Serializable]
public class Vector3Message
{
    public float x;
    public float y;
    public float z;
}

public class OrleansClusterClient : MonoBehaviour
{
    public static OrleansClusterClient Instance { get; private set; }

    [SerializeField] private string hubUrl = "http://synapsevisualization.dev.localhost:5200/visualizationHub";
    [SerializeField] private float reconnectInterval = 5f;

    private string connectionToken;
    private bool isConnected = false;
    private Coroutine pollCoroutine;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        StartCoroutine(ConnectToHub());
    }

    void OnDestroy()
    {
        Disconnect();
    }

    private IEnumerator ConnectToHub()
    {
        Debug.Log("[ClusterClient] Connecting to SignalR hub...");

        string negotiateUrl = $"{hubUrl}/negotiate";
        using (UnityWebRequest request = UnityWebRequest.PostWwwForm(negotiateUrl, ""))
        {
            request.SetRequestHeader("Content-Type", "application/json");
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                string response = request.downloadHandler.text;
                Debug.Log($"[ClusterClient] Negotiate response: {response}");

                NegotiateResponse negotiateResponse = JsonUtility.FromJson<NegotiateResponse>(response);
                connectionToken = negotiateResponse.connectionToken;

                isConnected = true;
                Debug.Log($"[ClusterClient] Connected with token: {connectionToken}");

                StartLongPolling();
            }
            else
            {
                Debug.LogError($"[ClusterClient] Failed to connect: {request.error}");
                yield return new WaitForSeconds(reconnectInterval);
                StartCoroutine(ConnectToHub());
            }
        }
    }

    private void StartLongPolling()
    {
        if (pollCoroutine != null)
        {
            StopCoroutine(pollCoroutine);
        }
        pollCoroutine = StartCoroutine(PollMessages());
    }

    private IEnumerator PollMessages()
    {
        while (isConnected)
        {
            string pollUrl = $"{hubUrl}?id={connectionToken}";
            using (UnityWebRequest request = UnityWebRequest.Get(pollUrl))
            {
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    string messages = request.downloadHandler.text;
                    if (!string.IsNullOrEmpty(messages))
                    {
                        ProcessMessages(messages);
                    }
                }
                else
                {
                    Debug.LogWarning($"[ClusterClient] Poll failed: {request.error}");
                    isConnected = false;
                    StartCoroutine(ConnectToHub());
                    yield break;
                }
            }

            yield return new WaitForSeconds(0.1f);
        }
    }

    private void ProcessMessages(string messagesJson)
    {
        Debug.Log($"[ClusterClient] Received messages: {messagesJson}");
    }

    public void ActivateSynapse(string synapseId, Vector3 position, Action<bool, string> callback = null)
    {
        StartCoroutine(InvokeHubMethod("ActivateSynapse",
            new object[] { synapseId, position.x, position.y, position.z }, callback));
    }

    public void SendMessage(string fromId, string toId, string message, Action<bool, string> callback = null)
    {
        StartCoroutine(InvokeHubMethod("SendMessage",
            new object[] { fromId, toId, message }, callback));
    }

    private IEnumerator InvokeHubMethod(string methodName, object[] arguments, Action<bool, string> callback)
    {
        if (!isConnected)
        {
            callback?.Invoke(false, "Not connected to hub");
            yield break;
        }

        string invokeUrl = $"{hubUrl}?id={connectionToken}";
        string jsonData = CreateInvocationMessage(methodName, arguments);

        using (UnityWebRequest request = new UnityWebRequest(invokeUrl, "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log($"[ClusterClient] Method {methodName} invoked successfully");
                callback?.Invoke(true, $"Method {methodName} invoked");
            }
            else
            {
                Debug.LogError($"[ClusterClient] Failed to invoke {methodName}: {request.error}");
                callback?.Invoke(false, request.error);
            }
        }
    }

    private string CreateInvocationMessage(string methodName, object[] arguments)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("{\"type\":1,\"target\":\"");
        sb.Append(methodName);
        sb.Append("\",\"arguments\":[");

        for (int i = 0; i < arguments.Length; i++)
        {
            if (i > 0) sb.Append(",");

            if (arguments[i] is string)
            {
                sb.Append("\"").Append(arguments[i]).Append("\"");
            }
            else
            {
                sb.Append(arguments[i]);
            }
        }

        sb.Append("]}");
        return sb.ToString();
    }

    private void Disconnect()
    {
        isConnected = false;
        if (pollCoroutine != null)
        {
            StopCoroutine(pollCoroutine);
            pollCoroutine = null;
        }
        Debug.Log("[ClusterClient] Disconnected");
    }
}

[Serializable]
public class NegotiateResponse
{
    public string connectionToken;
    public string connectionId;
    public string negotiateVersion;
    public AvailableTransport[] availableTransports;
}

[Serializable]
public class AvailableTransport
{
    public string transport;
    public string[] transferFormats;
}
