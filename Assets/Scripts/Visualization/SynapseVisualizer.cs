using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SynapseVisualizer : MonoBehaviour
{
    public static SynapseVisualizer Instance { get; private set; }

    [SerializeField] private Material sphereMaterial;
    [SerializeField] private Material lineMaterial;
    [SerializeField] private float sphereRadius = 0.5f;
    [SerializeField] private float lineDisplayDuration = 2f;

    private readonly Dictionary<string, GameObject> activeSpheres = new();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SpawnSphere(string synapseId, Vector3 position)
    {
        if (activeSpheres.ContainsKey(synapseId))
        {
            Debug.LogWarning($"Sphere {synapseId} already exists");
            return;
        }

        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.name = $"Synapse_{synapseId}";
        sphere.transform.position = position;
        sphere.transform.localScale = Vector3.one * sphereRadius;

        Renderer renderer = sphere.GetComponent<Renderer>();
        if (sphereMaterial != null)
        {
            renderer.material = sphereMaterial;
        }
        else
        {
            renderer.material.color = Random.ColorHSV(0f, 1f, 0.8f, 1f, 0.8f, 1f);
        }

        activeSpheres[synapseId] = sphere;
        Debug.Log($"[Visualizer] Spawned sphere: {synapseId} at {position}");
    }

    public void DestroySphere(string synapseId)
    {
        if (activeSpheres.TryGetValue(synapseId, out GameObject sphere))
        {
            Destroy(sphere);
            activeSpheres.Remove(synapseId);
            Debug.Log($"[Visualizer] Destroyed sphere: {synapseId}");
        }
        else
        {
            Debug.LogWarning($"[Visualizer] Sphere {synapseId} not found for destruction");
        }
    }

    public void DrawCommunicationLine(string fromSynapseId, string toSynapseId)
    {
        if (!activeSpheres.TryGetValue(fromSynapseId, out GameObject fromSphere))
        {
            Debug.LogWarning($"Source sphere {fromSynapseId} not found");
            return;
        }

        if (!activeSpheres.TryGetValue(toSynapseId, out GameObject toSphere))
        {
            Debug.LogWarning($"Target sphere {toSynapseId} not found");
            return;
        }

        GameObject lineObj = new GameObject($"Line_{fromSynapseId}_to_{toSynapseId}");
        LineRenderer line = lineObj.AddComponent<LineRenderer>();

        line.startWidth = 0.05f;
        line.endWidth = 0.05f;
        line.positionCount = 2;
        line.SetPosition(0, fromSphere.transform.position);
        line.SetPosition(1, toSphere.transform.position);

        if (lineMaterial != null)
        {
            line.material = lineMaterial;
        }
        else
        {
            line.material = new Material(Shader.Find("Sprites/Default"));
            line.material.color = Color.yellow;
        }

        StartCoroutine(RemoveLineAfterDelay(line, lineDisplayDuration));
        Debug.Log($"[Visualizer] Drew line: {fromSynapseId} → {toSynapseId}");
    }

    private IEnumerator RemoveLineAfterDelay(LineRenderer line, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (line != null)
        {
            Destroy(line.gameObject);
        }
    }

    public void ClearAll()
    {
        foreach (var kvp in activeSpheres)
        {
            Destroy(kvp.Value);
        }
        activeSpheres.Clear();
        Debug.Log("[Visualizer] Cleared all spheres");
    }

    public int GetActiveSphereCount()
    {
        return activeSpheres.Count;
    }
}
