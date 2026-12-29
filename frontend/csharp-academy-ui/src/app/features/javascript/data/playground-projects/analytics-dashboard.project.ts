import { PlaygroundProject } from '../../models/js-academy.models';

export const ANALYTICS_DASHBOARD_PROJECT: PlaygroundProject = {
  id: 'analytics-dashboard',
  slug: 'analytics-admin-dashboard',
  number: 4,
  title: 'Analytics & Admin Dashboard',
  shortDescription:
    'Static KPI cards & bar charts se lekar searchable/paginated async data tables aur Event Loop + performance + memory optimization tak dashboard engineer bano.',
  category: 'Data & Performance',
  icon: 'bi-graph-up-arrow',
  accentColor: '#38bdf8',
  difficultyRange: 'Beginner → Advanced',
  topicsPreview: ['KPI & Charts', 'Pagination & API', 'Event Loop & Perf', 'Debugging'],
  levels: [
    {
      id: 'basic',
      slug: 'analytics-dashboard-basic',
      title: 'KPI Cards, Tables & Bar Indicators',
      difficulty: 'Beginner',
      recommendedMode: 'web-studio',
      estimatedMinutes: 25,
      introduction:
        'Clean Admin Dashboard banao jisme KPI stat cards, CSS progress bar charts, aur searchable/filterable user orders table ho.',
      realWorldUseCase:
        'Stripe, Shopify aur Razorpay dashboards mein daily revenue cards, conversion bars, aur quick searchable tables essential hote hain.',
      objectives: [
        'Stats array ko loop/functions se aggregate karna.',
        'Simple visual CSS bars ko dynamic percentages se render karna.',
        'Search box aur status filter se table rows dynamically filter karna.',
      ],
      topics: [
        'Variables',
        'Data Types',
        'Arrays',
        'Objects',
        'Functions',
        'Conditions',
        'Loops',
        'DOM Manipulation',
      ],
      requirements: [
        'Top row mein KPI cards dikhao (`Total Users`, `Revenue`, `Orders`, `Conversion`).',
        'Har region/channel ke liye horizontal bar chart width dynamically calculate karo.',
        'Search input aur status filter (`All`, `Paid`, `Pending`) se table filter karo.',
      ],
      expectedOutput:
        'KPI cards accurate numbers dikhate hain, bar chart dynamic width ke saath render hota hai, aur table search/filter smoothly kaam karta hai.',
      hints: [
        'Bar percentage nikalne ke liye `(value / maxVal) * 100` formula use karo.',
        'XSS-safe table rows ke liye `document.createElement("tr")` + `td.textContent` use karo.',
      ],
      challenges: [
        'Pending orders ko yellow badge aur Paid ko green badge do.',
        'KPI card par month-over-month growth % show karo.',
        'Footer row mein visible orders ka total revenue dikhao.',
      ],
      completionCriteria: [
        'KPI cards, visual bars aur table accurately render hote hain.',
        'Search + Status filter work karta hai.',
        'Zero console errors.',
      ],
      starterHtml: `<div class="dash">
  <h2>Analytics Overview</h2>
  <div id="kpiGrid" class="kpis"></div>
  <div class="card">
    <h3>Traffic Channels</h3>
    <div id="bars" class="bars"></div>
  </div>
  <div class="card">
    <div class="tbl-head">
      <h3>Recent Orders</h3>
      <div class="ctrls">
        <input id="q" type="search" placeholder="Search customer..." />
        <select id="statusFilter">
          <option value="all">All</option>
          <option value="Paid">Paid</option>
          <option value="Pending">Pending</option>
        </select>
      </div>
    </div>
    <table>
      <thead><tr><th>Customer</th><th>Amount</th><th>Status</th></tr></thead>
      <tbody id="tbody"></tbody>
    </table>
  </div>
</div>`,
      starterCss: `* { box-sizing: border-box; margin: 0; padding: 0; }
body { font-family: system-ui, sans-serif; background: #0b0e14; color: #f8fafc; padding: 14px; }
.dash { max-width: 640px; margin: 0 auto; display: grid; gap: 12px; }
h2 { font-size: 1.05rem; color: #38bdf8; }
h3 { font-size: 0.88rem; margin-bottom: 8px; }
.kpis { display: grid; grid-template-columns: repeat(auto-fit, minmax(130px, 1fr)); gap: 8px; }
.kpi { background: #141a29; border: 1px solid #28324b; border-radius: 10px; padding: 10px; }
.kpi span { font-size: 0.68rem; color: #94a3b8; }
.kpi strong { display: block; font-size: 1.2rem; color: #f8fafc; margin-top: 2px; }
.card { background: #141a29; border: 1px solid #28324b; border-radius: 12px; padding: 12px; }
.bars { display: grid; gap: 7px; }
.bar-row { display: grid; grid-template-columns: 76px 1fr 40px; gap: 8px; align-items: center; font-size: 0.76rem; }
.track { height: 8px; background: #0f172a; border-radius: 999px; overflow: hidden; }
.fill { height: 100%; background: linear-gradient(90deg, #38bdf8, #818cf8); border-radius: 999px; }
.tbl-head { display: flex; justify-content: space-between; align-items: center; flex-wrap: wrap; gap: 8px; margin-bottom: 8px; }
.ctrls { display: flex; gap: 6px; }
input, select { background: #0b1220; border: 1px solid #334155; color: #f8fafc; border-radius: 7px; padding: 5px 8px; font-size: 0.74rem; }
table { width: 100%; border-collapse: collapse; font-size: 0.78rem; }
th, td { text-align: left; padding: 6px; border-bottom: 1px solid #1e293b; }
.pill { padding: 2px 7px; border-radius: 999px; font-size: 0.66rem; font-weight: 700; }
.pill.Paid { background: rgba(45, 212, 191, 0.2); color: #5eead4; }
.pill.Pending { background: rgba(245, 158, 11, 0.2); color: #fcd34d; }`,
      starterJs: `const orders = [
  { customer: 'Priya', amount: 2400, status: 'Paid' },
  { customer: 'Rohan', amount: 1850, status: 'Pending' },
  { customer: 'Sneha', amount: 3200, status: 'Paid' },
  { customer: 'Karan', amount: 950, status: 'Pending' }
];
const channels = [
  { label: 'Organic', value: 68 },
  { label: 'Social', value: 42 },
  { label: 'Referral', value: 27 }
];

// TODO 1: KPI cards render karo
// TODO 2: Channels bars render karo
// TODO 3: Search + statusFilter ke saath orders table render karo

console.log('Dashboard starter ready | Orders:', orders.length);`,
      solutionHtml: `<div class="dash">
  <h2>Analytics Overview</h2>
  <div id="kpiGrid" class="kpis"></div>
  <div class="card">
    <h3>Traffic Channels</h3>
    <div id="bars" class="bars"></div>
  </div>
  <div class="card">
    <div class="tbl-head">
      <h3>Recent Orders</h3>
      <div class="ctrls">
        <input id="q" type="search" placeholder="Search customer..." />
        <select id="statusFilter">
          <option value="all">All</option>
          <option value="Paid">Paid</option>
          <option value="Pending">Pending</option>
        </select>
      </div>
    </div>
    <table>
      <thead><tr><th>Customer</th><th>Amount</th><th>Status</th></tr></thead>
      <tbody id="tbody"></tbody>
    </table>
  </div>
</div>`,
      solutionCss: `* { box-sizing: border-box; margin: 0; padding: 0; }
body { font-family: system-ui, sans-serif; background: #0b0e14; color: #f8fafc; padding: 14px; }
.dash { max-width: 640px; margin: 0 auto; display: grid; gap: 12px; }
h2 { font-size: 1.05rem; color: #38bdf8; }
h3 { font-size: 0.88rem; margin-bottom: 8px; }
.kpis { display: grid; grid-template-columns: repeat(auto-fit, minmax(130px, 1fr)); gap: 8px; }
.kpi { background: #141a29; border: 1px solid #28324b; border-radius: 10px; padding: 10px; }
.kpi span { font-size: 0.68rem; color: #94a3b8; }
.kpi strong { display: block; font-size: 1.2rem; color: #f8fafc; margin-top: 2px; }
.card { background: #141a29; border: 1px solid #28324b; border-radius: 12px; padding: 12px; }
.bars { display: grid; gap: 7px; }
.bar-row { display: grid; grid-template-columns: 76px 1fr 40px; gap: 8px; align-items: center; font-size: 0.76rem; }
.track { height: 8px; background: #0f172a; border-radius: 999px; overflow: hidden; }
.fill { height: 100%; background: linear-gradient(90deg, #38bdf8, #818cf8); border-radius: 999px; }
.tbl-head { display: flex; justify-content: space-between; align-items: center; flex-wrap: wrap; gap: 8px; margin-bottom: 8px; }
.ctrls { display: flex; gap: 6px; }
input, select { background: #0b1220; border: 1px solid #334155; color: #f8fafc; border-radius: 7px; padding: 5px 8px; font-size: 0.74rem; }
table { width: 100%; border-collapse: collapse; font-size: 0.78rem; }
th, td { text-align: left; padding: 6px; border-bottom: 1px solid #1e293b; }
.pill { padding: 2px 7px; border-radius: 999px; font-size: 0.66rem; font-weight: 700; }
.pill.Paid { background: rgba(45, 212, 191, 0.2); color: #5eead4; }
.pill.Pending { background: rgba(245, 158, 11, 0.2); color: #fcd34d; }`,
      solutionJs: `const orders = [
  { customer: 'Priya', amount: 2400, status: 'Paid' },
  { customer: 'Rohan', amount: 1850, status: 'Pending' },
  { customer: 'Sneha', amount: 3200, status: 'Paid' },
  { customer: 'Karan', amount: 950, status: 'Pending' }
];
const channels = [
  { label: 'Organic', value: 68 },
  { label: 'Social', value: 42 },
  { label: 'Referral', value: 27 }
];

const kpiGrid = document.getElementById('kpiGrid');
const bars = document.getElementById('bars');
const tbody = document.getElementById('tbody');
const qInput = document.getElementById('q');
const statusFilter = document.getElementById('statusFilter');

function renderKpis() {
  if (!kpiGrid) return;
  let revenue = 0;
  let paidCount = 0;
  for (const o of orders) {
    revenue += o.amount;
    if (o.status === 'Paid') paidCount++;
  }
  const metrics = [
    { label: 'Total Orders', value: String(orders.length) },
    { label: 'Revenue', value: \`Rs.\${revenue}\` },
    { label: 'Paid Orders', value: String(paidCount) },
    { label: 'Conversion', value: \`\${Math.round((paidCount / orders.length) * 100)}%\` }
  ];
  kpiGrid.replaceChildren();
  metrics.forEach((m) => {
    const box = document.createElement('div');
    box.className = 'kpi';
    const s = document.createElement('span'); s.textContent = m.label;
    const v = document.createElement('strong'); v.textContent = m.value;
    box.append(s, v);
    kpiGrid.appendChild(box);
  });
}

function renderBars() {
  if (!bars) return;
  const max = Math.max(...channels.map((c) => c.value));
  bars.replaceChildren();
  channels.forEach((c) => {
    const row = document.createElement('div'); row.className = 'bar-row';
    const lbl = document.createElement('span'); lbl.textContent = c.label;
    const track = document.createElement('div'); track.className = 'track';
    const fill = document.createElement('div'); fill.className = 'fill';
    fill.style.width = \`\${Math.round((c.value / max) * 100)}%\`;
    track.appendChild(fill);
    const val = document.createElement('span'); val.textContent = \`\${c.value}%\`;
    row.append(lbl, track, val);
    bars.appendChild(row);
  });
}

function renderTable() {
  if (!tbody) return;
  const query = (qInput?.value || '').trim().toLowerCase();
  const st = statusFilter?.value || 'all';
  tbody.replaceChildren();
  const visible = orders.filter((o) => {
    if (st !== 'all' && o.status !== st) return false;
    return o.customer.toLowerCase().includes(query);
  });
  visible.forEach((o) => {
    const tr = document.createElement('tr');
    const c = document.createElement('td'); c.textContent = o.customer;
    const a = document.createElement('td'); a.textContent = \`Rs.\${o.amount}\`;
    const s = document.createElement('td');
    const badge = document.createElement('span');
    badge.className = \`pill \${o.status}\`; badge.textContent = o.status;
    s.appendChild(badge);
    tr.append(c, a, s);
    tbody.appendChild(tr);
  });
  console.log(\`Table rendered: \${visible.length}/\${orders.length} rows\`);
}

qInput?.addEventListener('input', renderTable);
statusFilter?.addEventListener('change', renderTable);

renderKpis();
renderBars();
renderTable();`,
    },
    {
      id: 'intermediate',
      slug: 'analytics-dashboard-intermediate',
      title: 'Async Paginated Table & Debounced Search',
      difficulty: 'Intermediate',
      recommendedMode: 'web-studio',
      estimatedMinutes: 35,
      introduction:
        'Ab dynamic API data ke saath full admin table banao: debounced search, column sorting, pagination (`Prev`/`Next`), loading/error states, aur safe storage mein page preferences.',
      realWorldUseCase:
        'Enterprise admin portals hazaron records ko client par paginate/sort/debounce karke responsive UI maintain karte hain.',
      objectives: [
        'Higher-order debounce function se search spam prevent karna.',
        'Slice-based pagination (`page`, `pageSize`) accurately compute karna.',
        'Async data loader with loading + error handling banana.',
      ],
      topics: [
        'Array Methods',
        'Higher-Order Functions',
        'Fetch API Pattern',
        'Async / Await',
        'Promises',
        'JSON',
        'LocalStorage',
        'Modules Pattern',
        'Error Handling',
        'Debounce / Throttle',
      ],
      requirements: [
        'Async `loadMetrics()` se 10 sample user records fetch karo.',
        'Debounced search input (`150ms`) se user/role filter karo.',
        'Column sort button (`score` asc/desc) add karo.',
        'Pagination (`pageSize = 4`) ke saath Prev / Next aur `Page X of Y` dikhao.',
      ],
      expectedOutput:
        'Debounced search, score sorting, aur Prev/Next pagination seamlessly kaam karein; console mein current page aur load timing log ho.',
      hints: [
        '`const start = (page - 1) * pageSize; const rows = filtered.slice(start, start + pageSize);`.',
        'Search query change hone par `page = 1` reset karna mat bhulo!',
      ],
      challenges: [
        'Page size selector (`3`, `5`, `10`) add karo.',
        'Selected sort direction safe storage mein remember karo.',
        'CSV export string console mein generate karo.',
      ],
      completionCriteria: [
        'Async loading state aur debounced search work karta hai.',
        'Sorting aur pagination accurate rows dikhate hain.',
      ],
      starterHtml: `<div class="panel">
  <div class="head">
    <h2>Admin Users Table</h2>
    <input id="search" type="search" placeholder="Debounced search..." />
    <button id="sortBtn" type="button">Sort Score ↓</button>
  </div>
  <div id="state" class="state">Ready</div>
  <table>
    <thead><tr><th>User</th><th>Role</th><th>Score</th></tr></thead>
    <tbody id="tbody"></tbody>
  </table>
  <div class="pager">
    <button id="prevBtn" type="button">Prev</button>
    <span id="pageInfo">Page 1</span>
    <button id="nextBtn" type="button">Next</button>
  </div>
</div>`,
      starterCss: `* { box-sizing: border-box; margin: 0; padding: 0; }
body { font-family: system-ui, sans-serif; background: #0b0e14; color: #f8fafc; padding: 14px; }
.panel { max-width: 580px; margin: 0 auto; background: #141a29; border: 1px solid #28324b; border-radius: 14px; padding: 14px; display: grid; gap: 10px; }
.head { display: flex; flex-wrap: wrap; align-items: center; gap: 8px; }
h2 { font-size: 0.96rem; color: #38bdf8; margin-right: auto; }
input { background: #0b1220; border: 1px solid #334155; color: #f8fafc; border-radius: 7px; padding: 6px 9px; font-size: 0.78rem; }
button { background: #1e293b; color: #f8fafc; border: 1px solid #334155; border-radius: 7px; padding: 6px 10px; font-size: 0.75rem; font-weight: 700; cursor: pointer; }
.state { font-size: 0.74rem; color: #94a3b8; }
table { width: 100%; border-collapse: collapse; font-size: 0.8rem; }
th, td { padding: 7px 6px; border-bottom: 1px solid #1e293b; text-align: left; }
.pager { display: flex; justify-content: space-between; align-items: center; font-size: 0.78rem; }
button:disabled { opacity: 0.4; cursor: not-allowed; }`,
      starterJs: `const MOCK_USERS = [
  { name: 'Aarav', role: 'Admin', score: 94 },
  { name: 'Diya', role: 'Editor', score: 88 },
  { name: 'Kabir', role: 'Viewer', score: 71 },
  { name: 'Meera', role: 'Editor', score: 91 },
  { name: 'Vikram', role: 'Admin', score: 85 },
  { name: 'Neha', role: 'Viewer', score: 79 },
  { name: 'Arjun', role: 'Editor', score: 82 },
  { name: 'Isha', role: 'Viewer', score: 96 }
];

// TODO 1: debounce helper likho
// TODO 2: async loadUsers() implement karo
// TODO 3: sort + pagination (pageSize = 4) wire karo

console.log('Paginated table starter loaded:', MOCK_USERS.length, 'records');`,
      solutionHtml: `<div class="panel">
  <div class="head">
    <h2>Admin Users Table</h2>
    <input id="search" type="search" placeholder="Debounced search..." />
    <button id="sortBtn" type="button">Sort Score ↓</button>
  </div>
  <div id="state" class="state">Ready</div>
  <table>
    <thead><tr><th>User</th><th>Role</th><th>Score</th></tr></thead>
    <tbody id="tbody"></tbody>
  </table>
  <div class="pager">
    <button id="prevBtn" type="button">Prev</button>
    <span id="pageInfo">Page 1</span>
    <button id="nextBtn" type="button">Next</button>
  </div>
</div>`,
      solutionCss: `* { box-sizing: border-box; margin: 0; padding: 0; }
body { font-family: system-ui, sans-serif; background: #0b0e14; color: #f8fafc; padding: 14px; }
.panel { max-width: 580px; margin: 0 auto; background: #141a29; border: 1px solid #28324b; border-radius: 14px; padding: 14px; display: grid; gap: 10px; }
.head { display: flex; flex-wrap: wrap; align-items: center; gap: 8px; }
h2 { font-size: 0.96rem; color: #38bdf8; margin-right: auto; }
input { background: #0b1220; border: 1px solid #334155; color: #f8fafc; border-radius: 7px; padding: 6px 9px; font-size: 0.78rem; }
button { background: #1e293b; color: #f8fafc; border: 1px solid #334155; border-radius: 7px; padding: 6px 10px; font-size: 0.75rem; font-weight: 700; cursor: pointer; }
.state { font-size: 0.74rem; color: #94a3b8; }
table { width: 100%; border-collapse: collapse; font-size: 0.8rem; }
th, td { padding: 7px 6px; border-bottom: 1px solid #1e293b; text-align: left; }
.pager { display: flex; justify-content: space-between; align-items: center; font-size: 0.78rem; }
button:disabled { opacity: 0.4; cursor: not-allowed; }`,
      solutionJs: `const MOCK_USERS = [
  { name: 'Aarav', role: 'Admin', score: 94 },
  { name: 'Diya', role: 'Editor', score: 88 },
  { name: 'Kabir', role: 'Viewer', score: 71 },
  { name: 'Meera', role: 'Editor', score: 91 },
  { name: 'Vikram', role: 'Admin', score: 85 },
  { name: 'Neha', role: 'Viewer', score: 79 },
  { name: 'Arjun', role: 'Editor', score: 82 },
  { name: 'Isha', role: 'Viewer', score: 96 }
];

const debounce = (fn, ms = 150) => {
  let t;
  return (...args) => { clearTimeout(t); t = setTimeout(() => fn(...args), ms); };
};

const fetchUsers = () => new Promise((res) => setTimeout(() => res([...MOCK_USERS]), 180));

let users = [];
let query = '';
let desc = true;
let page = 1;
const pageSize = 4;

const tbody = document.getElementById('tbody');
const stateEl = document.getElementById('state');
const searchEl = document.getElementById('search');
const sortBtn = document.getElementById('sortBtn');
const prevBtn = document.getElementById('prevBtn');
const nextBtn = document.getElementById('nextBtn');
const pageInfo = document.getElementById('pageInfo');

function render() {
  const q = query.trim().toLowerCase();
  const filtered = users
    .filter((u) => u.name.toLowerCase().includes(q) || u.role.toLowerCase().includes(q))
    .sort((a, b) => (desc ? b.score - a.score : a.score - b.score));

  const totalPages = Math.max(1, Math.ceil(filtered.length / pageSize));
  if (page > totalPages) page = totalPages;
  const start = (page - 1) * pageSize;
  const slice = filtered.slice(start, start + pageSize);

  if (tbody) {
    tbody.replaceChildren();
    slice.forEach((u) => {
      const tr = document.createElement('tr');
      [u.name, u.role, String(u.score)].forEach((val) => {
        const td = document.createElement('td');
        td.textContent = val;
        tr.appendChild(td);
      });
      tbody.appendChild(tr);
    });
  }
  if (pageInfo) pageInfo.textContent = \`Page \${page} of \${totalPages} (\${filtered.length} rows)\`;
  if (prevBtn) prevBtn.disabled = page <= 1;
  if (nextBtn) nextBtn.disabled = page >= totalPages;
  if (sortBtn) sortBtn.textContent = desc ? 'Sort Score ↓' : 'Sort Score ↑';
  if (stateEl) stateEl.textContent = \`Loaded \${users.length} users • Showing \${slice.length}\`;
}

searchEl?.addEventListener('input', debounce((e) => {
  query = e.target.value;
  page = 1;
  console.log('Debounced query:', query);
  render();
}, 150));

sortBtn?.addEventListener('click', () => { desc = !desc; render(); });
prevBtn?.addEventListener('click', () => { if (page > 1) { page--; render(); } });
nextBtn?.addEventListener('click', () => { page++; render(); });

(async () => {
  if (stateEl) stateEl.textContent = 'Loading users...';
  try {
    users = await fetchUsers();
    console.log('Async users loaded:', users.length);
    render();
  } catch (err) {
    if (stateEl) stateEl.textContent = 'Failed: ' + err.message;
  }
})();`,
    },
    {
      id: 'advanced',
      slug: 'analytics-dashboard-advanced',
      title: 'Event Loop, Performance & Safe Architecture Lab',
      difficulty: 'Advanced',
      recommendedMode: 'js-focus',
      estimatedMinutes: 45,
      introduction:
        'Senior-level diagnostics lab! Execution Context, Call Stack, Event Loop (Microtask vs Macrotask), `performance.now()` profiling, centralized error boundary, WeakMap GC-friendly caching, aur unit checks execute karo.',
      realWorldUseCase:
        'High-traffic analytics dashboards frame drops, memory leaks aur silent promise errors avoid karne ke liye Event Loop mastery aur centralized telemetry use karte hain.',
      objectives: [
        'Microtask (`Promise.then` / `queueMicrotask`) vs Macrotask (`setTimeout`) FIFO ordering prove karna.',
        '`WeakMap` se memory-leak-free metadata caching demonstrate karna.',
        '`performance.now()` se fast vs slow algorithms benchmark karna.',
        'Centralized `ErrorBoundary` wrapper aur unit test assertions likhna.',
      ],
      topics: [
        'Execution Context',
        'Call Stack',
        'Event Loop',
        'Microtasks & Macrotasks',
        'Memory Management',
        'Garbage Collection',
        'Web Workers Concepts',
        'Performance Optimization',
        'Memory Leak Detection',
        'Security',
        'Unit & Integration Testing',
        'Debugging',
      ],
      requirements: [
        'Event Loop trace run karo aur order verify karo: Sync -> Microtasks -> Macrotask.',
        '`WeakMap` cache example likho jo garbage collection block nahi karta.',
        'Centralized `withErrorBoundary(name, fn)` wrapper likho jo errors capture aur log kare.',
        '10,000 items par O(n) Map lookup vs naive O(n²) benchmark `performance.now()` se measure karo.',
      ],
      expectedOutput:
        'Console mein benchmark timings, centralized error boundary log, unit test PASS lines, aur exact Event Loop FIFO execution trace print ho.',
      hints: [
        '`WeakMap` sirf object keys accept karta hai; jab key object unreachable hota hai to GC entry automatically free kar deta hai.',
        'Web Worker note: Sandbox CSP mein blob/external workers restricted ho sakte hain, isliye heavy CPU work chunking (`setTimeout(..., 0)` slicing) pattern simulate karo.',
      ],
      challenges: [
        'Chunked array processor banao jo 50,000 items ko main thread freeze kiye bina batches mein sum kare.',
        'Custom event listener registry banao jo `disposeAll()` call karke memory leaks roke.',
      ],
      completionCriteria: [
        'Benchmark, WeakMap cache, ErrorBoundary, aur Event Loop order cleanly run hote hain.',
        'Saare assertions PASS hote hain.',
      ],
      starterHtml: `<div class="box"><h3>Performance &amp; Event Loop Lab</h3><p>Open Console to inspect timings &amp; trace.</p></div>`,
      starterCss: `body { font-family: system-ui, sans-serif; background: #0b0e14; color: #f8fafc; padding: 20px; } .box { max-width: 390px; margin: 0 auto; background: #141a29; border: 1px solid #28324b; border-radius: 12px; padding: 16px; }`,
      starterJs: `// Advanced Level: Event Loop + WeakMap GC + Perf + Error Boundary
function withErrorBoundary(label, fn) {
  // TODO 1: try/catch wrapper that returns { ok, value/error }
  return () => fn();
}

// TODO 2: WeakMap cache demo
// TODO 3: performance.now() benchmark (O(n) vs naive search)
// TODO 4: Sync -> queueMicrotask / Promise.then -> setTimeout trace

console.log('Analytics Advanced Lab starter ready!');`,
      solutionHtml: `<div class="box"><h3>Performance &amp; Event Loop Lab</h3><p>Open Console to inspect timings &amp; trace.</p></div>`,
      solutionCss: `body { font-family: system-ui, sans-serif; background: #0b0e14; color: #f8fafc; padding: 20px; } .box { max-width: 390px; margin: 0 auto; background: #141a29; border: 1px solid #28324b; border-radius: 12px; padding: 16px; }`,
      solutionJs: `// 1. Centralized Error Boundary
const errorLog = [];
function withErrorBoundary(label, fn) {
  return (...args) => {
    try {
      return { ok: true, value: fn(...args) };
    } catch (err) {
      errorLog.push({ label, message: err.message });
      console.warn(\`[ErrorBoundary:\${label}] caught:\`, err.message);
      return { ok: false, error: err.message };
    }
  };
}

// 2. GC-Friendly WeakMap Cache (no memory leak when widget objects are dropped)
const statsCache = new WeakMap();
function computeMetric(widget) {
  if (statsCache.has(widget)) return statsCache.get(widget);
  const score = widget.values.reduce((a, b) => a + b, 0);
  statsCache.set(widget, score);
  return score;
}

const sampleWidget = { id: 'rev-chart', values: [120, 240, 360] };
const first = computeMetric(sampleWidget);
const second = computeMetric(sampleWidget);
console.log('WeakMap cache result:', { first, second, cached: first === second });

// 3. Performance Benchmark: O(n) Map lookup vs linear scan
const rows = Array.from({ length: 4000 }, (_, i) => ({ id: i, value: i * 3 }));
const t0 = performance.now();
const index = new Map(rows.map((r) => [r.id, r]));
let foundFast = 0;
for (let i = 0; i < 400; i++) foundFast += index.get(i * 9)?.value ?? 0;
const fastMs = (performance.now() - t0).toFixed(2);

const t1 = performance.now();
let foundSlow = 0;
for (let i = 0; i < 400; i++) foundSlow += rows.find((r) => r.id === i * 9)?.value ?? 0;
const slowMs = (performance.now() - t1).toFixed(2);

console.log(\`Benchmark -> Map O(1): \${fastMs}ms | Array.find O(n): \${slowMs}ms\`);

// 4. Error Boundary + Unit Assertions
const safeDivide = withErrorBoundary('divide', (a, b) => {
  if (b === 0) throw new Error('Division by zero blocked');
  return a / b;
});
const okRes = safeDivide(20, 4);
const badRes = safeDivide(20, 0);
console.log('PASS assertions:', okRes.value === 5 && badRes.ok === false && foundFast === foundSlow);

// 5. Event Loop FIFO Trace (Sync -> Microtasks -> Macrotask)
const trace = [];
trace.push('1. Sync Start');
setTimeout(() => {
  trace.push('4. Macrotask (setTimeout 0ms)');
  console.log('Event Loop Final Order:', trace);
}, 0);
Promise.resolve().then(() => trace.push('3a. Microtask (Promise.then)'));
queueMicrotask(() => trace.push('3b. Microtask (queueMicrotask)'));
trace.push('2. Sync End');`,
    },
  ],
};
