# Unity Synapse Visualization - Setup Guide

## Overview

This Unity project visualizes Orleans grain lifecycle in real-time:
- **Spheres spawn** when Orleans grains activate
- **Spheres disappear** when grains deactivate (after 10 seconds)
- **Lines appear** between spheres during inter-grain communication

## Architecture

```
Unity (REST Client) ←→ HTTP ←→ synapse-visualization service ←→ Orleans Cluster
                                                                   ↓
                                                           VisualizationSynapse Grains
```

## Unity Scripts

### 1. **OrleansRestClient.cs**
- Polls `/test/active` endpoint every 2 seconds
- Detects new/removed grains and updates visualization
- Provides methods to activate synapses and trigger communication

### 2. **SynapseVisualizer.cs**
- Spawns/destroys sphere GameObjects
- Draws LineRenderers between communicating spheres
- Manages active sphere dictionary

### 3. **SynapseTestController.cs**
- UI controller for testing
- Buttons to activate synapses and trigger communication
- Status display

## Unity Scene Setup

### Step 1: Create Scene

1. Open Unity project at `E:\sources\ToDelete\UnityAssistant`
2. Create new scene: `File → New Scene`
3. Save as: `Assets/Scenes/SynapseVisualization.unity`

### Step 2: Add Manager GameObjects

1. **Create Orleans Client Manager:**
   - Create empty GameObject: `GameObject → Create Empty`
   - Rename to: `OrleansClientManager`
   - Add script: `OrleansRestClient.cs`
   - Configure Base URL: `http://synapsevisualization.dev.localhost:5200`
   - Configure Poll Interval: `2` seconds

2. **Create Synapse Visualizer:**
   - Create empty GameObject
   - Rename to: `SynapseVisualizer`
   - Add script: `SynapseVisualizer.cs`
   - Configure:
     - Sphere Radius: `0.5`
     - Line Display Duration: `2` seconds

3. **Create Main Camera:**
   - Position: `(0, 10, -10)`
   - Rotation: `(30, 0, 0)` (looking down at origin)

4. **Add Directional Light:**
   - `GameObject → Light → Directional Light`

### Step 3: Create UI Canvas

1. **Create Canvas:**
   - `GameObject → UI → Canvas`
   - Canvas Scaler: Scale with Screen Size
   - Reference Resolution: `1920x1080`

2. **Create Test Controller:**
   - Create empty child of Canvas
   - Rename to: `TestController`
   - Add script: `SynapseTestController.cs`

3. **Add Buttons:**
   - Create Button: `Activate Synapse` (position: top-left)
   - Create Button: `Trigger Communication` (position: top-center)
   - Create Button: `Clear All` (position: top-right)

4. **Add Status Text:**
   - Create Text: `StatusText` (position: bottom-center)
   - Font Size: `24`

5. **Add Sphere Count Text:**
   - Create Text: `SphereCountText` (position: top-right)
   - Font Size: `18`

6. **Wire Up Test Controller:**
   - Drag buttons to TestController script slots in Inspector
   - Drag text elements to TestController script slots

### Step 4: Create Materials (Optional)

1. **Sphere Material:**
   - `Assets → Create → Material`
   - Name: `SynapseMaterial`
   - Shader: `Standard`
   - Color: Blue with emission
   - Metallic: `0.5`
   - Smoothness: `0.8`

2. **Line Material:**
   - `Assets → Create → Material`
   - Name: `LineMaterial`
   - Shader: `Sprites/Default` or `Unlit/Color`
   - Color: Yellow/Cyan

3. **Assign Materials:**
   - Drag `SynapseMaterial` to SynapseVisualizer → Sphere Material
   - Drag `LineMaterial` to SynapseVisualizer → Line Material

## Testing Instructions

### Prerequisites

1. **Ensure Aspire is running:**
   ```bash
   cd E:\sources\ToDelete\Assistant\src\Assistant.AppHost
   aspire run
   ```

2. **Verify synapse-visualization service is running:**
   ```bash
   aspire mcp list_resources
   ```
   Look for `synapse-visualization` with state `Running`

3. **Test HTTP endpoint manually:**
   ```bash
   curl http://synapsevisualization.dev.localhost:5200/test/activate/test-1
   ```

### In Unity Editor

1. **Play the scene** (Press Play button)

2. **Observe console logs:**
   ```
   [OrleansClient] Started polling active synapses
   [Visualizer] Spawned sphere: unity-synapse-0 at (x, y, z)
   ```

