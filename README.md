# Advent of Code

My C# solutions to [Advent of Code](https://adventofcode.com/) puzzles. So far they cover 2015, 2023, 2024, 2025 and 2026.

## Layout

| Folder | What it is |
|---|---|
| `AdventOfCode/` | Launcher console app (`AdventOfCode.slnx`) that runs any year's solutions |
| `AdventOfCode20XX/` | One project per year, with one `DayNN.cs` file per puzzle |
| `Inputs/20XX/` | Puzzle inputs. Git ignores this folder (see below) |

Each day is a class named `DayNN` in the `AdventOfCode20XX` namespace. It has `PartOne(string inputPath)` and `PartTwo(string inputPath)` methods. Each year's project can also run on its own.

## Running

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```sh
dotnet run --project AdventOfCode
```

Or open `AdventOfCode/AdventOfCode.slnx` in Visual Studio and start the `AdventOfCode` project.

The launcher asks for the year (`15`, `23`, `24`, ...), the day, the part (1 or 2) and which input file to use. It then prints the result and how long the run took. Type `Q` at any prompt to quit.

## Inputs

The puzzle authors ask that inputs not be shared, so `Inputs/` is not committed. To run a day, download your own input from the puzzle page and save it as:

```
Inputs/<year>/Day<day><suffix>.txt
```

For example, `Inputs/2025/Day1Input.txt` or `Inputs/2025/Day1Test.txt`. The day number has no leading zero, and you can keep several files per day, such as your real input and the example. The build copies `Inputs/` next to the executable. If a day has more than one file, the launcher lets you pick which one to run.
