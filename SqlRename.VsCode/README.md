# SQL Rename for VS Code

Rename temporary tables and explicit SQL aliases in the active SQL editor, including unsaved tabs. The command uses the same ScriptDom-based C# engine as the SSMS extension. It preserves comments, strings, whitespace, and formatting, shows a count before applying edits, and makes the edits as one undo step.

## Build and install

Requires the .NET 8 runtime and Node.js. From this directory:

```powershell
npm install
npm test
npm run package
code --install-extension .\sql-rename-0.1.0.vsix
```

Alternatively, use **Extensions → … → Install from VSIX…** in VS Code. Open a `.sql` file, then run **SQL Rename: Rename SQL Identifier** from the Command Palette or the editor context menu. Select an identifier first to prefill the prompt.

The VS Code package is separate from the SSMS VSIX. Its author is **Jake Hayes** and its proposed Marketplace publisher ID is `jakehayes12798`. To publish publicly, register that ID in the [Visual Studio Marketplace publisher management page](https://marketplace.visualstudio.com/manage) first.

## Current behavior

- Temporary-table renames replace references to that exact identifier.
- Alias renames require an explicit `AS alias` declaration and update qualified references such as `alias.Column`.
- Dynamic SQL is treated as text and is not rewritten.
- The extension runs the local .NET engine; it does not send SQL to a service or execute it.

## License

SQL Rename is licensed under the [GNU General Public License version 3 or later](LICENSE). Copyright (C) 2026 Jacob Hayes. The bundled Microsoft ScriptDom library retains its [MIT license](THIRD_PARTY_LICENSES/SqlScriptDOM-MIT.txt).
