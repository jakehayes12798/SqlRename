# SqlRename

A local, conservative T-SQL identifier renamer. It parses SQL with Microsoft's ScriptDom parser and rewrites identifier token ranges so comments, strings, whitespace, and formatting are preserved.

## Build

```powershell
dotnet restore
dotnet build
```

## Use

```powershell
dotnet run -- .\input.sql .\renamed.sql `
  --rename '#src=#ProductFeed' `
  --rename 'm=Product' `
  --rename 'e=Error'
```

Temporary-table renames replace all references to the exact temporary-table identifier. Alias renames currently require an explicit `AS` declaration and rename the declaration plus qualified references such as `m.ProductId`.

The tool writes a new output file and never executes the SQL.

## Current limitations

- Alias declarations without `AS` are reported as warnings and are not changed.
- Dynamic SQL is intentionally treated as text and is not rewritten.
- Renames are explicit; the tool does not guess names or infer business meaning.
- The current implementation does not yet expose an SSMS command or preview UI.
