// Small presentational helpers. All return HTML strings with values escaped.
import { esc, pct } from './format.js';

export function mark(size = 28) {
  // Key tag: punched hole above a check.
  return `<svg viewBox="0 0 32 32" width="${size}" height="${size}" aria-hidden="true" focusable="false"><path class="tagkey" d="M8 3h16a2 2 0 0 1 2 2v22a2 2 0 0 1-2 2H8a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2z"/><circle class="tagcut" cx="16" cy="9" r="2.5"/><path class="tagcheck" d="M10.5 20l4 4 7-8" stroke-width="2.5"/></svg>`;
}
export const lockup = role => `<div class="lockup">${mark()}<span>SuiteFlow${role ? `<span class="role">${esc(role)}</span>` : ''}</span></div>`;

const TONES = {
  ok: ['Locally approved', 'Active', 'Published', 'Resolved', 'Closed', 'Done', 'Enabled'],
  due: ['Awaiting inspection', 'In progress', 'Pending', 'Draft', 'Invitation pending', 'Open', 'Medium'],
  bad: ['Failed', 'Returned', 'Locked', 'Invitation expired', 'Critical', 'Urgent'],
  info: ['Normal']
};
export function tone(status) {
  for (const [t, list] of Object.entries(TONES)) if (list.includes(status)) return t;
  return '';
}
export const tag = s => `<span class="tag ${tone(s)}">${esc(s)}</span>`;
export const plate = s => `<span class="plate">${esc(s)}</span>`;

const SEG = { 'Locally approved': 'seg-ok', 'In progress': 'seg-prog', 'Awaiting inspection': 'seg-wait', Returned: 'seg-bad' };
export const segClass = s => SEG[s] || 'seg-neutral';
export const swClass = s => segClass(s).replace('seg-', 'sw-');

// Single bar made from SVG so no inline styles are needed.
export function bars(items, max = Math.max(1, ...items.map(x => x[1]))) {
  if (!items.length) return '<p class="muted">No records match the current filters.</p>';
  return `<div class="barlist">${items.map(([n, v]) => `<div class="barrow"><span>${esc(n)}</span><svg viewBox="0 0 100 10" preserveAspectRatio="none" role="presentation"><rect class="bar-track" width="100" height="10"/><rect class="bar-fill" width="${(v / max * 100).toFixed(2)}" height="10"/></svg><span class="val">${v}</span></div>`).join('')}</div>`;
}

// Stacked horizontal bar plus a legend that doubles as drill-down buttons.
export function stacked(items, total, nav) {
  let x = 0;
  const label = items.map(([n, v]) => `${n}: ${v}`).join(', ');
  const segs = items.map(([n, v]) => { const w = total ? v / total * 100 : 0; const r = `<rect class="${segClass(n)}" x="${x.toFixed(2)}" width="${w.toFixed(2)}" height="18"/>`; x += w; return r; }).join('');
  const legend = items.map(([n, v]) => `<button data-nav="${nav}" data-status="${esc(n)}"><span class="swatch ${swClass(n)}"></span><span>${esc(n)}</span><span class="num"><b>${v}</b></span><span class="num muted">${pct(v, total)}</span></button>`).join('');
  return `<svg class="stackbar" viewBox="0 0 100 18" preserveAspectRatio="none" role="img" aria-label="${esc(label)}"><rect class="bar-track" width="100" height="18"/>${segs}</svg><div class="legend">${legend}</div>`;
}

export function kpi({ label, value, of, sub, nav, status, extra = '', attention = false }) {
  const l = nav ? `<button class="linklike" data-nav="${nav}" data-status="${esc(status || '')}" ${extra}>${esc(label)}</button>` : esc(label);
  return `<div class="kpi${attention ? ' attn' : ''}"><div class="label">${l}</div><div class="value">${esc(value)}${of !== undefined ? ` <span class="of">of ${esc(of)}</span>` : ''}</div>${sub ? `<div class="sub">${esc(sub)}</div>` : ''}</div>`;
}
