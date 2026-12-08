using MathNet.Numerics.LinearAlgebra;

namespace AdventOfCode2026
{
    public class Day08 : IDay
    {
        /// <summary>
        /// Idea: the input is small enough to simulate it
        /// </summary>
        public void PartOne(string inputPath)
        {
            string[] s = File.ReadAllLines(inputPath);
            string seed = s[0].Split(": ").Last();
            int start = int.Parse(s[1].Split(": ").Last());
            int length = int.Parse(s[2].Split(": ").Last());
            int end = start + length;

            int i = 0;
            while (seed.Length < end)
            {
                ++i;
                seed += string.Join("", seed.Substring(i - 1, i).Reverse());
            }

            string solution = seed.Substring(start - 1, length);
            Console.WriteLine($"The password is '{solution}'!");
        }

        /// <summary>
        /// Now simulating isnt an option, but for each character (index) a chain can be determined, so fo that
        /// </summary>
        public void PartTwo(string inputPath)
        {
            string[] s = File.ReadAllLines(inputPath);
            string seed = s[0].Split(": ").Last();
            long start = int.Parse(s[1].Split(": ").Last()) + (long)1e14 - 1; // start + 100000000000000 - 1
            int length = int.Parse(s[2].Split(": ").Last());
            long end = start + length;

            char getCharFromIndex(long index)
            {
                if (index < seed.Length)
                    return seed[(int)index];

                long i = 0;
                long currSum = seed.Length;
                while (currSum <= index)
                {
                    i++;
                    currSum += i;
                }

                long distanceFromSum = currSum - index;
                long prevStep = i - 1;

                long smallerSameIndex = prevStep + distanceFromSum - 1;

                return getCharFromIndex(smallerSameIndex);
            }

            string solution = "";
            while (start < end)
                solution += getCharFromIndex(start++);

            Console.WriteLine($"The password is '{solution}'!");
        }
    }
}
