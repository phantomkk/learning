using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csharp
{
    public static class TopKFrequentWrapper
    {
        public static int[] TopKFrequent(int[] nums, int k)
        {
 
            var bucket = new List<List<int>>();
            var counter = new Dictionary<int, int>();
            for(var i = 0; i <= nums.Length; i++){
                bucket.Add(new List<int>());
            }
            for (var i = 0; i < nums.Length; i++)
            {
                if (counter.ContainsKey(nums[i])) { counter[nums[i]]++; } else
                {
                    counter.Add(nums[i], 1);
                }
            }

            foreach(var item in counter)
            {
                bucket[item.Value].Add(item.Key);
            }

            var response = new int[k];
            var t = 0;
            for(var i = bucket.Count - 1; i >= 0; i--)
            {
                foreach (var item in bucket[i])
                {
                    response[t++] = item;
                    if(t == k)
                    {
                        return response;
                    }
                }
            }

            return response;
        }
    }
}
