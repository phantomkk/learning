using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csharp
{
    public static class ProductionExceptSelf
    {
        public static int[] ProductExceptSelfDivision(int[] nums)
        {
            var prefix = new int[nums.Length];
            var suffix = new int[nums.Length];
            var prefixPro = 1;
            var suffPro = 1;
            for (var i = 0; i < nums.Length; i++)
            {
                if (i == 0)
                    prefixPro = 1;
                else
                {
                    prefixPro = prefixPro * nums[i-1];
                }
                prefix[i] = prefixPro;
            }

            for (var i = nums.Length - 1; i >= 0; i--)
            {
                if (i == nums.Length - 1)
                    suffPro = 1;
                else
                {
                    suffPro = suffPro * nums[i+1];
                }

                suffix[i] = suffPro;

            }
            var result = new int[nums.Length];
            for (var i = 0; i < nums.Length; i++)
            {
                result[i] = prefix[i] * suffix[i];
            }

            return result;
        }
        public static int[] ProductExceptSelfDivision2(int[] nums)
        {
            var prod = 1;
            var zeroCount = 0;
            for (var i = 0; i < nums.Length; i++)
            {
                if (nums[i] == 0)
                {
                    zeroCount++;
                }
                else
                {
                    prod *= nums[i];
                }
            }

            if (zeroCount > 1) return new int[0];

            var arr = new int[nums.Length];
            for (var i = 0; i < nums.Length; i++)
            {
                if (nums[i] != 0)
                {
                    arr[i] = prod / nums[i];
                }
                else
                {
                    arr[i] = prod;
                }
            }

            return arr;
        }
    }
}
