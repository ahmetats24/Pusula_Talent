using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

class Program
{
    public static void Main()
    {
        var samples = new List<List<string>>
        {
            new List<string> { "aeiou", "bcd", "aaa" },
            new List<string> { "miscellaneous", "queue", "sky", "cooperative" },
            new List<string> { "sequential", "beautifully", "rhythms", "encyclopaedia" },
            new List<string> { "algorithm", "education", "idea", "strength" },
            new List<string>()
        };

        foreach (var input in samples)
        {
            string json = LongestVowelSubsequenceAsJson(input);
            Console.WriteLine(json);
        }
    }

    public static string LongestVowelSubsequenceAsJson(List<string> words)
    {
        if (words == null || words.Count == 0)
        {
            return JsonSerializer.Serialize(new List<object>());
        }

        var results = new List<object>(words.Count);

        foreach (var word in words)
        {
            if (string.IsNullOrEmpty(word))
            {
                results.Add(new { word = word ?? string.Empty, sequence = string.Empty, length = 0 });
                continue;
            }

            int bestStart = -1;
            int bestLen = 0;
            int currentStart = -1;
            int currentLen = 0;

            for (int i = 0; i < word.Length; i++)
            {
                char c = word[i];
                bool isVowel = IsVowel(c);

                if (isVowel)
                {
                    if (currentLen == 0)
                    {
                        currentStart = i;
                    }
                    currentLen++;

                    if (currentLen > bestLen)
                    {
                        bestLen = currentLen;
                        bestStart = currentStart;
                    }
                }
                else
                {
                    currentLen = 0;
                    currentStart = -1;
                }
            }

            string bestSeq = bestLen > 0 && bestStart >= 0 ? word.Substring(bestStart, bestLen) : string.Empty;

            results.Add(new { word = word, sequence = bestSeq, length = bestLen });
        }

        return JsonSerializer.Serialize(results);
    }

    private static bool IsVowel(char c)
    {
        switch (char.ToLowerInvariant(c))
        {
            case 'a':
            case 'e':
            case 'i':
            case 'o':
            case 'u':
                return true;
            default:
                return false;
        }
    }
}


