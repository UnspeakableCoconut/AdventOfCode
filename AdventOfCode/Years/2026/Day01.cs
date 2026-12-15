using AdventOfCode;
using AoC2015;
using System.Collections;

namespace AoC2026
{
    public class Day01
    {
        private static readonly Hashtable Data = [];

        public static void Run()
        {
            int yr = 2026,
                day = 01;
            string[] input = Setup.GetInput(yr, day);
            Console.WriteLine($"{yr} Day {day}:");
            PartOne(input).Message(1);
            PartTwo().Message(2);
        }

        static int PartOne(string[] input)
        {
            foreach (string s in input)
                Data[s] = Data[s].DefaultTo("0").ToInt() + 1;
            return Data.Keys.Cast<string>()
                .Select(k => new { Key = k, Count = Data[k].ToPossInt() })
                .OrderBy(o => -o.Count).Take(3).Select(o => o.Key.ToInt())
                .Aggregate(1, (acc, val) => acc * val);
        }

        static int PartTwo()
        {
            return Data.Keys.Cast<string>()
                .Select(k => new { Key = k, Count = Data[k].ToPossInt() })
                .OrderBy(o => o.Count).Take(3).Select(o => o.Key.ToInt())
                .Aggregate(1, (acc, val) => acc * val);
        }
    }
}