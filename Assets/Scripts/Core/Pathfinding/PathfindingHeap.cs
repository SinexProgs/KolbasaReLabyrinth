using System.Collections.Generic;
using KRL.Core.MazeGen;
using UnityEngine;

namespace KRL.Core.Pathfinding
{
    public class PathfindingHeap
    {
        private List<Vector2Int> _list = new List<Vector2Int>();
        private Maze _maze;

        public void SetMaze(Maze maze) => _maze = maze;
        
        public void Add(Vector2Int value)
        {
            _list.Add(value);
            HeapifyUp(_list.Count - 1);
        }

        public Vector2Int PeekTop()
        {
            return _list[0];
        }

        public Vector2Int PopTop()
        {
            var result = PeekTop();
            Swap(0, _list.Count - 1);
            _list.RemoveAt(_list.Count - 1);
            HeapifyDown(0);
            return result;
        }

        public void Remove(Vector2Int value)
        {
            if (_list[_list.Count - 1] == value)
            {
                _list.RemoveAt(_list.Count - 1);
                return;
            }

            var index = _list.IndexOf(value);
            Swap(index, _list.Count - 1);
            _list.RemoveAt(_list.Count - 1);

            int parentIndex = (index - 1) / 2;
            Vector2Int aVec = _list[index];
            Vector2Int bVec = _list[parentIndex];
            if (_maze.Cells[aVec.x, aVec.y].FCost - _maze.Cells[bVec.x, bVec.y].FCost < 0)
            {
                HeapifyUp(index);
            }
            else
            {
                HeapifyDown(index);
            }
        }

        public bool Contains(Vector2Int value) => _list.Contains(value);
        public void Clear() => _list.Clear();

        public int Count => _list.Count;

        private void HeapifyUp(int index)
        {
            while (index > 0)
            {
                int parentIndex = (index - 1) / 2;
                Vector2Int aVec = _list[index];
                Vector2Int bVec = _list[parentIndex];
                if (_maze.Cells[aVec.x, aVec.y].FCost - _maze.Cells[bVec.x, bVec.y].FCost < 0)
                {
                    Swap(index, parentIndex);
                    index = parentIndex;
                }
                else
                {
                    break;
                }
            }
        }

        private void HeapifyDown(int index)
        {
            while (true)
            {
                var leftChildIndex = index * 2 + 1;
                if (leftChildIndex >= _list.Count)
                {
                    return;
                }

                var bestChildIndex = leftChildIndex;

                var rightChildIndex = index * 2 + 2;
                if (rightChildIndex < _list.Count)
                {
                    Vector2Int rightVec = _list[rightChildIndex];
                    Vector2Int leftVec = _list[leftChildIndex];
                    if (_maze.Cells[rightVec.x, rightVec.y].FCost - _maze.Cells[leftVec.x, leftVec.y].FCost < 0)
                    {
                        bestChildIndex = rightChildIndex;
                    }
                }

                Vector2Int aVec = _list[bestChildIndex];
                Vector2Int bVec = _list[index];
                if (_maze.Cells[aVec.x, aVec.y].FCost - _maze.Cells[bVec.x, bVec.y].FCost < 0)
                {
                    Swap(bestChildIndex, index);
                    index = bestChildIndex;
                }
                else
                {
                    break;
                }
            }
        }

        private void Swap(int i, int j)
        {
            var t = _list[i];
            _list[i] = _list[j];
            _list[j] = t;
        }
    }
}