3. **Click "Activate Synapse" button:**
   - Creates a new synapse in Orleans
   - Sphere should appear within 2 seconds (next poll)
   - Sphere has random color

4. **Wait 12 seconds:**
   - Sphere should disappear (grain deactivated after 10s idle)

5. **Click "Trigger Communication":**
   - Must have at least 2 active synapses
   - Yellow line appears between test-synapse-1 and test-synapse-2
   - Line disappears after 2 seconds

6. **Monitor "Active Spheres" counter:**
   - Updates every 0.5 seconds
   - Shows current visualization count

## How It Works

### Grain Activation Flow

1. User clicks "Activate Synapse" in Unity
2. Unity sends HTTP GET to `/test/activate/{id}`
3. Orleans creates VisualizationSynapse grain
4. Grain calls `OnActivateAsync()`:
   - Persists state
   - Notifies VisualizationManager
5. Unity polls `/test/active` endpoint
6. Detects new grain in response
7. Spawns sphere at grain's position

### Grain Deactivation Flow

1. Grain idle for 10 seconds (no method calls)
2. Orleans Collection triggers `OnDeactivateAsync()`
3. Grain notifies VisualizationManager
4. Unity polls `/test/active` endpoint
5. Detects missing grain
6. Destroys corresponding sphere

### Communication Flow

1. User clicks "Trigger Communication"
2. Unity sends HTTP GET to `/test/communicate`
3. Synapse-1 calls `SendMessageToSynapseAsync("test-synapse-2", "msg")`
4. Manager broadcasts communication event
5. Unity manually draws line (REST API limitation - no real-time push)
6. Line removed after 2 seconds

## Troubleshooting

### "Failed to get active synapses: Could not resolve host"

**Solution:** Ensure Aspire AppHost is running and synapse-visualization service started.

### "Activated synapse but no sphere appears"

**Solution:**
- Check poll interval (default 2 seconds)
- Verify SynapseVisualizer.Instance exists in scene
- Check Unity console for errors

### Spheres don't disappear after 10 seconds

**Solution:**
- Check Orleans logs: `aspire mcp list_structured_logs --resourceName synapse-visualization`
- Look for "deactivated" messages
- Verify grain collection configuration

### Line doesn't appear for communication

**Solution:**
- Ensure at least 2 synapses are active
- Check that synapse IDs are `test-synapse-1` and `test-synapse-2`
- Manually activate using:
  ```bash
  curl http://synapsevisualization.dev.localhost:5200/test/activate/test-synapse-1
  curl http://synapsevisualization.dev.localhost:5200/test/activate/test-synapse-2
  ```

## REST API Endpoints

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/test/activate/{id}` | GET | Activate a synapse with random position |
| `/test/communicate` | GET | Trigger communication between test-synapse-1 and test-synapse-2 |
| `/test/active` | GET | Get list of all active synapses |

## Configuration

### OrleansRestClient

- **Base URL:** Backend service URL (default: `http://synapsevisualization.dev.localhost:5200`)
- **Poll Interval:** How often to check for changes (default: `2` seconds)

### SynapseVisualizer

- **Sphere Radius:** Size of spawned spheres (default: `0.5`)
- **Line Display Duration:** How long communication lines stay visible (default: `2` seconds)
- **Sphere Material:** Optional custom material for spheres
- **Line Material:** Optional custom material for lines

## Grain Lifecycle Configuration

Backend configuration at `src/Synapse.Visualization/Program.cs`:

```csharp
CollectionAge: 00:00:10      // Grains deactivate after 10 seconds idle
CollectionQuantum: 00:00:02  // Check for idle grains every 2 seconds
```

To adjust grain lifetime, modify these settings and restart Aspire.

## Limitations of REST API Approach

1. **Polling delay:** Changes appear with ~2 second latency
2. **No real-time push:** Uses polling instead of Orleans Observer pattern
3. **Communication visualization:** Manual line drawing, not from actual events

### Future Enhancement: Direct Orleans Client

For production use, consider:
1. Extract Orleans client DLLs compatible with Unity (.NET Standard 2.1)
2. Use direct `IClusterClient` connection
3. Implement `IUnityObserver` with real-time event notifications
4. Eliminate polling overhead

See implementation plan at: `C:\Users\vhorb\.claude\plans\noble-leaping-stonebraker.md`

## Next Steps

1. **Test basic activation/deactivation cycle**
2. **Adjust camera and lighting for better visualization**
3. **Create custom materials for visual appeal**
4. **Add particle effects for grain activation/deactivation**
5. **Implement direct Orleans client for production**
