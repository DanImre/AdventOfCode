using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode2026
{
    public class Day02 : IDay
    {
        public void PartOne(string inputPath)
        {
            string s = File.ReadAllLines(inputPath)[0];

            char[] reapeatingFields = ['r', 'o', 'y', 'g', 'b', 'v'];
            int n = reapeatingFields.Length;
            char currPos = 'r';

            int solution = 0;
            foreach (var instruct in s)
            {
                int indexOfCurrentPos = reapeatingFields.IndexOf(currPos);
                int indexOfNextWayPoint = reapeatingFields.IndexOf(instruct);

                if (indexOfCurrentPos < indexOfNextWayPoint)
                    solution += indexOfNextWayPoint - indexOfCurrentPos;
                else
                    solution += (n - indexOfCurrentPos) + indexOfNextWayPoint;

                currPos = instruct;
            }

            Console.WriteLine($"The distance that the program would cause the robot to travel is {solution}.");
        }

        /// <summary>
        /// Idea: Count the characters, order the counts with the most efficient way to move the robots, which is:
        /// r -> (b -> g -> y -> o) // r then the reverse order of the instruction list
        /// First move from current position to the instructrion point (from r -> r its 6, from r -> v its 5, from v -> b its 5 and so on)
        /// Then we go in a loop (count - 1) times
        /// We need to do it this way, because nothing garantees that every character is present in the instruction list, otherwise it would be trivial
        /// Then repeat
        /// </summary>
        public void PartTwo(string inputPath)
        {
            char[] reapeatingFields = ['r', 'o', 'y', 'g', 'b', 'v'];

            List<(char key, int count)> s = File.ReadAllLines(inputPath)[0]
                .GroupBy(x => x)
                .Select(x => (x.Key, x.Count()))
                .OrderByDescending(x =>
                {
                    int index = reapeatingFields.IndexOf(x.Key);
                    if (index == 0)
                        return 6;

                    return index;
                })
                .ToList();

            int n = reapeatingFields.Length;
            char currPos = 'r';

            int solution = 0;
            foreach (var item in s)
            {
                int indexOfCurrentPos = reapeatingFields.IndexOf(currPos);
                int indexOfNextWayPoint = reapeatingFields.IndexOf(item.key);

                if (indexOfCurrentPos < indexOfNextWayPoint)
                    solution += indexOfNextWayPoint - indexOfCurrentPos;
                else
                    solution += (n - indexOfCurrentPos) + indexOfNextWayPoint;

                currPos = item.key;

                solution += (item.count - 1) * 6;
            }

            Console.WriteLine($"The distance that the rearranged program would cause the robot to travel is {solution}.");
        }
    }
}
