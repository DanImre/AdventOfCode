using MathNet.Numerics.LinearAlgebra;

namespace AdventOfCode2026
{
    public class Day11 : IDay
    {
        /// <summary>
        /// Idea: Just simulate it
        /// </summary>
        public void PartOne(string inputPath)
        {
            Func<long, long>[] instructionList = File.ReadAllLines(inputPath)
                .Select<string, Func<long, long>>(row =>
                {
                    string[] splitted = row.Split(" = ")[1].Split(' ');

                    return (long acc) =>
                    {
                        if (splitted.Length > 3) // Has if
                        {
                            long ifVal = long.Parse(splitted[^1]);
                            if (splitted[^2] == ">"
                                && acc <= ifVal)
                                return acc;

                            if (splitted[^2] == "<"
                                && acc >= ifVal)
                                return acc;
                        }

                        if (splitted[0] == "acc")
                        {
                            long secondAsVal = long.Parse(splitted[2]);
                            if (splitted[1] == "-")
                                return acc - secondAsVal;
                            else
                                return acc + secondAsVal;
                        }


                        long firstAsVal = long.Parse(splitted[0]);
                        if (splitted[1] == "-")
                            return firstAsVal - acc;
                        else
                            return firstAsVal + acc;
                    };
                })
                .ToArray();

            long solution = 2026;
            foreach (var item in instructionList)
                solution = item.Invoke(solution);
            Console.WriteLine($"The location ID that the logistics software report for item number 2026 is {solution}!");
        }

        /// <summary>
        /// We need from the back, and keep a list of every item that can cause the solution to be 2026,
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
            List<(long start, long end)> combineRanges(List<(long start, long end)> list)
            {
                List<(long start, long end)> solution = [];

                List<(long start, long end)> orderedList = list.OrderBy(x => x.start).ToList();
                for (int i = 0; i < orderedList.Count; i++)
                {
                    long start = orderedList[i].start;
                    long end = orderedList[i].end;
                    while (i != orderedList.Count - 1 && end + 1 >= orderedList[i + 1].start)
                    {
                        ++i;
                        end = Math.Max(end, orderedList[i].end);
                    }
                    solution.Add((start, end));
                }

                return solution;
            }

            //foreach (var item in combineRanges([(1, 1), (2, 2), (2, 2), (2, 2), (2, 2), (2, 2), (3, 3)]))
            //{
            //    Console.WriteLine(item);
            //}

            //return;

            Func<List<(long, long)>, List<(long, long)>>[] instructionList = File.ReadAllLines(inputPath)
                .Select<string, Func<List<(long, long)>, List<(long, long)>>>(row =>
                {
                    string[] splitted = row.Split(" = ")[1].Split(' ');

                    bool containsIf = splitted.Length != 3;
                    bool isAccFirst = splitted[0] == "acc";
                    bool isOperationMinus = splitted[1] == "-";
                    long eqConstant = long.TryParse(splitted[0], out long firstAsVal) ? firstAsVal : long.Parse(splitted[2]);
                    long ifContant = containsIf ? long.Parse(splitted[^1]) : 0;
                    bool isIfAccLarger = splitted[^2] == ">";

                    return (List<(long, long)> accRanges) =>
                    {
                        List<(long, long)> nextRanges = [];
                        foreach ((long start, long end) in accRanges)
                        {
                            if (!containsIf) // not conditional
                            {
                                if (isAccFirst)
                                {
                                    if (isOperationMinus)
                                        nextRanges.Add((start + eqConstant, end + eqConstant));
                                    else
                                        nextRanges.Add((start - eqConstant, end - eqConstant));
                                }
                                else
                                {
                                    if (isOperationMinus)
                                        nextRanges.Add((eqConstant - end, eqConstant - start));
                                    else
                                        nextRanges.Add((start - eqConstant, end - eqConstant));
                                }

                                continue;
                            }

                            if (isIfAccLarger
                                && start <= ifContant)
                                nextRanges.Add((start, Math.Min(ifContant, end)));

                            if (!isIfAccLarger
                                && end >= ifContant)
                                nextRanges.Add((Math.Max(start, ifContant), end));

                            (long start, long end) prosoposedPrevRange = (0, 0);
                            if (isAccFirst)
                            {
                                if (isOperationMinus)
                                    prosoposedPrevRange = (start + eqConstant, end + eqConstant);
                                else
                                    prosoposedPrevRange = (start - eqConstant, end - eqConstant);
                            }
                            else
                            {
                                if (isOperationMinus)
                                    prosoposedPrevRange = (eqConstant - end, eqConstant - start);
                                else
                                    prosoposedPrevRange = (start - eqConstant, end - eqConstant);
                            }

                            if (isIfAccLarger
                                && prosoposedPrevRange.end > ifContant)
                                nextRanges.Add((Math.Max(prosoposedPrevRange.start, ifContant + 1), prosoposedPrevRange.end));

                            if (!isIfAccLarger
                                && prosoposedPrevRange.start < ifContant)
                                nextRanges.Add((prosoposedPrevRange.start, Math.Min(prosoposedPrevRange.end, ifContant - 1)));
                        }

                        return combineRanges(nextRanges);
                    };
                })
                .Reverse()
                .ToArray();

