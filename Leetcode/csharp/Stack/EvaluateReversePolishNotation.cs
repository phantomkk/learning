using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csharp.Stack
{
    public class EvaluateReversePolishNotation
    {
        public static void Run()
        {
            var instance = new EvaluateReversePolishNotation();
            var result = instance.EvalRPN(["1", "2", "+", "3", "*", "4", "-"]);
            var result2 = instance.EvalRPN(["1", "1", "+", "0", "*", "1", "-"]);
            Console.WriteLine(result);
        }

        public int EvalRPN(string[] tokens)
        {
            var stack = new Stack<int>();
            foreach (var token in tokens)
            {
                if (int.TryParse(token, out int num))
                {
                    stack.Push(num);
                }
                else
                {
                    var right = stack.Pop();
                    var left = stack.Pop();
                    var rs = Calculate(token, left, right);
                    stack.Push(rs);
                }
            }

            return stack.Pop();
        }

        private int Calculate(string token, int left, int right)
        {
            switch (token)
            {
                case "+":
                    return left + right;
                case "-":
                    return left - right;
                case "*":
                    return left * right;
                case "/":

                    //if (right == 0) return 0;

                    return left / right;
                default: return 0;
            }
        }
    }
}
