# SQL Rename SSMS extension

This project is the SSMS adapter for the `RenameEngine`. It reads the active query editor buffer, so it supports unsaved tabs such as `SQLQuery2.sql*`.

## Prerequisites

- Visual Studio 2022 with the **Visual Studio extension development** workload
- .NET Framework 4.7.2 developer targeting pack
- SSMS 22 installed

## Build

```powershell
dotnet restore .\SqlRename.SsmsExtension\SqlRename.SsmsExtension.csproj
dotnet build .\SqlRename.SsmsExtension\SqlRename.SsmsExtension.csproj
```

The output is a VSIX package. SSMS uses its own extension installation mechanism; do not use `VSIXInstaller.exe` for SSMS. Copy the produced extension package/folder into the SSMS extension location described by Microsoft's SSMS extension-installation documentation, then restart SSMS.

The first version adds a command named **Rename SQL Identifier**. It prompts for the source and target names, previews the number of token changes, and applies the complete edit to the active query editor.
