using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace csharp.SlidingWindows
{
    public static class LongestStringWithReplacement
    {

        public static int CharacterReplacement(string s, int k)
        {
            return CharacterReplacementBest(s, k);
        }
        public static int CharacterReplacementBest(string s, int k)
        {
            s = "BBAAAA";
            s = "BBBAAAA";
            s = "BABAAA";
            s = "BBABAAAA"; //7
            s = "ABABAAAAB"; //8
            s = "ABABAAAABAAA"; //10
            //s = "ABABAAAABABAAB";
            // Tổng max frequency
            var freq = new int[26];
            var res = 0;
            var maxCountInRange = 0;
            var left = 0;
            for (var right = 0; right < s.Length; right++)
            {
                freq[s[right] - 'A']++;
                maxCountInRange = Math.Max(freq[s[right] - 'A'], maxCountInRange);
                if ((right - left + 1) - maxCountInRange <= k)
                {
                    res = Math.Max(right - left + 1, res);
                }
                else
                {
                    freq[s[left] - 'A']--;
                    left++;
                }
            }


            return res;
        }

        public static int CharacterReplacementBruteForce(string s, int k)
        {
            s = "BBAAAA";
            s = "BABAAA";
            s = "BBABAAAA";
            s = "ABABAAAAB";
            s = "ABABAAAABAAA";
            //s = "ABABAAAABABAAB";
            // Tổng max frequency

            if (s.Length <= 1) return s.Length;
            var res = 0;

            for (var pointer = 1; pointer < s.Length - 1; pointer++)
            {
                if (pointer != 1 && s[pointer] == s[pointer - 1]) continue;
                var left = pointer - 1;
                var right = pointer + 1;
                var maxLeftIndex = pointer;
                var maxRightIndex = pointer;
                var allowedDiff = k;
                while (left >= 0)
                {
                    if (s[left] == s[pointer])
                    {
                        maxLeftIndex = left;
                    }
                    else if (allowedDiff > 0 && s[left] != s[pointer])
                    {
                        maxLeftIndex = left;
                        allowedDiff--;
                    }
                    else
                    {
                        break;
                    }

                    left--;
                }

                //s = "BBABAAAA";
                while (right < s.Length)
                {
                    if (s[right] == s[pointer])
                    {
                        maxRightIndex = right;
                    }
                    else if (allowedDiff > 0 && s[right] != s[pointer])
                    {
                        maxRightIndex = right;
                        allowedDiff--;
                    }
                    else
                    {
                        break;
                    }

                    right++;
                }

                res = Math.Max(res, maxRightIndex - maxLeftIndex + 1);

            }

            return res;
        }
    }
}
