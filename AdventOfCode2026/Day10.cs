using MathNet.Numerics.LinearAlgebra;

namespace AdventOfCode2026
{
    public class Day10 : IDay
    {
        /// <summary>
        /// From the inputs it seems like every robot is locked in its cage,
        /// If thats the case its an easy shortest path sum
        /// </summary>
        public void PartOne(string inputPath)
        {
            List<char[][]> maps = File.ReadAllText(inputPath)
                .Split("\n\n")
                .Select(x => x
                    .Split('\n')
                    .Select(y => y.ToArray())
                    .ToArray())
                .ToList();

            long solution = 1;
            foreach (var map in maps)
            {
                long sum = 0;
                foreach (var robotPos in map.Index().SelectMany(x => x.Item.Index().Select(y => (y: x.Index, x: y.Index, value: y.Item))).Where(x => x.value == '@'))
                {
                    HashSet<(int y, int x)> seen = [];
                    Queue<((int y, int x) pos, int steps)> q = [];
                    q.Enqueue(((robotPos.y, robotPos.x), 0));
                    while (q.Count != 0)
                    {
                        var curr = q.Dequeue();


                        if (map[curr.pos.y][curr.pos.x] == '#'
                            || !seen.Add(curr.pos))
                            continue;

                        if (map[curr.pos.y][curr.pos.x] == 'S')
                        {
                            sum += curr.steps;
                            break;
                        }

                        q.Enqueue(((curr.pos.y - 1, curr.pos.x), curr.steps + 1));
                        q.Enqueue(((curr.pos.y + 1, curr.pos.x), curr.steps + 1));
                        q.Enqueue(((curr.pos.y, curr.pos.x - 1), curr.steps + 1));
                        q.Enqueue(((curr.pos.y, curr.pos.x + 1), curr.steps + 1));
                    }
                }

                solution *= sum;
            }

            Console.WriteLine($"If you multiply these values together, you get: {solution}.");
        }

