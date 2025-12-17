using AdventOfCode;
using System.Runtime.CompilerServices;

namespace AoC2025
{
    public class Day03
    {
        public static void Run()
        {
            int yr = 2025,
                day = 03;
            string[] input = Setup.GetInput(yr, day);
            Console.WriteLine($"{yr} Day {day}:");
            PartOne(input).Message(1);
            PartTwo(input).Message(2);
        }

        static int PartOne(string[] input)
        {
            return input.Select(s => s.ToCharArray().Select(c => ("0" + c).ToInt()).ToArray())
                .Select(a => a.Length.GetIndexOpts().Select(o => new int[] {
                    a[o.FirstIndex],
                    a[o.SecondIndex]
                }.Conjoin().ToInt()).Max()).Sum();
        }

        static int PartTwo(string[] input)
        {
            return 0;
        }

        
    }

    public static class Helpers2025Day03
    {
        public static IndexOpts[] GetIndexOpts(this int length)
        {
            List<IndexOpts> opts = [];
            for (int i = 0; i < length; i++)
            {
                for (int j = 1; j < length; j++)
                {
                    if (i >= j) continue;
                    opts.Add(new IndexOpts(i, j));
                }
            }
            return [.. opts];
        }
        /*
        public static TwelveOpts[] GetTwelveOpts(this int length)
        {
            for (int i = )
        }
        */
    }

    public class IndexOpts(int first, int second)
    {
        public readonly int FirstIndex = first;
        public readonly int SecondIndex = second;
    }
}