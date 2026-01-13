# Unity MCP Setup for Claude Code

This Unity project is now configured to use the Unity MCP (Model Context Protocol) server with Claude Code.

## What is Unity MCP?

The Unity MCP server (`@modelcontextprotocol/server-unity`) provides Claude Code with direct access to Unity-specific operations, allowing AI-assisted development within Unity projects.

## Configuration Files

### `.mcp.json`
Located in the project root, this file configures the Unity MCP server:

```json
{
  "mcpServers": {
    "unity": {
      "command": "npx",
      "args": [
        "-y",
        "@modelcontextprotocol/server-unity"
      ]
    }
  }
}
```

### `.claude/settings.local.json`
Project-specific Claude Code settings with Unity MCP permissions:

```json
{
  "permissions": {
    "allow": [
      "mcp__unity__*",
      "Bash(git:*)",
      "Bash(dotnet:*)"
    ]
  },
  "enableAllProjectMcpServers": true
}
```

## How to Use

1. **Restart Claude Code** or navigate to this directory to load the MCP server:
   ```bash
   cd E:\sources\ToDelete\UnityAssistant
   ```

2. **Verify MCP Server is Running:**
   - Claude Code will automatically start the Unity MCP server when entering this directory
   - Look for Unity MCP tools in the available tools list

3. **Unity MCP Features** (when server is active):
   - Unity project analysis
   - Scene hierarchy inspection
   - GameObject manipulation
   - Script generation and modification
   - Asset management
   - Unity API assistance

## Troubleshooting

### MCP Server Not Loading

**Issue:** Unity MCP tools not available

**Solutions:**
1. Ensure Node.js and npx are installed:
   ```bash
   node --version
   npx --version
   ```

2. Restart Claude Code in this directory

3. Check MCP server logs in Claude Code output

### Permission Denied

**Issue:** Claude Code cannot execute Unity MCP commands

**Solutions:**
1. Verify `.claude/settings.local.json` includes `"mcp__unity__*"` permission
2. Approve Unity MCP server when prompted by Claude Code

## Parent Workspace Configuration

The parent workspace (`E:\sources\ToDelete`) also has Unity MCP configured at `.mcp.json` and enabled in `.claude/settings.local.json`:

```json
{
  "enableAllProjectMcpServers": true,
  "enabledMcpjsonServers": ["unity"]
}
```

This allows Unity MCP to work across the entire workspace.

## Next Steps

With Unity MCP enabled, you can now:

1. **Ask Claude to analyze your Unity project:**
   - "What scenes are in this project?"
   - "Show me all GameObjects in the SynapseVisualization scene"
   - "What scripts are attached to the SynapseVisualizer GameObject?"

2. **Generate Unity code:**
   - "Create a script to rotate this GameObject"
   - "Add a particle effect when spheres spawn"

3. **Modify Unity assets:**
   - "Update the material properties"
   - "Change the camera position in the scene"

## Documentation

- **Unity MCP Package:** `@modelcontextprotocol/server-unity`
- **MCP Documentation:** https://modelcontextprotocol.io
- **Claude Code MCP Guide:** https://github.com/anthropics/claude-code

## Repository

This configuration has been committed to:
- **GitHub:** https://github.com/LeftTwixWand/unity-orleans-visualization
- **Commit:** 01a3688
