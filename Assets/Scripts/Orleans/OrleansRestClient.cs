using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

[Serializable]
public class SynapseInfo
{
    public string id;
    public PositionInfo position;
    public string activatedAt;
    public int messageCount;
}

[Serializable]
public class PositionInfo
{
    public float X;
    public float Y;
    public float Z;

    public Vector3 ToUnityVector3()
    {
        return new Vector3(X, Y, Z);
    }
}

[Serializable]
public class ActivateResponse
{
    public string synapseId;
    public PositionInfo position;
    public string activatedAt;
    public int messageCount;
}

[Serializable]
public class ActiveSynapsesResponse
{
    public int count;
    public List<SynapseInfo> synapses;
}

public class OrleansRestClient : MonoBehaviour
{
    public static OrleansRestClient Instance { get; private set; }

    [SerializeField] private string baseUrl = "https://synapsevisualization.dev.localhost:7200";
    [SerializeField] private float pollInterval = 2f;

    private HashSet<string> knownSynapses = new HashSet<string>();
    private bool isPolling = false;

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
        StartPolling();
    }

    void OnDestroy()
    {
        StopPolling();
    }

    public void StartPolling()
    {
        if (!isPolling)
        {
            isPolling = true;
            StartCoroutine(PollActiveSynapses());
            Debug.Log("[OrleansClient] Started polling active synapses");
        }
    }

    public void StopPolling()
    {
        isPolling = false;
        Debug.Log("[OrleansClient] Stopped polling");
    }

    private IEnumerator PollActiveSynapses()
    {
        while (isPolling)
        {
            yield return StartCoroutine(GetActiveSynapses());
            yield return new WaitForSeconds(pollInterval);
        }
    }

    private IEnumerator GetActiveSynapses()
    {
        string url = $"{baseUrl}/api/Visualization/active";

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            request.certificateHandler = new AcceptAllCertificatesHandler();
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                string json = request.downloadHandler.text;
                ActiveSynapsesResponse response = JsonUtility.FromJson<ActiveSynapsesResponse>(json);

                ProcessActiveSynapsesUpdate(response);
            }
            else
            {
                Debug.LogWarning($"[OrleansClient] Failed to get active synapses: {request.error}");
            }
        }
    }

    private void ProcessActiveSynapsesUpdate(ActiveSynapsesResponse response)
    {
        HashSet<string> currentSynapses = new HashSet<string>();

        foreach (SynapseInfo synapse in response.synapses)
        {
            currentSynapses.Add(synapse.id);

            if (!knownSynapses.Contains(synapse.id))
            {
                Vector3 position = synapse.position.ToUnityVector3();
                SynapseVisualizer.Instance?.SpawnSphere(synapse.id, position);
                knownSynapses.Add(synapse.id);
            }
        }

        List<string> toRemove = new List<string>();
        foreach (string knownId in knownSynapses)
        {
            if (!currentSynapses.Contains(knownId))
            {
                SynapseVisualizer.Instance?.DestroySphere(knownId);
                toRemove.Add(knownId);
            }
        }

        foreach (string id in toRemove)
        {
            knownSynapses.Remove(id);
        }
    }

    public void ActivateSynapse(string synapseId, Action<bool, string> callback = null)
    {
        StartCoroutine(ActivateSynapseCoroutine(synapseId, callback));
    }

    private IEnumerator ActivateSynapseCoroutine(string synapseId, Action<bool, string> callback)
    {
        string url = $"{baseUrl}/api/Visualization/activate";

        ActivateRequest activateRequest = new ActivateRequest
        {
            synapseId = synapseId,
            x = UnityEngine.Random.Range(-5f, 5f),
            y = 0,
            z = UnityEngine.Random.Range(-5f, 5f)
        };

        string jsonBody = JsonUtility.ToJson(activateRequest);

        using (UnityWebRequest request = UnityWebRequest.Post(url, jsonBody, "application/json"))
        {
            request.certificateHandler = new AcceptAllCertificatesHandler();
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                string json = request.downloadHandler.text;
                ActivateResponse response = JsonUtility.FromJson<ActivateResponse>(json);

                Debug.Log($"[OrleansClient] Activated synapse: {response.synapseId}");
                callback?.Invoke(true, $"Activated {response.synapseId}");
            }
            else
            {
                Debug.LogError($"[OrleansClient] Failed to activate synapse: {request.error}");
                callback?.Invoke(false, request.error);
            }
        }
    }

    public void TriggerCommunication(Action<bool, string> callback = null)
    {
        StartCoroutine(TriggerCommunicationCoroutine(callback));
    }

    private IEnumerator TriggerCommunicationCoroutine(Action<bool, string> callback)
    {
        string url = $"{baseUrl}/api/Visualization/send-message";

        SendMessageRequest sendRequest = new SendMessageRequest
        {
            fromSynapseId = "test-synapse-1",
            toSynapseId = "test-synapse-2",
            message = "Hello from Unity"
        };

        string jsonBody = JsonUtility.ToJson(sendRequest);

        using (UnityWebRequest request = UnityWebRequest.Post(url, jsonBody, "application/json"))
        {
            request.certificateHandler = new AcceptAllCertificatesHandler();
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("[OrleansClient] Triggered communication");

                SynapseVisualizer.Instance?.DrawCommunicationLine("test-synapse-1", "test-synapse-2");

                callback?.Invoke(true, "Communication triggered");
            }
            else
            {
                Debug.LogError($"[OrleansClient] Failed to trigger communication: {request.error}");
                callback?.Invoke(false, request.error);
            }
        }
    }
}

[Serializable]
public class ActivateRequest
{
    public string synapseId;
    public float x;
    public float y;
    public float z;
}

[Serializable]
public class SendMessageRequest
{
    public string fromSynapseId;
    public string toSynapseId;
    public string message;
}

public class AcceptAllCertificatesHandler : CertificateHandler
{
    protected override bool ValidateCertificate(byte[] certificateData)
    {
        return true;
    }
}
