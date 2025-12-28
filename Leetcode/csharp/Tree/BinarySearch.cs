using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csharp.Tree
{
    public class BinarySearch
    {
        public static void Run()
        {
            var b = new BinarySearch();
            var rs = b.Search([-1, 0, 2], -1);
            rs = b.Search([-1, 0], 0);
            rs = b.Search([-1, 0], -1);
            rs = b.Search([-1], -1);
            rs = b.Search([0], -1);
            rs = b.Search([-1, 0, 2, 4, 6, 8], 4);
            rs = b.Search([-1, 0, 2, 4, 6, 8], 2);
            rs = b.Search([-1, 0, 2, 4, 6, 8], 8);
            rs = b.Search([-1, 0, 2, 4, 6, 8], -1);
            rs = b.Search([0, 0, 0], -1);
            rs = b.Search([0, 0, 0], 0);

        }

        public int Search(int[] nums, int target)
        {
            if (nums.Length == 0) return -1;

            var left = 0;
            var right = nums.Length - 1;
            var result = -1;
            //rs = b.Search([-1, 0], 0);
            //rs = b.Search([-1, 0], 2);
            //rs = b.Search([-1, 0], -1);
            while (left <= right)
            {
                var mid = (left + right) / 2;
                var numMid = nums[mid];

                if (numMid == target)
                {
                    result = mid;
                    break;
                }
                else if (numMid > target)
                {
                    right = mid - 1;
                }
                else
                {
                    left = mid + 1;
                }
            }
            return result;
        }
    }
}
