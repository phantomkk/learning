using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace csharp.Stack
{
    public class MinStack
    {
        private LinkedList<int> _mainStack;
        private LinkedList<int> _minStack;

        public MinStack()
        {
            _mainStack = new LinkedList<int>();
            _minStack = new LinkedList<int>();
        }

        public void Push(int val)
        {
            // 4 6 7 1 0 4 5 9 0
            // 0 1 0 4 5 9 0
            _mainStack.AddLast(val);

            if (_minStack.Count == 0 || val <= _minStack.Last())
            {
                _minStack.AddLast(val);
            }
            else
            {
                _minStack.AddLast(_minStack.Last());
            }
        }

        public void Pop()
        {
            _mainStack.RemoveLast();
            _minStack.RemoveLast();
        }

        public int Top()
        {
            return _mainStack.Last();
        }

        public int GetMin()
        {
            return _minStack.Last();
        }

        public static void Run()
        {
            MinStack minStack = new MinStack();
            minStack.Push(1);
            minStack.Push(2);
            minStack.Push(0);
           var m1= minStack.GetMin(); // return 0
            minStack.Pop();
            minStack.Top();    // return 2
             m1 = minStack.GetMin(); // return 1

            MinStack minStack2 = new MinStack();
            new List<int> { 4, 6, 7, 1, 5, 9, 0 }.ForEach(item => minStack2.Push(item));
            minStack2.Pop();
            var min = minStack2.GetMin();
            minStack2.Pop();
            min = minStack2.GetMin();
            minStack2.Pop();
            min = minStack2.GetMin();
            minStack2.Pop();
            min = minStack2.GetMin();
            minStack2.Pop();
            min = minStack2.GetMin();
            minStack2.Pop();
            min = minStack2.GetMin();
            minStack2.Pop();
            min = minStack2.GetMin();
            minStack2.Pop();
            var min2 = minStack2.GetMin();
        }
    }

}
