using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;

namespace AdventOfCode2015
{
    public class Day16 : IDay
    {
        public void PartOne(string inputPath)
        {
            string[] s = File.ReadAllLines(inputPath);

            string[] props = ["children", "cats", "samoyeds", "pomeranians", "akitas", "vizslas", "goldfish", "trees", "cars", "perfumes"];
            int[] propValues = [3, 7, 2, 3, 0, 0, 5, 3, 2, 1];


            int?[][] aunts = s.Select(x =>
                {
                    string[] splitted = [.. x.Split([':', ',', ' '], StringSplitOptions.RemoveEmptyEntries).Skip(2)];
                    int?[] results = new int?[10];
                    for (int i = 0; i < splitted.Length; i += 2)
                    {
                        int index = props.IndexOf(splitted[i]);
                        results[index] = int.Parse(splitted[i + 1]);
                    }
                    return results;
                })
                .ToArray();

            var solution = 0;
            foreach (var (auntIndex, auntValues) in aunts.Index())
            {
                if (auntValues.Index().Where(x => x.Item != null).All(x => propValues[x.Index] == x.Item))
                {
                    solution = auntIndex + 1;
                    break;
                }
            }

            Console.WriteLine($"The number of the Sue that got you the gift is: {solution}.");
        }

        public void PartTwo(string inputPath)
        {
            string[] s = File.ReadAllLines(inputPath);

            string[] props = ["children", "cats", "samoyeds", "pomeranians", "akitas", "vizslas", "goldfish", "trees", "cars", "perfumes"];
            int[] propValues = [3, 7, 2, 3, 0, 0, 5, 3, 2, 1];


            int?[][] aunts = s.Select(x =>
                {
                    string[] splitted = [.. x.Split([':', ',', ' '], StringSplitOptions.RemoveEmptyEntries).Skip(2)];
                    int?[] results = new int?[10];
                    for (int i = 0; i < splitted.Length; i += 2)
                    {
                        int index = props.IndexOf(splitted[i]);
                        results[index] = int.Parse(splitted[i + 1]);
                    }
                    return results;
                })
                .ToArray();

            var solution = 0;
            foreach (var (auntIndex, auntValues) in aunts.Index())
            {
                if (auntValues.Index().Where(x => x.Item != null).All(x =>
                {
                    if ((new string[] { "cats", "trees" }).Contains(props[x.Index]))
                        return propValues[x.Index] < x.Item;
                    if ((new string[] { "pomeranians", "goldfish" }).Contains(props[x.Index]))
                        return propValues[x.Index] > x.Item;
                    return propValues[x.Index] == x.Item;
                }))
                {
                    solution = auntIndex + 1;
                    break;
                }
            }

            Console.WriteLine($"The number of the Sue that got you the gift is: {solution}.");
        }
    }
}
