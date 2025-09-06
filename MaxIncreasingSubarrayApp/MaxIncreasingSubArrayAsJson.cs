using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

class Program
{
    public static void Main()
    {
        var samples = new List<List<int>>
        {
            new List<int> { 1, 2, 3, 1, 2 },
            new List<int> { 2, 5, 4, 3, 2, 1 },
            new List<int> { 1, 2, 2, 3 },
            new List<int> { 1, 3, 5, 4, 7, 8, 2 },
            new List<int>()
        };

        foreach (var input in samples)
        {
            string result = MaxIncreasingSubarrayAsJson(input);
            Console.WriteLine(result);
        }
    }

    public static string MaxIncreasingSubarrayAsJson(List<int> numbers)
    {
        if (numbers == null || numbers.Count == 0)
            return JsonSerializer.Serialize(new List<int>());

        List<int> current = new List<int>();
        List<int> maxSubarray = new List<int>();
        int maxSum = int.MinValue;

        current.Add(numbers[0]);

        for (int i = 1; i < numbers.Count; i++)
        {
            if (numbers[i] > numbers[i - 1])
            {
                current.Add(numbers[i]);
            }
            else
            {
                int sum = current.Sum();
                if (sum > maxSum)
                {
                    maxSum = sum;
                    maxSubarray = new List<int>(current);
                }
                current = new List<int> { numbers[i] };
            }
        }

        // Son alt dizi kontrolü
        int lastSum = current.Sum();
        if (lastSum > maxSum)
        {
            maxSubarray = new List<int>(current);
        }

        return JsonSerializer.Serialize(maxSubarray);
    }
}
