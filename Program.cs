// SQL Rename is a T-SQL identifier renamer for SSMS and VS Code.
// Copyright (C) 2026 Jacob Hayes.
//
// This program is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
//
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
//
// You should have received a copy of the GNU General Public License
// along with this program.  If not, see <https://www.gnu.org/licenses/>.

using System.Text.Json;
using System.Text;
using SqlRename;

if (args.Length == 1 && args[0] == "--stdio")
{
    try
    {
        Console.InputEncoding = new UTF8Encoding(false);
        Console.OutputEncoding = new UTF8Encoding(false);
        var request = JsonSerializer.Deserialize<StdioRequest>(
            await Console.In.ReadToEndAsync(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidOperationException("No rename request was provided.");
        var result = new RenameEngine().Rename(
            request.Text ?? throw new InvalidOperationException("SQL text is required."),
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                [request.Source ?? throw new InvalidOperationException("Source identifier is required.")] =
                    request.Target ?? throw new InvalidOperationException("Target identifier is required.")
            });
        Console.Write(JsonSerializer.Serialize(result, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        }));
        return 0;
    }
    catch (Exception ex) when (ex is InvalidOperationException or JsonException or ArgumentException)
    {
        Console.Error.WriteLine(ex.Message);
        return 1;
    }
}

if (args.Length < 2)
{
    Console.Error.WriteLine("Usage: SqlRename <input.sql> <output.sql> [--rename old=new ...]");
    return 2;
}

var inputPath = args[0];
var outputPath = args[1];
var renames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

for (var i = 2; i < args.Length; i++)
{
    if (!args[i].Equals("--rename", StringComparison.OrdinalIgnoreCase) || i + 1 >= args.Length)
    {
        Console.Error.WriteLine("Expected: --rename old=new");
        return 2;
    }

    var pair = args[++i];
    var separator = pair.IndexOf('=');
    if (separator <= 0 || separator == pair.Length - 1)
    {
        Console.Error.WriteLine($"Invalid rename: {pair}");
        return 2;
    }

    renames[pair[..separator]] = pair[(separator + 1)..];
}

try
{
    var sql = await File.ReadAllTextAsync(inputPath);
    var result = new RenameEngine().Rename(sql, renames);
    await File.WriteAllTextAsync(outputPath, result.Text);

    Console.WriteLine($"Wrote {result.Changes.Count} rename(s) to {outputPath}");
    foreach (var change in result.Changes)
    {
        Console.WriteLine($"  {change.OldText} -> {change.NewText} at offset {change.Offset}");
    }

    foreach (var warning in result.Warnings)
    {
        Console.Error.WriteLine($"Warning: {warning}");
    }

    return 0;
}
catch (Exception ex) when (ex is IOException or InvalidOperationException or JsonException)
{
    Console.Error.WriteLine(ex.Message);
    return 1;
}

internal sealed record StdioRequest(string? Text, string? Source, string? Target);
