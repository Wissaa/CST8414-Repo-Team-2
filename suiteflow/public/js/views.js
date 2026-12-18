// Page content: overviews, filter bar, results table. Pure HTML builders reading from model.js.
import { S, filtered, sorted, optionsFor, activeChips, attention, navCounts, suiteById, targetName, isOverdue, statusOf } from './model.js';
import { NAMES, columnsFor, NUMERIC, TAGGED, PAGE_FILTERS, FILTER_LABELS, PAGE_SIZE } from './config.js';
import { esc, label, display, pct, unique } from './format.js';
import { accountStatus } from './auth-ui.js';
import { tag, plate, bars, stacked, kpi } from './ui.js';
import { trendChart } from './analytics.js';

const counts = (rows, key) => Object.entries(rows.reduce((a, r) => (a[r[key]] = (a[r[key]] || 0) + 1, a), {})).sort((a, b) => b[1] - a[1]);
const isAdmin = () => S.api.user.role === 'Administrator';

/* ---------- Filter bar and chips ---------- */
export function filterBar(page) {
  const keys = PAGE_FILTERS[page === 'Overview' ? 'leadership' : page] || [];
  if (!keys.length) return '';
  const field = key => {
    if (key === 'q') return `<label class="search">Search<input id="f-q" type="search" value="${esc(S.f.q || '')}" placeholder="Name, suite, status, any text" autocomplete="off"></label>`;
    if (key === 'from' || key === 'to') return `<label class="date">${FILTER_LABELS[key]}<input id="f-${key}" type="date" value="${esc(S.f[key] || '')}"></label>`;
    const opts = optionsFor(key, page);
    return `<label>${S.api.mode === 'live' && key === 'building' ? 'Address' : FILTER_LABELS[key]}<select id="f-${key}"><option value="">All</option>${opts.map(o => `<option value="${esc(o)}" ${S.f[key] === o ? 'selected' : ''}>${esc(o)}</option>`).join('')}</select></label>`;
  };
  return `<form class="filters" id="filters" role="search" aria-label="Filter ${esc(NAMES[page])}">${keys.map(field).join('')}${keys.length > 1 ? `<button type="button" class="filter-toggle" id="filter-toggle" aria-expanded="false" aria-controls="filters">More filters</button>` : ''}</form>`;
}

export function chips() {
  const list = activeChips();
  if (!list.length) return '';
  return `<div class="chips" aria-label="Active filters">${list.map(([k, v]) => `<span class="chip">${esc(FILTER_LABELS[k])}${k === 'overdue' ? '' : ': ' + esc(v)}<button type="button" data-clear="${k}" aria-label="Remove filter ${esc(FILTER_LABELS[k])}">\u00d7</button></span>`).join('')}<button type="button" class="linklike" data-clear="all">Clear all filters</button></div>`;
}

/* ---------- Table ---------- */
function cell(k, c, r) {
  const v = c === 'accountStatus' ? accountStatus(r) : r[c];
  if (TAGGED.has(c)) return tag(v);
  if (c === 'suite') return plate(v);
  if (c === 'suiteId') return plate(suiteById(v)?.suite ? suiteById(v).suite : v);
  if (c === 'target') return esc(targetName(v));
  if (c === 'detail' && !v) return '<span class="muted">\u2014</span>';
  if (c === 'due') return `<span ${isOverdue(r) ? 'class="danger"' : ''}>${esc(display(v))}${isOverdue(r) ? ' (overdue)' : ''}</span>`;
  if (c === 'grade') return v === null || v === undefined ? '<span class="muted">Not graded</span>' : esc(v);
  return esc(display(v));
}

