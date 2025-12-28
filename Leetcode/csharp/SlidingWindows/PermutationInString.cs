using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace csharp.SlidingWindows
{
    public static class PermutationInString
    {
        public static bool CheckInclusion(string s1, string s2)
        {

            s1 = "abc"; s2 = "lecaabee";
            s1 = "abc"; s2 = "acblecabee";
            s1 = "aabbbc"; s2 = "cbababee";
            s1 = "adc"; s2 = "dcda";
            //s1 = "a"; s2 = "aa";
            //s1 = "a"; s2 = "bb";
            s1 = "trinitrophenylmethylnitramine";
            s2 = "dinitrophenylhydrazinetrinitrophenylmethylnitramine";
            int left = 0;
            var counter_s1 = new int[26];
            var counter_s2 = new int[26];

            if (s1.Length > s2.Length) return false;

            for (var i = 0; i < s1.Length; i++)
            {
                counter_s1[s1[i] - 'a']++;
                
            }
            for(var i=0; i < 26; i++) counter_s2[i] = 0;
            //1. For each right, loop 0 -> 26, check counter_s1 ==> O(n2)

            var window_size = 0;
            for (var right = 0; right < s2.Length; right++)
            {
                counter_s2[s2[right] - 'a']++;
                window_size++; 
                var flag = true;
                if (window_size == s1.Length)
                {
                    for (var i = 0; i < 26; i++)
                    {
                        if (counter_s1[i] != counter_s2[i])
                        {
                            flag = false;
                            break;
                        }
                    }

                    if (flag == true)
                    {
                        return true;
                    }

                    counter_s2[s2[left] - 'a']--;
                    left++;
                    window_size--;
                }

            }

            return false;
        }

        public static bool CheckInclusionBruteForce(string s1, string s2)
        {
            s1 = "abc"; s2 = "lecaabee";
            s1 = "abc"; s2 = "lecabee";
            s1 = "adc";
            s2 = "dcda";
            var counter = new int[26];
            foreach (var chr in s1)
            {
                counter[chr - 'a']++;
            }

            for (var i = 0; i < s2.Length - s1.Length + 1; i++)
            {
                if (!s1.Contains(s2[i]))
                    continue;

                for (var j = i; j < i + s1.Length; j++)
                {
                    counter[s2[j] - 'a']--;
                }
                if (counter.All(x => x == 0))
                    return true;
                for (var k = 0; k < counter.Length; k++) counter[k] = 0;
                foreach (var chr in s1)
                {
                    counter[chr - 'a']++;
                }
            }

            return false;
        }
    }
}
