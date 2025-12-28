using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csharp.TwoPointer
{
    public static class ThreeSumSelfDone
    {
        public static List<List<int>> ThreeSumSort(int[] nums)
        {
            var result = new List<List<int>>();
            Array.Sort(nums);
            for (var i = 0; i < nums.Length - 2; i++)
            {

                if (i > 0 && nums[i] == nums[i - 1]) continue;
                var left = i + 1;
                var right = nums.Length - 1;
                while (left < right)
                {
                    var sum = nums[i] + nums[left] + nums[right];
                    if (sum < 0)
                    {
                        left++;
                    }
                    else if (sum > 0)
                    {
                        right--;
                    }
                    else
                    {
                        result.Add(new List<int> { nums[i], nums[left], nums[right] });
                        var leftVal = nums[left];
                        var rightVal = nums[right];
                        while (left < right && nums[left] == leftVal) left++;
                        while (left < right && nums[right] == rightVal) right--;
                    }
                }
            }

            return result;
        }
        public static List<List<int>> ThreeSumDics(int[] nums)
        {
            var target = 0;
            var result = new List<List<int>>();
            Array.Sort(nums);
            // -4 -2 -1 -1 0 1 2  i
            //    -2 -1 -1 0 1 2  j
            for (var i = 0; i < nums.Length - 1; i++)
            {
                if (i > 0 && nums[i] == nums[i - 1]) continue;

                var comp = target - nums[i];
                var seen = new Dictionary<int, int>();
                for (var j = i + 1; j < nums.Length; j++)
                {
                    if (j > i + 1 && nums[j] == nums[j - 1]) continue;
                    var targetToFind = comp - nums[j];
                    if (seen.ContainsKey(targetToFind))
                    {
                        result.Add(new List<int> { nums[i], nums[j], targetToFind });
                    }
                    else  if (!seen.ContainsKey(nums[j]))
                            seen.Add(nums[j], j);
                     
                }
            }

            return result;
        }
    }
}
