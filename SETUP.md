# Detailed Setup Guide

This guide covers every installation option in detail.

---

## Prerequisites

### 1. Install Claude Code

```bash
npm install -g @anthropic-ai/claude-code
```

You need either:
- An **Anthropic API key** (set `ANTHROPIC_API_KEY` environment variable), or
- A **Claude Pro/Max subscription** (authenticates through the browser)

Verify:
```bash
claude --version
```

### 2. Install Unity

Download [Unity Hub](https://unity.com/download) and install **Unity 6.3 LTS** (recommended) or any Unity 6.x version.

The toolkit works with Unity 2022+ but the knowledge skills target Unity 6.3 LTS APIs specifically.

### 3. Install Git

```bash
git --version  # Should be 2.x+
```

---

## Installation Methods

### Method 1: Setup Script (Recommended)

```bash
# Clone the toolkit
git clone https://github.com/IdoCohen560/claude-unity-game-studio.git

# Create your game workspace
mkdir MyGame && cd MyGame

# Run the setup script
bash ../claude-unity-game-studio/setup.sh

# Create your Unity project inside the workspace
# Open Unity Hub -> New Project -> Core 3D -> save as MyGame/MyGameUnity/

# Start Claude Code with plugins
claude --plugin-dir ../claude-unity-game-studio/unity-knowledge-skills \
       --plugin-dir ../claude-unity-game-studio/unity-middleware-skills
```

### Method 2: Manual Copy

If you prefer to understand every piece:

```bash
# Clone the toolkit
git clone https://github.com/IdoCohen560/claude-unity-game-studio.git
TOOLKIT=./claude-unity-game-studio

# Create workspace
mkdir MyGame && cd MyGame

# Copy core infrastructure
cp -r $TOOLKIT/game-studios-template/.claude ./.claude
cp $TOOLKIT/game-studios-template/CLAUDE.md ./CLAUDE.md
cp $TOOLKIT/game-studios-template/.gitignore ./.gitignore

# Copy workflow commands (optional — adds /uw-cmd-* commands)
cp -r $TOOLKIT/unity-ai-workflow/.claude/commands/* ./.claude/commands/
cp -r $TOOLKIT/unity-ai-workflow/.claude/skills/* ./.claude/skills/

# Copy docs and templates
cp -r $TOOLKIT/unity-ai-workflow/docs/* ./docs/
mkdir -p templates
cp -r $TOOLKIT/unity-ai-workflow/templates/* ./templates/

# Create project structure
mkdir -p design/{gdd,narrative,levels,balance,registry}
mkdir -p src/{core,gameplay,ai,networking,ui,tools}
mkdir -p assets/{art,audio,vfx,shaders,data}
mkdir -p tests/{unit,integration,performance}
mkdir -p docs/architecture
mkdir -p production/{sprints,milestones,qa,session-state,session-logs}
mkdir -p prototypes

# Initialize git
git init
git add -A
git commit -m "Initial project setup with Claude Unity Game Studio"
```

### Method 3: Adopt Into Existing Project

Already have a Unity project? Use the `/adopt` skill:

```bash
# Copy just the .claude directory into your project root
cp -r $TOOLKIT/game-studios-template/.claude ./
cp $TOOLKIT/game-studios-template/CLAUDE.md ./

# Start Claude Code
claude --plugin-dir $TOOLKIT/unity-knowledge-skills \
       --plugin-dir $TOOLKIT/unity-middleware-skills

# Run the adoption workflow
# Type: /adopt
# This audits your project and creates a migration plan
```

---

## Configuring Your Engine

After setup, the first thing to do is configure Unity as your engine:

```
# In Claude Code, run:
/setup-engine

# Or manually edit CLAUDE.md to set:
# Engine: Unity 6.3 LTS
# Language: C#
# Rendering: URP (or HDRP)
```

This pins the engine version and activates the Unity specialist agents.

---

## Setting Up Unity MCP (Optional)

The Unity MCP bridge gives Claude Code real-time access to your Unity Editor — it can inspect your scene hierarchy, read component properties, and more.

### Install the MCP Server

```bash
cd claude-unity-game-studio/unity-mcp

# Follow the README for your platform
# Generally:
npm install
npm run build
```

### Install the Unity Plugin

1. Open your Unity project
2. Go to **Window > Package Manager**
3. Click **+** > **Add package from disk**
4. Navigate to `unity-mcp/UnityPlugin/` and select `package.json`

### Connect Claude Code to the MCP Server

Add to your Claude Code MCP configuration:
```json
{
  "mcpServers": {
    "unity": {
      "command": "node",
      "args": ["path/to/unity-mcp/dist/index.js"]
    }
  }
}
```

---

## Workspace Layout Explained

```
MyGame/                          <- Open THIS folder in Claude Code
|
+-- CLAUDE.md                    <- Master AI instructions (auto-loaded)
|                                   Defines engine, language, architecture rules
|
+-- .claude/
|   +-- agents/                  <- 49 agent definitions
|   |   +-- creative-director.md    (vision guardian, Opus tier)
|   |   +-- gameplay-programmer.md  (code specialist, Sonnet tier)
|   |   +-- unity-specialist.md     (Unity expert, Sonnet tier)
|   |   +-- ... (46 more)
|   |
|   +-- skills/                  <- 72+ skill definitions (slash commands)
|   |   +-- start/SKILL.md         (/start — onboarding)
|   |   +-- dev-story/SKILL.md     (/dev-story — implement a story)
|   |   +-- team-combat/SKILL.md   (/team-combat — combat team)
|   |   +-- ... (69 more)
|   |
|   +-- hooks/                   <- 12 automated hooks
|   |   +-- session-start.sh       (recovery on session open)
|   |   +-- validate-commit.sh     (pre-commit checks)
|   |   +-- ... (10 more)
|   |
|   +-- rules/                   <- 11 path-scoped coding standards
|   |   +-- gameplay-code.md       (applies to src/gameplay/**)
|   |   +-- ui-code.md             (applies to src/ui/**)
|   |   +-- ... (9 more)
|   |
|   +-- docs/                    <- Internal coordination docs
|   |   +-- coordination-rules.md
|   |   +-- coding-standards.md
|   |   +-- context-management.md
|   |   +-- directory-structure.md
|   |   +-- technical-preferences.md
|   |
|   +-- commands/                <- Workflow commands (/uw-cmd-*)
|       +-- uw-cmd-implement-feature.md
|       +-- uw-cmd-brainstorm.md
|       +-- ... (7 more)
|
+-- design/                      <- Game design documents
|   +-- gdd/                        (one doc per system)
|   +-- narrative/                   (story, lore, dialogue)
|   +-- levels/                      (level design docs)
|   +-- balance/                     (formulas, data tables)
|   +-- registry/entities.yaml       (cross-doc entity registry)
|
+-- src/                         <- Game source code (C#)
+-- assets/                      <- Art, audio, VFX, shaders
+-- tests/                       <- Test suites
+-- docs/                        <- Technical docs, ADRs
+-- production/                  <- Sprint plans, milestones
+-- prototypes/                  <- Throwaway experiments
+-- templates/                   <- Document templates
+-- MyGameUnity/                 <- Unity project
    +-- Assets/
    +-- Packages/
    +-- ProjectSettings/
```

---

## Verifying Your Setup

After installation, verify everything works:

```
# In Claude Code:

# 1. Check agents loaded
#    Ask: "How many agents are available?"

# 2. Check skills loaded
#    Type: /help
#    Should list all available skills

# 3. Check plugins loaded
#    Ask: "Do you have unity-foundations skill?"

# 4. Test a simple workflow
#    Type: /start
#    Should detect your project state and guide you
```

---

## Updating

To update to the latest version:

```bash
cd claude-unity-game-studio
git pull

# Re-run setup or manually copy updated files
# The setup script won't overwrite your game files — only .claude/ infrastructure
```

---

## Troubleshooting

### Skills not loading
- Make sure you're opening the **workspace root** (the folder containing `.claude/`), not the Unity project folder
- Check that `.claude/skills/` contains the SKILL.md files
- Try `claude --plugin-dir path/to/unity-knowledge-skills` explicitly

### Hooks not firing
- Check `.claude/settings.json` exists and has the hooks configured
- Hooks require Claude Code 1.x+ — update if needed

### Context running out
- Use `/clear` between unrelated tasks
- The system is designed to survive context compaction — state is in files, not conversation
- Read the [Context Management docs](.claude/docs/context-management.md)

### Unity MCP not connecting
- Ensure the MCP server is running (`node dist/index.js`)
- Check the Unity plugin is installed in your project
- Verify the MCP config in Claude Code settings
