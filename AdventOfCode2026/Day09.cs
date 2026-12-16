using MathNet.Numerics.LinearAlgebra;

namespace AdventOfCode2026
{
    public class Day09 : IDay
    {
        public void PartOne(string inputPath)
        {
            char[][] s = File.ReadAllLines(inputPath).Select(x => x.ToCharArray()).ToArray();
            char[] topEnablers = ['.', '|', 'F', '7'];
            char[] leftEnablers = ['.', '-', 'F', 'L'];
            char[] bottomEnablers = ['.', '|', 'L', 'J'];
            char[] rightEnablers = ['.', '-', 'J', '7'];

            char? getCorrectPipe(int y, int x)
            {
                bool blockedFromTop = y == 0 || !topEnablers.Contains(s[y - 1][x]);
                bool blockedFromLeft = x == 0 || !leftEnablers.Contains(s[y][x - 1]);
                bool blockedFromBottom = y == s.Length - 1 || !bottomEnablers.Contains(s[y + 1][x]);
                bool blockedFromRight = x == s[0].Length - 1 || !rightEnablers.Contains(s[y][x + 1]);

                bool entryFromTop = y != 0 && s[y - 1][x] != '.' && topEnablers.Contains(s[y - 1][x]);
                bool entryFromLeft = x != 0 && s[y][x - 1] != '.' && leftEnablers.Contains(s[y][x - 1]);
                bool entryFromBottom = y != s.Length - 1 && s[y + 1][x] != '.' && bottomEnablers.Contains(s[y + 1][x]);
                bool entryFromRight = x != s[0].Length - 1 && s[y][x + 1] != '.' && rightEnablers.Contains(s[y][x + 1]);

                if ((blockedFromTop && blockedFromLeft)
                    || (entryFromBottom && entryFromRight))
                    return 'F';
                if ((blockedFromTop && blockedFromBottom)
                    || (entryFromLeft && entryFromRight))
                    return '-';
                if ((blockedFromTop && blockedFromRight)
                    || (entryFromLeft && entryFromBottom))
                    return '7';

                if ((blockedFromLeft && blockedFromBottom)
                    || (entryFromTop && entryFromRight))
                    return 'L';
                if ((blockedFromLeft && blockedFromRight)
                    || (entryFromTop && entryFromBottom))
                    return '|';

                if ((blockedFromBottom && blockedFromRight)
                    || (entryFromTop && entryFromLeft))
                    return 'J';



                return null;
            }

            int changedCount = 1;
            while (changedCount != 0)
            {
                changedCount = 0;
                for (int i = 0; i < s.Length; i++)
                    for (int j = 0; j < s[i].Length; j++)
                    {
                        if (s[i][j] != '.')
                            continue;

                        char? proposedChar = getCorrectPipe(i, j);
                        if (proposedChar == null)
                            continue;

                        ++changedCount;
                        s[i][j] = proposedChar.Value;
                    }
            }

            long solution = 0;
            for (int i = 0; i < s.Length; i++)
            {
                for (int j = 0; j < s[i].Length; j++)
                {
                    int posFactor = 1 + i + j * 1000;

                    int baseFactor = s[i][j] switch
                    {
                        '|' => 2,
                        '-' => 3,
                        'F' => 5,
                        '7' => 7,
                        'L' => 11,
                        'J' => 13,
                        _ => 0
                    };

                    solution += baseFactor * posFactor;
                }
            }

            //Console.WriteLine("-------------");
            //foreach (var item in s)
            //{
            //    Console.WriteLine(string.Join("", item));
            //}
            //Console.WriteLine("-------------");
            //Console.WriteLine();

            // For the test: 1853455
            Console.WriteLine($"It would take {solution} microseconds to print a partially-repaired mainboard with as many traces as you can deduce!");
        }

