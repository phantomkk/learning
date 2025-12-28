using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace csharp.TwoPointer
{
    public static class TrappingRainWater
    {
        public static int Trap(int[] height)
        {
            height = [0, 2, 0, 3, 1, 0, 1, 3, 2, 1];
            if (height.Length < 3) return 0;
            var pointer = 1;
            var maxLeft = 0;
            var maxRight = 0;
            var result = new List<List<int>>();
            while (pointer < height.Length)
            {
                var previousMaxRight = maxRight;
                var left = pointer - 1;
                var right = pointer + 1;
                maxRight = right;
                maxLeft = left;
                while (left >= previousMaxRight)
                {
                    maxLeft = height[left] < height[maxLeft] ? left : maxLeft;
                    left--;
                }

                while (right < height.Length)
                {
                    maxRight = height[right] > height[maxRight] ? right : maxRight;
                    right++;
                }

                if (height[maxLeft] < height[pointer] || height[maxRight] < height[pointer])
                {
                    pointer++;
                }
                else
                {
                    pointer = maxRight + 1;
                    result.Add(new List<int> { maxLeft, maxRight });
                    Console.WriteLine($"{maxLeft} - {maxRight}");
                }
            }

            return 0;
        }
    }
}
