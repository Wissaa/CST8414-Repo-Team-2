// Boot, sign-in, navigation and event wiring.
import { Api } from './api.js';
import { S, filtered, sorted, targetName, navCounts, suiteById } from './model.js';
import { NAMES, columnsFor, NAV, allowedPages, PAGE_FILTERS, FILTER_LABELS } from './config.js';
import { esc, label, timeOnly } from './format.js';
import { lockup } from './ui.js';
import { accountStatus, credentialScreen } from './auth-ui.js';
import { filterBar, chips, results, adminOverview, leadershipOverview, leadershipKpis } from './views.js';
import { detail, edit, definitions, resend } from './drawers.js';
import { buildCsv, downloadCsv } from './export.js';

const app = document.querySelector('#app');
const $ = s => document.querySelector(s);

const isAdmin = () => S.api.user.role === 'Administrator';

const filterKey = () =>
  S.page === 'Overview' ? 'leadership' : S.page;

/* ---------- Sign in ---------- */

function login() {
  document.title = 'Sign in | SuiteFlow';

  app.innerHTML = `
    <div class="auth-screen">
      <main class="auth-card" id="main">

        ${lockup('Operations')}

        <div>
          <h1 id="auth-title" tabindex="-1">Sign in</h1>
          <p class="muted">
            For administrators and leadership.
            Field staff use the field application.
          </p>
        </div>

        <form id="login" novalidate>

          <label>
            Connection
            <select name="mode">
              <option value="live">Backend API</option>
              <option value="demo">
                Demonstration with synthetic data
              </option>
            </select>
          </label>

          <label>
            API base URL
            <input
              name="base"
              type="url"
              value="http://localhost:5209"
              placeholder="http://localhost:5209">
          </label>

          <label>
            Email
            <input
              name="email"
              type="email"
              required
              autocomplete="username"
              value="admin@demo.com">
          </label>

          <label>
            Password
            <input
              name="password"
              type="password"
              required
              autocomplete="current-password"
              value="1234">
          </label>

          <button class="primary">Sign in</button>

          <button type="button" id="forgot">
            Forgot your password?
          </button>

          <p id="error" role="alert" class="danger"></p>

        </form>
      </main>
    </div>`;

  const f = $('#login');

  f.base.disabled = f.mode.value === 'demo';
  f.base.required = !f.base.disabled;

  $('#auth-title').focus();

  $('#forgot').onclick = () =>
    credentialScreen(app, 'forgot', login, {
      mode: f.mode.value,
      base: f.base.value,
      email: f.email.value
    });

  f.mode.onchange = () => {
    f.base.disabled = f.mode.value === 'demo';
    f.base.required = !f.base.disabled;

    if (!f.base.disabled) {
      f.email.value = '';
      f.password.value = '';
      f.base.focus();
    }
  };

  f.onsubmit = async e => {
    e.preventDefault();

    const err = $('#error');
    err.textContent = '';

    try {
      if (
        f.mode.value === 'live' &&
        !/^https?:\/\//.test(f.base.value)
      ) {
        throw Error('Enter a valid API base URL.');
      }

      const api = new Api(
        f.mode.value,
        f.base.value
      );

      await api.login(
        f.email.value,
        f.password.value
      );

      S.api = api;

      if (!allowedPages(api.user.role).length) {
        S.api = null;

        throw Error(
          'This console is for Administrator and Leadership accounts only.'
        );
      }

      S.page = 'Overview';
      S.f = {};
      S.sort = null;
      S.pageNo = 1;
      S.notice = null;

      await load();

    } catch (e2) {
      err.textContent = e2.message;
    }
  };
}

/* ---------- Load backend data ---------- */

