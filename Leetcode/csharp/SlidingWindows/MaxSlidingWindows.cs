using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csharp.SlidingWindows
{
    public class MaxSlidingWindows
    {
        public static int[] MaxSlidingWindow(int[] nums, int k)
        {
            return MaxSlidingWindowDeque(nums, k);
        }

        public static int[] MaxSlidingWindowDeque(int[] nums, int k)
        {
            nums = [1, 2, 1, 0, 4, 2, 6];
            nums = [3, 2, 1, 0, 4, 2, 6];
            nums = [1, 3, 1, 2, 0, 5];
            //nums = [1, 3, 9, 2, 5, 1];
            nums = [-7, -8, 7, 5, 7, 1, 6, 0];
            k = 3;

            if (nums.Length <= 1) return nums;
            if (k == 1) return nums;

            var left = 0;
            var doubleEndQueue = new LinkedList<KeyValuePair<int, int>>();
            var result = new int[nums.Length - k + 1];
            var c = 0;
            for (var right = 0; right < nums.Length; right++)
            {
                while (doubleEndQueue.Any() && doubleEndQueue.ElementAt(0).Value <= nums[right])
                {
                    doubleEndQueue.RemoveFirst();
                }

                while (doubleEndQueue.Any() &&  doubleEndQueue.ElementAt(doubleEndQueue.Count - 1).Value <= nums[right])
                {
                    doubleEndQueue.RemoveLast();
                }

                doubleEndQueue.AddLast(KeyValuePair.Create(right, nums[right]));

                if (right - left >= k - 1)
                {
                    result[c++] = doubleEndQueue.ElementAt(0).Value;
                    if (doubleEndQueue.ElementAt(0).Key == left)
                    {
                        doubleEndQueue.RemoveFirst();
                    }
                    left++;
                }
            }

            return result;
        }

        public static int[] MaxSlidingWindowSelf(int[] nums, int k)
        {
            nums = [1, 2, 1, 0, 4, 2, 6];
            nums = [3, 2, 1, 0, 4, 2, 6];
            nums = [1, 3, 1, 2, 0, 5];
            nums = [-7, -8, 7, 5, 7, 1, 6, 0];
            k = 3;

            if (nums.Length <= 1)
            {
                return nums;
            }

            if (k == 1) return nums;
            var left = 0;
            var max_indexes = new int[2] { 0, 1 };
            var result = new List<int>(nums.Length - k + 1);
            for (var right = 0; right < nums.Length; right++)
            {
                AssertSwapMax(max_indexes, nums, right);
                if (right >= k - 1)
                {

                    Console.Write($"{nums[max_indexes[0]]}");

                    result.Add(nums[max_indexes[0]]);

                    if (max_indexes[0] <= left)
                    {
                        max_indexes[0] = max_indexes[1];
                    }

                    if (max_indexes[1] <= left)
                    {
                        max_indexes[1] = max_indexes[0];
                    }

                    left++;
                }

            }

            return result.ToArray();
        }

        private static void AssertSwapMax(int[] max_indexes, int[] nums, int index)
        {
            if (nums[max_indexes[0]] < nums[max_indexes[1]])
            {
                var tmp = max_indexes[0];
                max_indexes[0] = max_indexes[1];
                max_indexes[1] = tmp;
            }

            var num_at_index = nums[index];
            if (num_at_index >= nums[max_indexes[0]])
            {
                max_indexes[1] = max_indexes[0];
                max_indexes[0] = index;
            }
            else if (num_at_index < nums[max_indexes[0]]
                && (num_at_index >= nums[max_indexes[1]] || max_indexes[0] == max_indexes[1]))
            {
                max_indexes[1] = index;
            }
        }
    }
}
