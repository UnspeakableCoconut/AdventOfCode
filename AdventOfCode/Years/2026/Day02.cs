using AdventOfCode;

namespace AoC2026
{
    public class Day02
    {
        private static readonly string Pattern = "roygbv";

        private static readonly Dictionary<string, int> ColorDistances = [];

        public static void Run()
        {
            int yr = 2026,
                day = 02;
            string input = Setup.GetInput(yr, day)[0];
            input = "r" + input;
            Console.WriteLine($"{yr} Day {day}:");
            PartOne(input).Message(1);
            PartTwo(input).Message(2);
        }

        static int PartOne(string input)
        {
            string dualPattern = Pattern + Pattern;
            char[] clrs = Pattern.ToCharArray();
            foreach (char a in clrs)
            {
                foreach (char b in clrs)
                {
                    string rgx = $"(?<={a})[^{b}]*{b}",
                        key = $"{a}{b}";
                    ColorDistances[key] = dualPattern.Extract(rgx).Length;
                }
            }
            return Enumerable.Range(0, input.Length - 1).Select(i => $"{input[i]}{input[i + 1]}")
                .Select(k => ColorDistances[k]).Sum();
        }

        static int PartTwo(string input)
        {
            string altInput = "";
            char a = 'r';
            char[] opts = input.ToCharArray();
            while (a != ' ')
            {
                altInput += opts.Where(c => c == a).Conjoin();
                opts = [.. opts.Where(c => c != a)];

                char[] nextOpts = [.. ColorDistances.Keys.Cast<string>()
                    .Where(k => k[0] == a && k[1] != a)
                    .Select(k => new { Key = k, Value = ColorDistances[k] })
                    .OrderBy(o => -o.Value)
                    .Select(o => o.Key[1])
                    .Where(c => opts.Contains(c))];
                a = nextOpts.Length > 0 ? nextOpts[0] : ' ';
            }
            return Enumerable.Range(0, altInput.Length - 1).Select(i => $"{altInput[i]}{altInput[i + 1]}")
                .Select(k => ColorDistances[k]).Sum();
        }
    }
}