async function load() {
  const data = {};
  const errors = [];

  const pages = allowedPages(S.api.user.role)
    .filter(x => x !== 'Overview');

  if (S.api.mode === 'live') {
    pages.push('tasks');
  }

  await Promise.all(
    pages.map(async k => {
      try {
        data[k] = await S.api.list(k);
      } catch (e) {
        errors.push(
          `${NAMES[k] || 'Tasks'}: ${e.message}`
        );
      }
    })
  );

  data.errors = errors;

  S.data = data;
  S.fetchedAt = new Date();

  render();
}

/* ---------- Sidebar ---------- */

function navHtml() {
  const counts = navCounts();

  const badge = k => {
    const n =
      k === 'sync'
        ? counts.sync
        : k === 'users' && isAdmin()
          ? counts.users
          : 0;

    return n
      ? `<span class="count ${k === 'sync' ? 'bad' : ''}">
           ${n}
         </span>`
      : '';
  };

  const allowed = allowedPages(S.api.user.role);

  return NAV[S.api.user.role]
    .map(([title, keys]) => `
      <div class="navgroup">

        <h2>${esc(title)}</h2>

        ${keys
          .filter(k => allowed.includes(k))
          .map(k => `
            <button
              type="button"
              class="nav"
              data-nav="${k}"
              ${S.page === k ? 'aria-current="page"' : ''}>

              <span>${esc(NAMES[k])}</span>
              ${badge(k)}

            </button>
          `)
          .join('')}

      </div>
    `)
    .join('');
}

/* ---------- Page title ---------- */

const pageTitle = () =>
  S.page !== 'Overview'
    ? NAMES[S.page]
    : isAdmin()
      ? 'Administration overview'
      : 'Performance overview';

function subline() {
  const d = S.data;

  if (
    S.api.mode === 'live' &&
    S.page === 'Overview'
  ) {
    return 'Azure MySQL: suites, findings, inventory and tasks. Accounts, templates, audit and sync remain local.';
  }

  if (S.page === 'Overview') {
    return isAdmin()
      ? 'Accounts, templates and synchronization at a glance.'
      : `Based on ${(d.suites || []).length} suite jobs and ${(d.cases || []).length} findings in the retained records.`;
  }

  if (S.page === 'users') {
    return 'Invite staff, assign roles and regions, and resend invitations.';
  }

  if (S.page === 'templates') {
    return 'Published templates are never edited in place. Saving creates a draft.';
  }

  if (S.page === 'sync') {
    return 'Records that did not reach, or have not yet been received by, the server.';
  }

  if (S.page === 'audit') {
    return 'Account and template changes, newest first.';
  }

  return '';
}

/* ---------- Page actions ---------- */

function pageActions() {
  if (S.page !== 'Overview' || isAdmin()) {
    return '';
  }

  return `
    <button type="button" id="export-summary">
      Export summary
    </button>

    <button type="button" id="defs">
      Definitions and data gaps
    </button>`;
}

/* ---------- FIXED DASHBOARD RENDERING ---------- */

function contentHtml() {
  if (S.page === 'Overview') {
    return isAdmin()
      ? adminOverview()
      : leadershipOverview();
  }

  return results(S.page);
}

/* ---------- Notifications ---------- */

function noticeHtml() {
  const n = S.notice;

  return (
    n
      ? `
        <div class="notice ${n.kind}" role="status">
          <span>${esc(n.text)}</span>

          <button
            type="button"
            class="quiet"
            id="dismiss"
            aria-label="Dismiss message">
            &times;
          </button>
        </div>`
      : ''
  ) + (
    S.data.errors?.length
      ? `
        <div class="notice error" role="alert">
          Some data did not load:
          ${esc(S.data.errors.join('; '))}.
          Counts may be incomplete.
        </div>`
      : ''
  );
}

/* ---------- Render application ---------- */

