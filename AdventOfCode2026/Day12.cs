using MathNet.Numerics.Distributions;
using MathNet.Numerics.LinearAlgebra;

namespace AdventOfCode2026
{
    public class Day12 : IDay
    {
        private enum Direction
        {
            LEFT,
            UP,
            RIGHT,
            DOWN
        }
        // Heuristic: Even expanded rooms can only be accessed by the 4 cardinal directions (at the middle always)
        public void PartOne(string inputPath)
        {
            Dictionary<string, (string[] recusive, string[] mundane)> roomsDict = File.ReadAllText(inputPath)
                .Split("\n\n\n")
                .Select(roomDesc =>
                {
                    string[] split = roomDesc.Split("\n\n");

                    return (split[0].Split("\"")[1], split[1].Split("\n"), split[2].Split("\n"));
                })
                .ToDictionary(x => x.Item1, x => (x.Item2, x.Item3));

            // From left, up, right, down
            // To left, up, right, down
            // so (3,0) is from down to left is n steps
            Dictionary<string, long[][]> everyMundaneRoomDist = [];
            foreach ((string roomKey, string[] mundaneRoom) in roomsDict.Select(x => (x.Key, x.Value.mundane)))
            {
                long[][] distances = new long[4][];
                for (int i = 0; i < distances.Length; i++)
                {
                    distances[i] = new long[4];
                    Array.Fill(distances[i], -1);
                }

                (int y, int x) leftExit = (mundaneRoom.Length / 2, 0);
                (int y, int x) upExit = (0, mundaneRoom[0].Length / 2);
                (int y, int x) rightExit = (mundaneRoom.Length / 2, mundaneRoom[0].Length - 1);
                (int y, int x) downExit = (mundaneRoom.Length - 1, mundaneRoom[0].Length / 2);

                (int y, int x)[] exits = [leftExit, upExit, rightExit, downExit];

                foreach ((int currExitIndex, var currExit) in exits.Index())
                {
                    Queue<((int y, int x) pos, int steps)> q = [];
                    q.Enqueue((currExit, 0));
                    HashSet<(int y, int x)> seen = [];
                    while (q.Count != 0)
                    {
                        var curr = q.Dequeue();

                        if (!seen.Add(curr.pos))
                            continue;

                        int index = exits.IndexOf(curr.pos);
                        if (index != -1)
                            distances[currExitIndex][index] = curr.steps;

                        if (curr.pos.x != 0
                            && mundaneRoom[curr.pos.y][curr.pos.x - 1] == '.')
                            q.Enqueue(((curr.pos.y, curr.pos.x - 1), curr.steps + 1));
                        if (curr.pos.y != 0
                            && mundaneRoom[curr.pos.y - 1][curr.pos.x] == '.')
                            q.Enqueue(((curr.pos.y - 1, curr.pos.x), curr.steps + 1));
                        if (curr.pos.x != mundaneRoom[0].Length - 1
                            && mundaneRoom[curr.pos.y][curr.pos.x + 1] == '.')
                            q.Enqueue(((curr.pos.y, curr.pos.x + 1), curr.steps + 1));
                        if (curr.pos.y != mundaneRoom.Length - 1
                            && mundaneRoom[curr.pos.y + 1][curr.pos.x] == '.')
                            q.Enqueue(((curr.pos.y + 1, curr.pos.x), curr.steps + 1));
                    }
                }

                everyMundaneRoomDist.Add(roomKey, distances);
            }

            Dictionary<string, (string[] recusive, long[][] mundane)> transformedRoomsDict = roomsDict
                .ToDictionary(x => x.Key, x => (x.Value.recusive, everyMundaneRoomDist[x.Key]));

            Dictionary<(int level, string currMap, Direction entry, Direction exit), long> memo = [];

            long GetShortestPathLength(int level, string currMap, Direction entry, Direction exit)
            {
                if (memo.TryGetValue((level, currMap, entry, exit), out long memoRes))
                    return memoRes;

                //Console.WriteLine($"Level: {level}, node: {currMap}, entry: {entry.ToString()}, exit: {exit.ToString()}");
                if (level == 0)
                {
                    //Console.WriteLine($"Result: {transformedRoomsDict[currMap].mundane[(int)entry][(int)exit]}");
                    return transformedRoomsDict[currMap].mundane[(int)entry][(int)exit];
                }

                int n = transformedRoomsDict[currMap].recusive.Length;
                int m = transformedRoomsDict[currMap].recusive[0].Length;

                (int y, int x) leftExit = (n / 2, 0);
                (int y, int x) upExit = (0, m / 2);
                (int y, int x) rightExit = (n / 2, m - 1);
                (int y, int x) downExit = (n - 1, m / 2);

                (int y, int x)[] exits = [leftExit, upExit, rightExit, downExit];

                long result = long.MaxValue;

                PriorityQueue<((int y, int x) pos, Direction entry), long> prQ = new();
                prQ.Enqueue((exits[(int)entry], entry), 0);
                HashSet<((int y, int x) pos, Direction entry)> seen = [];
                while (prQ.Count != 0)
                {
                    prQ.TryDequeue(out var curr, out long currPrio);

                    if (!seen.Add(curr))
                        continue;

                    if (exits[(int)exit] == curr.pos)
                    {
                        long cost = GetShortestPathLength(level - 1, transformedRoomsDict[currMap].recusive[curr.pos.y][curr.pos.x].ToString(), curr.entry, exit);
                        if (cost != -1)
                            result = Math.Min(result, currPrio + cost);
                    }

                    if (curr.entry != Direction.LEFT
                        && curr.pos.x != 0)
                    {
                        long cost = GetShortestPathLength(level - 1, transformedRoomsDict[currMap].recusive[curr.pos.y][curr.pos.x].ToString(), curr.entry, Direction.LEFT);
                        if (cost != -1)
                            prQ.Enqueue(((curr.pos.y, curr.pos.x - 1), Direction.RIGHT), currPrio + cost + 1);
                    }
                    if (curr.entry != Direction.UP
                        && curr.pos.y != 0)
                    {
                        long cost = GetShortestPathLength(level - 1, transformedRoomsDict[currMap].recusive[curr.pos.y][curr.pos.x].ToString(), curr.entry, Direction.UP);
                        if (cost != -1)
                            prQ.Enqueue(((curr.pos.y - 1, curr.pos.x), Direction.DOWN), currPrio + cost + 1);
                    }
                    if (curr.entry != Direction.RIGHT
                        && curr.pos.x != m - 1)
                    {
                        long cost = GetShortestPathLength(level - 1, transformedRoomsDict[currMap].recusive[curr.pos.y][curr.pos.x].ToString(), curr.entry, Direction.RIGHT);
                        if (cost != -1)
                            prQ.Enqueue(((curr.pos.y, curr.pos.x + 1), Direction.LEFT), currPrio + cost + 1);
                    }
                    if (curr.entry != Direction.DOWN
                        && curr.pos.y != n - 1)
                    {
                        long cost = GetShortestPathLength(level - 1, transformedRoomsDict[currMap].recusive[curr.pos.y][curr.pos.x].ToString(), curr.entry, Direction.DOWN);
                        if (cost != -1)
                            prQ.Enqueue(((curr.pos.y + 1, curr.pos.x), Direction.UP), currPrio + cost + 1);
                    }
                }

                result = result == long.MaxValue ? -1 : result;
                //Console.WriteLine($"Result: {result}");
                memo.Add((level, currMap, entry, exit), result);

                return result;
            }

            long solution = GetShortestPathLength(9, "T", Direction.LEFT, Direction.RIGHT);
            Console.WriteLine($"The fewest steps required to get from any empty space in the leftmost column to any empty space in the rightmost column is {solution}!");
        }

        /// <summary>
        /// We need from the back, and keep a list of every mundaneRoom that can cause the solution to be 2026,
        /// Because these are additions and subtractions there shouldn't be that many at the end,
        /// each instruction either leaves it as is or doubles the list's length.
        /// 
        /// Even with only doubling, its still a huge amount of numbers, -- At command: 128/194 with 609898270 items!
        /// so we need to group them somehow,
        /// or maybe there is a dp solution
        /// 
        /// Going with ranges: At command:
        /// Each range is closed ex.: [1,10]
        /// we start with (2026,2026) and after every passing we merge the ranges
        /// runs ~35.1 seconds
        /// </summary>
        public void PartTwo(string inputPath)
        {

            int solution = 0;
            Console.WriteLine($"The logistics software produces {solution} location IDs for item number 2026!");
        }
    }
}
