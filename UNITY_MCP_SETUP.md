# Unity MCP Setup - UnityAssistant Project

This Unity project is configured to use **MCP Unity** by CoderGamester to enable Claude Code to interact directly with Unity Editor.

## Overview

**MCP Unity** creates a bridge between Claude Code and Unity Editor:

```
Claude Code → Node.js MCP Server → WebSocket (port 8090) → Unity Editor
```

## Installation Status

### ✅ MCP Server Configuration - COMPLETE

The Node.js MCP server is configured and ready:

- **Server Location:** `E:\sources\ToDelete\.mcp-unity\Server~\build\index.js`
- **Configuration File:** `.mcp.json` (in this directory)
- **Permissions:** Configured in `.claude/settings.local.json`

### ⚠️ Unity Editor Package - ACTION REQUIRED

You must install the Unity Editor package to enable the WebSocket server:

1. **Open this project in Unity Editor**

2. **Install via Package Manager:**
   - `Window > Package Manager`
   - Click `+` button (top-left)
   - Select `Add package from git URL...`
   - Enter: `https://github.com/CoderGamester/mcp-unity.git`
   - Click `Add`

3. **Verify Installation:**
   - Check that menu `Tools > MCP Unity > Server Window` appears
   - This confirms the package is installed correctly

## Configuration Files

### `.mcp.json`
```json
{
  "mcpServers": {
    "mcp-unity": {
      "command": "node",
      "args": [
        "E:\\sources\\ToDelete\\.mcp-unity\\Server~\\build\\index.js"
      ],
      "env": {
        "UNITY_PORT": "8090",
        "UNITY_REQUEST_TIMEOUT": "10000"
      }
    }
  }
}
```

### `.claude/settings.local.json`
```json
{
  "permissions": {
    "allow": [
      "mcp__mcp-unity__*",
      "Bash(git:*)",
      "Bash(dotnet:*)"
    ]
  },
  "enableAllProjectMcpServers": true
}
```

## How to Use

### Step 1: Start Unity Editor

1. Open this project in Unity Editor
2. Go to `Tools > MCP Unity > Server Window`
3. Click `Start Server`
4. Verify status shows "Server Running" on port 8090

### Step 2: Use Claude Code

Open Claude Code from the parent directory:

```bash
cd E:\sources\ToDelete
claude
```

Or from this directory:

```bash
cd E:\sources\ToDelete\UnityAssistant
claude
```

### Step 3: Ask Claude to Interact with Unity

**Query the project:**
```
- "What scenes are in this Unity project?"
- "List all C# scripts in Assets/Scripts"
- "Show me the GameObjects in SynapseVisualization scene"
```

**Analyze code:**
```
- "Explain what OrleansRestClient.cs does"
- "What components are attached to the SynapseVisualizer GameObject?"
```

**Generate code:**
```
- "Create a new script to handle particle effects"
- "Add a rotation animation to the spheres"
```

**Modify Unity assets:**
```
- "Update the sphere material to be metallic"
- "Change the camera position in the scene"
```

## Server Configuration

### Port (default: 8090)

Change in Unity: `Tools > MCP Unity > Server Window > Port`

Then update `.mcp.json`:
```json
"env": {
  "UNITY_PORT": "8090"  // Change this
}
```

### Request Timeout (default: 10 seconds)

Change in Unity: `Tools > MCP Unity > Server Window > Request Timeout`

Then update `.mcp.json`:
```json
"env": {
  "UNITY_REQUEST_TIMEOUT": "10000"  // Milliseconds
}
```

### Remote Connections

To allow connections from other machines:

1. In Unity: Enable `Allow Remote Connections` in Server Window
2. Server binds to `0.0.0.0` instead of `localhost`

## Troubleshooting

### "MCP Unity tools not available in Claude Code"

**Solutions:**
1. Ensure Unity Editor is running
2. Verify Unity MCP server is started: `Tools > MCP Unity > Server Window`
3. Check status shows "Server Running"
4. Restart Claude Code

### "Failed to connect to Unity Editor"

**Solutions:**
1. Install Unity package (see "ACTION REQUIRED" above)
2. Start Unity MCP server in Unity Editor
3. Check firewall isn't blocking port 8090
4. Verify in Unity Console for WebSocket errors

### "Tools > MCP Unity menu not found"

**Solutions:**
1. Unity package not installed - follow installation steps above
2. Restart Unity Editor after package installation
3. Check Package Manager shows `MCP Unity` package

### "WebSocket connection refused"

**Solutions:**
1. Unity Editor must be open with this project
2. Server must be started: `Tools > MCP Unity > Server Window > Start Server`
3. Check nothing else is using port 8090: `netstat -ano | findstr :8090`

## Project Structure

```
UnityAssistant/
├── .mcp.json                    # MCP server configuration
├── .claude/
│   └── settings.local.json      # Claude Code permissions
├── Assets/
│   ├── Scenes/
│   │   └── SynapseVisualization.unity
│   └── Scripts/
│       ├── Orleans/
│       │   └── OrleansRestClient.cs
│       ├── Visualization/
│       │   └── SynapseVisualizer.cs
│       └── Testing/
│           └── SynapseTestController.cs
├── Packages/
│   └── [mcp-unity will be installed here]
└── UNITY_MCP_SETUP.md           # This file
```

## Integration with Orleans Visualization

This project visualizes Orleans grains from the Assistant backend. With MCP Unity, Claude Code can now:

- Modify visualization scripts
- Adjust sphere and line rendering
- Update UI components
- Debug WebSocket communication with Orleans
- Generate new visualization features

## Next Steps

1. ✅ MCP server configured
2. ⏳ **Install Unity package** (follow steps above)
3. ⏳ **Start Unity server** in Editor
4. ⏳ **Test with Claude Code** by asking about the project

## Additional Resources

- **MCP Unity GitHub:** https://github.com/CoderGamester/mcp-unity
- **Parent Workspace Setup:** `E:\sources\ToDelete\UNITY_MCP_SETUP.md`
- **GitHub Repository:** https://github.com/LeftTwixWand/unity-orleans-visualization

---

**Updated:** 2026-01-13
**Status:** Ready for Unity package installation and testing
