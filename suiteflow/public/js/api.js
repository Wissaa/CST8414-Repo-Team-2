// Single adapter between the UI and the backend. Contracts below are proposed, not verified.
import { seed } from './data.js';

const KEY = 'suiteflow-demo-v1';

export class Api {
  constructor(mode = 'demo', base = '') {
    this.mode = mode;
    this.base = base.replace(/\/$/, '');
    this.token = null; // kept in memory only
    this.user = null;
    this.data = seed();
    if (mode === 'demo') {
      try { this.data = JSON.parse(localStorage.getItem(KEY)) || this.data; } catch { /* ignore corrupt storage */ }
    }
  }

  async request(path, method = 'GET', body) {
    const r = await fetch(this.base + '/api/v1' + path, {
      method,
      headers: { 'Content-Type': 'application/json', ...(this.token ? { Authorization: 'Bearer ' + this.token } : {}) },
      body: body === undefined ? undefined : JSON.stringify(body)
    });
    if (!r.ok) throw Error(`API ${r.status}: ${await r.text()}`);
    return r.status === 204 ? null : r.json();
  }

  async login(email, password) {
    if (this.mode === 'live') {
      const result = await this.request('/auth/login', 'POST', { email, password });
      this.token = result.accessToken;
      this.user = result.user;
      if (!this.token || !this.user) throw Error('Unexpected authentication contract');
      return this.user;
    }
    const user = this.data.users.find(u => u.email === email && u.active && /^U[1-6]$/.test(u.id) && (!u.accountStatus || u.accountStatus === 'Active'));
    if (!user || password !== '1234') throw Error('Invalid demo credentials');
    return this.user = user;
  }

  async list(name) {
    if (!this.user) throw Error('Sign in required');
    if (this.mode === 'live') {
      const r = await this.request('/' + ({ audit: 'audit-logs', sync: 'sync/status' }[name] || name));
      return Array.isArray(r) ? r : r.items ?? [];
    }
    return structuredClone(this.data[name] || []);
  }

  async save(name, row) {
    if (this.user?.role !== 'Administrator') throw Error('Administrator required');
    if (this.mode === 'live') return this.request('/' + name + (row.id ? '/' + encodeURIComponent(row.id) : ''), row.id ? 'PUT' : 'POST', row);
    const entries = this.data[name];
    const id = row.id || crypto.randomUUID();
    const i = entries.findIndex(x => x.id === id);
    const next = { ...row, id };
    const detail = i >= 0 ? changes(entries[i], next) : '';
    if (i >= 0) entries[i] = next; else entries.push(next);
    this.data.audit.unshift({ id: crypto.randomUUID(), actor: this.user.email, action: i >= 0 ? 'Update' : 'Create', target: name + '/' + id, detail, time: new Date().toISOString() });
    localStorage.setItem(KEY, JSON.stringify(this.data));
    return next;
  }
}

// Human-readable summary of what changed, stored with the demo audit entry.
function changes(before, after) {
  const skip = new Set(['id', 'invitationRequestedAt']);
  return Object.keys(after).filter(k => !skip.has(k) && String(before[k] ?? '') !== String(after[k] ?? ''))
    .map(k => `${k}: ${before[k] ?? 'empty'} to ${after[k] ?? 'empty'}`).join('; ').slice(0, 300);
}
