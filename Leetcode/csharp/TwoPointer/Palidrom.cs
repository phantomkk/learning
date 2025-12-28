using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csharp.TwoPointer
{
    public static class Palidrom
    {
        public static bool IsPalindrome(string s)
        {
            var bse = 'a';
            var a1 = 'a' - bse;
            var a2 = 'A' - bse;
            var a11 = 'b' - bse; //1
            var a21 = 'B' - bse; // -31
            var a3 = 'a' - 'b';
            var a4 = '0' - 'P';
            //1: 'A'   'a' < 0  
            //2: 'a'   'A'
            //3: 'a'   'a'
            //4: 'A'   'A'
            //s = "wW";
            //s = "asA?";
            //s = "asAa";
            if (s.Length == 1)
            {
                return true;
            }

            if (s.Length < 1) { return false; }

            var left = 0;
            var right = s.Length - 1;
            var hash = new HashSet<char>();
            for (var i = 'a'; i <= 'z'; i++) hash.Add(i);
            for (var i = 'A'; i <= 'Z'; i++) hash.Add(i);
            for (var i = '0'; i <= '9'; i++) hash.Add(i);

            while (left < right)
            {
                if (!hash.Contains(s[left]))
                {
                    left++;
                    continue;
                }

                if (!hash.Contains(s[right]))
                {
                    right--;
                    continue;
                }

                var chrLeft = s[left];
                var chrRight = s[right];
                var sub = chrLeft - chrRight;
                if (sub == 0 
                    || (Math.Abs(sub) == 32 
                    && (Math.Abs(chrLeft - 'a') + Math.Abs(chrRight - 'a')) == 32))
                {
                    left++;
                    right--;
                    continue;
                }

                return false;
            }

            return true;

        }
    }
}
