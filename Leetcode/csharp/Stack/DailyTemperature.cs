using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csharp.Stack
{
    public class DailyTemperature
    {
        public static void Run()
        {
            var instance = new DailyTemperature();
            instance.DailyTemperatures([30, 38, 30, 36, 35, 40, 28]);
        }

        public int[] DailyTemperatures(int[] temperatures)
        {
            if (temperatures.Length == 1) return [0];

            var decreaseStack = new Stack<int>();
            var result = new int[temperatures.Length];

            for (var i = 0; i < temperatures.Length; i++)
            {
                while (decreaseStack.TryPeek(out int peekIndex)
                    && (temperatures[peekIndex] < temperatures[i]))
                {
                    result[peekIndex] = i - peekIndex;
                    decreaseStack.Pop();
                }

                decreaseStack.Push(i);
            }

            return result;
        }
    }
}
