using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode2026
{
    public class Day06 : IDay
    {
        /// <summary>
        /// Idea: This is a graph, aranged in a square, we know the 4 corners (they only have 2 connections)
        /// Then find the a longest path (there will be 2), and choose the middle id
        /// Issue: This is a manhattan distance not a literal distance, so there are many shortest paths that dont include the middle of the square
        /// New Idea: somehow strech the graph into a square
        /// We can do that by starting from a corner and going 1 distance from already seen ones
        /// </summary>
        /// <param name="inputPath"></param>
        public void PartOne(string inputPath)
        {
            (int from, int[] to)[] s = File.ReadAllLines(inputPath)
                .Select(row =>
                {
                    string[] splitted = row.Split('-');
                    return (int.Parse(splitted[0]), splitted[1].Split(',').Select(int.Parse).ToArray());
                })
                .ToArray();

            Dictionary<int, HashSet<int>> connections = [];
            foreach (var item in s)
            {
                connections.TryAdd(item.from, []);
                foreach (var item2 in item.to)
                {
                    connections[item.from].Add(item2);
                    connections.TryAdd(item2, []);
                    connections[item2].Add(item.from);
                }
            }

            int n = (int)Math.Sqrt(connections.Count);

            int startCorner = connections.First(x => x.Value.Count == 2).Key;

            int[][] square = new int[n][];
            for (int i = 0; i < n; i++)
                square[i] = new int[n];

            square[0][0] = startCorner;
            Dictionary<int, (int y, int x)> seen = [];
            seen.Add(startCorner, (0, 0));

            for (int currDistance = 0; currDistance <= 2 * (n - 1); currDistance++)
                for (int i = Math.Max(0, currDistance - n + 1); i < n; i++)
                {
                    int j = currDistance - i;

                    if (j < 0)
                        break;

                    (int id, (int y, int x)[] neighbours)[] newConnWithRelatedPositions = connections[square[i][j]]
                        .Except(seen.Keys)
                        .Select(x =>
                        (
                            x,
                            connections[x]
                                .Intersect(seen.Keys)
                                .Select(y => seen[y])
                                .ToArray()
                        ))
                        .OrderByDescending(x => x.Item2.Length)
                        .ToArray();

                    foreach ((int id, (int y, int x)[] neighbours) in newConnWithRelatedPositions)
                    {
                        if (neighbours.Length == 2)
                        {
                            int y = neighbours.Max(x => x.y);
                            int x = neighbours.Max(x => x.x);
                            square[y][x] = id;
                            seen.Add(id, (y, x));
                            continue;
                        }

                        // We try to insert it below
                        if (i + 1 < n
                            && square[i + 1][j] == 0)
                        {
                            square[i + 1][j] = id;
                            seen.Add(id, (i + 1, j));
                            continue;
                        }

                        // Then to the right
                        square[i][j + 1] = id;
                        seen.Add(id, (i, j + 1));
                    }
                }


            // test should be 4268
            long solution = square[n / 2][n / 2];
            Console.WriteLine($"The ID of the light which is exactly in the middle of the grid is {solution}!");
        }

        /// <summary>
        /// Because we wanted the middle id in part one, the orientation didn't matter, but now it does
        /// So find the correctrly rotated square and get the index for id = 2026
        /// We could try out every orientation, choose any of the 4 corner pieces to be the top left corner
        /// and also swap the 1 distance away ids for the diagonal rotation
        /// Thats 8 possible squares, we have 1, then we just rotate and flip it to get the 8
        /// Then we check which one lignes up with the lights
        /// </summary>
        public void PartTwo(string inputPath)
        {
            (int from, int[] to)[] s = File.ReadAllLines(inputPath)
                .Select(row =>
                {
                    string[] splitted = row.Split('-');
                    return (int.Parse(splitted[0]), splitted[1].Split(',').Select(int.Parse).ToArray());
                })
                .ToArray();

            Dictionary<int, HashSet<int>> connections = [];
            foreach (var item in s)
            {
                connections.TryAdd(item.from, []);
                foreach (var item2 in item.to)
                {
                    connections[item.from].Add(item2);
                    connections.TryAdd(item2, []);
                    connections[item2].Add(item.from);
                }
            }

            int n = (int)Math.Sqrt(connections.Count);

            int startCorner = connections.First(x => x.Value.Count == 2).Key;

            int[][] square = new int[n][];
            for (int i = 0; i < n; i++)
                square[i] = new int[n];

            square[0][0] = startCorner;
            Dictionary<int, (int y, int x)> seen = [];
            seen.Add(startCorner, (0, 0));

            for (int currDistance = 0; currDistance <= 2 * (n - 1); currDistance++)
                for (int i = Math.Max(0, currDistance - n + 1); i < n; i++)
                {
                    int j = currDistance - i;

                    if (j < 0)
                        break;

                    (int id, (int y, int x)[] neighbours)[] newConnWithRelatedPositions = connections[square[i][j]]
                        .Except(seen.Keys)
                        .Select(x =>
                        (
                            x,
                            connections[x]
                                .Intersect(seen.Keys)
                                .Select(y => seen[y])
                                .ToArray()
                        ))
                        .OrderByDescending(x => x.Item2.Length)
                        .ToArray();

                    foreach ((int id, (int y, int x)[] neighbours) in newConnWithRelatedPositions)
                    {
                        if (neighbours.Length == 2)
                        {
                            int y = neighbours.Max(x => x.y);
                            int x = neighbours.Max(x => x.x);
                            square[y][x] = id;
                            seen.Add(id, (y, x));
                            continue;
                        }

                        // We try to insert it below
                        if (i + 1 < n
                            && square[i + 1][j] == 0)
                        {
                            square[i + 1][j] = id;
                            seen.Add(id, (i + 1, j));
                            continue;
                        }

                        // Then to the right
                        square[i][j + 1] = id;
                        seen.Add(id, (i, j + 1));
                    }
                }

            (bool works, (int y, int x) solutionIdPos) checkIdPositions()
            {
                Dictionary<int, (int y, int x)> desiredIds = [];

                for (int i = 0; i < n; i++)
                    for (int j = 0; j < n; j++)
                    {
                        if (square[i][j] == 1
                            || square[i][j] == 2
                            || square[i][j] == 3
                            || square[i][j] == 2026)
                        {
                            desiredIds.Add(square[i][j], (i, j));
                        }
                    }

                (int y, int x) padding = (47 - desiredIds[1].y, 30 - desiredIds[1].x);
                if (desiredIds[2].y + padding.y != 29
                    || desiredIds[2].x + padding.x != 59)
                    return (false, (0, 0));

                if (desiredIds[3].y + padding.y != 56
                    || desiredIds[3].x + padding.x != 35)
                    return (false, (0, 0));

                return (true, (desiredIds[2026].y + padding.y, desiredIds[2026].x + padding.x));
            }

            (int y, int x)? solutionIdPos = null;
            for (int i = 0; i < 4; i++)
            {
                var results = checkIdPositions();
                if (results.works)
                {
                    solutionIdPos = results.solutionIdPos;
                    break;
                }
                square = RotateSquareMatrixClockwise(square);
            }

            if (solutionIdPos == null)
            {
                square = TransposeSquareMatrix(square);
                var transposeResults = checkIdPositions();
                if (transposeResults.works)
                    solutionIdPos = transposeResults.solutionIdPos;
            }

            if (solutionIdPos == null)
                for (int i = 4; i < 8; i++)
                {
                    var results = checkIdPositions();
                    if (results.works)
                    {
                        solutionIdPos = results.solutionIdPos;
                        break;
                    }
                    square = RotateSquareMatrixClockwise(square);
                }

            // test should be 4268
            Console.WriteLine($"The coordinates of the light with ID 2026 is {solutionIdPos!.Value.y},{solutionIdPos!.Value.x}!");
        }

        private int[][] RotateSquareMatrixClockwise(int[][] matrix)
        {
            int n = matrix.Length;
            int[][] result = new int[n][];

            for (int i = 0; i < n; i++)
            {
                result[i] = new int[n];
                for (int j = 0; j < n; j++)
                    result[i][j] = matrix[n - 1 - j][i];
            }

            return result;
        }

        private int[][] TransposeSquareMatrix(int[][] matrix)
        {
            int n = matrix.Length;
            int[][] result = new int[n][];

            for (int i = 0; i < n; i++)
            {
                result[i] = new int[n];
                for (int j = 0; j < n; j++)
                    result[i][j] = matrix[j][i];
            }

            return result;
        }
    }
}
