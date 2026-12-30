import test from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import ts from 'typescript';

// Transpile pure grader-utils.ts in-memory with the repo's existing TypeScript package (zero extra deps)
const srcPath = new URL('../src/app/features/javascript/services/grader-utils.ts', import.meta.url);
const tsCode = fs.readFileSync(srcPath, 'utf8');
const { outputText } = ts.transpileModule(tsCode, {
  compilerOptions: { module: ts.ModuleKind.ESNext, target: ts.ScriptTarget.ES2022 },
});
const modUrl = `data:text/javascript;base64,${Buffer.from(outputText).toString('base64')}`;
const { deepEqual, formatValue, buildMultiTestWorkerSource } = await import(modUrl);

test('deepEqual handles primitives, NaN, null, and undefined', () => {
  assert.equal(deepEqual(5, 5), true);
  assert.equal(deepEqual(NaN, NaN), true);
  assert.equal(deepEqual(0, -0), true);
  assert.equal(deepEqual(null, undefined), false);
  assert.equal(deepEqual(null, {}), false);
  assert.equal(deepEqual('5', 5), false);
});

test('deepEqual handles nested arrays and plain objects', () => {
  assert.equal(deepEqual([1, { a: [2, 3] }], [1, { a: [2, 3] }]), true);
  assert.equal(deepEqual([1, 2], [2, 1]), false);
  assert.equal(deepEqual({ a: 1, b: 2 }, { b: 2, a: 1 }), true);
  assert.equal(deepEqual({ a: 1, b: undefined }, { a: 1 }), false);
});

test('deepEqual handles Date, Map, Set, and circular references', () => {
  assert.equal(deepEqual(new Date('2026-01-01'), new Date('2026-01-01')), true);
  assert.equal(deepEqual(new Date('2026-01-01'), new Date('2026-01-02')), false);
  assert.equal(deepEqual(new Date('invalid'), new Date('invalid')), true);

  assert.equal(deepEqual(new Map([['a', [1, 2]]]), new Map([['a', [1, 2]]])), true);
  assert.equal(deepEqual(new Map([['a', 1]]), new Map([['a', 2]])), false);

  assert.equal(deepEqual(new Set([{ x: 1 }, 2]), new Set([2, { x: 1 }])), true);
  assert.equal(deepEqual(new Set([1, 2]), new Set([1, 3])), false);

  const c1 = { name: 'node' };
  c1.self = c1;
  const c2 = { name: 'node' };
  c2.self = c2;
  assert.equal(deepEqual(c1, c2), true);
});

test('formatValue renders special JS values cleanly', () => {
  assert.equal(formatValue(undefined), 'undefined');
  assert.equal(formatValue(null), 'null');
  assert.equal(formatValue(NaN), 'NaN');
  assert.match(formatValue(new Map([['a', 1]])), /^Map\(1\)/);
  assert.match(formatValue(new Set([1, 2])), /^Set\(2\)/);
  assert.match(formatValue(new Date('2026-01-01T00:00:00.000Z')), /2026-01-01/);
});

async function runWorkerMock(payload) {
  const workerSource = buildMultiTestWorkerSource();
  let messageHandler = null;
  let posted = null;
  const fakeSelf = {
    console: globalThis.console,
    postMessage(msg) { posted = msg; },
    set onmessage(fn) { messageHandler = fn; },
    get onmessage() { return messageHandler; },
  };
  const init = new Function('self', workerSource);
  init(fakeSelf);
  await fakeSelf.onmessage({ data: payload });
  return posted;
}

test('worker source grades sync functions, async functions, and clones inputs', async () => {
  const addRes = await runWorkerMock({
    code: 'function add(a, b) { return a + b; }',
    functionName: 'add',
    testCases: [
      { name: 'positive', input: [2, 3], expected: 5 },
      { name: 'negative', input: [-5, 5], expected: 0 },
    ],
  });
  assert.equal(addRes.type, 'result');
  assert.equal(addRes.cases.every((c) => c.passed), true);

  const asyncRes = await runWorkerMock({
    code: 'async function double(n) { return Promise.resolve(n * 2); }',
    functionName: 'double',
    testCases: [{ name: 'async 6', input: [6], expected: 12 }],
  });
  assert.equal(asyncRes.cases[0].passed, true);

  // Mutation isolation: mutating input in Test 1 must not pollute Test 2
  const shared = [1, 2];
  const mutRes = await runWorkerMock({
    code: 'function pushAndLen(arr) { arr.push(99); return arr.length; }',
    functionName: 'pushAndLen',
    testCases: [
      { name: 'first', input: [shared], expected: 3 },
      { name: 'second fresh copy', input: [shared], expected: 3 },
    ],
  });
  assert.equal(mutRes.cases[0].passed, true);
  assert.equal(mutRes.cases[1].passed, true);
});

test('worker source reports compile errors, missing function, and per-test runtime errors', async () => {
  const syntaxRes = await runWorkerMock({
    code: 'function broken( { return 1;',
    functionName: 'broken',
    testCases: [{ input: [], expected: 1 }],
  });
  assert.equal(syntaxRes.type, 'compile-error');

  const missingRes = await runWorkerMock({
    code: 'const other = () => 1;',
    functionName: 'add',
    testCases: [{ input: [1, 2], expected: 3 }],
  });
  assert.equal(missingRes.type, 'compile-error');
  assert.match(missingRes.errorMessage, /add/);

  const errRes = await runWorkerMock({
    code: 'function boom(x) { if (x === 0) throw new Error("zero!"); return 10 / x; }',
    functionName: 'boom',
    testCases: [
      { name: 'ok', input: [2], expected: 5 },
      { name: 'throws', input: [0], expected: 0 },
    ],
  });
  assert.equal(errRes.cases[0].passed, true);
  assert.equal(errRes.cases[1].passed, false);
  assert.match(errRes.cases[1].error, /zero!/);
});
