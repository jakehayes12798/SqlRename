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

const { spawn } = require('node:child_process');
const path = require('node:path');

function runEngine(extensionPath, request) {
  return new Promise((resolve, reject) => {
    const dll = path.join(extensionPath, 'engine', 'SqlRename.dll');
    const child = spawn('dotnet', [dll, '--stdio'], { windowsHide: true });
    let stdout = '';
    let stderr = '';
    child.stdout.setEncoding('utf8');
    child.stderr.setEncoding('utf8');
    child.stdout.on('data', chunk => { stdout += chunk; });
    child.stderr.on('data', chunk => { stderr += chunk; });
    child.on('error', error => reject(new Error(`Could not start .NET 8: ${error.message}`)));
    child.on('close', code => {
      if (code !== 0) {
        reject(new Error(stderr.trim() || `Rename engine exited with code ${code}.`));
        return;
      }
      try {
        const result = JSON.parse(stdout);
        if (!Array.isArray(result.changes) || !Array.isArray(result.warnings)) {
          throw new Error('Rename engine returned an invalid response.');
        }
        resolve(result);
      } catch (error) {
        reject(error);
      }
    });
    child.stdin.on('error', error => reject(error));
    child.stdin.end(JSON.stringify(request));
  });
}

module.exports = { runEngine };
