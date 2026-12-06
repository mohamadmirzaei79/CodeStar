using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

internal static class Program
{
    private static readonly Regex Word = new Regex(@"[\p{L}\p{M}\p{N}]+");

    public static int Main(string[] args)
    {
        if (args.Length == 0 || Array.IndexOf(args, "--query") >= 0 &&
            (args.Length < 3 || Array.IndexOf(args, "--query") != args.Length - 2))
        {
            Console.Error.WriteLine("Usage: CodeStar <file> [file ...] < search-terms.txt");
            Console.Error.WriteLine("Or:    CodeStar <file> [file ...] --query <word>");
            return 2;
        }
        bool singleQuery = args.Length >= 3 && args[args.Length - 2] == "--query";
        int fileCount = singleQuery ? args.Length - 2 : args.Length;

        var index = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        try
        {
            for (int file = 0; file < fileCount; file++)
            {
                int lineNumber = 0;
                foreach (string line in File.ReadLines(args[file]))
                {
                    lineNumber++;
                    foreach (Match match in Word.Matches(line))
                    {
                        List<string> hits;
                        if (!index.TryGetValue(match.Value, out hits))
                        {
                            hits = new List<string>();
                            index.Add(match.Value, hits);
                        }
                        hits.Add(string.Format("{0}:{1}:{2}", args[file], lineNumber, match.Index + 1));
                    }
                }
            }
        }
        catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
        {
            Console.Error.WriteLine(error.Message);
            return 2;
        }

        if (singleQuery) return Lookup(index, args[args.Length - 1]) ? 0 : 1;
        string query;
        while ((query = Console.ReadLine()) != null) Lookup(index, query);
        return 0;
    }

    private static bool Lookup(Dictionary<string, List<string>> index, string query)
    {
        List<string> hits;
        if (!index.TryGetValue(query.Trim(), out hits)) return false;
        foreach (string hit in hits) Console.WriteLine(hit);
        return true;
    }
}
