// Account status, invitation requests and the credential screens (forgot, activate, reset, change).
import { Api } from './api.js';
import { lockup } from './ui.js';

export const accountStatus = user => user.accountStatus || (user.active ? 'Active' : 'Inactive');

export async function invitationAction(api, user, result, button) {
  if (api.mode === 'demo') {
    result.textContent = 'Preview only: no invitation email was sent. Connect the backend to send invitations.';
    return;
  }
  button.disabled = true;
  try {
    const response = await api.request('/auth/invite', 'POST', { userId: user.id });
    result.textContent = response?.message || 'Invitation request accepted by the backend.';
  } catch (error) {
    result.textContent = error.message;
  } finally {
    button.disabled = false;
  }
}

const TITLES = { forgot: 'Recover your account', activate: 'Activate your account', reset: 'Reset your password', change: 'Change your password' };
const BUTTONS = { forgot: 'Send reset link', activate: 'Activate account', reset: 'Save password', change: 'Save password' };

export function credentialScreen(app, action, back, context = {}) {
  const mode = context.api?.mode || context.mode || 'demo';
  const needsBase = mode === 'live' && !context.api;
  const inShell = action === 'change';
  app.innerHTML = `<div class="auth-screen"><main class="auth-card" id="main">
    ${lockup('Operations')}
    <h1 id="auth-title" tabindex="-1">${TITLES[action]}</h1>
    <p class="muted">${action === 'forgot' ? 'Enter your work email and we will request a reset link.' : 'Choose a password of at least 12 characters.'}</p>
    <form novalidate>
      ${needsBase ? '<label>API base URL<input name="base" type="url" required placeholder="https://your-api.example.com"></label>' : ''}
      ${action === 'forgot' ? '<label>Work email<input name="email" type="email" autocomplete="email" required></label>' : ''}
      ${action === 'change' ? '<label>Current password<input name="currentPassword" type="password" autocomplete="current-password" required></label>' : ''}
      ${action !== 'forgot' ? '<label>New password<span class="hint">At least 12 characters</span><input name="password" type="password" autocomplete="new-password" minlength="12" required></label><label>Confirm new password<input name="confirm" type="password" autocomplete="new-password" minlength="12" required></label>' : ''}
      <button class="primary">${BUTTONS[action]}</button>
      <p role="status" id="auth-result"></p>
    </form>
    <button id="back" type="button">${inShell ? 'Back to console' : 'Back to sign in'}</button>
    ${mode === 'demo' ? '<p class="notice info"><small>Demo preview: no credentials are saved and no email is sent.</small></p>' : ''}
  </main></div>`;
  const form = app.querySelector('form');
  app.querySelector('#auth-title').focus();
  if (form.elements.base) form.elements.base.value = context.base || '';
  if (form.elements.email) form.elements.email.value = context.email || '';
  app.querySelector('#back').onclick = back;
  form.onsubmit = async event => {
    event.preventDefault();
    const result = app.querySelector('#auth-result');
    result.className = '';
    const values = Object.fromEntries(new FormData(form));
    const fail = msg => { result.textContent = msg; result.className = 'danger'; };
    if (action === 'forgot' && !values.email.trim()) return fail('Enter your work email.');
    if (action !== 'forgot' && (values.password.length < 12 || values.password !== values.confirm)) return fail('Use at least 12 characters and make both passwords match.');
    if (mode === 'demo') { form.reset(); result.textContent = 'Preview complete. A connected backend is required to perform this action.'; return; }
    const button = form.querySelector('button');
    button.disabled = true;
    try {
      const base = values.base || context.base || '';
      if (!context.api && !/^https?:\/\//i.test(base)) throw Error('Enter a valid API base URL.');
      const api = context.api || new Api('live', base);
      const routes = { forgot: '/auth/forgot-password', activate: '/auth/activate', reset: '/auth/reset-password', change: '/auth/change-password' };
      const payload = action === 'forgot' ? { email: values.email.trim() } : action === 'change' ? { currentPassword: values.currentPassword, newPassword: values.password } : { token: context.token, password: values.password };
      await api.request(routes[action], 'POST', payload);
      form.reset();
      result.textContent = action === 'forgot' ? 'If the account is eligible, a recovery link will be sent.' : 'Request completed. Return to sign in when ready.';
    } catch (error) {
      fail(error.message);
    } finally {
      button.disabled = false;
    }
  };
}
