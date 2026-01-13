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

## Unity Scripts Location

All scripts are in `Assets/Scripts/`:
- `Orleans/OrleansRestClient.cs` - REST API client with polling
- `Visualization/SynapseVisualizer.cs` - Sphere spawning/destruction
- `Testing/SynapseTestController.cs` - UI controller

## Unity Scene Setup

### Step 1: Create Scene

1. Open Unity project at `E:\sources\ToDelete\UnityAssistant`
2. Create new scene: `File → New Scene`
3. Save as: `Assets/Scenes/SynapseVisualization.unity`

### Step 2: Add Manager GameObjects

1. **Create Orleans Client Manager:**
   - Create empty GameObject: `GameObject → Create Empty`
   - Rename to: `OrleansClientManager`
   - Add script: `Assets/Scripts/Orleans/OrleansRestClient.cs`
   - In Inspector, configure:
     - Base URL: `http://synapsevisualization.dev.localhost:5200`
     - Poll Interval: `2`

2. **Create Synapse Visualizer:**
   - Create empty GameObject: `GameObject → Create Empty`
   - Rename to: `SynapseVisualizer`
   - Add script: `Assets/Scripts/Visualization/SynapseVisualizer.cs`
   - In Inspector, configure:
     - Sphere Radius: `0.5`
     - Line Display Duration: `2`

3. **Setup Main Camera:**
   - Select Main Camera
   - Set Position: X=`0`, Y=`10`, Z=`-10`
   - Set Rotation: X=`30`, Y=`0`, Z=`0`

4. **Add Directional Light:**
   - `GameObject → Light → Directional Light`
   - Default settings are fine

### Step 3: Create UI Canvas

1. **Create Canvas:**
   - `GameObject → UI → Canvas`
   - In Canvas component:
     - Render Mode: `Screen Space - Overlay`
   - In Canvas Scaler component:
     - UI Scale Mode: `Scale With Screen Size`
     - Reference Resolution: X=`1920`, Y=`1080`

2. **Create Test Controller GameObject:**
   - Right-click Canvas in Hierarchy
   - Create empty child: `Create Empty`
   - Rename to: `TestController`
   - Add script: `Assets/Scripts/Testing/SynapseTestController.cs`

3. **Create Buttons:**

   **Button 1 - Activate Synapse:**
   - Right-click Canvas → `UI → Button`
   - Rename to: `ActivateSynapseButton`
   - Position: X=`-700`, Y=`450`, Z=`0`
   - Width=`200`, Height=`50`
   - Change button text to: `Activate Synapse`

   **Button 2 - Trigger Communication:**
   - Right-click Canvas → `UI → Button`
   - Rename to: `TriggerCommunicationButton`
   - Position: X=`0`, Y=`450`, Z=`0`
   - Width=`250`, Height=`50`
   - Change button text to: `Trigger Communication`

   **Button 3 - Clear All:**
   - Right-click Canvas → `UI → Button`
   - Rename to: `ClearAllButton`
   - Position: X=`700`, Y=`450`, Z=`0`
   - Width=`150`, Height=`50`
   - Change button text to: `Clear All`

4. **Create Text Elements:**

   **Status Text:**
   - Right-click Canvas → `UI → Text`
   - Rename to: `StatusText`
   - Position: X=`0`, Y=`-450`, Z=`0`
   - Width=`1800`, Height=`60`
   - Font Size: `24`
   - Alignment: Center
   - Color: White
   - Text: `Ready. Click 'Activate Synapse' to start.`

   **Sphere Count Text:**
   - Right-click Canvas → `UI → Text`
   - Rename to: `SphereCountText`
   - Position: X=`800`, Y=`400`, Z=`0`
   - Width=`300`, Height=`40`
   - Font Size: `18`
   - Alignment: Right
   - Color: Yellow
   - Text: `Active Spheres: 0`

5. **Wire Up Test Controller:**
   - Select `TestController` in Hierarchy
   - In Inspector, find `SynapseTestController` component
   - Drag `ActivateSynapseButton` to "Activate Synapse Button" slot
   - Drag `TriggerCommunicationButton` to "Trigger Communication Button" slot
   - Drag `ClearAllButton` to "Clear All Button" slot
   - Drag `StatusText` to "Status Text" slot
   - Drag `SphereCountText` to "Sphere Count Text" slot

### Step 4: Create Materials (Optional but Recommended)

1. **Create Sphere Material:**
   - In Project window: `Assets → Create → Material`
   - Name: `SynapseMaterial`
   - In Inspector:
     - Shader: `Standard`
     - Albedo Color: Blue `(0, 0.5, 1, 1)`
     - Metallic: `0.5`
     - Smoothness: `0.8`
     - Emission: Check the box
     - Emission Color: Light Blue `(0.3, 0.7, 1, 1)`

