using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode2026
{
    public class Day05 : IDay
    {
        public void PartOne(string inputPath)
        {
            var asd = File.ReadAllLines(inputPath)[0]
                .Split([' ', '[', ']'], StringSplitOptions.RemoveEmptyEntries).ToList();

            Func<long, long>[] instructions = File.ReadAllLines(inputPath)[0]
                .Split([' ', '[', ']'], StringSplitOptions.RemoveEmptyEntries)
                .Select<string, Func<long, long>>(button =>
                {
                    if (button[0] == 'b')
                        return x => x / 10;

                    if (button[0] == '*')
                    {
                        long buttonVal = long.Parse(button.Substring(1));
                        return x => x * buttonVal;
                    }

                    if (button[0] == '/')
                    {
                        long buttonVal = long.Parse(button.Substring(1));
                        return x => x / buttonVal;
                    }

                    if (button[0] == 'o') //oct
                        return x =>
                            {
                                string oct = "";
                                do
                                {
                                    oct = (x % 8) + oct;
                                    x /= 8;
                                }
                                while (x != 0);

                                return long.Parse(oct);
                            };

                    if (button.Contains("->"))
                    {
                        char a = button[0];
                        char b = button[^1];
                        return x => long.Parse(x.ToString().Replace(a, b));
                    }

                    return x => x * 10 + long.Parse(button);
                })
                .ToArray();

            // We only need to sum the distinct numbers
            HashSet<long> seen = [];

            void getAllUniqueNumbers(long curr, int instrCount)
            {
                if (instrCount == 4)
                    return;

                seen.Add(curr);

                foreach (var instr in instructions)
                    getAllUniqueNumbers(instr.Invoke(curr), instrCount + 1);
            }

            getAllUniqueNumbers(0, 0);


            // test should be 4268
            long solution = seen.Sum();
            Console.WriteLine($"The sum of every number reachable in at most three button presses is {solution}!");
        }

        /// <summary>
        /// Even if every possible number is reawchable, thats still less then 10^4 distinct ones, the Part 1 logic is still enough
        /// Because now there are unlimited moves, if we have already added a number that would be a loop, so we can use memoization
        /// </summary>
        public void PartTwo(string inputPath)
        {
            var asd = File.ReadAllLines(inputPath)[0]
                .Split([' ', '[', ']'], StringSplitOptions.RemoveEmptyEntries).ToList();

            Func<long, long>[] instructions = File.ReadAllLines(inputPath)[0]
                .Split([' ', '[', ']'], StringSplitOptions.RemoveEmptyEntries)
                .Select<string, Func<long, long>>(button =>
                {
                    if (button[0] == 'b')
                        return x => x / 10;

                    if (button[0] == '*')
                    {
                        long buttonVal = long.Parse(button.Substring(1));
                        return x => x * buttonVal;
                    }

                    if (button[0] == '/')
                    {
                        long buttonVal = long.Parse(button.Substring(1));
                        return x => x / buttonVal;
                    }

                    if (button[0] == 'o') //oct
                        return x =>
                        {
                            string oct = "";
                            do
                            {
                                oct = (x % 8) + oct;
                                x /= 8;
                            }
                            while (x != 0);

                            return long.Parse(oct);
                        };

                    if (button.Contains("->"))
                    {
                        char a = button[0];
                        char b = button[^1];
                        return x => long.Parse(x.ToString().Replace(a, b));
                    }

                    long buttonAsNum = long.Parse(button);
                    return x => x * 10 + buttonAsNum;
                })
                .ToArray();

            // We only need to sum the distinct numbers
            HashSet<long> seen = [];
            Stack<long> stack = [];
            stack.Push(0);

            while (stack.Count != 0)
            {
                long curr = stack.Pop();

                if (curr >= 1e4
                    || !seen.Add(curr))
                    continue;

                foreach (var instr in instructions)
                    stack.Push(instr.Invoke(curr));
            }


            // test should be 35332647
            long solution = seen.Sum();
            Console.WriteLine($"The sum of every number reachable in at most three button presses is {solution}!");
        }
    }
}
