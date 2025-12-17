using AdventOfCode;

namespace AoC2025
{
    public class Day01
    {
        public static void Run()
        {
            int yr = 2025,
                day = 1;
            string[] input = Setup.GetInput(yr, day);
            Console.WriteLine($"{yr} Day {day}:");
            PartOne(input).Message(1);
            PartTwo(input).Message(2);
        }

        static int PartOne(string[] input)
        {
            int pos = 50,
                zeros = 0;
            foreach (string s in input)
            {
                pos += s.Extract("\\d+").ToInt() * (s[0] == 'L' ? -1 : 1) % 100;
                if (pos < 0) pos += 100;
                else if (pos > 99) pos -= 100;
                if (pos == 0) zeros++;
            }
            return zeros;
        }

        static int PartTwo(string[] input)
        {
            int pos = 50;
            double hun = 100.0,
                zeros = 0;
            int[] moves = input.Select(s => s.Extract("\\d+").ToInt() * (s[0] == 'L' ? -1 : 1)).ToArray();
            foreach (int i in moves)
            {
                zeros += i > 0 ?
                    Math.Floor((pos + i) / hun) - Math.Floor(pos / hun) :
                    Math.Floor((pos - 1) / hun) - Math.Floor((pos - 1 + i) / hun);
                pos = (pos + i + 100) % 100;
            }
            return (int)zeros;
        }
    }
}