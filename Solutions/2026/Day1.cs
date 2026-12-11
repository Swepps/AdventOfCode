using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Solutions._2026
{
    public partial class Day1
    {
        //public static int Part1(string input)
        //{

        //    return output;
        //}

        //public static int Part2(string input)
        //{

        //    return output;
        //}

        [GeneratedRegex(@"(\d+)")]
        public static partial Regex SplitNumbers();

        public static int Part1(string input)
        {
            Dictionary<int, int> numbersCount = new();

            foreach (Match match in SplitNumbers().Matches(input))
            {
                int number = int.Parse(match.Groups[1].Value);
                numbersCount[number] = numbersCount.GetValueOrDefault(number) + 1;
            }

            List<int> sortedNumbersByFreq = [.. numbersCount.OrderByDescending(pair => pair.Value).Select(pair => pair.Key)];

            return sortedNumbersByFreq[0] * sortedNumbersByFreq[1] * sortedNumbersByFreq[2];
        }

        public static int Part2(string input)
        {
            Dictionary<int, int> numbersCount = new();

            foreach (Match match in SplitNumbers().Matches(input))
            {
                int number = int.Parse(match.Groups[1].Value);
                numbersCount[number] = numbersCount.GetValueOrDefault(number) + 1;
            }

            List<int> sortedNumbersByFreq = [.. numbersCount.OrderBy(pair => pair.Value).Select(pair => pair.Key)];

            return sortedNumbersByFreq[0] * sortedNumbersByFreq[1] * sortedNumbersByFreq[2];
        }
    }
}
