using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;

namespace AdventOfCode2015
{
    public class Day17 : IDay
    {
        public void PartOne(string inputPath)
        {
            int[] s = [.. File.ReadAllLines(inputPath).Select(int.Parse)];

            int liter = 150;
            //int liter = 25; //test

            HashSet<int> availableContainers = [.. Enumerable.Range(0, s.Length)];
            HashSet<int> usedContainers = [];

            HashSet<string> seen = [];
            long getCombinations(int capacity)
            {
                if (!seen.Add(string.Join(",", usedContainers.Order())))
                    return 0;

                if (capacity == 0)
                    return 1;

                long solution = 0;
                foreach (int containerIndex in availableContainers.ToList())
                {
                    int remainingCapacity = capacity - s[containerIndex];
                    if (remainingCapacity < 0)
                        continue;

                    availableContainers.Remove(containerIndex);
                    usedContainers.Add(containerIndex);

                    solution += getCombinations(remainingCapacity);

                    usedContainers.Remove(containerIndex);
                    availableContainers.Add(containerIndex);
                }

                return solution;
            }

            long solution = getCombinations(liter);
            // For the test with 25 liters: 4
            // 1638
            Console.WriteLine($"There are {solution} different combinations of containers can exactly fit all 150 liters of eggnog.");
        }

        public void PartTwo(string inputPath)
        {
            int[] s = [.. File.ReadAllLines(inputPath).Select(int.Parse)];

            int liter = 150;
            //int liter = 25; //test

            HashSet<int> availableContainers = [.. Enumerable.Range(0, s.Length)];
            HashSet<int> usedContainers = [];

            HashSet<string> seen = [];

            int minUsed = int.MaxValue;
            long solution = 0;

            void getCombinations(int capacity)
            {
                if (!seen.Add(string.Join(",", usedContainers.Order())))
                    return;

                if (capacity == 0)
                {
                    int usedCount = usedContainers.Count;
                    if(minUsed > usedCount)
                    {
                        minUsed = usedCount;
                        solution = 0;
                    }

                    if (minUsed == usedCount)
                        ++solution;
                }

                foreach (int containerIndex in availableContainers.ToList())
                {
                    int remainingCapacity = capacity - s[containerIndex];
                    if (remainingCapacity < 0)
                        continue;

                    availableContainers.Remove(containerIndex);
                    usedContainers.Add(containerIndex);

                    getCombinations(remainingCapacity);

                    usedContainers.Remove(containerIndex);
                    availableContainers.Add(containerIndex);
                }
            }

            getCombinations(liter);
            // For the test with 25 liters: 3
            // 1638
            Console.WriteLine($"Solution: {solution}.");
        }
    }
}
