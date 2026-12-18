// Right-hand drawers: record details, create/edit forms, definitions.
import { S, suiteById, regionOptions, targetName } from './model.js';
import { roles } from './data.js';
import { esc, label, display } from './format.js';
import { accountStatus, invitationAction } from './auth-ui.js';
import { tag, plate } from './ui.js';
import { definitionsHtml } from './views.js';

const dlg = () => document.querySelector('#dialog');
const isAdmin = () => S.api.user.role === 'Administrator';
const USER_FIELDS = ['name', 'email', 'role', 'region', 'accountStatus', 'invitationRequestedAt'];
const HIDDEN = new Set(['id', 'active', 'items', 'description']);
const LOCKED = ['Invitation pending', 'Invitation expired', 'Locked'];

function open(html, labelId = 'dlg-title') {
  const d = dlg();
  d.setAttribute('aria-labelledby', labelId);
  d.innerHTML = html;
  d.showModal();
  d.querySelector('#close, #cancel')?.addEventListener('click', () => d.close());
  return d;
}

function fact(k, v, r) {
  let out;
  if (['status', 'accountStatus', 'priority', 'severity'].includes(k)) out = tag(k === 'accountStatus' ? accountStatus(r) : v);
  else if (k === 'suite') out = plate(v);
  else if (k === 'suiteId') out = plate(suiteById(v)?.suite || v);
  else if (k === 'target') out = esc(targetName(v));
  else out = esc(display(v));
  return `<dt>${esc(label(k))}</dt><dd>${out}</dd>`;
}

export function detail(page, r, onRefresh) {
  const keys = Object.keys(r).filter(k => !HIDDEN.has(k) && (page !== 'users' || USER_FIELDS.includes(k)));
  if (page === 'users' && !keys.includes('accountStatus')) keys.push('accountStatus');
  const title = page === 'users' ? r.name : page === 'suites' ? `Suite ${r.suite}` : page === 'templates' ? r.name : page === 'audit' ? 'Change record' : `Record ${r.id}`;
  const related = page === 'suites' ? [...(S.data.cases || []).map(x => ({ ...x, kind: 'Finding' })), ...(S.data.inventory || []).map(x => ({ ...x, kind: 'Inventory' })), ...(S.data.tasks || []).map(x => ({ ...x, kind: 'Task' }))].filter(x => x.suiteId === r.id) : [];
  const history = page === 'users' || page === 'templates' ? (S.data.audit || []).filter(a => String(a.target).endsWith('/' + r.id)).slice(0, 5) : [];
  const canResend = page === 'users' && isAdmin() && ['Invitation pending', 'Invitation expired'].includes(accountStatus(r));
  const d = open(`<div class="stack"><h2 id="dlg-title">${esc(title)}</h2>
    <dl class="facts">${keys.map(k => fact(k, r[k], r)).join('')}</dl>
    ${page === 'templates' && r.items ? `<div><h3>Checklist items</h3><ol class="itemlist">${String(r.items).split('\n').filter(Boolean).map(i => `<li>${esc(i)}</li>`).join('')}</ol></div>` : ''}
    ${related.length ? `<div><h3>Linked findings, inventory and tasks</h3><ul class="itemlist">${related.map(x => `<li>${esc(x.kind)}: ${esc(x.category || x.item || x.title)}, ${esc(x.status)}</li>`).join('')}</ul></div>` : ''}
    ${history.length ? `<div><h3>Recent changes</h3><ul class="itemlist">${history.map(a => `<li>${esc(display(a.time))}: ${esc(a.action)} by ${esc(a.actor)}${a.detail ? ' (' + esc(a.detail) + ')' : ''}</li>`).join('')}</ul></div>` : ''}
    <div class="actions">${isAdmin() && ['users', 'templates'].includes(page) ? '<button id="edit" class="primary" type="button">Edit</button>' : ''}${canResend ? '<button id="invite" type="button">Resend invitation</button>' : ''}<button id="close" type="button">Close</button></div>
    <p id="invite-result" role="status"></p></div>`);
  d.querySelector('#edit')?.addEventListener('click', () => { d.close(); edit(page, r, onRefresh); });
  const inv = d.querySelector('#invite');
  if (inv) inv.addEventListener('click', () => invitationAction(S.api, r, d.querySelector('#invite-result'), inv));
}

export const definitions = () => open(definitionsHtml());

export function resend(r, setNotice) {
  const out = document.createElement('p'), btn = document.createElement('button');
  invitationAction(S.api, r, out, btn).then(() => setNotice(out.textContent, out.textContent.startsWith('API') ? 'error' : 'info'));
}