2. **Create Line Material:**
   - In Project window: `Assets → Create → Material`
   - Name: `LineMaterial`
   - In Inspector:
     - Shader: `Sprites/Default`
     - Color: Yellow `(1, 1, 0, 1)`

3. **Assign Materials:**
   - Select `SynapseVisualizer` GameObject in Hierarchy
   - In Inspector, find `SynapseVisualizer` component
   - Drag `SynapseMaterial` to "Sphere Material" slot
   - Drag `LineMaterial` to "Line Material" slot

## Testing Instructions

### Prerequisites

1. **Ensure Aspire is running:**
   ```bash
   cd E:\sources\ToDelete\Assistant\src\Assistant.AppHost
   aspire run
   ```

2. **Verify synapse-visualization service is running:**
   - Open browser: `https://localhost:17187`
   - Look for `synapse-visualization` resource with "Running" status

3. **Test HTTP endpoint manually (optional):**
   ```bash
   curl http://synapsevisualization.dev.localhost:5200/test/activate/test-1
   ```

### In Unity Editor

1. **Open the scene:** `Assets/Scenes/SynapseVisualization.unity`

2. **Press Play** button at top of Unity Editor

3. **Observe console logs** (Window → General → Console):
   ```
   [OrleansClient] Started polling active synapses
   ```

4. **Click "Activate Synapse" button:**
   - Wait up to 2 seconds
   - A colored sphere should appear in the scene
   - Status text updates: "✓ Activated unity-synapse-0"
   - Sphere count updates: "Active Spheres: 1"

5. **Click "Activate Synapse" again 2-3 more times:**
   - Multiple spheres appear at different positions
   - Each has a random color
   - Sphere count increases

6. **Wait 12 seconds without clicking:**
   - Spheres start disappearing
   - Sphere count decreases
   - This demonstrates grain deactivation after 10s idle

7. **Test Communication (need 2+ spheres active):**
   - Activate at least 2 synapses
   - Click "Trigger Communication"
   - A yellow line should appear between two spheres
   - Line disappears after 2 seconds

8. **Click "Clear All":**
   - All spheres removed immediately
   - They will respawn within 2 seconds if grains are still active in Orleans

## How It Works

### Grain Activation Flow

```
User clicks "Activate Synapse"
  ↓
Unity → HTTP GET /test/activate/unity-synapse-0
  ↓
Orleans creates VisualizationSynapse grain
  ↓
Grain.OnActivateAsync() called
  ↓
Grain notifies VisualizationManager
  ↓
Manager stores grain in active dictionary
  ↓
Unity polls GET /test/active (every 2 seconds)
  ↓
Response includes new grain
  ↓
Unity spawns sphere at grain's position
```

### Grain Deactivation Flow

```
Grain idle for 10 seconds (no method calls)
  ↓
Orleans GrainCollection detects idle grain
  ↓
Grain.OnDeactivateAsync() called
  ↓
Grain notifies VisualizationManager
  ↓
Manager removes grain from active dictionary
  ↓
Unity polls GET /test/active (every 2 seconds)
  ↓
Response missing the grain
  ↓
Unity destroys corresponding sphere
```

### Communication Flow

```
User clicks "Trigger Communication"
  ↓
Unity → HTTP GET /test/communicate
  ↓
test-synapse-1.SendMessageToSynapseAsync("test-synapse-2", "msg")
  ↓
Manager broadcasts communication event
  ↓
Unity draws line between spheres
  ↓
Line removed after 2 seconds
```

## Troubleshooting

### "Failed to get active synapses: Could not resolve host"

**Problem:** Unity can't connect to backend service

**Solutions:**
1. Ensure Aspire is running: `aspire run`
2. Check service is running in Aspire dashboard: `https://localhost:17187`
3. Verify URL in OrleansRestClient matches: `http://synapsevisualization.dev.localhost:5200`
4. Try manually: `curl http://synapsevisualization.dev.localhost:5200/test/active`

### "Activated synapse but no sphere appears"

**Problem:** Sphere spawn delayed or failed

**Solutions:**
1. Wait up to 2 seconds (polling interval)
2. Check Unity Console for errors
3. Verify SynapseVisualizer GameObject exists in scene with script attached
4. Check that SynapseVisualizer.Instance is not null (should log on Start)

### Spheres don't disappear after 10 seconds

**Problem:** Grain deactivation not working

**Solutions:**
1. Wait 12 seconds total (10s idle + 2s poll)
2. Check Orleans logs in Aspire dashboard
3. Look for "deactivated" messages in console logs
4. Verify grain collection configuration in backend

### Line doesn't appear for communication

**Problem:** Communication line not drawing

