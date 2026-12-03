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

using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualStudio;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using Microsoft.VisualStudio.TextManager.Interop;

namespace SqlRename.SsmsExtension;

internal sealed class RenameCommand
{
    private static readonly Guid CommandSet = new("F3FA7E64-4A32-42A4-A3B7-0D6F1B3CF9F8");
    private const int CommandId = 0x0100;

    private readonly AsyncPackage package;

    private RenameCommand(AsyncPackage package, OleMenuCommandService commandService)
    {
        this.package = package;
        var commandId = new CommandID(CommandSet, CommandId);
        commandService.AddCommand(new OleMenuCommand(Execute, commandId));
    }

    public static async Task InitializeAsync(AsyncPackage package)
    {
        var commandService = await package.GetServiceAsync(typeof(IMenuCommandService))
            as OleMenuCommandService;

        if (commandService is not null)
        {
            _ = new RenameCommand(package, commandService);
        }
    }

    private void Execute(object sender, EventArgs e)
    {
        ThreadHelper.ThrowIfNotOnUIThread();

        var textManager = (IVsTextManager)Package.GetGlobalService(typeof(SVsTextManager));
        ErrorHandler.ThrowOnFailure(textManager.GetActiveView(1, null, out IVsTextView? view));
        if (view is null)
        {
            ShowError("No active query editor was found.");
            return;
        }

        ErrorHandler.ThrowOnFailure(view.GetBuffer(out IVsTextLines? buffer));
        if (buffer is null)
        {
            ShowError("The active document does not expose a text buffer.");
            return;
        }

        ErrorHandler.ThrowOnFailure(buffer.GetLastLineIndex(out var lastLine, out var lastIndex));
        ErrorHandler.ThrowOnFailure(buffer.GetLineText(0, 0, lastLine, lastIndex, out var sql));

        var source = Prompt("Identifier to rename", "#src");
        if (source is null) return;

        var target = Prompt("New identifier", source);
        if (target is null) return;

        RenameResult result;
        try
        {
            result = new RenameEngine().Rename(
                sql,
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    [source] = target
                });
        }
        catch (InvalidOperationException exception)
        {
            ShowError(exception.Message);
            return;
        }

        if (result.Changes.Count == 0)
        {
            ShowError("No safe references were found for that identifier.");
            return;
        }

        var preview = $"Apply {result.Changes.Count} rename(s)?\n\n" +
            string.Join(Environment.NewLine, result.Changes);
        if (MessageBox.Show(preview, "Hayes Workshop: SQL Rename", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        var textHandle = Marshal.StringToHGlobalUni(result.Text);
        try
        {
            ErrorHandler.ThrowOnFailure(buffer.ReplaceLines(
                0, 0, lastLine, lastIndex, textHandle, result.Text.Length, new TextSpan[1]));
        }
        finally
        {
            Marshal.FreeHGlobal(textHandle);
        }
    }

    private static string? Prompt(string title, string initialValue)
    {
        using var dialog = new Form
        {
            Text = title,
            Width = 420,
            Height = 140,
            StartPosition = FormStartPosition.CenterScreen,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MinimizeBox = false,
            MaximizeBox = false
        };

        var textBox = new TextBox { Left = 12, Top = 12, Width = 380, Text = initialValue };
        var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Left = 236, Top = 48, Width = 75 };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Left = 317, Top = 48, Width = 75 };
        dialog.Controls.AddRange(new Control[] { textBox, ok, cancel });
        dialog.AcceptButton = ok;
        dialog.CancelButton = cancel;

        return dialog.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(textBox.Text)
            ? textBox.Text.Trim()
            : null;
    }

    private static void ShowError(string message) =>
        MessageBox.Show(message, "Hayes Workshop: SQL Rename", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