        /// <summary>
        /// Add rules so we can deterministically chose pipes for each iteration. 
        /// </summary>
        public void PartTwo(string inputPath)
        {
            char[][] s = File.ReadAllLines(inputPath).Select(x => x.ToCharArray()).ToArray();
            char[] topEnablers = ['|', 'F', '7', ','];
            char[] leftEnablers = ['-', 'F', 'L', ')'];
            char[] bottomEnablers = ['|', 'L', 'J', '\''];
            char[] rightEnablers = ['-', 'J', '7', '('];

            char[] topBlockCheck = ['-', 'J', 'L', '#'];
            char[] leftBlockCheck = ['|', 'J', '7', '#'];
            char[] bottomBlockCheck = ['-', '7', 'F', '#'];
            char[] rightBlockCheck = ['|', 'F', 'L', '#'];

            char[] tempCharacters = ['(', ')', ',', '\''];

            int boardNoRockCount = s.Sum(x => x.Count(y => y != '#'));
            bool onSameLoop((int y, int x) PointOne, (int y, int x) PointTwo)
            {
                (int y, int x) prev = PointOne;

                PointOne = s[PointOne.y][PointOne.x] switch
                {
                    '(' => (PointOne.y, PointOne.x - 1),
                    ')' => (PointOne.y, PointOne.x + 1),
                    ',' => (PointOne.y + 1, PointOne.x),
                    '\'' => (PointOne.y - 1, PointOne.x),
                    _ => throw new Exception("Invalid starting point!")
                };


                int loopCharCount = 1;
                while (!tempCharacters.Contains(s[PointOne.y][PointOne.x]) && s[PointOne.y][PointOne.x] != '.')
                {

                    switch (s[PointOne.y][PointOne.x])
                    {
                        case '-':
                            bool fromLeft = PointOne.x > prev.x;
                            prev = PointOne;
                            PointOne = (PointOne.y, PointOne.x + (fromLeft ? 1 : -1));
                            break;
                        case '|':
                            bool fromTop = PointOne.y > prev.y;
                            prev = PointOne;
                            PointOne = (PointOne.y + (fromTop ? 1 : -1), PointOne.x);
                            break;
                        case 'F':
                            bool fromBottom = PointOne.x == prev.x;
                            prev = PointOne;
                            PointOne = (PointOne.y + (fromBottom ? 0 : 1), PointOne.x + (fromBottom ? 1 : 0));
                            break;
                        case '7':
                            bool fromBottomSeven = PointOne.x == prev.x;
                            prev = PointOne;
                            PointOne = (PointOne.y + (fromBottomSeven ? 0 : 1), PointOne.x + (fromBottomSeven ? -1 : 0));
                            break;
                        case 'J':
                            bool fromTopJ = PointOne.x == prev.x;
                            prev = PointOne;
                            PointOne = (PointOne.y + (fromTopJ ? 0 : -1), PointOne.x + (fromTopJ ? -1 : 0));
                            break;
                        case 'L':
                            bool fromTopL = PointOne.x == prev.x;
                            prev = PointOne;
                            PointOne = (PointOne.y + (fromTopL ? 0 : -1), PointOne.x + (fromTopL ? 1 : 0));
                            break;
                        default:
                            throw new Exception("Invalid board state!");
                    }

                    loopCharCount++;
                }

                //Console.WriteLine($"{loopCharCount}, {boardNoRockCount} | {boardNoRockCount - loopCharCount}");
                return loopCharCount != boardNoRockCount - 1 // This check is needed, because if this would be the last connection needed, then make it
                    && PointOne.y == PointTwo.y && PointOne.x == PointTwo.x;
            }

            char? getCorrectPipe(int y, int x)
            {
                bool blockedFromTop = y == 0
                    || topBlockCheck.Contains(s[y - 1][x])
                    || (tempCharacters.Contains(s[y][x])
                        && tempCharacters.Contains(s[y - 1][x])
                        && onSameLoop((y - 1, x), (y, x)));

                bool blockedFromLeft = x == 0
                    || leftBlockCheck.Contains(s[y][x - 1])
                    || (tempCharacters.Contains(s[y][x])
                        && tempCharacters.Contains(s[y][x - 1])
                        && onSameLoop((y, x - 1), (y, x)));

                bool blockedFromBottom = y == s.Length - 1
                    || bottomBlockCheck.Contains(s[y + 1][x])
                    || (tempCharacters.Contains(s[y][x])
                        && tempCharacters.Contains(s[y + 1][x])
                        && onSameLoop((y + 1, x), (y, x)));

                bool blockedFromRight = x == s[0].Length - 1
                    || rightBlockCheck.Contains(s[y][x + 1])
                    || (tempCharacters.Contains(s[y][x])
                        && tempCharacters.Contains(s[y][x + 1])
                        && onSameLoop((y, x + 1), (y, x)));

                bool entryFromTop = y != 0 && topEnablers.Contains(s[y - 1][x]);
                bool entryFromLeft = x != 0 && leftEnablers.Contains(s[y][x - 1]);
                bool entryFromBottom = y != s.Length - 1 && bottomEnablers.Contains(s[y + 1][x]);
                bool entryFromRight = x != s[0].Length - 1 && rightEnablers.Contains(s[y][x + 1]);

                if ((blockedFromTop && blockedFromLeft)
                    || (entryFromBottom && entryFromRight))
                    return 'F';
                if ((blockedFromTop && blockedFromBottom)
                    || (entryFromLeft && entryFromRight))
                    return '-';
                if ((blockedFromTop && blockedFromRight)
                    || (entryFromLeft && entryFromBottom))
                    return '7';

                if ((blockedFromLeft && blockedFromBottom)
                    || (entryFromTop && entryFromRight))
                    return 'L';
                if ((blockedFromLeft && blockedFromRight)
                    || (entryFromTop && entryFromBottom))
                    return '|';

                if ((blockedFromBottom && blockedFromRight)
                    || (entryFromTop && entryFromLeft))
                    return 'J';

                if (entryFromTop)
                    return '\'';
                if (entryFromBottom)
                    return ',';
                if (entryFromLeft)
                    return '(';
                if (entryFromRight)
                    return ')';

                return null;
            }

            int changedCount = 1;
            while (changedCount != 0)
            {
                changedCount = 0;
                for (int i = 0; i < s.Length; i++)
                    for (int j = 0; j < s[i].Length; j++)
                    {
                        if (s[i][j] != '.'
                            && !tempCharacters.Contains(s[i][j]))
                            continue;

                        char? proposedChar = getCorrectPipe(i, j);
                        if (proposedChar == null)
                            continue;

                        ++changedCount;
                        s[i][j] = proposedChar.Value;
                    }

                //Console.WriteLine("-------------");
                //foreach (var item in s)
                //{
                //    Console.WriteLine(string.Join("", item));
                //}
                //Console.WriteLine("-------------");
                //Console.WriteLine();
            }

            long solution = 0;
            for (int i = 0; i < s.Length; i++)
            {
                for (int j = 0; j < s[i].Length; j++)
                {
                    int posFactor = 1 + i + j * 1000;

                    int baseFactor = s[i][j] switch
                    {
                        '|' => 2,
                        '-' => 3,
                        'F' => 5,
                        '7' => 7,
                        'L' => 11,
                        'J' => 13,
                        _ => 0
                    };

                    solution += baseFactor * posFactor;
                }
            }

            //Console.WriteLine("-------------");
            //foreach (var item in s)
            //{
            //    Console.WriteLine(string.Join("", item));
            //}
            //Console.WriteLine("-------------");
            //Console.WriteLine();

            //Console.WriteLine($"Contains spec char:{(s.Any(x => x.Any(y => y == '.' || tempCharacters.Contains(y))) ? "yep" : "no!")}");

            // For the test: 1853455
            // 8753073053 too low
            // 8753653269 the correct one
            Console.WriteLine($"It would take {solution} microseconds to print a partially-repaired mainboard with as many traces as you can deduce!");
        }
    }
}
