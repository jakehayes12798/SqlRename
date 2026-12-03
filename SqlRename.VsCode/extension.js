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

'use strict';

const vscode = require('vscode');
const { runEngine } = require('./runner');

function activate(context) {
  context.subscriptions.push(vscode.commands.registerCommand('sqlRename.renameIdentifier', async () => {
    const editor = vscode.window.activeTextEditor;
    if (!editor || editor.document.languageId !== 'sql') {
      await vscode.window.showWarningMessage('Open a SQL editor to rename an identifier.');
      return;
    }

    const document = editor.document;
    const selected = document.getText(editor.selection).trim();
    const source = await vscode.window.showInputBox({
      title: 'Identifier to rename',
      prompt: 'Enter a temporary table name or an explicit SQL alias',
      value: selected || '#src',
      validateInput: value => value.trim() ? undefined : 'Enter an identifier.'
    });
    if (source === undefined) return;

    const target = await vscode.window.showInputBox({
      title: 'New identifier',
      value: source.trim(),
      validateInput: value => value.trim() ? undefined : 'Enter a new identifier.'
    });
    if (target === undefined) return;
    if (source.trim().toLowerCase() === target.trim().toLowerCase()) {
      await vscode.window.showInformationMessage('The new identifier matches the current one.');
      return;
    }

    const version = document.version;
    const sql = document.getText();
    let result;
    try {
      result = await runEngine(context.extensionPath, {
        text: sql,
        source: source.trim(),
        target: target.trim()
      });
    } catch (error) {
      await vscode.window.showErrorMessage(`Hayes Workshop: ${error.message}`);
      return;
    }

    if (result.changes.length === 0) {
      await vscode.window.showInformationMessage(
        result.warnings.join('\n') || 'No safe references were found for that identifier.');
      return;
    }

    const answer = await vscode.window.showInformationMessage(
      `Rename ${result.changes.length} occurrence(s) of ${source.trim()} to ${target.trim()}?` +
        (result.warnings.length ? `\n${result.warnings.join('\n')}` : ''),
      { modal: true },
      'Apply'
    );
    if (answer !== 'Apply') return;
    if (document.version !== version) {
      await vscode.window.showWarningMessage('The SQL changed during the preview. Run Rename SQL Identifier again.');
      return;
    }

    const applied = await editor.edit(edit => {
      for (const change of result.changes) {
        const range = new vscode.Range(
          document.positionAt(change.offset),
          document.positionAt(change.offset + change.length)
        );
        edit.replace(range, change.newText);
      }
    });
    if (!applied) {
      await vscode.window.showErrorMessage('Hayes Workshop could not apply the edits.');
    }
  }));
}

function deactivate() {}

module.exports = { activate, deactivate };
