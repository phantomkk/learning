using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csharp.TwoPointer
{
    public static class Anagrams
    {
        public static List<List<string>> Run(string[] strs)
        {
            if (strs.Length == 0)
            {
                return new List<List<string>>();
            }

            // ["act","pots","tops","cat","stop","hat"]
            var result = new Dictionary<string, List<string>>();
            foreach (var item in strs)
            {
                var arr = new int[26];
                foreach (var chr in item)
                {
                    arr[chr - 'a']++;
                }
                var hash = string.Join("", arr);
                if (result.ContainsKey(hash))
                {
                    result[hash].Add(item);
                }
                else
                {
                    result[hash] = new List<string>() { item };
                }
            }
            return result.Select(x => x.Value).ToList();
        }

        public static IList<IList<string>> Run2(string[] strs = null)
        {
            if (strs == null)
            {
                strs = new string[]{"act", "pots", "tops", "cat", "stop", "hat" };
            }
            if (strs.Length == 0)
            {
                return new List<IList<string>>();
            }

            // ["act","pots","tops","cat","stop","hat"]
            var result = new Dictionary<string, List<string>>();
            foreach (var item in strs)
            {
                var itemSorted = new string(item.Order().ToArray());
                if (result.ContainsKey(itemSorted))
                {
                    result[itemSorted].Add(item);
                }
                else
                {
                    result[itemSorted] = new List<string>() { item };
                }
            }
            return result.Select(x => (IList<string>)x.Value).ToList();
        }
    }
}
