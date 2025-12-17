using AdventOfCode;

namespace AoC2016
{
    public class Day08
    {
        private static bool[,] screen = new bool[50, 6];

        public static void Run()
        {
            int yr = 2016,
                day = 8;
            string[] input = Setup.GetInput(yr, day);
            Console.WriteLine($"{yr} Day {day}:");
            PartOne(input).Message(1);
            PartTwo(input).Message(2);
        }

        static int PartOne(string[] input)
        {
            LoadScreen();
            input.Conjoin("\n").Write();
            return 0;
        }

        static int PartTwo(string[] input)
        {
            return 0;
        }

        static void LoadScreen()
        {
            for (int i = 0; i < 50; i++)
            {
                for (int j = 0; j < 6; j++)
                    screen[i, j] = false;
            }
        }
    }
}