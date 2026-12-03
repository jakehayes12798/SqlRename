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
