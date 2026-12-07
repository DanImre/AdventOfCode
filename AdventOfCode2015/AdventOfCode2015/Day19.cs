using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;

namespace AdventOfCode2015
{
    public class Day19 : IDay
    {
        public void PartOne(string inputPath)
        {
            var s = File.ReadAllText(inputPath)
                .Split("\n\n");

            Dictionary<string, string[]> replacements = s[0].Split("\n")
                .Select(x =>
                {
                    string[] arrowSplit = x.Split(" => ");
                    return (arrowSplit[0], arrowSplit[1]);
                })
                .GroupBy(x => x.Item1)
                .ToDictionary(x => x.Key, x => x.Select(y => y.Item2).ToArray());

            List<string> road = [];
            string currRoadPiece = s[1][0].ToString();
            for (int i = 1; i < s[1].Length; i++)
            {
                if (char.IsLower(s[1][i]))
                {
                    currRoadPiece += s[1][i];
                    continue;
                }

                road.Add(currRoadPiece);
                currRoadPiece = s[1][i].ToString();
            }
            road.Add(currRoadPiece);

            HashSet<(string curr, int index)> seen = [];

            Queue<(string curr, int index)> q = [];
            q.Enqueue(("", 0));
            while (q.Count != 0)
            {
                var curr = q.Dequeue();

                if (!seen.Add(curr))
                    continue;

                if (curr.index == road.Count)
                    continue;

                foreach (var item in replacements.TryGetValue(road[curr.index], out var list) ? list : [""])
                    q.Enqueue((curr.curr + item, curr.index + 1));
            }

            int solution = seen.Count(x => x.index == road.Count);

            // For the test: 7
            Console.WriteLine($"You can create {solution} distinct molecules!");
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
