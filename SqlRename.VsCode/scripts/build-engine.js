'use strict';

const { execFileSync } = require('node:child_process');
const path = require('node:path');

const root = path.resolve(__dirname, '..', '..');
const project = path.join(root, 'SqlRename.csproj');
const output = path.join(root, 'SqlRename.VsCode', 'engine');

execFileSync('dotnet', ['publish', project, '-c', 'Release', '-o', output], {
  stdio: 'inherit'
});
