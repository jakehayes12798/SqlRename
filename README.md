# SqlRename

A local, conservative T-SQL identifier renamer. It parses SQL with Microsoft's ScriptDom parser and rewrites identifier token ranges so comments, strings, whitespace, and formatting are preserved.

The repository also contains an [SSMS 22 extension](SqlRename.SsmsExtension/README.md) and a [VS Code extension](SqlRename.VsCode/README.md). Both use the same rename engine.

The extension family uses the [Hayes Workshop name and visual system](BRAND.md).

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

## License

SQL Rename is licensed under the [GNU General Public License version 3 or later](LICENSE). Copyright (C) 2026 Jacob Hayes. The bundled Microsoft ScriptDom library retains its own MIT license; see the third-party notice in the VS Code extension package.

## Current limitations

- Alias declarations without `AS` are reported as warnings and are not changed.
- Dynamic SQL is intentionally treated as text and is not rewritten.
- Renames are explicit; the tool does not guess names or infer business meaning.
