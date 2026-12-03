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
