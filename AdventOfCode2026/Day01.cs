using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode2026
{
    public class Day01 : IDay
    {
        public void PartOne(string inputPath)
        {
            int solution = File.ReadAllLines(inputPath)
                .GroupBy(x => x)
                .OrderByDescending(x => x.Count())
                .Take(3)
                .Select(x => int.Parse(x.Key))
                .Aggregate((a, b) => a * b);

            Console.WriteLine($"You get {solution} if you multiply together the three IDs which appear most often."); 
        }

        public void PartTwo(string inputPath)
        {
            int solution = File.ReadAllLines(inputPath)
                .GroupBy(x => x)
                .OrderBy(x => x.Count())
                .Take(3)
                .Select(x => int.Parse(x.Key))
                .Aggregate((a, b) => a * b);

            Console.WriteLine($"You get {solution} if you multiply together the three IDs which appear least often.");
        }
    }
}
