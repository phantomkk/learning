using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csharp.SlidingWindows
{
    public static class LongestSubstrinWithoutRepeat
    {
        public static int LengthOfLongestSubstring(string s)
        {
            return LengthOfLongestSubstringSliding(s);
        }

        public static int LengthOfLongestSubstringSliding(string s)
        {
            s = "xyzxyzxyz";
            s = "xyzxyazxyz";
            s = "xyzx";
            s = "xyzz";
            s = "fdvd";
            s = "xxxx";
            //s = "dvdf";
            //s = "au";
            s = "pwwkew";
            if (s.Length <= 1) return s.Length;

            var left = 0;
            var h = new HashSet<int>();
            var rs = 0;
            for (var right = 0; right < s.Length; right++)
            {
                while (h.Contains(s[right]))
                {
                    h.Remove(s[left]);
                    left++;
                }

                h.Add(s[right]);
                rs = Math.Max(rs, right - left + 1);

            }

            return rs;
        }

        public static int LengthOfLongestSubstring_Worst(string s)
        {
            s = "xyzxyzxyz";
            //    yzxyzxyz
            if (s.Length <= 1) return s.Length;

            var result = 0;
            for (var i = 0; i < s.Length - 1; i++)
            {
                var hashset = new HashSet<char>() { s[i] };
                var current = 1;
                for (var j = i + 1; j < s.Length; j++)
                {
                    if (!hashset.Contains(s[j]))
                    {
                        hashset.Add(s[j]);
                        current++;
                    }
                    else
                    {
                        break;
                    }
                }

                if (current > result)
                {
                    result = current;
                }
            }

            return result;
        }
    }
}
