using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csharp.TwoPointer
{
    public static class ContainerWithMostWater
    {
        public static int MaxArea(int[] heights)
        {

            var left = 0;
            var right = heights.Length - 1;
            var max = int.MinValue;
            //7	6 99 10 2
            while (left < right)
            {
                var leftHeight = heights[left];
                var rightHeight = heights[right];
               
                var amount = (right - left) * Math.Min(leftHeight, rightHeight);

                if (amount > max) 
                    max = amount;
                if (leftHeight < rightHeight)
                {
                    left++;
                }
                else
                {
                    right--;
                }
            }

            return max;
        }
    }
}
