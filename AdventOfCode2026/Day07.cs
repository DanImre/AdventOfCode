using MathNet.Numerics.LinearAlgebra;

namespace AdventOfCode2026
{
    public class Day07 : IDay
    {
        public void PartOne(string inputPath)
        {
            string[] s = File.ReadAllLines(inputPath);
            Dictionary<string, Func<(int x, int y)>> map = [];

            foreach (var row in s)
            {
                string[] splitted = row.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries);
                if (row.Contains("at"))
                    map.TryAdd(splitted[0], () => (int.Parse(splitted[^2]), int.Parse(splitted[^1])));
                else if (row.Contains("from"))
                    map.TryAdd(splitted[0], () =>
                    {
                        (int x, int y) otherPoint = map[splitted[^1]].Invoke();
                        return (otherPoint.x + int.Parse(splitted[2]), otherPoint.y + int.Parse(splitted[3]));
                    });
                else // BETWEEN
                {
                    map.TryAdd(splitted[0], () =>
                    {
                        (int x, int y) otherPoint = map[splitted[^1]].Invoke();
                        (int x, int y) otherPointTwo = map[splitted[^3]].Invoke();
                        return ((otherPoint.x + otherPointTwo.x) / 2, (otherPoint.y + otherPointTwo.y) / 2);
                    });
                }
            }

            (int x, int y) solution = map["SHOVEL"].Invoke();

            Console.WriteLine($"The coordinates of the SHOVEL is {solution.x},{solution.y}!");
        }

        /// <summary>
        /// At part 1 I got lucky, these instructions are two way bindings,
        /// but that means we have to avoid loops and we have more then 1 way of getting the position of a node
        /// 
        /// Problem:
        /// M is at 10,10
        /// M is between P and Q 
        /// Q is +4,+2 from P
        /// 
        /// This is an equation system, we only now 1 point for sure, so we cant solve it with one step at a time
        /// 
        /// Therefor the next idea is that we write out every equation and solve it with Gauss elimination,
        /// Known problem: it might be underdefined, some nodes are not needed for X => Use SVD (Single-Value-Decomposition)
        /// </summary>
        public void PartTwo(string inputPath)
        {
            string[] s = File.ReadAllLines(inputPath);

            // Give each location name a column index.
            Dictionary<string, int> ids = [];
            int Id(string name)
            {
                if (!ids.TryGetValue(name, out int id))
                {
                    id = ids.Count;
                    ids[name] = id;
                }
                return id;
            }

            // First pass: turn each rule into one equation.
            // coefficients: column index -> coefficient; rx / ry: right-hand side for x and y.
            List<(List<(int column, double value)> coefficients, double rx, double ry)> equations = [];
            foreach (var row in s)
            {
                string[] p = row.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries);

                if (row.Contains(" is at ")) // X is at a,b   ->   X = (a, b)
                    equations.Add(([(Id(p[0]), 1)], int.Parse(p[^2]), int.Parse(p[^1])));
                else if (row.Contains(" from ")) // Y is dx,dy from X   ->   Y - X = (dx, dy)
                    equations.Add(([(Id(p[0]), 1), (Id(p[^1]), -1)], int.Parse(p[2]), int.Parse(p[3])));
                else if (row.Contains(" between ")) // Z is between X and Y   ->   2Z - X - Y = (0, 0)
                    equations.Add(([(Id(p[0]), 2), (Id(p[^3]), -1), (Id(p[^1]), -1)], 0, 0));
            }

            string target = "X";
            int targetId = Id(target);

            int n = ids.Count;
            var A = Matrix<double>.Build.Dense(equations.Count, n);   // coefficients
            var B = Matrix<double>.Build.Dense(equations.Count, 2);   // column 0 = x, column 1 = y

            for (int r = 0; r < equations.Count; r++)
            {
                foreach (var (column, value) in equations[r].coefficients)
                    A[r, column] += value;   // += in case one location appears twice in a rule

                B[r, 0] = equations[r].rx;
                B[r, 1] = equations[r].ry;
            }

            // Minimum-norm least-squares solution: free locations get arbitrary values,
            // but every determined location gets its exact value.
            var solution = A.Svd(computeVectors: true).Solve(B);

