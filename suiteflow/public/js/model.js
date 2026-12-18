// Application state and record selectors. Views read from here; they never fetch.
import { columnsFor, ACCOUNT_STATUSES, PAGE_FILTERS } from './config.js';
import { unique, compare } from './format.js';
import { accountStatus } from './auth-ui.js';

export const S = { api: null, page: 'Overview', data: {}, f: {}, sort: null, pageNo: 1, trendDays: 7, fetchedAt: null, notice: null };

export const suiteById = id => (S.data.suites || []).find(s => s.id === id);
export const regionOf = r => r.region || suiteById(r.suiteId)?.region;
export const buildingOf = r => r.building || suiteById(r.suiteId)?.building;
export const priorityOf = r => r.priority || suiteById(r.suiteId)?.priority;
export const statusOf = (k, r) => k === 'users' ? accountStatus(r) : r.status;
export const isOverdue = s => s.status !== 'Locally approved' && s.due && new Date(s.due) < new Date();

export function filterPage() { return S.page === 'Overview' ? 'leadership' : S.page; }

export function matches(k, r, f = S.f) {
  if (f.region && regionOf(r) !== f.region) return false;
  if (f.building && buildingOf(r) !== f.building) return false;
  if (f.priority && priorityOf(r) !== f.priority) return false;
  if (f.overdue && k === 'suites' && !isOverdue(r)) return false;
  if (f.status && statusOf(k, r) !== f.status) return false;
  if (f.severity && r.severity !== f.severity) return false;
  if (f.role && r.role !== f.role) return false;
  if (f.actor && r.actor !== f.actor) return false;
  if (f.action && r.action !== f.action) return false;
  if (f.from && r.time && new Date(r.time) < new Date(f.from + 'T00:00:00')) return false;
  if (f.to && r.time && new Date(r.time) > new Date(f.to + 'T23:59:59')) return false;
  if (f.q && !Object.values(r).join(' ').toLowerCase().includes(f.q.trim().toLowerCase())) return false;
  return true;
}

// Filters only apply to the pages that support them, so stale filters never hide records elsewhere.
export function filtered(k) {
  const allowed = new Set(PAGE_FILTERS[S.page === 'Overview' ? 'leadership' : k] || []);
  if (S.page === 'Overview' && S.f.overdue) allowed.add('overdue');
  const f = Object.fromEntries(Object.entries(S.f).filter(([key, v]) => v && allowed.has(key)));
  return (S.data[k] || []).filter(r => matches(k, r, f));
}

export function sorted(k, rows) {
  if (!S.sort || !columnsFor(k, S.api?.mode)?.includes(S.sort.key)) return rows;
  const { key, dir } = S.sort;
  const get = r => key === 'accountStatus' ? accountStatus(r) : r[key];
  return [...rows].sort((a, b) => (dir === 'ascending' ? 1 : -1) * compare(get(a), get(b)));
}

export const regionOptions = () => unique([...(S.data.suites || []).map(x => x.region), ...(S.data.users || []).map(x => x.region)].filter(x => x !== 'All'));

export function optionsFor(key, page) {
  const d = S.data;
  switch (key) {
    case 'region': return regionOptions();
    case 'building': return unique((d.suites || []).map(x => x.building));
    case 'priority': return unique((d.suites || []).map(x => x.priority));
    case 'severity': return unique((d.cases || []).map(x => x.severity));
    case 'role': return unique((d.users || []).map(x => x.role));
    case 'actor': return unique((d.audit || []).map(x => x.actor));
    case 'action': return unique((d.audit || []).map(x => x.action));
    case 'status': return page === 'users' ? ACCOUNT_STATUSES : unique((d[page] || []).map(x => statusOf(page, x)));
    default: return [];
  }
}

// Names for audit targets such as users/ID or templates/ID.
export function targetName(target) {
  const [kind, id] = String(target || '').split('/');
  const rec = (S.data[kind] || []).find(x => x.id === id);
  const noun = { users: 'Staff account', templates: 'Checklist template' }[kind] || kind;
  return rec ? `${noun}: ${rec.name}` : (id ? `${noun}: ${id.slice(0, 8)}` : String(target ?? ''));
}

export function attention() {
  const d = S.data, items = [];
  for (const s of (d.sync || []).filter(x => x.status === 'Failed')) items.push({ type: 'Sync failed', item: `Suite ${suiteById(s.suiteId)?.suite || s.suiteId}`, detail: s.message, status: 'Failed', page: 'sync', id: s.id });
  for (const u of (d.users || []).filter(x => ['Invitation expired', 'Invitation pending'].includes(accountStatus(x)))) items.push({ type: 'Invitation', item: u.name, detail: u.email, status: accountStatus(u), page: 'users', id: u.id });
  for (const t of (d.templates || []).filter(x => x.status === 'Draft')) items.push({ type: 'Template draft', item: t.name, detail: `Version ${t.version}, awaiting publication`, status: 'Draft', page: 'templates', id: t.id });
  const rank = { 'Sync failed': 0, Invitation: 1, 'Template draft': 2 };
  return items.sort((a, b) => rank[a.type] - rank[b.type] || (a.status === 'Invitation expired' ? -1 : 1));
}

export function navCounts() {
  const d = S.data;
  return {
    sync: (d.sync || []).filter(x => x.status === 'Failed').length,
    users: (d.users || []).filter(x => ['Invitation pending', 'Invitation expired'].includes(accountStatus(x))).length
  };
}

export function activeChips() {
  const allowed = new Set(PAGE_FILTERS[filterPage()] || []);
  if (S.page === 'Overview' && S.f.overdue) allowed.add('overdue');
  return Object.entries(S.f).filter(([k, v]) => v && allowed.has(k));
}
