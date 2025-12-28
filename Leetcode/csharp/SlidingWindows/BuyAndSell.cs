using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csharp.SlidingWindows
{
    public static class BuyAndSell
    {
        public static int MaxProfit(int[] prices)
        {

            prices = new int[] { 1, 2, 1, 4, 5, 1 };// 1 5
            //prices = new int[] {    2, 1, 4, 5, 1 };// 1 5
            prices = new int[] { 8, 9, 1, 4, 5, 1 };// 1 5
            prices = new int[] { 9, 8, 6, 5, 5, 1 };// 0

            if (prices.Length < 2) return 0;

            var maxProfit = 0;
            var left = 0;
            for (var right = left + 1; right < prices.Length; right++)
            {
                if (prices[left] < prices[right])
                {
                    var profit = prices[right] - prices[left];
                    maxProfit = Math.Max(maxProfit, profit);
                }
                else
                {
                    left = right;
                } 
            }

            return maxProfit;
        }

        public static int MaxProfitDynamic(int[] prices)
        {
            int maxP = 0;
            int minBuy = prices[0];

            foreach (int sell in prices)
            {
                maxP = Math.Max(maxP, sell - minBuy);
                minBuy = Math.Min(minBuy, sell);
            }
            return maxP;
        }

        public static int MaxProfitWorst(int[] prices)
        {
            prices = new int[] { 1, 2, 1, 4, 5, 1 };// 1 5
            prices = new int[] { 8, 9, 1, 4, 5, 1 };// 1 5
            prices = new int[] { 9, 8, 6, 5, 5, 1 };// 0

            if (prices.Length < 2) return 0;

            var maxProfit = 0;
            for (var i = 0; i < prices.Length; i++)
            {
                for (var j = i + 1; j < prices.Length; j++)
                {
                    var profit = prices[j] - prices[i];
                    if (profit > 0 && profit > maxProfit)
                    {
                        maxProfit = profit;
                    }
                }
            }

            return maxProfit;
        }
    }
}
