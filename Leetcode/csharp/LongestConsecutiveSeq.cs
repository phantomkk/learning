using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csharp
{
    public static class LongestConsecutiveSeq
    {
        public static int LongestConsecutive(int[] nums)
        {

            var hashset = new HashSet<int>(nums);
            var longest = 0;
            for (var i = 0; i < nums.Length; i++)
            {
                if (!hashset.Contains(nums[i] - 1))
                {
                    var num = nums[i] + 1;
                    var counter = 1;
                    while (hashset.Contains(num))
                    {
                        counter++;
                        num++;
                    }

                    if(counter > longest) longest = counter;
                }
            }

            return longest;
        }
    }
}
