using System.Collections.Generic;
using SinexProgs.Utils.Vector;
using UnityEngine;
using static KRL.Core.Pathfinding.PathfindingConsts;

namespace KRL.Core.Pathfinding
{
    public class Path
    {
        private List<Vector2Int> _pathPoints = new List<Vector2Int>();
        private int _pointsCount;

        public void AddPoint(Vector2Int point)
        {
            _pathPoints.Add(point);
            _pointsCount++;
        }
        public void Clear()
        { 
            _pathPoints.Clear();
            _pointsCount = 0;
        }

        public Vector2Int GetPoint(int point) => _pathPoints[_pointsCount - point - 1];
        public int PointsCount => _pointsCount;
        
        public int GetLength()
        {
            int pointsCount = _pathPoints.Count;
            if (pointsCount == 0) return 0;
            int totalLength = 0;
            Vector2Int prevPoint = _pathPoints[0];
            for (int i = 1; i < pointsCount; i++)
            {
                Vector2Int curPoint = _pathPoints[i];
                Vector2Int diff = VectorUtils.Abs(curPoint - prevPoint);
                if (diff.x == diff.y)
                    totalLength += DiagonalCost * diff.x;
                else if (diff.x != 0)
                    totalLength += StraightCost * diff.x;
                else
                    totalLength += StraightCost * diff.y;
                prevPoint = curPoint;
            }

            return totalLength;
        }
        
        public float GetActualLength()
        {
            int pointsCount = _pathPoints.Count;
            if (pointsCount == 0) return 0f;
            float totalLength = 0;
            Vector2Int prevPoint = _pathPoints[0];
            for (int i = 1; i < pointsCount; i++)
            {
                Vector2Int curPoint = _pathPoints[i];
                Vector2Int diff = VectorUtils.Abs(curPoint - prevPoint);
                if (diff.x == diff.y)
                    totalLength += DiagonalDist * diff.x;
                else if (diff.x != 0)
                    totalLength += StraightDist * diff.x;
                else
                    totalLength += StraightDist * diff.y;
                prevPoint = curPoint;
            }
            
            return totalLength;
        }
        
        /*public void Simplify()
        {
            int length = PathPoints.Count;
            if (length == 0) return;
            Vector2Int prevPos = PathPoints[length - 1];
            for (int i = length - 2; i >= 1; i--)
            {
                if (IsSameAxis(prevPos, PathPoints[i]))
                {
                    
                }
            }

            bool IsSameAxis(Vector2Int a, Vector2Int b) => a.x == b.x || a.y == b.y;
            int ManhDist(Vector2Int a, Vector2Int b) => Math.Abs(a.x - b.x) + Math.Abs(b.x - b.x);
        }*/
    }
}