using AdventOfCode;
using System.Text.RegularExpressions;

namespace AoC2015
{
    public class Day05
    {
        static char[] alphabet = "abcdefghijklmnopqrstuvwxyz".ToCharArray();

        public static void Run()
        {
            int yr = 2015,
                day = 5;
            string[] input = Setup.GetInput(yr, day);
            Console.WriteLine($"{yr} Day {day}:");
            PartOne(input).Message(1);
            PartTwo(input).Message(2);
        }

        private static int PartOne(string[] input)
        {
            string dbls = alphabet.Select(c => c.ToString()).Select(c => c + c).Conjoin("|");
            return input.Where(s => s.ExtractAll("a|e|i|o|u").Length >= 3)
                .Where(s => s.Extract("ab|cd|pq|xy") == "")
                .Where(s => Regex.IsMatch(s, dbls))
                .Count();
        }

        private static int PartTwo(string[] input)
        {
            string pairRegex = alphabet.ToPairs().Select(s => $"{s}.*{s}").Conjoin("|"),
                sandwichRegex = alphabet.Select(c => c.ToString()).Select(s => $"{s}.{s}").Conjoin("|");
            return input.Where(s => Regex.IsMatch(s, pairRegex))
                .Where(s => Regex.IsMatch(s, sandwichRegex))
                .Count();
        }
    }

    public static class Day5Helpers
    {
        public static string[] ToPairs(this char[] alphabet)
        {
            List<string> pairs = [];
            foreach (char c1 in alphabet)
            {
                foreach (char c2 in alphabet)
                {
                    pairs.Add(c1.ToString() + c2.ToString());
                }
            }
            return [.. pairs];
        }
    }
}
