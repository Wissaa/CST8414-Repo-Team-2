// CSV building. Cells that could be read as spreadsheet formulas are prefixed with an apostrophe.
export function csvCell(v) {
  let s = String(v ?? '');
  if (/^[\s]*[=+\-@]/.test(s) || /^[\t\r\n]/.test(s)) s = "'" + s;
  return '"' + s.replaceAll('"', '""') + '"';
}
export const csvLine = cells => cells.map(csvCell).join(',');

// meta: array of [name, value] rows written above the header (generated time, filters).
export function buildCsv(headers, rows, meta = []) {
  const lines = meta.map(([k, v]) => csvLine([k, v]));
  if (meta.length) lines.push('');
  lines.push(csvLine(headers), ...rows.map(csvLine));
  return lines.join('\r\n');
}

export function downloadCsv(filename, csv) {
  const url = URL.createObjectURL(new Blob([csv], { type: 'text/csv;charset=utf-8' }));
  const a = document.createElement('a');
  a.href = url; a.download = filename; a.click();
  setTimeout(() => URL.revokeObjectURL(url), 1000);
}
