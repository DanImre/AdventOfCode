using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;

namespace AdventOfCode2015
{
    public class Day15 : IDay
    {
        public void PartOne(string inputPath)
        {
            string[] s = File.ReadAllLines(inputPath);

            Dictionary<string, int[]> ingredients = s.Select(x =>
                {
                    var split = x.Split([':', ' ', ','], StringSplitOptions.RemoveEmptyEntries);
                    return (split[0], new int[] { int.Parse(split[2]), int.Parse(split[4]), int.Parse(split[6]), int.Parse(split[8]) });
                })
                .ToDictionary(x => x.Item1, x => x.Item2);

            long solution = 0;
            (int remainingSpace, int c, int d, int f, int t) bestCurr = (0, 0, 0, 0, 0);

            HashSet<(int remainingSpace, int c, int d, int f, int t)> seen = [];
            Queue<(int remainingSpace, int c, int d, int f, int t)> q = [];
            q.Enqueue((100, 0, 0, 0, 0));
            while (q.Count != 0)
            {
                var curr = q.Dequeue();

                if (!seen.Add(curr))
                    continue;

                if (curr.remainingSpace == 0)
                {
                    long newSol = Math.Max(curr.c, 0)
                        * Math.Max(curr.d, 0)
                        * Math.Max(curr.f, 0)
                        * Math.Max(curr.t, 0);
                    if (solution < newSol)
                    {
                        bestCurr = curr;
                        solution = newSol;
                    }
                    continue;
                }

                foreach (var item in ingredients.Values)
                {
                    (int remainingSpace, int c, int d, int f, int t) newCurr = (
                        curr.remainingSpace - 1,
                        curr.c + item[0],
                        curr.d + item[1],
                        curr.f + item[2],
                        curr.t + item[3]
                        );

                    q.Enqueue(newCurr);
                }
            }

            // 13842120 - Too low
            // The test should be 62842880
            Console.WriteLine($"{bestCurr.c}, {bestCurr.d}, {bestCurr.f}, {bestCurr.t}");
            Console.WriteLine($"The total score of the highest-scoring cookie you can make is: {solution}.");
        }

        public void PartTwo(string inputPath)
        {
            string[] s = File.ReadAllLines(inputPath);

            Dictionary<string, int[]> ingredients = s.Select(x =>
                {
                    var split = x.Split([':', ' ', ','], StringSplitOptions.RemoveEmptyEntries);
                    return (split[0], new int[] { int.Parse(split[2]), int.Parse(split[4]), int.Parse(split[6]), int.Parse(split[8]), int.Parse(split[10]) });
                })
                .ToDictionary(x => x.Item1, x => x.Item2);

            long solution = 0;
            (int remainingSpace, int c, int d, int f, int t, int cal) bestCurr = (0, 0, 0, 0, 0, 0);

            HashSet<(int remainingSpace, int c, int d, int f, int t, int cal)> seen = [];
            Queue<(int remainingSpace, int c, int d, int f, int t, int cal)> q = [];
            q.Enqueue((100, 0, 0, 0, 0, 0));
            while (q.Count != 0)
            {
                var curr = q.Dequeue();

                if (!seen.Add(curr))
                    continue;

                if (curr.remainingSpace == 0)
                {
                    if (curr.cal != 500)
                        continue;

                    long newSol = Math.Max(curr.c, 0)
                        * Math.Max(curr.d, 0)
                        * Math.Max(curr.f, 0)
                        * Math.Max(curr.t, 0);
                    if (solution < newSol)
                    {
                        bestCurr = curr;
                        solution = newSol;
                    }
                    continue;
                }

                foreach (var item in ingredients.Values)
                {
                    (int remainingSpace, int c, int d, int f, int t, int cal) newCurr = (
                        curr.remainingSpace - 1,
                        curr.c + item[0],
                        curr.d + item[1],
                        curr.f + item[2],
                        curr.t + item[3],
                        curr.cal + item[4]
                        );

                    if (newCurr.cal <= 500)
                        q.Enqueue(newCurr);
                }
            }

            // 13842120 - Too low
            // The test should be 57600000
            Console.WriteLine($"{bestCurr.c}, {bestCurr.d}, {bestCurr.f}, {bestCurr.t}");
            Console.WriteLine($"The total score of the highest-scoring cookie you can make with a calorie total of 500 is: {solution}.");
        }
    }
}
