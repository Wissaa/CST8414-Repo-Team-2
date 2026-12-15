// Shared formatting helpers: one copy of escaping, labels and date display.
export const esc = v => String(v ?? '\u2014').replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));

const LABELS = {
  id: 'ID', suiteId: 'Suite ID', suite: 'Suite', accountStatus: 'Account status', invitationRequestedAt: 'Invitation requested',
  active: 'Account enabled', owner: 'Assigned to', due: 'Due', grade: 'Grade', priority: 'Priority', created: 'Reported',
  requested: 'Requested', delivered: 'Delivered', blocking: 'Blocks suite release', reinspection: 'Reinspection',
  confirmedReady: 'Confirmed ready', archived: 'Archived', completed: 'Completed', time: 'Time', actor: 'Changed by',
  email: 'Email', name: 'Name', role: 'Role', region: 'Region', city: 'City', building: 'Building', type: 'Job type',
  status: 'Status', severity: 'Severity', category: 'Category', description: 'Description', item: 'Item', items: 'Checklist items',
  version: 'Version', message: 'Message', team: 'Team', action: 'Action', target: 'Record'
};
export const label = key => LABELS[key] || key.replace(/([a-z])([A-Z])/g, '$1 $2').replace(/^./, c => c.toUpperCase());

const ISO = /^\d{4}-\d\d-\d\dT/;
export const display = v => typeof v === 'boolean' ? (v ? 'Yes' : 'No')
  : typeof v === 'string' && ISO.test(v) ? new Date(v).toLocaleString([], { dateStyle: 'medium', timeStyle: 'short' }) : v;

export const pct = (n, d) => d ? Math.round(n / d * 100) + '%' : '0%';
export const unique = list => [...new Set(list.filter(x => x !== undefined && x !== null && x !== ''))].sort((a, b) => String(a).localeCompare(String(b), undefined, { numeric: true }));
export const timeOnly = d => d ? d.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' }) : 'not yet';

export function debounce(fn, ms = 150) {
  let t;
  return (...args) => { clearTimeout(t); t = setTimeout(() => fn(...args), ms); };
}

// Sort helper for mixed strings, numbers and ISO dates.
export function compare(a, b) {
  if (a === b) return 0;
  if (a === undefined || a === null || a === '') return 1;
  if (b === undefined || b === null || b === '') return -1;
  if (typeof a === 'number' && typeof b === 'number') return a - b;
  if (typeof a === 'string' && typeof b === 'string' && ISO.test(a) && ISO.test(b)) return new Date(a) - new Date(b);
  return String(a).localeCompare(String(b), undefined, { numeric: true, sensitivity: 'base' });
}
