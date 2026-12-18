import test from 'node:test';
import assert from 'node:assert/strict';
import { Api, mapCloud } from '../public/js/api.js';

test('cloud suites retain scheduled dates without inventing due dates', () => {
  const [suite] = mapCloud('suites', [{ id: 'a', name: '201', isApproved: 1, scheduledDate: '2026-12-18' }]);
  assert.equal(suite.status, 'Locally approved');
  assert.equal(suite.scheduledDate, '2026-12-18');
  assert.equal(suite.due, undefined);
});

test('cloud inventory keeps expected and counted separate from delivery', () => {
  const [row] = mapCloud('inventory', [{ suiteId: 'a', name: 'Towels', position: 1, expected: 4, counted: 2 }]);
  assert.equal(row.status, 'Shortage');
  assert.equal(row.expected, 4);
  assert.equal(row.counted, 2);
  assert.equal(row.delivered, undefined);
});

test('cloud issues and tasks map their stored state', () => {
  assert.equal(mapCloud('cases', [{ id: 'a', isResolved: false, createdAt: 1700000000000 }])[0].created,
    '2023-11-14T22:13:20.000Z');
  assert.equal(mapCloud('tasks', [{ id: 'a', isCompleted: true }])[0].status, 'Completed');
});

test('cloud routes are used only for operational data and reject dashboard writes', async () => {
  const api = new Api('live', 'http://localhost:5209');
  api.user = { role: 'Administrator' };
  const routes = [];
  api.request = async path => { routes.push(path); return []; };
  await api.list('suites'); await api.list('cases'); await api.list('inventory'); await api.list('tasks'); await api.list('users');
  assert.deepEqual(routes, ['/cloud/suites', '/cloud/cases', '/cloud/inventory', '/cloud/tasks', '/users']);
  await assert.rejects(api.save('suites', { id: 'a' }), /read-only/);
});