export function results(k) {
  const all = sorted(k, filtered(k));
  const pages = Math.max(1, Math.ceil(all.length / PAGE_SIZE));
  if (S.pageNo > pages) S.pageNo = pages;
  const rows = all.slice((S.pageNo - 1) * PAGE_SIZE, S.pageNo * PAGE_SIZE);
  const cols = columnsFor(k, S.api.mode);
  const admin = isAdmin() && ['users', 'templates'].includes(k);
  const first = cols[0];
  const head = cols.map(c => {
    const dir = S.sort?.key === c ? S.sort.dir : 'none';
    return `<th scope="col" class="${NUMERIC.has(c) ? 'right' : ''}" aria-sort="${dir}"><button type="button" data-sort="${c}">${esc(label(c))}</button></th>`;
  }).join('') + (admin ? '<th scope="col">Actions</th>' : '');
  const body = rows.map(r => {
    const open = ['Invitation pending', 'Invitation expired'].includes(accountStatus(r));
    const link = `<button type="button" class="linklike" data-detail="${esc(r.id)}" aria-label="Open details for ${esc(r[first] ?? r.id)}">${first === 'suite' ? plate(r[first]) : first === 'suiteId' ? plate(suiteById(r.suiteId)?.suite || r.suiteId) : esc(display(r[first]))}</button>`;
    return `<tr>${cols.map((c, i) => `<td class="${NUMERIC.has(c) ? 'right' : ''}">${i === 0 ? link : cell(k, c, r)}</td>`).join('')}${admin ? `<td><div class="rowactions"><button type="button" data-edit="${esc(r.id)}" aria-label="Edit ${esc(r.name)}">Edit</button>${k === 'users' && open ? `<button type="button" data-resend="${esc(r.id)}" aria-label="Resend invitation to ${esc(r.name)}">Resend invitation</button>` : ''}</div></td>` : ''}</tr>`;
  }).join('');
  const total = (S.data[k] || []).length;
  const empty = rows.length ? '' : `<div class="empty">${total ? 'No records match these filters. Remove a filter to see more.' : 'No records yet.'}</div>`;
  return `<section class="panel" aria-label="${esc(NAMES[k])} results"><div class="pager"><span class="num"><strong>${all.length}</strong> of ${total} records${S.sort ? `, sorted by ${esc(label(S.sort.key).toLowerCase())}` : ''}</span><span class="actions">${admin ? `<button id="add" class="primary" type="button">${k === 'users' ? 'Invite staff member' : 'New template'}</button>` : ''}<button id="export" type="button">Export CSV</button></span></div>
  <div class="tablewrap" tabindex="0" role="region" aria-label="${esc(NAMES[k])} table"><table><caption class="sr-only">${esc(NAMES[k])}, ${all.length} records. Column headers are buttons that sort the table.</caption><thead><tr>${head}</tr></thead><tbody>${body}</tbody></table></div>${empty}
  ${pages > 1 ? `<div class="pager"><span class="num">Page ${S.pageNo} of ${pages}</span><span class="actions"><button type="button" data-page="${S.pageNo - 1}" ${S.pageNo <= 1 ? 'disabled' : ''}>Previous</button><button type="button" data-page="${S.pageNo + 1}" ${S.pageNo >= pages ? 'disabled' : ''}>Next</button></span></div>` : ''}</section>`;
}

