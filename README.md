# CodeStar
A small C# positional index. Give it UTF-8 text files and a search term to find each occurrence by file, line and column. The original [learning exercise](https://github.com/mohamadmirzaei79/CodeStar/tree/master) indexed two local documents. This version accepts a corpus on the command line.

With the .NET 8 SDK, try the README as your first document:

```sh
dotnet run -- README.md --query corpus
```

For repeated lookups, run `dotnet run -- first.txt second.txt` and enter one term per line. Terms match entire words case-insensitively. Results use one-based line numbers and UTF-16 column offsets. In single-query mode, exit codes are 0 for matches, 1 for no matches and 2 for a usage or file error.
