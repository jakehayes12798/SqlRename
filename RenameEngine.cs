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

using Microsoft.SqlServer.TransactSql.ScriptDom;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SqlRename;

public sealed record RenameChange(int Offset, int Length, string OldText, string NewText);

public sealed record RenameResult(
    string Text,
    IReadOnlyList<RenameChange> Changes,
    IReadOnlyList<string> Warnings);

public sealed class RenameEngine
{
    public RenameResult Rename(string sql, IReadOnlyDictionary<string, string> renames)
    {
        if (sql is null) throw new ArgumentNullException(nameof(sql));
        if (renames is null) throw new ArgumentNullException(nameof(renames));

        var parser = new TSql160Parser(initialQuotedIdentifiers: true);
        using var reader = new StringReader(sql);
        var tokens = parser.GetTokenStream(reader, out IList<ParseError> errors);

        if (errors.Count > 0)
        {
            var message = string.Join(Environment.NewLine,
                errors.Select(e => $"{e.Line}:{e.Column} {e.Message}"));
            throw new InvalidOperationException($"The SQL could not be parsed:{Environment.NewLine}{message}");
        }

        var changes = new List<RenameChange>();
        var warnings = new List<string>();

        foreach (var rename in renames)
        {
            if (string.IsNullOrWhiteSpace(rename.Key))
            {
                warnings.Add("An empty source identifier was ignored.");
                continue;
            }

            if (string.IsNullOrWhiteSpace(rename.Value))
            {
                warnings.Add($"Rename for '{rename.Key}' was ignored because the target is empty.");
                continue;
            }

            if (rename.Key.StartsWith("#", StringComparison.Ordinal))
            {
                AddTemporaryTableChanges(tokens, rename.Key, rename.Value, changes);
            }
            else
            {
                AddAliasChanges(tokens, rename.Key, rename.Value, changes, warnings);
            }
        }

        var distinctChanges = changes
            .GroupBy(c => c.Offset)
            .Select(g => g.First())
            .OrderByDescending(c => c.Offset)
            .ToList();

        foreach (var change in distinctChanges)
        {
            sql = sql.Remove(change.Offset, change.Length)
                     .Insert(change.Offset, change.NewText);
        }

        return new RenameResult(sql, distinctChanges.OrderBy(c => c.Offset).ToList(), warnings);
    }

    private static void AddTemporaryTableChanges(
        IList<TSqlParserToken> tokens,
        string source,
        string target,
        ICollection<RenameChange> changes)
    {
        foreach (var token in tokens)
        {
            if (IsIdentifier(token) && IdentifierEquals(token.Text, source))
            {
                changes.Add(new RenameChange(token.Offset, token.Text.Length, token.Text, target));
            }
        }
    }

    private static void AddAliasChanges(
        IList<TSqlParserToken> tokens,
        string source,
        string target,
        ICollection<RenameChange> changes,
        ICollection<string> warnings)
    {
        var significant = tokens.Where(t => !IsTrivia(t)).ToList();
        var declarations = significant
            .Where((token, index) => index > 0 &&
                IsIdentifier(token) && IdentifierEquals(token.Text, source) &&
                significant[index - 1].Text.Equals("AS", StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (declarations.Count == 0)
        {
            warnings.Add($"No explicit 'AS {source}' alias declaration was found. The alias was not renamed.");
            return;
        }

        foreach (var token in significant)
        {
            if (!IsIdentifier(token) || !IdentifierEquals(token.Text, source))
            {
                continue;
            }

            var index = significant.IndexOf(token);
            var isDeclaration = declarations.Contains(token);
            var isQualifier = index + 1 < significant.Count && significant[index + 1].Text == ".";

            if (isDeclaration || isQualifier)
            {
                changes.Add(new RenameChange(token.Offset, token.Text.Length, token.Text, target));
            }
        }
    }

    private static bool IsIdentifier(TSqlParserToken token) =>
        token.TokenType is TSqlTokenType.Identifier or TSqlTokenType.QuotedIdentifier;

    private static bool IsTrivia(TSqlParserToken token) =>
        token.TokenType is TSqlTokenType.WhiteSpace or
            TSqlTokenType.SingleLineComment or
            TSqlTokenType.MultilineComment;

    private static bool IdentifierEquals(string actual, string expected) =>
        actual.Trim('[', ']').Equals(expected.Trim('[', ']'), StringComparison.OrdinalIgnoreCase);
}
