// Single adapter between the SuiteFlow console and its ASP.NET Core API.
import { seed } from './data.js';

const KEY = 'suiteflow-demo-v1';

export class Api {
  constructor(mode = 'demo', base = '') {
    this.mode = mode;
    this.base = base.replace(/\/$/, '');
    this.token = null; // JWT is intentionally kept in memory only.
    this.user = null;
    this.data = seed();
    if (mode === 'demo') {
      try { this.data = JSON.parse(localStorage.getItem(KEY)) || this.data; } catch { /* ignore corrupt storage */ }
    }
  }

  async request(path, method = 'GET', body) {
    const response = await fetch(this.base + '/api/v1' + path, {
      method,
      headers: {
        Accept: 'application/json',
        ...(body === undefined ? {} : { 'Content-Type': 'application/json' }),
        ...(this.token ? { Authorization: `Bearer ${this.token}` } : {})
      },
      body: body === undefined ? undefined : JSON.stringify(body)
    });

    if (!response.ok) {
      const raw = await response.text();
      let message = raw;
      try {
        const parsed = JSON.parse(raw);
        message = parsed.message || parsed.title || raw;
      } catch { /* response is plain text */ }
      throw Error(`API ${response.status}: ${message || response.statusText}`);
    }

    if (response.status === 204) return null;
    const text = await response.text();
    return text ? JSON.parse(text) : null;
  }

  async login(email, password) {
    if (this.mode === 'live') {
      const result = await this.request('/auth/login', 'POST', { email, password });
      this.token = result?.accessToken || null;
      this.user = result?.user || null;
      if (!this.token || !this.user) throw Error('The backend returned an unexpected login response.');
      return this.user;
    }

    const user = this.data.users.find(u => u.email === email && u.active && /^U[1-6]$/.test(u.id) && (!u.accountStatus || u.accountStatus === 'Active'));
    if (!user || password !== '1234') throw Error('Invalid demo credentials');
    return this.user = user;
  }

  async list(name) {
    if (!this.user) throw Error('Sign in required');
    if (this.mode === 'live') {
      const route = ({ audit: 'audit-logs', sync: 'sync/status' })[name] || name;
      const result = await this.request('/' + route);
      return Array.isArray(result) ? result : result?.items ?? [];
    }
    return structuredClone(this.data[name] || []);
  }

  async save(name, row) {
    if (this.user?.role !== 'Administrator') throw Error('Administrator required');
    if (this.mode === 'live') {
      const id = row.id;
      return this.request('/' + name + (id ? '/' + encodeURIComponent(id) : ''), id ? 'PUT' : 'POST', row);
    }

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

function changes(before, after) {
  const skip = new Set(['id', 'invitationRequestedAt']);
  return Object.keys(after).filter(k => !skip.has(k) && String(before[k] ?? '') !== String(after[k] ?? ''))
    .map(k => `${k}: ${before[k] ?? 'empty'} to ${after[k] ?? 'empty'}`).join('; ').slice(0, 300);
}
