using UnityEngine;
using UnityEngine.UI;

public class SynapseTestController : MonoBehaviour
{
    [SerializeField] private Button activateSynapseButton;
    [SerializeField] private Button triggerCommunicationButton;
    [SerializeField] private Button clearAllButton;
    [SerializeField] private Text statusText;
    [SerializeField] private Text sphereCountText;

    private int synapseCounter = 0;

    void Start()
    {
        if (activateSynapseButton != null)
        {
            activateSynapseButton.onClick.AddListener(OnActivateSynapse);
        }

        if (triggerCommunicationButton != null)
        {
            triggerCommunicationButton.onClick.AddListener(OnTriggerCommunication);
        }

        if (clearAllButton != null)
        {
            clearAllButton.onClick.AddListener(OnClearAll);
        }

        UpdateStatus("Ready. Click 'Activate Synapse' to start.");
        InvokeRepeating(nameof(UpdateSphereCount), 0.5f, 0.5f);
    }

    void OnActivateSynapse()
    {
        if (OrleansRestClient.Instance == null)
        {
            UpdateStatus("Error: OrleansRestClient not found!");
            return;
        }

        string synapseId = $"unity-synapse-{synapseCounter++}";
        UpdateStatus($"Activating {synapseId}...");

        OrleansRestClient.Instance.ActivateSynapse(synapseId, (success, message) =>
        {
            if (success)
            {
                UpdateStatus($"✓ {message}");
            }
            else
            {
                UpdateStatus($"✗ Failed: {message}");
            }
        });
    }

    void OnTriggerCommunication()
    {
        if (OrleansRestClient.Instance == null)
        {
            UpdateStatus("Error: OrleansRestClient not found!");
            return;
        }

        UpdateStatus("Triggering communication...");

        OrleansRestClient.Instance.TriggerCommunication((success, message) =>
        {
            if (success)
            {
                UpdateStatus($"✓ {message}");
            }
            else
            {
                UpdateStatus($"✗ Failed: {message}");
            }
        });
    }

    void OnClearAll()
    {
        if (SynapseVisualizer.Instance != null)
        {
            SynapseVisualizer.Instance.ClearAll();
            UpdateStatus("Cleared all spheres (they will respawn if grains are still active)");
        }
    }

    void UpdateStatus(string message)
    {
        if (statusText != null)
        {
            statusText.text = message;
        }
        Debug.Log($"[TestController] {message}");
    }

    void UpdateSphereCount()
    {
        if (sphereCountText != null && SynapseVisualizer.Instance != null)
        {
            int count = SynapseVisualizer.Instance.GetActiveSphereCount();
            sphereCountText.text = $"Active Spheres: {count}";
        }
    }

    void OnDestroy()
    {
        CancelInvoke(nameof(UpdateSphereCount));
    }
}