function render() {
  const u = S.api.user;

  document.title = `${pageTitle()} | SuiteFlow`;

  app.innerHTML = `
    <a class="skip" href="#main">
      Skip to main content
    </a>

    <div class="shell" id="shell">

      <aside class="rail" id="rail" aria-label="Sidebar">

        <button
          type="button"
          id="rail-close"
          class="rail-close">
          Close menu
        </button>

        ${lockup(
          u.role === 'Leadership'
            ? 'Leadership'
            : 'Operations'
        )}

        <nav aria-label="Main navigation">
          ${navHtml()}
        </nav>

      </aside>

      <div class="maincol">

        <header class="topbar">

          <button
            type="button"
            id="menu"
            aria-expanded="false"
            aria-controls="rail">
            Menu
          </button>

          <span class="who">
            ${esc(u.role)}
          </span>

          <span class="spacer"></span>

          <span class="updated" id="updated">
            Updated ${timeOnly(S.fetchedAt)}
          </span>

          <button type="button" id="refresh">
            Refresh data
          </button>

          <details class="acct" id="acct">

            <summary>
              ${esc(u.name || u.email)}
            </summary>

            <div class="menu">

              <div class="id">

                <strong>
                  ${esc(u.name || u.email)}
                </strong>

                <span>${esc(u.email)}</span>
                <span>${esc(u.role)}</span>

              </div>

              <button type="button" id="password">
                Change password
              </button>

              <button type="button" id="logout">
                Sign out
              </button>

            </div>

          </details>

        </header>

        <main id="main" tabindex="-1">

          <div class="pagehead">

            <div>
              <h1 id="page-title" tabindex="-1">
                ${esc(pageTitle())}
              </h1>

              <p class="sub">
                ${esc(subline())}
              </p>
            </div>

            <div class="actions">
              ${pageActions()}
            </div>

          </div>

          <div id="notice">
            ${noticeHtml()}
          </div>

          ${
            S.page === 'Overview' && isAdmin()
              ? ''
              : filterBar(S.page)
          }

          <div id="chips">
            ${chips()}
          </div>

          <div id="content" class="stack">
            ${contentHtml()}
          </div>

        </main>

      </div>

    </div>

    <div
      id="live"
      class="sr-only"
      role="status"
      aria-live="polite">
    </div>

    <dialog id="dialog"></dialog>`;
}

/* ---------- Update content ---------- */

function updateContent(announce = true) {
  $('#chips').innerHTML = chips();
  $('#content').innerHTML = contentHtml();

  if (announce && S.page !== 'Overview') {
    $('#live').textContent =
      `${filtered(S.page).length} records shown`;
  }
}

function setNotice(text, kind = 'info') {
  S.notice = text ? { text, kind } : null;

  const n = $('#notice');

  if (n) {
    n.innerHTML = noticeHtml();
  }
}

/* ---------- Navigation ---------- */

function navigate(
  page,
  { status = '', overdue = false } = {}
) {
  const keep = new Set(
    PAGE_FILTERS[
      page === 'Overview' ? 'leadership' : page
    ] || []
  );

  S.f = Object.fromEntries(
    Object.entries(S.f).filter(
      ([k, v]) =>
        v &&
        keep.has(k) &&
        ['region', 'building', 'priority'].includes(k)
    )
  );

  if (
    status &&
    (PAGE_FILTERS[page] || []).includes('status')
  ) {
    S.f.status = status;
  }

  if (overdue) {
    S.f.overdue = '1';
  }

  if (page === 'Overview' && isAdmin()) {
    S.f = {};
  }

  S.page = page;
  S.sort = null;
  S.pageNo = 1;
  S.notice = null;

  $('#shell')?.classList.remove('rail-open');

  render();

  $('#page-title').focus();

  window.scrollTo(0, 0);
}

/* ---------- Filters ---------- */

function setFilter(key, value) {
  if (value) {
    S.f[key] = value;
  } else {
    delete S.f[key];
  }

  S.pageNo = 1;

  updateContent();
}

