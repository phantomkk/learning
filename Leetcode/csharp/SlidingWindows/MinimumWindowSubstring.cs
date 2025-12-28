using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csharp.SlidingWindows
{
    static class MinimumWindowSubstring
    {
        //s = "AAABBC"
        //t = "AABC"
        public static string MinWindow(string s, string t)
        {
            return MinWindowUpercaseOnly(s, t);
        }
        public static string MinWindowUpercaseOnly(string s, string t)
        {
            t = "XYZ";
            s = "OUZODYXAZV";
            s = "XUZODYOAZV";
            s = "XYAZODYOAZ";
            //s = "XYAZOZYXAZ";
            //t = "XYZ";
            //s = "ZYDYXAZYYXV";
            //s = "ZYDYXAZXYYV";
            //t = "XY";
            //s = "AXAAXXAYAYX";
            //s = "XY";
            s = "xyz";
            t = "xyz";
            s = "a";
            t = "b";
            if (s.Length < t.Length || t.Length == 0) return string.Empty;

            var left = 0;
            var baseDics = new Dictionary<int, int>();
            var windowsDics = new Dictionary<int, int>();
            var result = "";
            foreach (var c in t)
            {
                if (!baseDics.ContainsKey(c))
                {
                    baseDics[c] = 0;
                }
                baseDics[c]++;
            }

            for (var i = 'A'; i <= 'Z'; i++)
            {
                windowsDics.Add(i, 0);
            }
            for (var i = 'a'; i <= 'z'; i++)
            {
                windowsDics.Add(i, 0);
            }


            for (var right = 0; right < s.Length; right++)
            {
                if (baseDics.ContainsKey(s[right]))
                {
                    windowsDics[s[right]]++;
                    while (IsWindowValid(baseDics, windowsDics))
                    {
                        if (result.Length == 0 || right - left  + 1 < result.Length)
                        {
                            result = s.Substring(left, right - left + 1);
                            //Console.WriteLine(result);
                        }
                        windowsDics[s[left]]--;
                        left++;
                    }
                }

            }

            return result;
        }

        private static bool IsWindowValid(Dictionary<int, int> d1, Dictionary<int, int> d2)
        {
            foreach (var key in d1.Keys)
            {
                if (!d2.ContainsKey(key) || d2[key] < d1[key])
                {
                    return false;
                }
            }

            return true;
        }
    }
}
