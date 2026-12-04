using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode2026
{
    public class Day04 : IDay
    {
        /// <summary>
        /// Idea: We try from instruction size 1 to n and we check weather there are any conflicting letter pairings
        /// </summary>
        public void PartOne(string inputPath)
        {
            string[] s = File.ReadAllLines(inputPath);

            List<int> solution = []; // so I can test it better
            foreach (string line in s)
            {
                int n = line.Length;
                for (int instruction_length = 1; instruction_length <= n; instruction_length++)
                {
                    char?[] letterHolder = new char?[instruction_length];
                    bool conflictFound = false;
                    for (int i = 0; i < n; i++)
                    {
                        if (line[i] == '?')
                            continue;

                        int instructionIndex = i % instruction_length;
                        if (letterHolder[instructionIndex] is not null
                            && letterHolder[instructionIndex] != line[i])
                        {
                            conflictFound = true;
                            break;
                        }

                        letterHolder[i % instruction_length] = line[i];
                    }

                    if (!conflictFound)
                    {
                        solution.Add(instruction_length);
                        break;
                    }
                }
            }

            //foreach ((var index, var item) in solution.Index())
            //    Console.WriteLine($"{s[index]} - {item}");

            // Fir the test its 16
            Console.WriteLine($"The total number of required instructions is {solution.Sum()}!");
        }

        /// <summary>
        /// Idea: Hopefully it works with the part1 solution
        /// </summary>
        public void PartTwo(string inputPath)
        {
            string line = File.ReadAllLines(inputPath).Aggregate((a, b) => a + b);

            int solution = 0; // so I can test it better
            int n = line.Length;
            for (int instruction_length = 1; instruction_length <= n; instruction_length++)
            {
                char?[] letterHolder = new char?[instruction_length];
                bool conflictFound = false;
                for (int i = 0; i < n; i++)
                {
                    if (line[i] == '?')
                        continue;

                    int instructionIndex = i % instruction_length;
                    if (letterHolder[instructionIndex] is not null
                        && letterHolder[instructionIndex] != line[i])
                    {
                        conflictFound = true;
                        break;
                    }

                    letterHolder[i % instruction_length] = line[i];
                }

                if (!conflictFound)
                {
                    solution = instruction_length;
                    break;
                }
            }

            //foreach ((var index, var item) in solution.Index())
            //    Console.WriteLine($"{s[index]} - {item}");

            // Fir the test(2) its 16
            Console.WriteLine($"The total number of required instructions is {solution}!");
        }
    }
}
