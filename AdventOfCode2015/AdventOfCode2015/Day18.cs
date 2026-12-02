using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;

namespace AdventOfCode2015
{
    public class Day18 : IDay
    {
        public void PartOne(string inputPath)
        {
            bool[][] s = [.. File.ReadAllLines(inputPath).Select(x => x.Select(x => x == '#').ToArray())];
            int n = s.Length;

            List<(int, int)> neighbourSteps = Enumerable.Sequence(-1, 1, 1)
                            .SelectMany(x => Enumerable.Sequence(-1, 1, 1)
                                .Select(y => (x, y)))
                            .Where(x => x.x != 0 || x.y != 0)
                            .ToList();

            bool[][] iterate()
            {
                bool[][] resultArr = new bool[n][];
                for (int i = 0; i < n; i++)
                    resultArr[i] = new bool[n];

                for (int i = 0; i < n; i++)
                    for (int j = 0; j < n; j++)
                    {
                        int adjacentOnCount = neighbourSteps
                            .Select(x => (i + x.Item1, j + x.Item2))
                            .Where(x => x.Item1 >= 0 && x.Item1 < n
                                && x.Item2 >= 0 && x.Item2 < n)
                            .Count(x => s[x.Item1][x.Item2]);

                        resultArr[i][j] = adjacentOnCount == 3 || (s[i][j] && adjacentOnCount == 2);
                    }

                return resultArr;
            }

            int steps = 100;
            //int steps = 4; //test

            for (int i = 0; i < steps; i++)
                s = iterate();

            int solution = s.Sum(x => x.Count(y => y));

            // For the test with 4 steps: 4
            Console.WriteLine($"There are {solution} lights which are on after {steps} steps.");
        }

        public void PartTwo(string inputPath)
        {
            bool[][] s = [.. File.ReadAllLines(inputPath).Select(x => x.Select(x => x == '#').ToArray())];
            int n = s.Length;

            s[0][0] = true;
            s[n - 1][0] = true;
            s[0][n - 1] = true;
            s[n - 1][n - 1] = true;

            List<(int, int)> neighbourSteps = Enumerable.Sequence(-1, 1, 1)
                            .SelectMany(x => Enumerable.Sequence(-1, 1, 1)
                                .Select(y => (x, y)))
                            .Where(x => x.x != 0 || x.y != 0)
                            .ToList();

            bool[][] iterate()
            {
                bool[][] resultArr = new bool[n][];
                for (int i = 0; i < n; i++)
                    resultArr[i] = new bool[n];

                for (int i = 0; i < n; i++)
                    for (int j = 0; j < n; j++)
                    {
                        bool iOnEnd = i == 0 || i == n - 1;
                        bool jOnEnd = j == 0 || j == n - 1;

                        if (iOnEnd && jOnEnd)
                        {
                            resultArr[i][j] = true;
                            continue;
                        }

                        int adjacentOnCount = neighbourSteps
                            .Select(x => (i + x.Item1, j + x.Item2))
                            .Where(x => x.Item1 >= 0 && x.Item1 < n
                                && x.Item2 >= 0 && x.Item2 < n)
                            .Count(x => s[x.Item1][x.Item2]);

                        resultArr[i][j] = adjacentOnCount == 3 || (s[i][j] && adjacentOnCount == 2);
                    }

                return resultArr;
            }

            int steps = 100;
            //int steps = 5; //test

            for (int i = 0; i < steps; i++)
                s = iterate();

            int solution = s.Sum(x => x.Count(y => y));

            // For the test with 5 steps: 17
            // 865 too low
            Console.WriteLine($"There are {solution} lights which are on after {steps} steps with the corners stuck ON.");
        }
    }
}