/* ---------- Administrator overview ---------- */
export function adminOverview() {
  const d = S.data, users = d.users || [], templates = d.templates || [];
  const queue = attention();
  const regions = unique(users.map(u => u.region));
  const roles = unique(users.map(u => u.role));
  const pending = users.filter(u => ['Invitation pending', 'Invitation expired'].includes(accountStatus(u))).length;
  const failed = (d.sync || []).filter(x => x.status === 'Failed').length;
  const drafts = templates.filter(t => t.status === 'Draft').length;
  const kpis = `<div class="kpis">${kpi({ label: 'Staff accounts', value: users.length, sub: `${users.filter(u => accountStatus(u) === 'Active').length} active`, nav: 'users' })}${kpi({ label: 'Invitations waiting', value: pending, sub: pending ? 'Pending or expired' : 'None waiting', nav: 'users', status: pending ? 'Invitation pending' : '', attention: pending > 0 })}${kpi({ label: 'Template drafts', value: drafts, sub: `${templates.length} templates in total`, nav: 'templates', status: drafts ? 'Draft' : '' })}${kpi({ label: 'Failed syncs', value: failed, sub: `${(d.sync || []).filter(x => x.status === 'Pending').length} pending`, nav: 'sync', status: failed ? 'Failed' : '', attention: failed > 0 })}</div>`;
  const queueRows = queue.map(q => `<tr><td>${esc(q.type)}</td><td>${esc(q.item)}</td><td>${esc(q.detail)}</td><td>${tag(q.status)}</td><td><button type="button" data-open-page="${q.page}" data-detail="${esc(q.id)}" aria-label="Open ${esc(q.type)}: ${esc(q.item)}">Open</button></td></tr>`).join('');
  const queuePanel = `<section class="panel" aria-labelledby="q-h"><header><h2 id="q-h">Needs attention</h2><p class="num">${queue.length} ${queue.length === 1 ? 'item' : 'items'}</p></header>${queue.length ? `<div class="tablewrap"><table><caption class="sr-only">Items that need an administrator</caption><thead><tr><th scope="col">Type</th><th scope="col">Item</th><th scope="col">Detail</th><th scope="col">Status</th><th scope="col">Action</th></tr></thead><tbody>${queueRows}</tbody></table></div>` : '<div class="empty">Nothing needs attention. Failed syncs, waiting invitations and template drafts will appear here.</div>'}</section>`;
  const matrix = `<section class="panel" aria-labelledby="m-h"><header><h2 id="m-h">Staff by role and region</h2><button type="button" data-nav="users">Manage accounts</button></header><div class="tablewrap"><table><caption class="sr-only">Number of staff accounts by role and region</caption><thead><tr><th scope="col">Role</th>${regions.map(r => `<th scope="col" class="right">${esc(r === 'All' ? 'All regions' : r)}</th>`).join('')}<th scope="col" class="right">Total</th></tr></thead><tbody>${roles.map(role => `<tr><th scope="row">${esc(role)}</th>${regions.map(r => `<td class="right">${users.filter(u => u.role === role && u.region === r).length || '\u2014'}</td>`).join('')}<td class="right"><strong>${users.filter(u => u.role === role).length}</strong></td></tr>`).join('')}</tbody></table></div></section>`;
  const audit = (d.audit || []).slice(0, 8);
  const auditPanel = `<section class="panel" aria-labelledby="a-h"><header><h2 id="a-h">Recent changes</h2><button type="button" data-nav="audit">Open audit history</button></header>${audit.length ? `<div class="tablewrap"><table><caption class="sr-only">Eight most recent account and template changes</caption><thead><tr><th scope="col">Time</th><th scope="col">Changed by</th><th scope="col">Action</th><th scope="col">Record</th></tr></thead><tbody>${audit.map(r => `<tr><td>${esc(display(r.time))}</td><td>${esc(r.actor)}</td><td>${esc(r.action)}</td><td>${esc(targetName(r.target))}</td></tr>`).join('')}</tbody></table></div>` : '<div class="empty">No account or template changes recorded yet.</div>'}</section>`;
  const cloudCounts = S.api.mode === 'live' ? '<div class="kpis">' + [
    ['Suites', 'suites'], ['Findings', 'cases'], ['Inventory rows', 'inventory'], ['Tasks', 'tasks']
  ].map(([label, key]) => kpi({ label, value: d[key]?.length ?? 'N/A', nav: key === 'tasks' ? undefined : key, sub: 'Azure MySQL' })).join('') + '</div>' : '';
  return `${cloudCounts}${kpis}${queuePanel}<div class="grid2">${auditPanel}${matrix}</div>`;
}