function describeFilters() {
  const allowed = new Set(
    PAGE_FILTERS[filterKey()] || []
  );

  if (S.page === 'Overview' && S.f.overdue) {
    allowed.add('overdue');
  }

  const parts = Object.entries(S.f)
    .filter(([k, v]) => v && allowed.has(k))
    .map(([k, v]) =>
      k === 'overdue'
        ? 'Overdue only'
        : `${FILTER_LABELS[k]} = ${v}`
    );

  return parts.length
    ? parts.join('; ')
    : 'None';
}

/* ---------- CSV export ---------- */

const metaRows = n => [
  ['Generated', new Date().toISOString()],
  [
    'Source',
    S.api.mode === 'demo'
      ? 'Demonstration (synthetic data)'
      : 'Live API'
  ],
  ['Filters', describeFilters()],
  ['Records', n]
];

function exportTable() {
  const k = S.page;
  const rows = sorted(k, filtered(k));
  const cols = columnsFor(k, S.api.mode);

  const val = (r, c) =>
    c === 'accountStatus'
      ? accountStatus(r)
      : c === 'target'
        ? targetName(r[c])
        : r[c];

  downloadCsv(
    `${S.api.mode}-${k}.csv`,
    buildCsv(
      cols.map(label),
      rows.map(r => cols.map(c => val(r, c))),
      metaRows(rows.length)
    )
  );
}

function exportSummary() {
  const k = leadershipKpis();
  const cloud = S.api.mode === 'live';

  const rows = [
    [
      'Locally approved',
      k.approved,
      k.s.length,
      'Suite jobs'
    ],
    [
      'Awaiting inspection',
      k.awaiting,
      k.s.length,
      'Suite jobs'
    ],
    [
      'Overdue suite jobs',
      cloud ? 'Unavailable' : k.overdue.length,
      k.s.length,
      cloud
        ? 'No due date in cloud schema'
        : `${k.urgentOverdue} urgent`
    ],
    [
      'Open findings',
      k.openCases.length,
      k.c.length,
      cloud
        ? 'Blocking flag unavailable'
        : `${k.blocking} block suite release`
    ],
    [
      cloud
        ? 'Inventory shortage'
        : 'Units to deliver',
      k.units,
      '',
      cloud
        ? 'Expected minus counted'
        : 'Requested minus delivered'
    ],
    [
      'Failed syncs',
      k.failed,
      k.sy.length,
      cloud
        ? 'Local sync exceptions only'
        : 'Sync exceptions'
    ]
  ];

  downloadCsv(
    `${S.api.mode}-leadership-summary.csv`,
    buildCsv(
      ['Measure', 'Value', 'Out of', 'Note'],
      rows,
      metaRows(rows.length)
    )
  );
}

/* ---------- Record details ---------- */

function openDetail(page, id) {
  const r = (S.data[page] || []).find(
    x => String(x.id) === String(id)
  );

  if (r) {
    detail(page, r, afterSave);
  }
}

async function afterSave(note) {
  S.notice = note;
  await load();
}

/* ---------- Mobile sidebar ---------- */

function closeRail() {
  const sh = $('#shell');

  if (!sh?.classList.contains('rail-open')) {
    return;
  }

  sh.classList.remove('rail-open');

  $('#menu')?.setAttribute(
    'aria-expanded',
    'false'
  );

  $('#menu')?.focus();
}

/* ---------- Click events ---------- */