        /// <summary>
        /// First idea: Like the previous implementation, but keep all three robot states in the togetherSeen at once.
        /// Really long running time.
        /// 
        /// Second idea: If there is only one possible path for each robot we can truncate the possible moves,
        /// if every robot would move away from the goal, then thats a bad move
        /// 
        /// Checked it, every robot has only one valid path, 
        /// so we can map that out and use that as a stack, then we keep track of the remaning path as we move the robots
        /// 
        /// With PriorityQueue (and correct heuristics) we can prioritize the solutions that seem to finish the quickest, instead of checking every branch with BFS
        /// </summary>
        public void PartTwo(string inputPath)
        {
            List<char[][]> maps = File.ReadAllText(inputPath)
                .Split("\n\n")
                .Select(x => x
                    .Split('\n')
                    .Select(y => y.ToArray())
                    .ToArray())
                .ToList();

            List<(int y, int x)> steps =
                [
                    (-1,0),
                    (1,0),
                    (0,-1),
                    (0,1)
                ];
            long solution = 1;
            foreach ((int mapIndex, var map) in maps.Index())
            {
                (int y, int x)[] robotPositions = map.Index().SelectMany(x => x.Item.Index().Where(y => y.Item == '@').Select(y => (y: x.Index, x: y.Index))).ToArray();

                string[] paths = new string[robotPositions.Length];
                foreach ((int robotIndex, (int y, int x) robotPos) in robotPositions.Index())
                {
                    HashSet<(int y, int x)> seen = [];
                    Queue<((int y, int x) pos, string path)> q = [];
                    q.Enqueue(((robotPos.y, robotPos.x), ""));
                    while (q.Count != 0)
                    {
                        var curr = q.Dequeue();

                        if (map[curr.pos.y][curr.pos.x] == '#'
                            || !seen.Add(curr.pos))
                            continue;

                        if (map[curr.pos.y][curr.pos.x] == 'S')
                        {
                            paths[robotIndex] = curr.path;
                            continue;
                        }

                        q.Enqueue(((curr.pos.y - 1, curr.pos.x), curr.path + 'U'));
                        q.Enqueue(((curr.pos.y + 1, curr.pos.x), curr.path + 'D'));
                        q.Enqueue(((curr.pos.y, curr.pos.x - 1), curr.path + 'L'));
                        q.Enqueue(((curr.pos.y, curr.pos.x + 1), curr.path + 'R'));
                    }
                }

                // We got the paths, now move them together

                int heuristic((int y, int x, string remaningPath)[] robotPosArr)
                {
                    return robotPosArr.Max(x => x.remaningPath.Length);
                }

                HashSet<string> togetherSeen = [];
                PriorityQueue<((int y, int x, string remaningPath)[] robotPosArr, int steps), int> prQ = new();
                var firstArr = robotPositions.Index().Select(x => (x.Item.y, x.Item.x, paths[x.Index])).ToArray();
                prQ.Enqueue((firstArr, 0), heuristic(firstArr));
                while (prQ.Count != 0)
                {
                    prQ.TryDequeue(out var curr, out int currPrio);

                    if (!togetherSeen.Add(string.Join("|", curr.robotPosArr.Select(x => $"({x.x},{x.y})"))))
                        continue;

                    if (curr.robotPosArr.All(robot => map[robot.y][robot.x] == 'S'))
                    {
                        solution *= curr.steps;
                        Console.WriteLine(curr.steps);
                        break;
                    }

                    foreach (var step in steps)
                    {
                        (int y, int x, string remainingPath)[] nextRobotPositions = new (int y, int x, string remainingPath)[curr.robotPosArr.Length];
                        curr.robotPosArr.CopyTo(nextRobotPositions);
                        for (int i = 0; i < curr.robotPosArr.Length; i++)
                        {
                            (int y, int x) nextRobotPos = (curr.robotPosArr[i].y + step.y, curr.robotPosArr[i].x + step.x);
                            if (map[nextRobotPos.y][nextRobotPos.x] == '#')
                                continue;

                            char currentMoveChar = step switch
                            {
                                (-1, 0) => 'U',
                                (1, 0) => 'D',
                                (0, -1) => 'L',
                                (0, 1) => 'R',
                                _ => throw new Exception("Invalid step!")
                            };

                            string nextRemainingPath = "";
                            if (currentMoveChar == nextRobotPositions[i].remainingPath.FirstOrDefault())
                                nextRemainingPath = nextRobotPositions[i].remainingPath.Substring(1);
                            else
                            {
                                nextRemainingPath =
                                currentMoveChar switch
                                {
                                    'U' => 'D',
                                    'D' => 'U',
                                    'L' => 'R',
                                    'R' => 'L',
                                    _ => throw new Exception("Invalid step!")
                                }
                                + nextRobotPositions[i].remainingPath;
                            }
                            nextRobotPositions[i] = (nextRobotPos.y, nextRobotPos.x, nextRemainingPath);
                        }

                        var cost_to_next = currPrio - heuristic(curr.robotPosArr) + 1;
                        var nextPrio = cost_to_next + heuristic(nextRobotPositions);
                        prQ.Enqueue((nextRobotPositions, curr.steps + 1), nextPrio);
                    }
                }
            }

            Console.WriteLine($"If you multiply these values together, you get: {solution}.");
        }
        public void PartTwoNotFastAndIncorrect(string inputPath)
        {
            List<char[][]> maps = File.ReadAllText(inputPath)
                .Split("\n\n")
                .Select(x => x
                    .Split('\n')
                    .Select(y => y.ToArray())
                    .ToArray())
                .ToList();

            List<(int y, int x)> steps =
                [
                    (-1,0),
                    (1,0),
                    (0,-1),
                    (0,1)
                ];
            long solution = 1;
            foreach ((int mapIndex, var map) in maps.Index())
            {
                //if (mapIndex == 1
                //    || mapIndex == 2)
                //    continue;

                (int y, int x)[] robotPositions = map.Index().SelectMany(x => x.Item.Index().Where(y => y.Item == '@').Select(y => (y: x.Index, x: y.Index))).ToArray();

                string[] paths = new string[robotPositions.Length];
                foreach ((int robotIndex, (int y, int x) robotPos) in robotPositions.Index())
                {
                    HashSet<(int y, int x)> seen = [];
                    Queue<((int y, int x) pos, string path)> q = [];
                    q.Enqueue(((robotPos.y, robotPos.x), ""));
                    while (q.Count != 0)
                    {
                        var curr = q.Dequeue();

                        if (map[curr.pos.y][curr.pos.x] == '#'
                            || !seen.Add(curr.pos))
                            continue;

                        if (map[curr.pos.y][curr.pos.x] == 'S')
                        {
                            paths[robotIndex] = curr.path;
                            continue;
                        }

                        q.Enqueue(((curr.pos.y - 1, curr.pos.x), curr.path + 'U'));
                        q.Enqueue(((curr.pos.y + 1, curr.pos.x), curr.path + 'D'));
                        q.Enqueue(((curr.pos.y, curr.pos.x - 1), curr.path + 'L'));
                        q.Enqueue(((curr.pos.y, curr.pos.x + 1), curr.path + 'R'));
                    }
                }

                // We got the paths, now move them together

                HashSet<string> togetherSeen = [];
                Queue<((int y, int x, string remaningPath)[] robotPosArr, int steps)> togetherQ = [];
                togetherQ.Enqueue((robotPositions.Index().Select(x => (x.Item.y, x.Item.x, paths[x.Index])).ToArray(), 0));
                while (togetherQ.Count != 0)
                {
                    var curr = togetherQ.Dequeue();

                    if (!togetherSeen.Add(string.Join("|", curr.robotPosArr.Select(x => $"({x.x},{x.y})"))))
                        continue;

                    if (curr.robotPosArr.All(robot => map[robot.y][robot.x] == 'S'))
                    {
                        solution *= curr.steps;
                        Console.WriteLine(curr.steps);
                        break;
                    }

                    foreach (var step in steps)
                    {
                        (int y, int x, string remainingPath)[] nextRobotPositions = new (int y, int x, string remainingPath)[curr.robotPosArr.Length];
                        curr.robotPosArr.CopyTo(nextRobotPositions);
                        for (int i = 0; i < curr.robotPosArr.Length; i++)
                        {
                            (int y, int x) nextRobotPos = (curr.robotPosArr[i].y + step.y, curr.robotPosArr[i].x + step.x);
                            if (map[nextRobotPos.y][nextRobotPos.x] == '#')
                                continue;

                            char currentMoveChar = step switch
                            {
                                (-1, 0) => 'U',
                                (1, 0) => 'D',
                                (0, -1) => 'L',
                                (0, 1) => 'R',
                                _ => throw new Exception("Invalid step!")
                            };

                            string nextRemainingPath = "";
                            if (currentMoveChar == nextRobotPositions[i].remainingPath.FirstOrDefault())
                                nextRemainingPath = nextRobotPositions[i].remainingPath.Substring(1);
                            else
                            {
                                nextRemainingPath =
                                currentMoveChar switch
                                {
                                    'U' => 'D',
                                    'D' => 'U',
                                    'L' => 'R',
                                    'R' => 'L',
                                    _ => throw new Exception("Invalid step!")
                                }
                                + nextRobotPositions[i].remainingPath;
                            }
                            nextRobotPositions[i] = (nextRobotPos.y, nextRobotPos.x, nextRemainingPath);
                        }

                        if (nextRobotPositions.Index().Any(x => x.Item.remainingPath.Length < curr.robotPosArr[x.Index].remaningPath.Length))
                            togetherQ.Enqueue((nextRobotPositions, curr.steps + 1));
                    }
                }
            }

            Console.WriteLine($"If you multiply these values together, you get: {solution}.");
        }
        public void PartTwoSlow(string inputPath)
        {
            List<char[][]> maps = File.ReadAllText(inputPath)
                .Split("\n\n")
                .Select(x => x
                    .Split('\n')
                    .Select(y => y.ToArray())
                    .ToArray())
                .ToList();

            List<(int y, int x)> steps =
                [
                    (-1,0),
                    (1,0),
                    (0,-1),
                    (0,1)
                ];
            long solution = 1;
            foreach (var map in maps)
            {
                (int y, int x)[] robotPositions = map.Index().SelectMany(x => x.Item.Index().Where(y => y.Item == '@').Select(y => (y: x.Index, x: y.Index))).ToArray();

                HashSet<string> seen = [];
                Queue<((int y, int x)[] robotPosArr, int steps)> q = [];
                q.Enqueue((robotPositions, 0));
                while (q.Count != 0)
                {
                    var curr = q.Dequeue();

                    if (!seen.Add(string.Join("|", curr.robotPosArr)))
                        continue;

                    if (curr.robotPosArr.All(robot => map[robot.y][robot.x] == 'S'))
                    {
                        solution *= curr.steps;
                        break;
                    }

                    foreach (var step in steps)
                    {
                        (int y, int x)[] nextRobotPositions = new (int y, int x)[curr.robotPosArr.Length];
                        curr.robotPosArr.CopyTo(nextRobotPositions);
                        for (int i = 0; i < curr.robotPosArr.Length; i++)
                        {
                            (int y, int x) nextRobotPos = (curr.robotPosArr[i].y + step.y, curr.robotPosArr[i].x + step.x);
                            if (map[nextRobotPos.y][nextRobotPos.x] != '#')
                                nextRobotPositions[i] = nextRobotPos;
                        }

                        q.Enqueue((nextRobotPositions, curr.steps + 1));
                    }

                }
            }

            Console.WriteLine($"If you multiply these values together, you get: {solution}.");
        }
    }
}
