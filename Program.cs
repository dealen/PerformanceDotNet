using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

var per = new Performance();
string input = "1,2,3,4,5\n6,7,8,,9,10,1";

// int result = per.SumHighLevel();
// Console.WriteLine($"The sum is: {result}");
// int result2 = per.SumHighLevelBareMetal();
// Console.WriteLine($"The sum is: {result2}");

BenchmarkRunner.Run<Performance>();


[MemoryDiagnoser]
public class Performance
{
    private string _input;

    [GlobalSetup]
    public void Setup()
    {
        var rng = new Random(42);
        _input = string.Join(",", Enumerable.Range(0, 1000).Select(x => rng.Next(0, 9999)));
    }

    [Benchmark(Baseline = true)]
    public int HighLevel_Split()
    {
        var parts = _input.Split(',');
        int sum = 0;
        foreach (var part in parts)
        {
            sum += int.Parse(part);
        }
        return sum;
    }

    [Benchmark]
    public int SumHighLevel()
    {
        ReadOnlySpan<char> span = _input.AsSpan();
        int sum = 0;

        while (!span.IsEmpty)
        {
            // Finding any index of ',' or '\n' in provided string
            // actually any means the closest from start? 
            int numberEnd = span.IndexOfAny(',', '\n');
            if (numberEnd == -1)
            {
                // if no elements were found answer is -1 from method IndexOfAny
                // so we parse remaining value
                if (int.TryParse(span, out int lastNumber))
                {
                    sum += lastNumber;
                }
                break;
            }

            // now that we have location of ',' or '\n' we slice (similar to substring) 
            // and get the string to parse into sum
            if (int.TryParse(span.Slice(0, numberEnd), out int number))
            {
                sum += number;
            }

            // we remove what we already have processed including the ',' or '\n' character
            span = span.Slice(numberEnd + 1);
        }

        return sum;
    }

    [Benchmark]
    public int SumHighLevelBareMetal()
    {
        ReadOnlySpan<char> span = _input.AsSpan();
        int sum = 0;

        while (!span.IsEmpty)
        {
            int number = span.IndexOfAny(',', '\n');
            ReadOnlySpan<char> segment = (number == -1)
            ? span
            : span.Slice(0, number);

            int value = 0;
            int lenght = segment.Length;
            for (int i = 0; i < lenght; i++)
            {
                var element = segment[i];
                if (element >= '0' && element <= '9')
                {
                    value = value * 10 + (element - '0');
                }
            }

            sum += value;

            if (number == -1) break;
            span = span.Slice(number + 1);
        }

        return sum;
    }
}

