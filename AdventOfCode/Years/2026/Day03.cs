using AdventOfCode;

namespace AoC2026
{
    public class Day03
    {
        private static int s_height;
        private static int s_width;
        private static readonly char s_hash = '#';

        public static void Run()
        {
            int yr = 2026,
                day = 03;
            string[] input = Setup.GetInput(yr, day);
            Console.WriteLine($"{yr} Day {day}:");
            PartOne(input).Message(1);
            PartTwo(input).Message(2);
        }

        static int PartOne(string[] input)
        {
            s_height = input.Length;
            s_width = input[0].Length;
            input.Conjoin("\n").Write();
            return 0;
        }

        static int PartTwo(string[] input)
        {
            return 0;
        }
    }
}