**Solutions:**
1. Ensure at least 2 synapses are active
2. The endpoint expects grains named `test-synapse-1` and `test-synapse-2`
3. Manually activate them first:
   ```bash
   curl http://synapsevisualization.dev.localhost:5200/test/activate/test-synapse-1
   curl http://synapsevisualization.dev.localhost:5200/test/activate/test-synapse-2
   ```
4. Then click "Trigger Communication" in Unity

### Unity Console shows errors

**Common errors and fixes:**

- `NullReferenceException` → Check all GameObjects and scripts are properly set up
- `Missing Reference` → Ensure buttons/text are wired up in TestController
- `404 Not Found` → Backend service not running, restart Aspire

## REST API Endpoints

| Endpoint | Method | Description | Response |
|----------|--------|-------------|----------|
| `/test/activate/{id}` | GET | Activate a synapse with random position | `{ synapseId, position, activatedAt, messageCount }` |
| `/test/communicate` | GET | Trigger communication between test-synapse-1 and test-synapse-2 | `{ message }` |
| `/test/active` | GET | Get list of all active synapses | `{ count, synapses: [...] }` |

## Configuration

### OrleansRestClient (Inspector)

- **Base URL:** `http://synapsevisualization.dev.localhost:5200`
  - Backend service URL
  - Change if backend runs on different port

- **Poll Interval:** `2` seconds
  - How often to check for grain changes
  - Lower = more responsive but more HTTP requests
  - Higher = less responsive but fewer requests

### SynapseVisualizer (Inspector)

- **Sphere Radius:** `0.5`
  - Size of spawned spheres

- **Line Display Duration:** `2` seconds
  - How long communication lines stay visible

- **Sphere Material:** Optional
  - Custom material for spheres
  - If empty, uses random colors

- **Line Material:** Optional
  - Custom material for communication lines
  - If empty, uses default yellow

## Backend Configuration

Grain lifetime settings in `src/Synapse.Visualization/Program.cs`:

```csharp
CollectionAge: 00:00:10      // Deactivate after 10 seconds idle
CollectionQuantum: 00:00:02  // Check every 2 seconds
```

To adjust grain lifetime:
1. Stop Aspire (CTRL+C)
2. Edit `src/Synapse.Visualization/Program.cs`
3. Change `TimeSpan.FromSeconds(10)` to desired value
4. Rebuild: `dotnet build`
5. Restart Aspire: `aspire run`

## Scene Hierarchy Reference

```
Hierarchy
├── Main Camera (0, 10, -10)
├── Directional Light
├── OrleansClientManager
│   └── OrleansRestClient.cs
├── SynapseVisualizer
│   └── SynapseVisualizer.cs
└── Canvas
    ├── TestController
    │   └── SynapseTestController.cs
    ├── ActivateSynapseButton
    ├── TriggerCommunicationButton
    ├── ClearAllButton
    ├── StatusText
    └── SphereCountText
```

## Expected Behavior

✅ **Normal Operation:**
1. Click "Activate Synapse" → Sphere appears within 2 seconds
2. Sphere has random color and position
3. Multiple activations create multiple spheres
4. After 10 seconds idle, spheres disappear
5. Sphere count updates every 0.5 seconds
6. Status text shows feedback for each action
7. Communication draws temporary lines

❌ **Issues to Watch For:**
- Spheres appearing but not disappearing → Check backend logs
- No spheres appearing → Check Aspire is running
- Immediate errors → Check scene setup matches guide
- Lines not appearing → Use test-synapse-1 and test-synapse-2 IDs

## Next Steps

1. ✅ **Test basic activation/deactivation cycle**
2. **Adjust camera angle/position** for better view
3. **Customize materials** for visual appeal
4. **Add particle effects** for activation/deactivation
5. **Create grid layout** instead of random positions
6. **Add UI slider** for grain lifetime control
7. **Implement direct Orleans client** for real-time push (advanced)

## Additional Resources

- **Implementation Plan:** `C:\Users\vhorb\.claude\plans\noble-leaping-stonebraker.md`
- **Backend Code:** `E:\sources\ToDelete\Assistant\src\Synapse.Visualization\`
- **Unity Scripts:** `E:\sources\ToDelete\UnityAssistant\Assets\Scripts\`
- **Aspire Dashboard:** `https://localhost:17187`

## Support

Check logs when debugging:

**Unity Console:**
```
Window → General → Console
```

**Aspire Console Logs:**
```bash
aspire mcp list_console_logs --resourceName synapse-visualization
```

**Aspire Structured Logs:**
```bash
aspire mcp list_structured_logs --resourceName synapse-visualization
```

Look for:
- `"Synapse unity-synapse-X activated"`
- `"Synapse unity-synapse-X deactivated"`
- `"Notified observers of synapse activation"`
