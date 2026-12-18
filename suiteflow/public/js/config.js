// Page names, columns, filters and role descriptions in one place.
export const NAMES = {
  Overview: 'Overview', suites: 'Suites and inspections', cases: 'Cases and findings', inventory: 'Inventory',
  users: 'Staff accounts', templates: 'Checklist templates', audit: 'Audit history', sync: 'Sync exceptions'
};

export const COLUMNS = {
  suites: ['suite', 'region', 'city', 'building', 'type', 'owner', 'status', 'priority', 'due', 'grade'],
  cases: ['id', 'suiteId', 'category', 'severity', 'owner', 'status', 'created'],
  inventory: ['id', 'suiteId', 'item', 'requested', 'delivered', 'owner', 'status'],
  users: ['name', 'email', 'role', 'region', 'accountStatus'],
  templates: ['name', 'version', 'status'],
  audit: ['time', 'actor', 'action', 'target', 'detail'],
  sync: ['suiteId', 'status', 'message']
};
export const columnsFor = (name, mode) => mode === 'live' && ({
  suites: ['suite', 'address', 'owner', 'status', 'priority', 'scheduledDate'],
  cases: ['suiteId', 'category', 'severity', 'status', 'created'],
  inventory: ['item', 'suiteId', 'expected', 'counted', 'status']
})[name] || COLUMNS[name];
export const NUMERIC = new Set(['requested', 'delivered', 'expected', 'counted', 'version', 'grade']);
export const TAGGED = new Set(['status', 'accountStatus', 'priority', 'severity']);

export const PAGE_FILTERS = {
  suites: ['q', 'region', 'building', 'status', 'priority'],
  cases: ['q', 'region', 'building', 'priority', 'severity', 'status'],
  inventory: ['q', 'region', 'building', 'priority', 'status'],
  users: ['q', 'region', 'role', 'status'],
  templates: ['q', 'status'],
  audit: ['q', 'actor', 'action', 'from', 'to'],
  sync: ['q', 'region', 'building', 'priority', 'status'],
  leadership: ['region', 'building', 'priority']
};
export const FILTER_LABELS = { q: 'Search', region: 'Region', building: 'Building', status: 'Status', priority: 'Priority', severity: 'Severity', role: 'Role', actor: 'Changed by', action: 'Action', from: 'From date', to: 'To date', overdue: 'Overdue only' };
export const ACCOUNT_STATUSES = ['Active', 'Inactive', 'Invitation pending', 'Invitation expired', 'Locked'];
export const NO_REGION_PAGES = ['templates', 'audit'];
export const REGION_PAGES = ['Overview', 'suites', 'cases', 'inventory', 'users', 'sync'];
export const PAGE_SIZE = 25;

// What each role can do. Field roles use the mobile field application and cannot sign in here.
export const ROLE_INFO = {
  Administrator: 'Full access to this console: staff accounts, checklist templates, audit history and sync exceptions.',
  Leadership: 'Read-only analytics and record details, with CSV export. Cannot change accounts or templates.',
  Housekeeper: 'Uses the field application only. Cannot sign in to this console.',
  'Guest Service Manager': 'Uses the field application only. Cannot sign in to this console.',
  'Guest Experience Manager': 'Uses the field application only. Cannot sign in to this console.',
  'Operations Manager': 'Uses the field application only. Cannot sign in to this console.'
};

// Navigation groups per console role.
export const NAV = {
  Administrator: [['Workspace', ['Overview', 'suites', 'cases', 'inventory']], ['Administration', ['users', 'templates', 'audit', 'sync']]],
  Leadership: [['Performance', ['Overview', 'suites']], ['Operational analysis', ['cases', 'inventory', 'sync']]]
};
export const allowedPages = role => role === 'Administrator' ? Object.keys(NAMES) : role === 'Leadership' ? ['Overview', 'suites', 'cases', 'inventory', 'sync'] : [];
