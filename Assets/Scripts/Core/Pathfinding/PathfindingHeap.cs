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
            int lastIndex = _list.Count - 1;
            var result = PeekTop();
            Swap(0, lastIndex);
            _list.RemoveAt(lastIndex);
            HeapifyDown(0);
            return result;
        }

        public void Remove(MazeCell value)
        {
            int lastIndex = _list.Count - 1;
            if (_list[lastIndex] == value)
            {
                _list.RemoveAt(lastIndex);
                return;
            }

            var index = _list.IndexOf(value);
            Swap(index, lastIndex);
            _list.RemoveAt(lastIndex);

            int parentIndex = (index - 1) / 2;
            if (_list[index].FCost < _list[parentIndex].FCost)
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
                var indexValue = _list[index];
                var parentIndexValue = _list[parentIndex];
                if (indexValue.FCost < parentIndexValue.FCost)
                {
                    Swap(index, parentIndex, indexValue, parentIndexValue);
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
            var listCount = _list.Count;
            while (true)
            {
                var leftChildIndex = index * 2 + 1;
                if (leftChildIndex >= listCount)
                {
                    return;
                }

                var leftChildValue = _list[leftChildIndex];

                var bestChildIndex = leftChildIndex;
                var bestChildValue = leftChildValue;

                var rightChildIndex = index * 2 + 2;
                if (rightChildIndex < listCount)
                {
                    var rightChildValue = _list[rightChildIndex];
                    if (rightChildValue.FCost < leftChildValue.FCost)
                    {
                        bestChildIndex = rightChildIndex;
                        bestChildValue = rightChildValue;
                    }
                }

                var indexValue = _list[index];
                if (bestChildValue.FCost < indexValue.FCost)
                {
                    Swap(bestChildIndex, index, bestChildValue, indexValue);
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
        private void Swap(int i, int j, MazeCell iVal, MazeCell jVal)
        {
            _list[i] = jVal;
            _list[j] = iVal;
        }
    }
}