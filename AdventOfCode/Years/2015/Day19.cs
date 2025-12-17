using AdventOfCode;
using System.Reflection;
using System.Text.RegularExpressions;

namespace AoC2015
{
    public class Day19
    {
        public static RedNosedReplacer[] converter;

        public static void Run()
        {
            int yr = 2015,
                day = 19;
            string[] input = Setup.GetInput(yr, day);
            Console.WriteLine($"{yr} Day {day}:");
            PartOne(input).Message(1);
            PartTwo(input).Message(2);
        }

        static int PartOne(string[] input)
        {
            string molecule = input[^1];
            converter = input.InitConverter(molecule);
            string[] molecules = converter
                .Where(c => c.Indices.Length > 0)
                .Select(c => c.Indices.Select(i => molecule.Remove(i, c.Original.Length).Insert(i, c.Replacement)).Conjoin(";"))
                .Conjoin(";").Split(";").Distinct().ToArray();
            return molecules.Length;
        }

        static int PartTwo(string[] input)
        {
            return 0;
        }
    }

    public static class Day19Helpers
    {
        public static RedNosedReplacer[] InitConverter(this string[] arr, string molecule)
        {
            return arr.Where(s => s.Contains("=>")).Select(s => s.ToReplacer(molecule)).ToArray();
        }

        public static RedNosedReplacer ToReplacer(this string converter, string molecule)
        {
            string original = converter.Extract("^\\w+"),
                replacement = converter.Extract("\\w+$");
            return new RedNosedReplacer(original, replacement, molecule.IndicesOf(original));
        }

        public static int[] IndicesOf(this string str, string substr)
        {
            return Regex.Matches(str, substr).Select(m => m.Index).ToArray();
        }
    }

    public struct RedNosedReplacer
    {
        public string Original { get; set; }

        public string Replacement { get; set; }

        public int[] Indices { get; set; }

        public RedNosedReplacer(string original, string replacement, int[] indices)
        {
            Original = original;
            Replacement = replacement;
            Indices = indices;
        }
    }
}