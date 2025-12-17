using AdventOfCode;
using AoC2015;
using System.Linq;

namespace AoC2025
{
    public class Day02
    {
        public static void Run()
        {
            int yr = 2025,
                day = 02;
            string input = Setup.GetInput(yr, day)[0];
            Console.WriteLine($"{yr} Day {day}:");
            PartOne(input).Message(1);
            PartTwo(input).Message(2);
        }

        static long PartOne(string input)
        {
            return input.Split(',').Select(s =>
                s.Split('-').GetRange().Select(s => new { Mid = s.Length / 2, Value = s })
                .Where(o => o.Value[..o.Mid] == o.Value[o.Mid..]).Select(o => o.Value.ToLong()).Sum()
            ).Sum();
        }

        static long PartTwo(string input)
        {
            return input.Split(',').Select(s =>
                s.Split('-').GetRange().Select(s => new { Regex = s.Length.GetDivisors().AsRegex(), Value = s })
                .Where(o => o.Regex.Where(r => o.Value.ExtractAll(r).Distinct().Count() == 1).Count() > 1)
                .Select(o => o.Value.ToLong()).Sum()).Sum();
        }
    }

    public static class Helpers2025Day02
    {
        public static string[] GetRange(this string[] arr)
        {
            List<long> range = [arr[0].ToLong()];
            while (range[^1] <= arr[1].ToLong())
                range.Add(range[^1] + 1);
            return range.Select(l => l.ToString()).ToArray();
        }

        public static int[] GetDivisors(this int num)
        {
            return Enumerable.Range(1, num).Select(i => (decimal)i)
                .Where(i => Math.Floor(num / i) == num / i)
                .Select(i => (int)i).ToArray();
        }

        public static string[] AsRegex(this int[] nums)
        {
            return nums.Select(i => "\\d{" + i + "}").ToArray();
        }
    }
}