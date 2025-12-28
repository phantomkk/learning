using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace csharp.TwoPointer
{
    public class ThreeSum
    {
        // 1 2 3 4 5 6 7 8 9
        // Target = 
        public static IList<int> ThreeSumWithTarget(int[] nums, int target)
        {
            if (nums.Length < 3)
            {
                return new List<int>();
            }

            Array.Sort(nums);

            for (var i = 0; i < nums.Length - 2; i++)
            {
                var left = i + 1;
                var right = nums.Length - 1;

                while (left < right && left < nums.Length && right > i)
                {
                    var sum = nums[i] + nums[left] + nums[right];

                    if (sum == target)
                    {
                        return new List<int> { i, left, right };
                    }
                    else if (sum < target)
                    {
                        left++;
                    }
                    else if (sum > target)
                    {
                        right--;
                    }
                }
            }

            return new List<int>();

        }
        public static IList<IList<int>> ThreeSumEqualZero(int[] nums)
        {
            if (nums.Length < 3)
            {
                return new List<IList<int>>();
            }

            Array.Sort(nums);

            var result = new List<IList<int>>();
            for (var i = 0; i < nums.Length - 2; i++)
            {
                if (i > 0 && nums[i] == nums[i - 1]) continue;
                if (nums[i] > 0) break;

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
                        while (left < right && nums[left] == nums[left + 1]) left++;
                        while (left < right && nums[right] == nums[right - 1]) right--;
                        left++;
                        right--;
                    }
                }
            }

            return result;
        }

        public static List<IList<int>> ThreeSumTwoPassHashMap(int[] nums)
        {
            if(nums.Length <= 3) return new List<IList<int>>();
            var result = new List<IList<int>>();

            for (var i = 0; i < nums.Length - 1; i++)
            {
                var complement = -nums[i];
                var dics = new Dictionary<int, int>() { { nums[i], i } };
                for (var j = i + 1; j < nums.Length; j++)
                {
                    var com2 = complement - nums[j];
                    if (dics.ContainsKey(com2))
                    {
                        result.Add(new List<int> { nums[i], nums[j], com2 });
                    }
                    else if (!dics.ContainsKey(nums[j]))
                    {
                        dics.Add(nums[j], j);
                    }
                }
            }

            return result;
        }

    }
}
