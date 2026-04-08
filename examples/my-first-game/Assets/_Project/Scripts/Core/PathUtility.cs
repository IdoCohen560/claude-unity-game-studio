using System;
using UnityEngine;

namespace RodentDefense.Core
{
    public static class PathUtility
    {
        public struct PathPoint
        {
            public float X;
            public float Y;
            public float Angle; // radians

            public Vector2 Position => new(X, Y);
        }

        /// <summary>Total length of a polyline path.</summary>
        public static float PathTotalLength(Vector2[] points)
        {
            float total = 0f;
            for (int i = 1; i < points.Length; i++)
            {
                float dx = points[i].x - points[i - 1].x;
                float dy = points[i].y - points[i - 1].y;
                total += Mathf.Sqrt(dx * dx + dy * dy);
            }
            return total;
        }

        /// <summary>
        /// Returns the position and tangent angle at a given distance along the path.
        /// Linear interpolation between waypoints.
        /// </summary>
        public static PathPoint PointOnPath(Vector2[] points, float dist)
        {
            if (points == null || points.Length < 2)
                return new PathPoint { X = 0, Y = 0, Angle = 0 };

            if (dist <= 0f)
            {
                float dx = points[1].x - points[0].x;
                float dy = points[1].y - points[0].y;
                return new PathPoint
                {
                    X = points[0].x,
                    Y = points[0].y,
                    Angle = Mathf.Atan2(dy, dx)
                };
            }

            float accumulated = 0f;
            for (int i = 1; i < points.Length; i++)
            {
                float segDx = points[i].x - points[i - 1].x;
                float segDy = points[i].y - points[i - 1].y;
                float segLen = Mathf.Sqrt(segDx * segDx + segDy * segDy);

                if (accumulated + segLen >= dist)
                {
                    float t = (dist - accumulated) / segLen;
                    return new PathPoint
                    {
                        X = points[i - 1].x + segDx * t,
                        Y = points[i - 1].y + segDy * t,
                        Angle = Mathf.Atan2(segDy, segDx)
                    };
                }

                accumulated += segLen;
            }

            // Past end of path
            int last = points.Length - 1;
            float endDx = points[last].x - points[last - 1].x;
            float endDy = points[last].y - points[last - 1].y;
            return new PathPoint
            {
                X = points[last].x,
                Y = points[last].y,
                Angle = Mathf.Atan2(endDy, endDx)
            };
        }

        /// <summary>
        /// Minimum distance from point to any segment of the path.
        /// Used for tower placement validation.
        /// </summary>
        public static float DistanceToPath(Vector2 point, Vector2[] pathPoints)
        {
            float minDist = float.MaxValue;
            for (int i = 1; i < pathPoints.Length; i++)
            {
                float d = DistanceToSegment(point, pathPoints[i - 1], pathPoints[i]);
                if (d < minDist) minDist = d;
            }
            return minDist;
        }

        private static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float lenSq = ab.sqrMagnitude;
            if (lenSq < 0.0001f) return Vector2.Distance(p, a);

            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / lenSq);
            Vector2 proj = a + ab * t;
            return Vector2.Distance(p, proj);
        }
    }
}
