using System.Collections.Generic;
using KRL.Core.MazeGen;
using UnityEngine;

namespace KRL.Core.Pathfinding
{
    public class PathfindingHeap
    {
        private List<MazeCell> _list = new List<MazeCell>();

        public void Add(MazeCell value)
        {
            _list.Add(value);
            HeapifyUp(_list.Count - 1);
        }

        public MazeCell PeekTop()
        {
            return _list[0];
        }

        public MazeCell PopTop()
        {
            var result = PeekTop();
            Swap(0, _list.Count - 1);
            _list.RemoveAt(_list.Count - 1);
            HeapifyDown(0);
            return result;
        }

        public void Remove(MazeCell value)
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
            if (_list[index].FCost - _list[parentIndex].FCost < 0)
            {
                HeapifyUp(index);
            }
            else
            {
                HeapifyDown(index);
            }
        }

        public bool Contains(MazeCell value) => _list.Contains(value);
        public bool Contains(Vector2Int pos)
        {
            int count = Count;
            for (int i = 0; i < count; i++)
            {
                if (pos == _list[i].Position) return true;
            }
            return false;
        }
        public void Clear() => _list.Clear();

        public int Count => _list.Count;

        private void HeapifyUp(int index)
        {
            while (index > 0)
            {
                int parentIndex = (index - 1) / 2;
                if (_list[index].FCost - _list[parentIndex].FCost < 0)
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
                    if (_list[rightChildIndex].FCost - _list[leftChildIndex].FCost < 0)
                    {
                        bestChildIndex = rightChildIndex;
                    }
                }

                if (_list[bestChildIndex].FCost - _list[index].FCost < 0)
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