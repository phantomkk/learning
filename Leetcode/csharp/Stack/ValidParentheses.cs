using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csharp.Stack
{
    public static class ValidParentheses
    {
        private static Dictionary<char, char> bracketMapping = new Dictionary<char, char>{
        {'[', ']'},
        {'{', '}'},
        {'(', ')'},
    };
        public static bool IsValid(string s)
        {
            s = "((";
            if (s.Length < 2) return false;
            var stack = new Stack<char>();
            for (var i = 0; i < s.Length; i++)
            {
                if (IsOpenBacket(s[i]))
                {
                    stack.Push(s[i]);
                    continue;
                }
                if (!stack.TryPop(out char item)) return false;
                if (bracketMapping[item] != s[i])
                    return false;
            }
            if (stack.Count != 0) return false;
            return true;
        }

        private static bool IsOpenBacket(char c)
        {
            if (c == '(' || c == '{' || c == '[')
            {
                return true;
            }

            return false;
        }
    }
}