/* ---------- Leadership overview ---------- */
const shortage = x => {
  const expected = x.expected ?? x.requested, counted = x.counted ?? x.delivered;
  return expected == null || counted == null ? 0 : Math.max(0, expected - counted);
};
export function leadershipKpis() {
  const s = filtered('suites'), c = filtered('cases'), inv = filtered('inventory'), sy = filtered('sync');
  const openCases = c.filter(x => !['Resolved', 'Closed'].includes(x.status));
  const approved = s.filter(x => x.status === 'Locally approved').length;
  const awaiting = s.filter(x => x.status === 'Awaiting inspection').length;
  const overdue = s.filter(isOverdue);
  const units = inv.reduce((a, x) => a + shortage(x), 0);
  const itemsShort = new Set(inv.filter(x => shortage(x) > 0).map(x => x.item)).size;
  const failed = sy.filter(x => x.status === 'Failed').length;
  return { s, c, inv, sy, openCases, approved, awaiting, overdue, units, itemsShort, failed, blocking: openCases.filter(x => x.blocking).length, urgentOverdue: overdue.filter(x => x.priority === 'Urgent').length };
}

export function leadershipOverview() {
  const k = leadershipKpis(), cloud = S.api.mode === "live";
  const kpis = `<div class="kpis">
    ${kpi({ label: 'Locally approved', value: k.approved, of: k.s.length, sub: `${pct(k.approved, k.s.length)} of suite jobs`, nav: 'suites', status: 'Locally approved' })}
    ${kpi({ label: 'Awaiting inspection', value: k.awaiting, of: k.s.length, sub: `${pct(k.awaiting, k.s.length)} of suite jobs`, nav: 'suites', status: 'Awaiting inspection' })}
    ${kpi({ label: 'Overdue suite jobs', value: cloud ? 'N/A' : k.overdue.length, of: cloud ? undefined : k.s.length, sub: cloud ? 'No due date recorded' : `${k.urgentOverdue} urgent`, nav: cloud ? undefined : 'suites', extra: 'data-overdue="1"', attention: !cloud && k.overdue.length > 0 })}
    ${kpi({ label: 'Open findings', value: k.openCases.length, of: k.c.length, sub: cloud ? 'Blocking flag unavailable' : `${k.blocking} block suite release`, nav: 'cases', status: 'Open', attention: k.blocking > 0 })}
    ${kpi({ label: cloud ? 'Inventory shortage' : 'Units to deliver', value: k.units, sub: `Across ${k.itemsShort} ${k.itemsShort === 1 ? 'item' : 'items'}${cloud && k.inv.some(x => x.expected == null || x.counted == null) ? ' (incomplete counts)' : ''}`, nav: 'inventory' })}
    ${kpi({ label: cloud ? 'Local failed syncs' : 'Failed syncs', value: k.failed, sub: `${k.sy.filter(x => x.status === 'Pending').length} pending`, nav: 'sync', status: k.failed ? 'Failed' : '', attention: k.failed > 0 })}
  </div>`;
  const stages = counts(k.s, 'status');
  const stagePanel = `<section class="panel" aria-labelledby="w-h"><header><h2 id="w-h">Suite jobs by stage</h2><p class="num">${k.s.length} jobs</p></header>${k.s.length ? stacked(stages, k.s.length, 'suites') : '<div class="empty">No suite jobs match the filters.</div>'}</section>`;
  // Region and building breakdown from the same filtered records.
  const groups = {};
  for (const x of k.s) { const key = `${x.region}|${x.building}`; (groups[key] ||= { region: x.region, building: x.building, jobs: 0, overdue: 0, urgent: 0, open: 0 }); const g = groups[key]; g.jobs++; if (isOverdue(x)) g.overdue++; if (x.priority === 'Urgent') g.urgent++; if (x.status !== 'Locally approved') g.open++; }
  const gr = Object.values(groups).sort((a, b) => b.overdue - a.overdue || b.open - a.open);
  const regionPanel = `<section class="panel" aria-labelledby="r-h"><header><h2 id="r-h">${cloud ? 'Work by address' : 'Work by region and building'}</h2><p>${cloud ? 'Cloud schema does not store region or due date' : 'Sorted by overdue jobs'}</p></header>${gr.length ? `<div class="tablewrap"><table><caption class="sr-only">Suite jobs, overdue jobs, urgent jobs and unapproved jobs by region and building</caption><thead><tr><th scope="col">Region</th><th scope="col">${cloud ? "Address" : "Building"}</th><th scope="col" class="right">Jobs</th><th scope="col" class="right">Not yet approved</th><th scope="col" class="right">Overdue</th><th scope="col" class="right">Urgent</th></tr></thead><tbody>${gr.map(g => `<tr><td>${esc(g.region)}</td><td>${esc(g.building)}</td><td class="right">${g.jobs}</td><td class="right">${g.open}</td><td class="right ${g.overdue ? 'danger' : ''}"><strong>${cloud ? "—" : g.overdue}</strong></td><td class="right">${g.urgent}</td></tr>`).join('')}</tbody></table></div>` : '<div class="empty">No suite jobs match the filters.</div>'}</section>`;
  const cats = unique(k.openCases.map(x => x.category)), sevs = cloud ? unique(k.openCases.map(x => x.severity)) : ['Critical', 'Medium', 'Low'];
  const findPanel = `<section class="panel" aria-labelledby="f-h"><header><h2 id="f-h">Open findings by category and severity</h2><button type="button" data-nav="cases" data-status="Open">View open findings</button></header>${k.openCases.length ? `<div class="tablewrap"><table><caption class="sr-only">Open findings by category and severity</caption><thead><tr><th scope="col">Category</th>${sevs.map(v => `<th scope="col" class="right">${esc(v)}</th>`).join('')}<th scope="col" class="right">Block release</th><th scope="col" class="right">Total</th></tr></thead><tbody>${cats.map(cat => { const rows = k.openCases.filter(x => x.category === cat); return rows.length ? `<tr><th scope="row">${esc(cat)}</th>${sevs.map(v => `<td class="right">${rows.filter(x => x.severity === v).length || '\u2014'}</td>`).join('')}<td class="right">${cloud ? '—' : rows.filter(x => x.blocking).length || '\u2014'}</td><td class="right"><strong>${rows.length}</strong></td></tr>` : ''; }).join('')}</tbody></table></div>` : '<div class="empty">No open findings match the filters.</div>'}</section>`;
  const invItems = Object.entries(k.inv.reduce((a, x) => (a[x.item] = (a[x.item] || 0) + shortage(x), a), {})).sort((a, b) => b[1] - a[1]);
  const owners = counts(k.s, 'owner');
  return `${kpis}<div class="grid2">${stagePanel}${regionPanel}</div>${trendChart(k.c, S.trendDays)}<div class="grid2">${findPanel}<section class="panel" aria-labelledby="i-h"><header><h2 id="i-h">${cloud ? 'Inventory shortage' : 'Units still to deliver'}</h2><button type="button" data-nav="inventory">View inventory</button></header>${bars(invItems)}</section></div>
  <section class="panel" aria-labelledby="o-h"><header><h2 id="o-h">Suite jobs by assignee</h2><p class="muted">Each job counts once</p></header>${bars(owners)}</section>`;
}

