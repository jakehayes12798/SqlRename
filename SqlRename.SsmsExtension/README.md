# Hayes Workshop: SQL Rename for SSMS

This project is the SSMS adapter for the `RenameEngine`. It reads the active query editor buffer, so it supports unsaved tabs such as `SQLQuery2.sql*`.

## Prerequisites

- Visual Studio with the **Visual Studio extension development** workload
- .NET Framework 4.7.2 developer targeting pack
- SSMS 22 installed

## Build

```powershell
dotnet restore .\SqlRename.SsmsExtension\SqlRename.SsmsExtension.csproj
dotnet build .\SqlRename.SsmsExtension\SqlRename.SsmsExtension.csproj
```

The output is `bin\Debug\vs17_14\SqlRename.SsmsExtension.vsix`. Close SSMS, then open the VSIX and select **SQL Server Management Studio 22** in the installer. Restart SSMS after installation. The VSIX manifest targets SSMS 22 specifically, so installing it into Visual Studio is not expected.

Microsoft does not support third-party SSMS extensions, so test installation, removal, and command behavior against the SSMS version you use.

The first version adds a command named **Hayes Workshop: Rename SQL Identifier**. It prompts for the source and target names, previews the number of token changes, and applies the complete edit to the active query editor.

## License

SQL Rename is licensed under the [GNU General Public License version 3 or later](../LICENSE). Copyright (C) 2026 Jacob Hayes. The VSIX includes Microsoft's separate MIT notice for the bundled ScriptDom library.
