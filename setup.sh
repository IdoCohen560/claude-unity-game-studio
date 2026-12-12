#!/bin/bash
# Claude Unity Game Studio — Quick Setup Script
# Sets up a new game workspace with the full toolkit
#
# Usage:
#   cd MyGame
#   bash path/to/claude-unity-game-studio/setup.sh
#
# This script copies the studio template into your current directory
# and configures the plugin paths.

set -e

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
WORKSPACE="$(pwd)"

echo "========================================="
echo " Claude Unity Game Studio — Setup"
echo "========================================="
echo ""
echo "Workspace: $WORKSPACE"
echo "Toolkit:   $SCRIPT_DIR"
echo ""

# Check if workspace already has CLAUDE.md
if [ -f "$WORKSPACE/CLAUDE.md" ]; then
    echo "WARNING: CLAUDE.md already exists in this directory."
    read -p "Overwrite? (y/N) " -n 1 -r
    echo
    if [[ ! $REPLY =~ ^[Yy]$ ]]; then
        echo "Aborted."
        exit 1
    fi
fi

# Copy the game studios template (core infrastructure)
echo "[1/5] Copying studio template (agents, skills, hooks, rules)..."
mkdir -p "$WORKSPACE/.claude/commands"
# "/." copies the contents, so a re-run does not nest .claude/.claude
cp -r "$SCRIPT_DIR/game-studios-template/.claude/." "$WORKSPACE/.claude/"
cp "$SCRIPT_DIR/game-studios-template/CLAUDE.md" "$WORKSPACE/CLAUDE.md"
cp "$SCRIPT_DIR/game-studios-template/.gitignore" "$WORKSPACE/.gitignore" 2>/dev/null || true

# Copy design directory structure
echo "[2/5] Creating project structure..."
mkdir -p "$WORKSPACE/design/gdd"
mkdir -p "$WORKSPACE/design/narrative"
mkdir -p "$WORKSPACE/design/levels"
mkdir -p "$WORKSPACE/design/balance"
mkdir -p "$WORKSPACE/design/registry"
mkdir -p "$WORKSPACE/src/core"
mkdir -p "$WORKSPACE/src/gameplay"
mkdir -p "$WORKSPACE/src/ai"
mkdir -p "$WORKSPACE/src/networking"
mkdir -p "$WORKSPACE/src/ui"
mkdir -p "$WORKSPACE/src/tools"
mkdir -p "$WORKSPACE/assets/art"
mkdir -p "$WORKSPACE/assets/audio"
mkdir -p "$WORKSPACE/assets/vfx"
mkdir -p "$WORKSPACE/assets/shaders"
mkdir -p "$WORKSPACE/assets/data"
mkdir -p "$WORKSPACE/tests/unit"
mkdir -p "$WORKSPACE/tests/integration"
mkdir -p "$WORKSPACE/tests/performance"
mkdir -p "$WORKSPACE/docs/architecture"
mkdir -p "$WORKSPACE/docs/engine-reference"
mkdir -p "$WORKSPACE/tools"
mkdir -p "$WORKSPACE/prototypes"
mkdir -p "$WORKSPACE/production/sprints"
mkdir -p "$WORKSPACE/production/milestones"
mkdir -p "$WORKSPACE/production/qa"
mkdir -p "$WORKSPACE/production/session-state"
mkdir -p "$WORKSPACE/production/session-logs"

# Copy entity registry template
if [ -f "$SCRIPT_DIR/game-studios-template/design/registry/entities.yaml" ]; then
    cp "$SCRIPT_DIR/game-studios-template/design/registry/entities.yaml" "$WORKSPACE/design/registry/" 2>/dev/null || true
fi

# Copy unity-ai-workflow commands and skills (optional simplified experience)
echo "[3/5] Adding Unity AI Workflow commands..."
if [ -d "$SCRIPT_DIR/unity-ai-workflow/.claude/commands" ]; then
    cp -r "$SCRIPT_DIR/unity-ai-workflow/.claude/commands/"* "$WORKSPACE/.claude/commands/" 2>/dev/null || true
fi
if [ -d "$SCRIPT_DIR/unity-ai-workflow/.claude/skills" ]; then
    cp -r "$SCRIPT_DIR/unity-ai-workflow/.claude/skills/"* "$WORKSPACE/.claude/skills/" 2>/dev/null || true
fi
# Copy workflow docs and templates
if [ -d "$SCRIPT_DIR/unity-ai-workflow/docs" ]; then
    cp -r "$SCRIPT_DIR/unity-ai-workflow/docs/"* "$WORKSPACE/docs/" 2>/dev/null || true
fi
if [ -d "$SCRIPT_DIR/unity-ai-workflow/templates" ]; then
    mkdir -p "$WORKSPACE/templates"
    cp -r "$SCRIPT_DIR/unity-ai-workflow/templates/"* "$WORKSPACE/templates/" 2>/dev/null || true
fi

# Set up plugin paths
echo "[4/5] Configuring Unity knowledge plugins..."
PLUGINS_NOTE="$WORKSPACE/.claude-plugins"
cat > "$PLUGINS_NOTE" <<EOF
# Claude Code Unity Plugins
# Load these when starting Claude Code:
#   claude --plugin-dir path/to/unity-knowledge-skills --plugin-dir path/to/unity-middleware-skills
#
# Plugin locations (relative to toolkit clone):
# - $SCRIPT_DIR/unity-knowledge-skills
# - $SCRIPT_DIR/unity-middleware-skills
#
# Or copy them next to your project for automatic discovery.
EOF

# Summary
echo "[5/5] Setup complete!"
echo ""
echo "========================================="
echo " Next Steps"
echo "========================================="
echo ""
echo "1. Create your Unity project inside this workspace:"
echo "   Unity Hub -> New Project -> save to: $WORKSPACE/MyGameUnity/"
echo ""
echo "2. Start Claude Code with Unity plugins:"
echo "   claude --plugin-dir $SCRIPT_DIR/unity-knowledge-skills \\"
echo "          --plugin-dir $SCRIPT_DIR/unity-middleware-skills"
echo ""
echo "3. In Claude Code, type: /start"
echo "   This begins the guided onboarding."
echo ""
echo "4. (Optional) Set up Unity MCP for real-time editor integration:"
echo "   See: $SCRIPT_DIR/unity-mcp/README.md"
echo ""
echo "Have fun building your game!"
