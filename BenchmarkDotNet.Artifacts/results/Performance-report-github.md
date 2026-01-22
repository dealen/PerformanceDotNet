```

BenchmarkDotNet v0.15.8, Linux Debian GNU/Linux 13 (trixie)
13th Gen Intel Core i7-13700H 0.40GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 9.0.310
  [Host]     : .NET 9.0.12 (9.0.12, 9.0.1225.60609), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 9.0.12 (9.0.12, 9.0.1225.60609), X64 RyuJIT x86-64-v3


```
| Method                | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0   | Gen1   | Allocated | Alloc Ratio |
|---------------------- |----------:|----------:|----------:|----------:|------:|--------:|-------:|-------:|----------:|------------:|
| HighLevel_Split       | 14.383 μs | 0.1455 μs | 0.1289 μs | 14.361 μs |  1.00 |    0.01 | 3.1891 | 0.4272 |   40016 B |        1.00 |
| SumHighLevel          |  8.791 μs | 0.1725 μs | 0.2929 μs |  8.927 μs |  0.61 |    0.02 |      - |      - |         - |        0.00 |
| SumHighLevelBareMetal |  7.765 μs | 0.0266 μs | 0.0236 μs |  7.760 μs |  0.54 |    0.00 |      - |      - |         - |        0.00 |
