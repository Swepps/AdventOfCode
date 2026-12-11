using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Solutions;
using Solutions._2026;
using Xunit.Abstractions;

namespace AdventOfCode
{
    public class AdventOfCode2026(ITestOutputHelper output)
    {
        private readonly ITestOutputHelper output = output;

        private void RunDay<T>(int day, Func<string, T> part1, Func<string, T> part2)
            where T : System.Numerics.INumber<T>
        {
            output.WriteLine($"Day {day}, 2026\n-----------");

            string input = InputLoader.Load(2026, day);
            string exampleInput = InputLoader.LoadExample(2026, day);

            if (!string.IsNullOrEmpty(exampleInput))
            {
                T p1Example = part1(exampleInput);
                output.WriteLine($"Part 1 Example Result: {p1Example}");
            }

            Stopwatch sw = new();

            sw.Start();
            T p1 = part1(input);
            sw.Stop();

            Assert.True(p1 > T.Zero, $"Part 1 result must be > 0 but was {p1}");
            output.WriteLine(
                $"Part 1 Result: {p1}\nTime Elapsed: {sw.Elapsed.TotalMilliseconds}\n"
            );
            sw.Reset();

            if (!string.IsNullOrEmpty(exampleInput))
            {
                T p2Example = part2(exampleInput);
                output.WriteLine($"Part 2 Example Result: {p2Example}");
            }

            sw.Start();
            T p2 = part2(input);
            sw.Stop();

            Assert.True(p2 > T.Zero, $"Part 2 result must be > 0 but was {p2}");
            output.WriteLine(
                $"Part 2 Result: {p2}\nTime Elapsed: {sw.Elapsed.TotalMilliseconds}\n"
            );
            sw.Reset();
        }

        [Fact]
        public void Day1_Dusty_Shed()
        {
            RunDay(1, Day1.Part1, Day1.Part2);
        }
        [Fact]
        public void Day2_Fulminating_Farmland()
        {
            RunDay(2, Day2.Part1, Day2.Part2);
        }
    }
}
