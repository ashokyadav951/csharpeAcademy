/**
 * Pure, framework-free helpers for the Web Worker Multi-Test Grader.
 * Handles deep equality for primitives, NaN, undefined, null, Date, Map, Set,
 * Arrays, plain Objects, and circular references.
 */
export function deepEqual(a: unknown, b: unknown, seen = new WeakMap<object, object>()): boolean {
  if (a === b) return true; // handles +0 === -0 and identical refs
  if (typeof a === 'number' && typeof b === 'number' && Number.isNaN(a) && Number.isNaN(b)) {
    return true;
  }
  if (a === null || b === null || typeof a !== 'object' || typeof b !== 'object') {
    return false;
  }

  // Prevent infinite recursion on circular objects
  if (seen.get(a as object) === b) return true;
  seen.set(a as object, b as object);

  if (a instanceof Date || b instanceof Date) {
    if (!(a instanceof Date && b instanceof Date)) return false;
    const ta = a.getTime();
    const tb = b.getTime();
    return Number.isNaN(ta) && Number.isNaN(tb) ? true : ta === tb;
  }

  if (a instanceof Map || b instanceof Map) {
    if (!(a instanceof Map && b instanceof Map) || a.size !== b.size) return false;
    for (const [k, v] of a.entries()) {
      if (!b.has(k) || !deepEqual(v, b.get(k), seen)) return false;
    }
    return true;
  }

  if (a instanceof Set || b instanceof Set) {
    if (!(a instanceof Set && b instanceof Set) || a.size !== b.size) return false;
    const bArr = Array.from(b.values());
    const used = new Set<number>();
    for (const val of a.values()) {
      const idx = bArr.findIndex((other, i) => !used.has(i) && deepEqual(val, other, seen));
      if (idx === -1) return false;
      used.add(idx);
    }
    return true;
  }

  if (Array.isArray(a) || Array.isArray(b)) {
    if (!Array.isArray(a) || !Array.isArray(b) || a.length !== b.length) return false;
    for (let i = 0; i < a.length; i++) {
      if (!deepEqual(a[i], b[i], seen)) return false;
    }
    return true;
  }

  const keysA = Object.keys(a as Record<string, unknown>);
  const keysB = Object.keys(b as Record<string, unknown>);
  if (keysA.length !== keysB.length) return false;

  for (const key of keysA) {
    if (!Object.prototype.hasOwnProperty.call(b, key)) return false;
    if (!deepEqual((a as Record<string, unknown>)[key], (b as Record<string, unknown>)[key], seen)) {
      return false;
    }
  }
  return true;
}

export function formatValue(val: unknown, seen = new WeakSet<object>()): string {
  if (val === undefined) return 'undefined';
  if (val === null) return 'null';
  if (typeof val === 'number') return Number.isNaN(val) ? 'NaN' : String(val);
  if (typeof val === 'string') return JSON.stringify(val);
  if (typeof val === 'boolean' || typeof val === 'bigint' || typeof val === 'symbol') return String(val);
  if (typeof val === 'function') return `[Function: ${val.name || 'anonymous'}]`;
  if (val instanceof Error) return `${val.name}: ${val.message}`;
  if (val instanceof Date) return Number.isNaN(val.getTime()) ? 'Invalid Date' : `Date(${val.toISOString()})`;
  if (typeof val === 'object') {
    if (seen.has(val as object)) return '[Circular]';
    seen.add(val as object);
    if (val instanceof Map) {
      const entries = [...val.entries()].map(([k, v]) => `${formatValue(k, seen)} => ${formatValue(v, seen)}`);
      return `Map(${val.size}) { ${entries.join(', ')} }`;
    }
    if (val instanceof Set) {
      const vals = [...val.values()].map((v) => formatValue(v, seen));
      return `Set(${val.size}) { ${vals.join(', ')} }`;
    }
    if (Array.isArray(val)) {
      return `[${val.map((v) => formatValue(v, seen)).join(', ')}]`;
    }
    const pairs = Object.keys(val as Record<string, unknown>).map(
      (k) => `${k}: ${formatValue((val as Record<string, unknown>)[k], seen)}`
    );
    return `{ ${pairs.join(', ')} }`;
  }
  return String(val);
}

/**
 * Generates an isolated, zero-DOM Web Worker script that evaluates student code
 * against multiple structured-cloned test cases and returns exact PASS/FAIL results.
 */
export function buildMultiTestWorkerSource(): string {
  return `
${deepEqual.toString()}
${formatValue.toString()}

self.onmessage = async function (evt) {
  const start = performance.now();
  const { code, functionName, testCases } = evt.data;

  // Silence console logs from student starter code so worker only posts grading payload
  const noop = function() {};
  const origConsole = self.console;
  self.console = { log: noop, info: noop, warn: noop, error: noop, table: noop };

  let targetFn;
  try {
    const loader = new Function(code + '\\nreturn typeof ' + functionName + ' === "function" ? ' + functionName + ' : undefined;');
    targetFn = loader();
  } catch (err) {
    self.console = origConsole;
    const msg = err instanceof Error ? err.name + ': ' + err.message : String(err);
    self.postMessage({
      type: 'compile-error',
      errorMessage: msg,
      durationMs: Math.round(performance.now() - start)
    });
    return;
  }

  if (typeof targetFn !== 'function') {
    self.console = origConsole;
    self.postMessage({
      type: 'compile-error',
      errorMessage: 'Function "' + functionName + '" nahi mila. Check karein ki function name exact match karta hai.',
      durationMs: Math.round(performance.now() - start)
    });
    return;
  }

  const results = [];
  for (let i = 0; i < testCases.length; i++) {
    const tc = testCases[i];
    const clonedInput = typeof structuredClone === 'function' ? structuredClone(tc.input) : JSON.parse(JSON.stringify(tc.input));
    const clonedExpected = typeof structuredClone === 'function' ? structuredClone(tc.expected) : JSON.parse(JSON.stringify(tc.expected));
    const inputDisplay = '(' + clonedInput.map(function(v) { return formatValue(v); }).join(', ') + ')';
    const expectedDisplay = formatValue(clonedExpected);

    try {
      const actual = await targetFn.apply(undefined, clonedInput);
      const passed = deepEqual(actual, clonedExpected);
      results.push({
        index: i + 1,
        name: tc.name || ('Test ' + (i + 1)),
        passed: passed,
        inputDisplay: inputDisplay,
        expectedDisplay: expectedDisplay,
        actualDisplay: formatValue(actual)
      });
    } catch (err) {
      const msg = err instanceof Error ? err.name + ': ' + err.message : String(err);
      results.push({
        index: i + 1,
        name: tc.name || ('Test ' + (i + 1)),
        passed: false,
        inputDisplay: inputDisplay,
        expectedDisplay: expectedDisplay,
        actualDisplay: 'Error',
        error: msg
      });
    }
  }

  self.console = origConsole;
  self.postMessage({
    type: 'result',
    cases: results,
    durationMs: Math.round(performance.now() - start)
  });
};
`;
}