export function edit(page, r, onSaved) {
  const isUser = page === 'users', isNew = !r.id;
  const field = (name, text, type = 'text') => `<label>${text}<input name="${name}" type="${type}" value="${esc(r[name] ?? '')}" required autocomplete="off"><span class="field-error" data-err="${name}"></span></label>`;
  const regions = [...regionOptions(), 'All'];
  const roleOpts = roles.map(x => `<option ${x === (r.role || roles[0]) ? 'selected' : ''}>${esc(x)}</option>`).join('');
  const userForm = `${field('name', 'Full name')}${field('email', 'Work email', 'email')}
    <label>Role<select name="role">${roleOpts}</select></label>
    <label>Region access<span class="hint">Choose All regions only for staff who work across every region.</span><select name="region" required><option value="" disabled ${!r.region ? 'selected' : ''}>Select a region</option>${regions.map(x => `<option value="${esc(x)}" ${x === r.region ? 'selected' : ''}>${esc(x === 'All' ? 'All regions' : x)}</option>`).join('')}</select><span class="field-error" data-err="region"></span></label>
    ${isNew ? ''
      : `<label>Account access<select name="active" ${LOCKED.includes(accountStatus(r)) ? 'disabled' : ''}><option value="true">Enabled</option><option value="false" ${!r.active ? 'selected' : ''}>Disabled</option></select></label><p class="muted">Current status: ${esc(accountStatus(r))}</p>`}`;
  const tmplForm = `${field('name', 'Template name')}<label>Checklist items<span class="hint">One item per line. Saved as a draft; publication approval and version pinning need the backend workflow.</span><textarea name="items" rows="8" required>${esc(r.items || '')}</textarea><span class="field-error" data-err="items"></span></label>${r.status === 'Published' ? '<p class="notice warn">This template is published. Saving creates a new draft version and leaves the published one unchanged.</p>' : ''}`;
  const d = open(`<form class="stack" novalidate><h2 id="dlg-title">${isNew ? (isUser ? 'Invite staff member' : 'New checklist template') : (isUser ? 'Edit staff account' : 'Edit checklist template')}</h2><p role="alert" class="notice error" id="err" hidden></p>${isUser ? userForm : tmplForm}<div class="actions"><button class="primary">${isNew ? (isUser ? 'Send invitation' : 'Save draft') : 'Save changes'}</button><button type="button" id="cancel">Cancel</button></div></form>`);
  const form = d.querySelector('form');
  form.elements.name.focus();

  const clear = () => { d.querySelector('#err').hidden = true; form.querySelectorAll('[data-err]').forEach(x => x.textContent = ''); form.querySelectorAll('[aria-invalid]').forEach(x => x.removeAttribute('aria-invalid')); };
  const bad = (name, msg) => { const el = form.elements[name]; el.setAttribute('aria-invalid', 'true'); form.querySelector(`[data-err="${name}"]`).textContent = msg; return el; };

  form.onsubmit = async e => {
    e.preventDefault(); clear();
    const values = Object.fromEntries(new FormData(form));
    let first = null;
    const flag = (n, m) => { const el = bad(n, m); first ||= el; };
    try {
      if (isUser) {
        values.name = values.name.trim(); values.email = values.email.trim().toLowerCase();
        if (!values.name) flag('name', 'Enter the full name.');
        if (!/^\S+@\S+\.\S+$/.test(values.email)) flag('email', 'Enter a valid work email, like name@company.com.');
        else if ((S.data.users || []).some(x => x.email.toLowerCase() === values.email && x.id !== r.id)) flag('email', 'Another account already uses this email.');
        if (![...regionOptions(), 'All'].includes(values.region)) flag('region', 'Select the region this person works in.');
        if (first) { first.focus(); return; }
        if (isNew) { values.active = false; values.accountStatus = 'Invitation pending'; values.invitationRequestedAt = new Date().toISOString(); }
        else {
          values.active = values.active === undefined ? Boolean(r.active) : values.active === 'true';
          if (!LOCKED.includes(accountStatus(r))) values.accountStatus = values.active ? 'Active' : 'Inactive';
        }
        if (r.id === S.api.user.id && (!values.active || values.role !== 'Administrator')) { const err = d.querySelector('#err'); err.textContent = 'You cannot disable your own account or remove your own Administrator role.'; err.hidden = false; return; }
      } else {
        values.name = values.name.trim();
        if (!values.name) flag('name', 'Enter a template name.');
        if (!values.items.trim()) flag('items', 'Add at least one checklist item.');
        if (first) { first.focus(); return; }
        values.status = 'Draft'; values.version = r.version || 1;
      }
      let base = r;
      if (!isUser && r.status === 'Published') { values.version++; base = {}; }
      const saved = await S.api.save(page, { ...base, ...values });
      let note = { text: isUser && isNew ? `${values.name} was added with an invitation pending.` : `${values.name} was saved.`, kind: 'good' };
      if (isUser && isNew && S.api.mode === 'live') {
        try { await S.api.request('/auth/invite', 'POST', { userId: saved.id }); }
        catch (err) { note = { text: `Account created, but the invitation request failed: ${err.message}. Use Resend invitation.`, kind: 'error' }; }
      }
      d.close();
      await onSaved(note);
    } catch (err) {
      const box = d.querySelector('#err'); box.textContent = err.message; box.hidden = false;
    }
  };
}
