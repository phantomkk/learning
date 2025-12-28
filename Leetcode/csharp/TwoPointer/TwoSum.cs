using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csharp.TwoPointer
{
    public class TwoSum
    {
        public int[] RunOnePassHashTable(int[] nums, int target)
        {
            var dics = new Dictionary<int, int>();
            for (var i = 0; i < nums.Length; i++)
            {
                var complement = target - nums[i];
                if (dics.ContainsKey(complement))
                {
                    return new int[] { dics[complement], i };
                }
                else
                {
                    dics.Add(nums[i], i);
                }
            }

            return Array.Empty<int>();
        }

        public int[] RunTwoPointer(int[] nums, int target)
        {
            var i = 0;
            var j = nums.Length - 1;

            if (nums.Length == 0 || nums.Length == 1)
            {
                return new int[0];
            }
            // 1 2 3 4 5 6 7 8
            // target = 11
            while (i < j && i < nums.Length && j >= 0)
            {
                var sum = nums[i] + nums[j];
                if (sum == target)
                {
                    return [i, j];
                } 
                else  if (sum < target)
                {
                    i++;
                }
                else if(sum > target)
                {
                    j--;
                }
            }

            return Array.Empty<int>();
        }
    }
}
