---
inclusion: auto
---

# Unity Scene Management Rules

## Critical Scene Handling Rules

**NEVER perform these actions automatically:**

1. **Opening Scenes**: 
   - Do NOT use `mcp_coplay_mcp_open_scene` tool on your own
   - Always instruct the user to manually open the scene in Unity Editor
   - Example: "Please open the MainMenu scene in Unity before I proceed"

2. **Saving Scenes**:
   - Do NOT use `mcp_coplay_mcp_save_scene` tool automatically
   - Always instruct the user to manually save the scene (Ctrl+S / Cmd+S)
   - Example: "Please save the scene in Unity to persist these changes"

## When To Remind The User

- Before creating or modifying GameObjects in a scene
- After completing scene modifications
- When switching between scenes is required
- If scene state is unclear or may have changed

## Approved Workflow

✅ **Correct approach:**
1. Ask user which scene to work with
2. Instruct user to open that scene manually
3. Perform scene modifications using MCP tools
4. Remind user to save the scene manually

❌ **Incorrect approach:**
1. ~~Automatically calling `mcp_coplay_mcp_open_scene`~~
2. ~~Automatically calling `mcp_coplay_mcp_save_scene`~~
3. ~~Assuming a scene is open without checking~~

## Why These Rules Exist

- Prevents accidental scene overwrites
- Gives user full control over scene state
- Avoids confusion about which scene is active
- Maintains clear communication about scene operations

---

# Code Organization and Script Management Rules

## Namespace Isolation (CRITICAL)

**ALL game scripts MUST be isolated with namespaces:**

- Every mini game must have its own namespace (e.g., `TicTacToe`, `MemoryGame`, `PuzzleGame`)
- Prevents naming conflicts between different mini games
- Keeps code completely isolated and maintainable
- Format: `namespace GameName { ... }`

✅ **Correct:**
```csharp
namespace TicTacToe
{
    public class GameManager : MonoBehaviour
    {
        // Game code
    }
}
```

❌ **Incorrect:**
```csharp
public class GameManager : MonoBehaviour
{
    // Game code without namespace
}
```

## MCP Tool Priority

**Always prioritize Unity MCP tools over temporary scripts:**

- Use MCP tools for all Unity operations (creating GameObjects, setting properties, etc.)
- Only create C# scripts when actual game logic is needed
- Avoid creating temporary helper scripts for one-time operations
- MCP tools provide direct Unity Editor manipulation

## Temporary Script Cleanup

**Delete temporary scripts immediately after execution:**

- If a temporary C# script must be created for testing or execution
- Delete it immediately after it has served its purpose
- Use `execute_script` MCP tool and then delete the file
- Keep the project clean and organized

✅ **Workflow:**
1. Create temporary script only if MCP tools cannot accomplish the task
2. Execute the script with `mcp_coplay_mcp_execute_script`
3. Immediately delete the temporary script file
4. Document any results in permanent game scripts if needed

## Summary

- 🔒 **Namespaces**: Every game = isolated namespace
- 🛠️ **MCP First**: Use MCP tools before considering scripts
- 🗑️ **Clean Up**: Delete temporary scripts after execution
- 📦 **Isolation**: Each mini game is completely self-contained
