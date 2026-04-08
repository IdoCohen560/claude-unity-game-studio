using System.Collections.Generic;
using UnityEngine;
using RodentDefense.Core;

namespace RodentDefense.GameLogic
{
    /// <summary>
    /// Validates tower placement positions.
    /// Direct port of GameController.isValidPlacement.
    /// </summary>
    public static class PlacementValidator
    {
        public static bool IsValidPlacement(
            float x, float y,
            Vector2[][] mapPaths,
            List<PlacedTower> existingTowers)
        {
            // Within bounds (with margin)
            if (x < Constants.PLACEMENT_MARGIN || x > Constants.DESIGN_WIDTH - Constants.PLACEMENT_MARGIN)
                return false;
            if (y < Constants.PLACEMENT_MARGIN || y > Constants.DESIGN_HEIGHT - Constants.PLACEMENT_MARGIN)
                return false;

            // Not too close to any path
            var point = new Vector2(x, y);
            foreach (var path in mapPaths)
            {
                float distToPath = PathUtility.DistanceToPath(point, path);
                if (distToPath < Constants.PLACEMENT_PATH_MIN_DIST)
                    return false;

                // Not too close to path start/end markers
                if (path.Length >= 2)
                {
                    if (Vector2.Distance(point, path[0]) < Constants.PLACEMENT_MARKER_MIN_DIST)
                        return false;
                    if (Vector2.Distance(point, path[path.Length - 1]) < Constants.PLACEMENT_MARKER_MIN_DIST)
                        return false;
                }
            }

            // Not too close to existing towers
            foreach (var tower in existingTowers)
            {
                float dx = tower.X - x;
                float dy = tower.Y - y;
                if (dx * dx + dy * dy < Constants.PLACEMENT_TOWER_MIN_DIST * Constants.PLACEMENT_TOWER_MIN_DIST)
                    return false;
            }

            return true;
        }
    }
}
