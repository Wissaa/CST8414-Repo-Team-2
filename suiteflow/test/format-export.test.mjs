import test from 'node:test';
import assert from 'node:assert/strict';
import { esc, label, compare, pct } from '../public/js/format.js';
import { csvCell, buildCsv } from '../public/js/export.js';
import { dailyFindings, periodComparison } from '../public/js/analytics.js';

test('esc escapes HTML and shows a dash for missing values', () => {
  assert.equal(esc('<b>"x"&\'</b>'), '&lt;b&gt;&quot;x&quot;&amp;&#39;&lt;/b&gt;');
  assert.equal(esc(null), '\u2014');
});
test('label humanises field names', () => {
  assert.equal(label('suiteId'), 'Suite ID');
  assert.equal(label('someNewField'), 'Some New Field');
});
test('compare sorts numbers, dates and text; blanks go last', () => {
  assert.ok(compare(2, 10) < 0);
  assert.ok(compare('2026-01-02T00:00:00Z', '2026-01-10T00:00:00Z') < 0);
  assert.ok(compare('S2', 'S10') < 0);
  assert.ok(compare('', 'a') > 0);
});
test('pct handles zero denominators', () => { assert.equal(pct(1, 0), '0%'); assert.equal(pct(1, 4), '25%'); });
test('csvCell quotes and neutralises spreadsheet formulas', () => {
  assert.equal(csvCell('a"b'), '"a""b"');
  assert.equal(csvCell('=SUM(A1)'), '"\'=SUM(A1)"');
  assert.equal(csvCell('+1'), '"\'+1"');
});
test('buildCsv writes metadata, a blank line, headers and rows', () => {
  const csv = buildCsv(['A', 'B'], [[1, 'x']], [['Filters', 'None']]);
  assert.equal(csv, '"Filters","None"\r\n\r\n"A","B"\r\n"1","x"');
});
test('dailyFindings buckets by UTC day and period comparison splits halves', () => {
  const now = new Date('2026-12-10T12:00:00Z');
  const rows = [{ created: '2026-12-10T01:00:00Z' }, { created: '2026-12-09T23:00:00Z' }, { created: '2026-12-03T10:00:00Z' }, { created: 'bad' }, {}];
  const week = dailyFindings(rows, 7, now);
  assert.equal(week.length, 7);
  assert.equal(week[6].count, 1);
  const cmp = periodComparison(rows, 7, now);
  assert.equal(cmp.currentTotal, 2);
  assert.equal(cmp.priorTotal, 1);
});
