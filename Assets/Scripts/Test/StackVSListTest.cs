/*
using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEditor;
using Debug = UnityEngine.Debug;

namespace Test
{
    public static class StackVSListTest
    {
        static Stopwatch a = new();
        static Stopwatch b = new();
	
        static Stack<int> stack;
        static List<int> list;
		
        [MenuItem("Test/Stack vs List/S then L")]
        public static void A()
        {
            stack = new();
            list = new();
            const int count = 25;
            a.Start();
            for (int i = 0; i < count; i++)
            {
                stack.Push(i >> 1);
            }
            a.Stop();
            b.Start();
            for (int i = 0; i < count; i++)
            {
                list.Add(i >> 1);
            }
            b.Stop();
            Debug.Log("Stack adding: " + a.ElapsedTicks);
            Debug.Log("List adding: " + b.ElapsedTicks);
            a.Restart();
            foreach (int i in stack)
            {
                int j = i + 1;
            }
            a.Stop();
            b.Restart();
            foreach (int i in list)
            {
                int j = i - 1;
            }
            b.Stop();
            Debug.Log("Stack reading: " + a.ElapsedTicks);
            Debug.Log("List reading: " + b.ElapsedTicks);
        }
        
        [MenuItem("Test/Stack vs List/L then S")]
        public static void B()
        {
            stack = new();
            list = new();
            const int count = 25;
            b.Start();
            for (int i = 0; i < count; i++)
            {
                list.Add(i >> 1);
            }
            b.Stop();
            a.Start();
            for (int i = 0; i < count; i++)
            {
                stack.Push(i >> 1);
            }
            a.Stop();
            Debug.Log("Stack adding: " + a.ElapsedTicks);
            Debug.Log("List adding: " + b.ElapsedTicks);
            b.Restart();
            foreach (int i in list)
            {
                int j = i - 1;
            }
            b.Stop();
            a.Restart();
            foreach (int i in stack)
            {
                int j = i + 1;
            }
            a.Stop();
            Debug.Log("Stack reading: " + a.ElapsedTicks);
            Debug.Log("List reading: " + b.ElapsedTicks);
        }
    }
}
*/