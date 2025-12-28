using csharp;
using csharp.SlidingWindows;
using csharp.Stack;
using csharp.Tree;
using csharp.TwoPointer;
using System;
using System.Collections.Generic;

namespace Leetcode
{
    static class Ex
    {

        public static void Print<T>(this IEnumerable<T> array)
        {
            foreach (T item in array) Console.Write($"{item} ");
            Console.WriteLine();
        }

    }
    public class Program
    {
        public static void Main(string[] args)
        {
            var ar = new List<string> { string.Empty };
            var a = string.Join(",", ar);

            //var twoSum = new TwoSum().Run([1, 2, 3, 4, 5, 6, 7, 8, 9], 13);
            //var twoSum = new TwoSum().RunOnePassHashTable([-1, -2, -3, -4, -5], -8);
            //var threeSum = ThreeSum.ThreeSumWithTarget(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }, 13);//0,2,3
            //var threeSum = ThreeSum.ThreeSumEqualZero(new int[] { -1, 0, 1, 2, -1, -4 });
            //var threeSum = ThreeSum.ThreeSumTwoPassHashMap(new int[] { -1, 0, 1, 2, -1, -4 });
            //threeSum.ToList().ForEach(x=> Print<int>(x.ToArray()));
            //var topKFrequence = TopKFrequentWrapper.TopKFrequent([1, 2, 2, 3, 3, 3, 3, 4], 2);
            //var topKFrequence = TopKFrequentWrapper.TopKFrequent([7,7], 1);
            //topKFrequence.Print();
            //var anagrams = Anagrams.Run(["bdddddddddd", "bbbbbbbbbbc"]);
            //anagrams.ToList().ForEach(x => x.Print());
            BinarySearch.Run();
            DailyTemperature.Run();
            EvaluateReversePolishNotation.Run();
            MinStack.Run();
            MaxSlidingWindows.MaxSlidingWindow([], 3);
            MinimumWindowSubstring.MinWindow("", "");
            PermutationInString.CheckInclusion("", "");
            LongestStringWithReplacement.CharacterReplacement("",2);
            LongestSubstrinWithoutRepeat.LengthOfLongestSubstring(string.Empty);

            TrappingRainWater.Trap([]);
            BuyAndSell.MaxProfit([]);
            ValidParentheses.IsValid("]]");
            //Console.WriteLine($"Result TwoSum: {string.Join(',', twoSum)}");
            ThreeSumSelfDone.ThreeSumDics("-4 -2 -1 -1 0 1 2".Split(' ').Select(x => int.Parse(x)).ToArray());
            ThreeSum.ThreeSumTwoPassHashMap("-4 -2 -1 -1 0 1 2".Split(' ').Select(x=>int.Parse(x)).ToArray());
            Console.WriteLine($"ContainerWithMostWater=[{ContainerWithMostWater.MaxArea([7,6 ,99, 10, 2])}]");
            Palidrom.IsPalindrome("test");
            var rs = LongestConsecutiveSeq.LongestConsecutive([0, 3, 2, 5, 4, 6, 1, 1]);
            Console.WriteLine($"Result: {IsAnaram("bbcc", "ccbc")}");
        }

        public static bool IsAnaram2(string s, string t)
        {
            var hashset = new HashSet<int>();

            foreach (char c1 in s)
            {
                for (var i = 0; i < t.Length; i++)
                {
                    if (hashset.Contains(i))
                    {
                        continue;
                    }

                    var item = t[i];
                    if (c1 == item)
                    {
                        hashset.Add(i);
                        break;
                    }
                }
            }

            return hashset.Count == s.Length;
        }

        public static bool IsAnaram(string s, string t)
        {
            if (s.Length != t.Length)
            {
                return false;
            }

            int[] arr = new int[26];
            for (var i = 0; i < s.Length; i++)
            {
                arr[s[i] - 'a']++;
                arr[t[i] - 'a']--;
            }

            foreach (var item in arr)
            {
                if (item != 0) return false;
            }

            return true;
        }
    }

}