            // 17537,13787
            Console.WriteLine($"The coordinates of {target} are {Math.Round(solution[targetId, 0])},{Math.Round(solution[targetId, 1])}!");
        }
        public void PartTwoFailed(string inputPath)
        {
            string[] s = File.ReadAllLines(inputPath);
            Dictionary<string, List<(string type, string[] operands)>> map = [];

            Dictionary<string, (int x, int y)> memo = [];
            foreach (var row in s)
            {
                string[] splitted = row.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries);
                if (row.Contains("at"))
                {
                    memo.TryAdd(splitted[0], (int.Parse(splitted[^2]), int.Parse(splitted[^1])));
                    map.Remove(splitted[0]);
                }
                else if (row.Contains("from"))
                {
                    if (!memo.ContainsKey(splitted[0]))
                    {
                        map.TryAdd(splitted[0], []);
                        map[splitted[0]].Add(("from", [splitted[^1], splitted[2], splitted[3]]));
                    }

                    if (!memo.ContainsKey(splitted[^1]))
                    {
                        map.TryAdd(splitted[^1], []);
                        map[splitted[^1]].Add(("from", [splitted[0], (-int.Parse(splitted[2])).ToString(), (-int.Parse(splitted[3])).ToString()]));
                    }
                }
                else // BETWEEN
                {
                    if (!memo.ContainsKey(splitted[0]))
                    {
                        map.TryAdd(splitted[0], []);
                        map[splitted[0]].Add(("between", [splitted[^1], splitted[^3]]));
                    }

                    if (!memo.ContainsKey(splitted[^1]))
                    {
                        map.TryAdd(splitted[^1], []);
                        map[splitted[^1]].Add(("between-projection", [splitted[0], splitted[^3]]));
                    }

                    if (!memo.ContainsKey(splitted[^3]))
                    {
                        map.TryAdd(splitted[^3], []);
                        map[splitted[^3]].Add(("between-projection", [splitted[0], splitted[^1]]));
                    }
                }
            }

            HashSet<string> usedNodes = [];
            (int x, int y)? DFS(string currNode)
            {
                if (memo.TryGetValue(currNode, out var memoResult))
                    return memoResult;

                if (!usedNodes.Add(currNode))
                    return null;

                (int x, int y)? result = null;
                foreach (var item in map[currNode])
                {
                    switch (item.type)
                    {
                        case "from":
                            (int x, int y)? fromOtherPoint = DFS(item.operands[0]);
                            if (fromOtherPoint == null)
                                continue;

                            result = (fromOtherPoint.Value.x + int.Parse(item.operands[1]), fromOtherPoint.Value.y + int.Parse(item.operands[2]));
                            break;
                        case "between":
                            (int x, int y)? betweenOtherPoint = DFS(item.operands[0]);
                            if (betweenOtherPoint == null)
                                continue;

                            (int x, int y)? betweenOtherPointTwo = DFS(item.operands[1]);
                            if (betweenOtherPointTwo == null)
                                continue;

                            result = ((betweenOtherPoint.Value.x + betweenOtherPointTwo.Value.x) / 2, (betweenOtherPoint.Value.y + betweenOtherPointTwo.Value.y) / 2);
                            break;
                        case "between-projection":
                            (int x, int y)? betweenProjectionOtherPoint = DFS(item.operands[0]);
                            if (betweenProjectionOtherPoint == null)
                                continue;

                            (int x, int y)? betweenProjectionOtherPointTwo = DFS(item.operands[1]);
                            if (betweenProjectionOtherPointTwo == null)
                                continue;

                            (int x, int y) vector = (betweenProjectionOtherPointTwo.Value.x - betweenProjectionOtherPoint.Value.x, betweenProjectionOtherPointTwo.Value.y - betweenProjectionOtherPoint.Value.y);

                            result = (betweenProjectionOtherPointTwo.Value.x + vector.x, betweenProjectionOtherPointTwo.Value.y + vector.y);
                            break;
                        default:
                            break;
                    }

                    if (result != null)
                        break;
                }

                usedNodes.Remove(currNode);

                if (result != null)
                    memo.Add(currNode, (result.Value.x, result.Value.y));

                return result;
            }

            (int x, int y)? solution = DFS("X");
            if (solution == null)
                throw new Exception("No result can be found!");

            Console.WriteLine($"The coordinates of the X is {solution.Value.x},{solution.Value.y}!");
        }
    }
}