            List<(long start, long end)> solution = [(2026, 2026)];
            int count = instructionList.Length;
            foreach ((int index, var item) in instructionList.Index())
            {
                //Console.WriteLine($"At command: {index + 1}/{count} with {solution.Count} ranges!");
                solution = item.Invoke(solution);
            }
            Console.WriteLine($"The logistics software produces {solution.Sum(x => x.end - x.start + 1)} location IDs for item number 2026!");
        }
        public void PartTwoSlow(string inputPath)
        {
            Func<HashSet<long>, HashSet<long>>[] instructionList = File.ReadAllLines(inputPath)
                .Select<string, Func<HashSet<long>, HashSet<long>>>(row =>
                {
                    string[] splitted = row.Split(" = ")[1].Split(' ');

                    bool containsIf = splitted.Length != 3;
                    bool isAccFirst = splitted[0] == "acc";
                    bool isOperationMinus = splitted[1] == "-";
                    long eqConstant = long.TryParse(splitted[0], out long firstAsVal) ? firstAsVal : long.Parse(splitted[2]);
                    long ifContant = containsIf ? long.Parse(splitted[^1]) : 0;
                    bool isIfAccLarger = splitted[^2] == ">";

                    return (HashSet<long> accList) =>
                    {
                        HashSet<long> possibleInputs = [];
                        foreach (var acc in accList)
                        {
                            if (!containsIf) // not conditional
                            {
                                if (isAccFirst)
                                {
                                    if (isOperationMinus)
                                        possibleInputs.Add(acc + eqConstant);
                                    else
                                        possibleInputs.Add(acc - eqConstant);

                                }

                                if (isOperationMinus)
                                    possibleInputs.Add(eqConstant - acc);
                                else
                                    possibleInputs.Add(acc - eqConstant);

                                continue;
                            }

                            if (isIfAccLarger
                                && acc <= ifContant)
                                possibleInputs.Add(acc);

                            if (!isIfAccLarger
                                && acc >= ifContant)
                                possibleInputs.Add(acc);

                            long prosoposedPrev = 0;
                            if (isAccFirst)
                            {
                                if (isOperationMinus)
                                    prosoposedPrev = acc + eqConstant;
                                else
                                    prosoposedPrev = acc - eqConstant;
                            }
                            else
                            {
                                if (isOperationMinus)
                                    prosoposedPrev = eqConstant - acc;
                                else
                                    prosoposedPrev = acc - eqConstant;
                            }

                            if (isIfAccLarger
                                && prosoposedPrev > ifContant)
                                possibleInputs.Add(prosoposedPrev);

                            if (!isIfAccLarger
                                && prosoposedPrev < ifContant)
                                possibleInputs.Add(prosoposedPrev);
                        }

                        return possibleInputs;
                    };
                })
                .Reverse()
                .ToArray();

            HashSet<long> solution = [2026];
            int count = instructionList.Length;
            foreach ((int index, var item) in instructionList.Index())
            {
                Console.WriteLine($"At command: {index + 1}/{count} with {solution.Count} items!");
                solution = item.Invoke(solution);
            }
            Console.WriteLine($"The logistics software produces {solution.Count} location IDs for item number 2026!");
        }
    }
}
