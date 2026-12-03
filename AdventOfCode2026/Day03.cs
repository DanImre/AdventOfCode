using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode2026
{
    public class Day03 : IDay
    {
        /// <summary>
        /// Main idea: Going from the top left corner and counting the squares that the current coordinate is a part of, then add those together.
        /// </summary>
        /// <param name="inputPath"></param>
        public void PartOne(string inputPath)
        {
            // This will contain the coordinates of the '#' characters in the (next_hor_y,next_hor_x) format, top left is (0,0)
            HashSet<(int y, int x)> coords = File.ReadAllLines(inputPath)
                .Index()
                .SelectMany(x => x.Item
                    .Index()
                    .Where(y => y.Item == '#')
                    .Select(y => (x.Index,y.Index)))
                .ToHashSet();

            int solution = 0;

            foreach (var item in coords)
            {
                var nextHorizontalCoords = coords.Where(x => x.x > item.x && x.y == item.y);
                foreach (var (next_hor_y, next_hor_x) in nextHorizontalCoords)
                {
                    int dist = next_hor_x - item.x;
                    if (coords.Contains((item.y + dist, item.x))
                        && coords.Contains((item.y + dist, next_hor_x)))
                        solution++;
                }
            }

            // The test should be 5
            Console.WriteLine($"The map contains {solution} squares!");
        }

        /// <summary>
        /// Main question: What makes a square a square:
        /// The four side are equal, the angles are 90 degrees
        /// Main idea: Like at part one, starting from the top left, get the potential squares and check if they are really a square
        /// Still an important thing, only grab one of the corders per square so we dont count every square 4 times
        /// Or just divide by 4 at the end, this seems like the easies solution to implement
        /// </summary>
        public void PartTwo(string inputPath)
        {
            // This will contain the coordinates of the '#' characters in the (next_hor_y,next_hor_x) format, top left is (0,0)
            HashSet<(int y, int x)> coords = File.ReadAllLines(inputPath)
                .Index()
                .SelectMany(x => x.Item
                    .Index()
                    .Where(y => y.Item == '#')
                    .Select(y => (x.Index, y.Index)))
                .ToHashSet();

            long solution = 0;

            foreach (var start_item in coords)
                foreach (var end_item in coords.Where(x => x != start_item))
                {
                    // this corner paring gives us one side, now we have to rotate it 90 degrees and check for the other 2 corners
                    (int y, int x) vector = (start_item.y - end_item.y, start_item.x - end_item.x);
                    (int y, int x) vectorRotated90 = (-vector.x, vector.y);

                    // now we check from both sides
                    (int y, int x) proposedPointOne = (start_item.y + vectorRotated90.y, start_item.x + vectorRotated90.x);
                    (int y, int x) proposedPointTwo = (end_item.y + vectorRotated90.y, end_item.x + vectorRotated90.x);
                    if (coords.Contains(proposedPointOne)
                        && coords.Contains(proposedPointTwo))
                        ++solution;

                    proposedPointOne = (start_item.y - vectorRotated90.y, start_item.x - vectorRotated90.x);
                    proposedPointTwo = (end_item.y - vectorRotated90.y, end_item.x - vectorRotated90.x);
                    if (coords.Contains(proposedPointOne)
                        && coords.Contains(proposedPointTwo))
                        ++solution;
                }

            solution /= 4; // because we count the squares from every corner
            solution /= 2; // because we count the squares from 2 sides for each corner

            // The test2 should be 6
            Console.WriteLine($"The map contains {solution} squares (with rotated ones included)!");
        }
    }
}
