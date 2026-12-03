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

const assert = require('node:assert/strict');
const path = require('node:path');
const test = require('node:test');
const { runEngine } = require('../runner');

const extensionPath = path.resolve(__dirname, '..');

test('renames an unsaved SQL buffer and preserves comments and strings', async () => {
  const text = "-- #src stays here\nSELECT * FROM #src WHERE label = '#src';";
  const result = await runEngine(extensionPath, {
    text, source: '#src', target: '#renamed'
  });
  assert.equal(result.text, "-- #src stays here\nSELECT * FROM #renamed WHERE label = '#src';");
  assert.equal(result.changes.length, 1);
  assert.equal(result.changes[0].offset, text.indexOf('#src', text.indexOf('SELECT')));
});

test('returns a parser error for invalid SQL', async () => {
  await assert.rejects(
    runEngine(extensionPath, { text: "SELECT 'unterminated", source: '#a', target: '#b' }),
    /could not be parsed/i
  );
});