app.addEventListener('click', async e => {

  if (!e.target.closest('#rail, #menu')) {
    closeRail();
  }

  if (e.target.closest('#rail-close')) {
    return closeRail();
  }

  const t = e.target.closest('button, summary');

  if (!t || !S.api) {
    return;
  }

  const d = t.dataset;

  if (d.nav) {
    return navigate(d.nav, {
      status: d.status,
      overdue: !!d.overdue
    });
  }

  if (d.detail) {
    return openDetail(
      d.openPage || S.page,
      d.detail
    );
  }

  if (d.edit) {
    const r = (S.data[S.page] || []).find(
      x => String(x.id) === d.edit
    );

    return r && edit(S.page, r, afterSave);
  }

  if (d.resend) {
    const r = (S.data.users || []).find(
      x => String(x.id) === d.resend
    );

    return r && resend(r, setNotice);
  }

  if (d.sort) {
    const dir =
      S.sort?.key === d.sort &&
      S.sort.dir === 'ascending'
        ? 'descending'
        : 'ascending';

    S.sort = {
      key: d.sort,
      dir
    };

    S.pageNo = 1;

    updateContent(false);

    $(`[data-sort="${d.sort}"]`)?.focus();

    return;
  }

  if (d.page) {
    S.pageNo = Number(d.page);

    updateContent(false);

    $('#content').scrollIntoView({
      block: 'start'
    });

    return;
  }

  if (d.clear) {

    if (d.clear === 'all') {
      S.f = {};
    } else {
      delete S.f[d.clear];
    }

    S.pageNo = 1;

    render();

    return;
  }

  switch (t.id) {

    case 'add':
      return edit(S.page, {}, afterSave);

    case 'export':
      return exportTable();

    case 'export-summary':
      return exportSummary();

    case 'defs':
      return definitions();

    case 'dismiss':
      return setNotice('');

    case 'refresh':

      t.disabled = true;

      try {
        await load();
      } finally {
        if ($('#refresh')) {
          $('#refresh').disabled = false;
        }
      }

      return;

    case 'password':

      $('#acct').open = false;

      return credentialScreen(
        app,
        'change',
        render,
        { api: S.api }
      );

    case 'logout':

      S.api = null;
      S.f = {};

      return login();

    case 'menu': {

      const sh = $('#shell');

      const on = sh.classList.toggle(
        'rail-open'
      );

      t.setAttribute('aria-expanded', on);

      return;
    }

    case 'filter-toggle': {

      const f = $('#filters');

      const on = f.classList.toggle('open');

      t.setAttribute('aria-expanded', on);

      t.textContent = on
        ? 'Fewer filters'
        : 'More filters';

      return;
    }
  }
});

/* ---------- Form events ---------- */

app.addEventListener('submit', e => {
  if (e.target.id === 'filters') {
    e.preventDefault();
  }
});

/* ---------- Search ---------- */

let searchTimer;

app.addEventListener('input', e => {

  if (e.target.id !== 'f-q') {
    return;
  }

  clearTimeout(searchTimer);

  searchTimer = setTimeout(
    () => setFilter(
      'q',
      e.target.value.trim()
        ? e.target.value
        : ''
    ),
    150
  );
});

/* ---------- Filter change ---------- */

app.addEventListener('change', e => {

  const id = e.target.id || '';

  if (
    id.startsWith('f-') &&
    id !== 'f-q'
  ) {
    return setFilter(
      id.slice(2),
      e.target.value
    );
  }

  if (id === 'trendPeriod') {

    S.trendDays = Number(e.target.value);

    updateContent(false);

    $('#trendPeriod').focus();
  }
});

/* ---------- Close account menu ---------- */

document.addEventListener('click', e => {

  const a = $('#acct');

  if (a?.open && !a.contains(e.target)) {
    a.open = false;
  }
});

document.addEventListener('keydown', e => {

  if (e.key === 'Escape') {

    closeRail();

    const a = $('#acct');

    if (a?.open) {
      a.open = false;
      a.querySelector('summary').focus();
    }
  }
});

/* ---------- Start application ---------- */

const params = new URLSearchParams(
  location.search
);

if (
  params.has('token') &&
  ['activate', 'reset'].includes(
    params.get('action')
  )
) {

  credentialScreen(
    app,
    params.get('action'),
    () => {
      history.replaceState(
        null,
        '',
        location.pathname
      );

      login();
    },
    {
      mode: 'live',
      token: params.get('token')
    }
  );

} else {
  login();
}