export const definitionsHtml = () => `<div class="stack"><h2 id="dlg-title">Definitions and data gaps</h2>
  <p><strong>Locally approved</strong> is a status recorded in this system. It is not enterprise-confirmed readiness.</p>
  <p><strong>Overdue</strong> means the due date has passed and the job is not locally approved.</p>
  <p><strong>Open findings</strong> are findings that are not Resolved or Closed. <strong>Block suite release</strong> counts open findings flagged as blocking.</p>
  <p>${S.api.mode === 'live' ? '<strong>Inventory shortage</strong> is expected minus counted, never below zero, where both values are recorded. Scheduled date is not treated as a due date; region and blocking flags are unavailable.' : '<strong>Units to deliver</strong> is requested minus delivered, never below zero, per replenishment record.'}</p>
  <p><strong>Findings per day</strong> counts retained records by UTC creation date. It is not a complete historical audit.</p>
  <p class="notice warn">Archived inspections, verified grades across compatible versions, reinspection rates and on-time completion need validated backend records. Missing values are not zero.</p>
  <p class="muted">Data freshness: ${esc(S.fetchedAt?.toLocaleString() || 'Unavailable')} (when this browser last fetched records, not the enterprise sync time).</p>
  <div class="actions"><button type="button" id="close" class="primary">Close</button></div></div>`;
