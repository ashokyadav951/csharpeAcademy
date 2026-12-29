import { PlaygroundProject } from '../../models/js-academy.models';

export const TASK_MANAGER_PROJECT: PlaygroundProject = {
  id: 'task-manager',
  slug: 'task-management-application',
  number: 2,
  title: 'Task Management Application',
  shortDescription:
    'Todo list se lekar priority/due-date manager aur OOP + async/await + debounce architecture wala production Task App build karo.',
  category: 'CRUD & State',
  icon: 'bi-check2-square',
  accentColor: '#2dd4bf',
  difficultyRange: 'Beginner → Advanced',
  topicsPreview: ['CRUD & Filters', 'Due Dates & Storage', 'OOP & Async', 'Unit Testing'],
  levels: [
    {
      id: 'basic',
      slug: 'task-manager-basic',
      title: 'Core Todo List & Filters',
      difficulty: 'Beginner',
      recommendedMode: 'web-studio',
      estimatedMinutes: 25,
      introduction:
        'Har developer ka classic milestone: ek clean Task App jisme tasks add, complete, delete, aur All / Pending / Completed filters bilkul smooth kaam karein.',
      realWorldUseCase:
        'Jira, Trello, Notion checklists aur personal reminders mein isi core CRUD + filtering pattern ka daily use hota hai.',
      objectives: [
        'Array of task objects maintain karna.',
        'Loops aur conditions se filtered task list render karna.',
        'Click events se toggle complete aur delete karna.',
      ],
      topics: [
        'Variables',
        'Conditions',
        'Loops',
        'Functions',
        'Arrays',
        'Objects',
        'DOM',
        'Events',
      ],
      requirements: [
        'Har task object mein `{ id, title, done }` rakho.',
        'Add Task form se empty task reject karo aur valid task array mein add karo.',
        'Checkbox / button se `done` status toggle karo.',
        'Delete button se task remove karo.',
        'All / Pending / Completed filter buttons se view switch karo.',
      ],
      expectedOutput:
        'Tasks add, toggle complete (line-through), delete aur filter smoothly kaam karein; console mein action logs dikhein.',
      hints: [
        'Har task ke liye unique id `Date.now() + Math.random()` se bana sakte ho.',
        '`render()` function ko single source of truth banao — har state change ke baad usi ko call karo.',
        'Filter state ko alag variable `activeFilter = "all"` mein store karo.',
      ],
      challenges: [
        '"Clear Completed" button add karo jo saare done tasks remove kare.',
        'Pending task count badge header mein dikhao.',
        'Task double-click par inline rename allow karo.',
      ],
      completionCriteria: [
        'Add, Delete, aur Toggle Complete work karta hai.',
        'All / Pending / Completed filters accurate list dikhate hain.',
        'Zero console errors.',
      ],
      starterHtml: `<div class="todo">
  <h2>Task Manager</h2>
  <form id="taskForm" class="add-row">
    <input id="taskInput" type="text" placeholder="Add a new task..." />
    <button type="submit">Add</button>
  </form>
  <div class="filters">
    <button type="button" data-filter="all" class="active">All</button>
    <button type="button" data-filter="pending">Pending</button>
    <button type="button" data-filter="completed">Completed</button>
  </div>
  <ul id="taskList" class="list"></ul>
</div>`,
      starterCss: `* { box-sizing: border-box; margin: 0; padding: 0; }
body { font-family: system-ui, sans-serif; background: #0b0e14; color: #f8fafc; padding: 16px; }
.todo { max-width: 420px; margin: 0 auto; background: #141a29; border: 1px solid #28324b; border-radius: 14px; padding: 16px; display: grid; gap: 10px; }
h2 { font-size: 1.05rem; }
.add-row { display: flex; gap: 8px; }
input { flex: 1; padding: 8px 10px; border-radius: 8px; border: 1px solid #334155; background: #0b1220; color: #f8fafc; }
button { border: 0; border-radius: 8px; padding: 7px 12px; font-weight: 700; font-size: 0.78rem; cursor: pointer; background: #2dd4bf; color: #0b0e14; }
.filters { display: flex; gap: 6px; }
.filters button { background: #1e293b; color: #cbd5e1; }
.filters button.active { background: #818cf8; color: #0b0e14; }
.list { list-style: none; display: grid; gap: 6px; }
.item { display: flex; align-items: center; justify-content: space-between; gap: 8px; padding: 8px 10px; background: #0f172a; border: 1px solid #243047; border-radius: 8px; font-size: 0.84rem; }
.item.done span { text-decoration: line-through; opacity: 0.55; }
.item button.del { background: transparent; color: #f87171; padding: 2px 6px; }`,
      starterJs: `let tasks = [
  { id: 1, title: 'Revise JS Arrays', done: true },
  { id: 2, title: 'Build Task Manager', done: false }
];
let activeFilter = 'all';

const form = document.getElementById('taskForm');
const input = document.getElementById('taskInput');
const list = document.getElementById('taskList');

function render() {
  if (!list) return;
  list.replaceChildren();
  // TODO 1: activeFilter ke hisaab se tasks filter karo
  // TODO 2: har task ke liye <li> render karo with toggle + delete button
}

// TODO 3: form submit par naya task push karo
// TODO 4: .filters buttons click par activeFilter update karo

render();
console.log('Task starter loaded with', tasks.length, 'tasks');`,
      solutionHtml: `<div class="todo">
  <h2>Task Manager</h2>
  <form id="taskForm" class="add-row">
    <input id="taskInput" type="text" placeholder="Add a new task..." />
    <button type="submit">Add</button>
  </form>
  <div class="filters">
    <button type="button" data-filter="all" class="active">All</button>
    <button type="button" data-filter="pending">Pending</button>
    <button type="button" data-filter="completed">Completed</button>
  </div>
  <ul id="taskList" class="list"></ul>
</div>`,
      solutionCss: `* { box-sizing: border-box; margin: 0; padding: 0; }
body { font-family: system-ui, sans-serif; background: #0b0e14; color: #f8fafc; padding: 16px; }
.todo { max-width: 420px; margin: 0 auto; background: #141a29; border: 1px solid #28324b; border-radius: 14px; padding: 16px; display: grid; gap: 10px; }
h2 { font-size: 1.05rem; }
.add-row { display: flex; gap: 8px; }
input { flex: 1; padding: 8px 10px; border-radius: 8px; border: 1px solid #334155; background: #0b1220; color: #f8fafc; }
button { border: 0; border-radius: 8px; padding: 7px 12px; font-weight: 700; font-size: 0.78rem; cursor: pointer; background: #2dd4bf; color: #0b0e14; }
.filters { display: flex; gap: 6px; }
.filters button { background: #1e293b; color: #cbd5e1; }
.filters button.active { background: #818cf8; color: #0b0e14; }
.list { list-style: none; display: grid; gap: 6px; }
.item { display: flex; align-items: center; justify-content: space-between; gap: 8px; padding: 8px 10px; background: #0f172a; border: 1px solid #243047; border-radius: 8px; font-size: 0.84rem; }
.item.done span { text-decoration: line-through; opacity: 0.55; }
.item label { display: flex; align-items: center; gap: 8px; flex: 1; cursor: pointer; }
.item button.del { background: transparent; color: #f87171; padding: 2px 6px; }`,
      solutionJs: `let tasks = [
  { id: 1, title: 'Revise JS Arrays', done: true },
  { id: 2, title: 'Build Task Manager', done: false }
];
let activeFilter = 'all';

const form = document.getElementById('taskForm');
const input = document.getElementById('taskInput');
const list = document.getElementById('taskList');
const filterButtons = document.querySelectorAll('[data-filter]');

function getVisibleTasks() {
  const result = [];
  for (let i = 0; i < tasks.length; i++) {
    const t = tasks[i];
    if (activeFilter === 'pending' && t.done) continue;
    if (activeFilter === 'completed' && !t.done) continue;
    result.push(t);
  }
  return result;
}

function render() {
  if (!list) return;
  list.replaceChildren();
  const visible = getVisibleTasks();
  for (const t of visible) {
    const li = document.createElement('li');
    li.className = 'item' + (t.done ? ' done' : '');

    const label = document.createElement('label');
    const cb = document.createElement('input');
    cb.type = 'checkbox';
    cb.checked = t.done;
    cb.addEventListener('change', () => {
      t.done = cb.checked;
      console.log('Toggled:', t.title, '->', t.done ? 'Done' : 'Pending');
      render();
    });
    const text = document.createElement('span');
    text.textContent = t.title;
    label.append(cb, text);

    const del = document.createElement('button');
    del.type = 'button';
    del.className = 'del';
    del.textContent = 'Delete';
    del.addEventListener('click', () => {
      tasks = tasks.filter((item) => item.id !== t.id);
      console.log('Deleted:', t.title);
      render();
    });

    li.append(label, del);
    list.appendChild(li);
  }
}

if (form) {
  form.addEventListener('submit', (e) => {
    e.preventDefault();
    const title = input.value.trim();
    if (!title) return;
    tasks.push({ id: Date.now() + Math.random(), title, done: false });
    input.value = '';
    console.log('Added task:', title, '| Total:', tasks.length);
    render();
  });
}

filterButtons.forEach((btn) => {
  btn.addEventListener('click', () => {
    activeFilter = btn.dataset.filter;
    filterButtons.forEach((b) => b.classList.toggle('active', b === btn));
    console.log('Filter:', activeFilter);
    render();
  });
});

render();
console.log('Task Manager ready | Total:', tasks.length);`,
    },
    {
      id: 'intermediate',
      slug: 'task-manager-intermediate',
      title: 'Priority, Search & Due Dates',
      difficulty: 'Intermediate',
      recommendedMode: 'web-studio',
      estimatedMinutes: 35,
      introduction:
        'Task Manager ko pro-level utility banao: Priority tags (`High`/`Medium`/`Low`), Categories, Due Dates, live Search, Edit mode, aur sandbox-safe LocalStorage persistence.',
      realWorldUseCase:
        'Linear aur Asana jaise tools mein multi-criteria filtering, due date overdue warnings, aur instant search core productivity features hain.',
      objectives: [
        'Date comparisons se overdue tasks detect karna.',
        'Search + Priority + Category multi-filter array pipelines likhna.',
        'Event delegation aur safe JSON storage persistence implement karna.',
      ],
      topics: [
        'Array Methods',
        'LocalStorage',
        'JSON',
        'Destructuring',
        'Spread Operator',
        'ES Modules Pattern',
        'Event Delegation',
        'Date Handling',
      ],
      requirements: [
        'Task schema: `{ id, title, priority, category, dueDate, done }`.',
        'Live search input se case-insensitive title match karo.',
        'Overdue check likho (`dueDate < today && !done`).',
        'Edit button se task title update karo aur safe storage mein save karo.',
      ],
      expectedOutput:
        'Search box, priority badges, overdue highlights, aur task edits bina reload ke live update aur save hon.',
      hints: [
        'Aaj ki ISO date string `new Date().toISOString().slice(0, 10)` se milti hai, jo `<input type="date">` format (`YYYY-MM-DD`) se match karti hai.',
        'Event delegation mein `e.target.closest("button")` aur `btn.dataset.action` use karo (`toggle`, `edit`, `delete`).',
      ],
      challenges: [
        'Tasks ko priority order (`High -> Medium -> Low`) mein sort karo.',
        'Category filter dropdown (`All`, `Work`, `Study`, `Personal`) add karo.',
        'Total overdue count summary badge mein dikhao.',
      ],
      completionCriteria: [
        'Search + priority + due date display work karta hai.',
        'Task edit aur delete event delegation se kaam karta hai.',
        'Data safe storage mein persist hota hai.',
      ],
      starterHtml: `<div class="app">
  <div class="top">
    <h2>Smart Task Workspace</h2>
    <input id="searchInput" type="search" placeholder="Search tasks..." />
  </div>
  <form id="taskForm" class="form-grid">
    <input id="titleInput" type="text" placeholder="Task title" required />
    <select id="priorityInput">
      <option value="high">High</option>
      <option value="medium" selected>Medium</option>
      <option value="low">Low</option>
    </select>
    <select id="categoryInput">
      <option value="Study">Study</option>
      <option value="Work">Work</option>
      <option value="Personal">Personal</option>
    </select>
    <input id="dueInput" type="date" />
    <button type="submit">Save Task</button>
  </form>
  <ul id="taskList" class="list"></ul>
</div>`,
      starterCss: `* { box-sizing: border-box; margin: 0; padding: 0; }
body { font-family: system-ui, sans-serif; background: #0b0e14; color: #f8fafc; padding: 14px; }
.app { max-width: 560px; margin: 0 auto; background: #141a29; border: 1px solid #28324b; border-radius: 14px; padding: 16px; display: grid; gap: 12px; }
.top { display: flex; justify-content: space-between; align-items: center; gap: 8px; flex-wrap: wrap; }
.form-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(110px, 1fr)); gap: 8px; }
input, select { padding: 7px 9px; border-radius: 8px; border: 1px solid #334155; background: #0b1220; color: #f8fafc; font-size: 0.78rem; }
button { border: 0; border-radius: 8px; padding: 7px 12px; font-weight: 700; font-size: 0.76rem; cursor: pointer; background: #2dd4bf; color: #0b0e14; }
.list { list-style: none; display: grid; gap: 6px; }
.row { display: flex; justify-content: space-between; align-items: center; gap: 8px; padding: 9px 10px; background: #0f172a; border: 1px solid #243047; border-radius: 10px; font-size: 0.82rem; }
.row.overdue { border-color: #ef4444; }
.meta { font-size: 0.7rem; color: #94a3b8; display: flex; gap: 6px; margin-top: 2px; }
.prio { padding: 1px 6px; border-radius: 999px; font-weight: 700; text-transform: uppercase; font-size: 0.62rem; }
.prio.high { background: rgba(239, 68, 68, 0.25); color: #fca5a5; }
.prio.medium { background: rgba(245, 158, 11, 0.25); color: #fcd34d; }
.prio.low { background: rgba(45, 212, 191, 0.2); color: #5eead4; }
.acts { display: flex; gap: 4px; }
.acts button { padding: 3px 7px; background: #1e293b; color: #cbd5e1; }`,
      starterJs: `const today = new Date().toISOString().slice(0, 10);
let tasks = [
  { id: 1, title: 'Finish Async Module', priority: 'high', category: 'Study', dueDate: today, done: false },
  { id: 2, title: 'Refactor Utils', priority: 'medium', category: 'Work', dueDate: '2025-01-01', done: false }
];

// TODO 1: Safe storage helper add karo
// TODO 2: Search + Overdue check ke saath render() likho
// TODO 3: Event delegation se toggle / edit / delete handle karo

console.log('Smart Tasks starter loaded:', tasks.length);`,
      solutionHtml: `<div class="app">
  <div class="top">
    <h2>Smart Task Workspace</h2>
    <input id="searchInput" type="search" placeholder="Search tasks..." />
  </div>
  <form id="taskForm" class="form-grid">
    <input id="titleInput" type="text" placeholder="Task title" required />
    <select id="priorityInput">
      <option value="high">High</option>
      <option value="medium" selected>Medium</option>
      <option value="low">Low</option>
    </select>
    <select id="categoryInput">
      <option value="Study">Study</option>
      <option value="Work">Work</option>
      <option value="Personal">Personal</option>
    </select>
    <input id="dueInput" type="date" />
    <button type="submit">Save Task</button>
  </form>
  <ul id="taskList" class="list"></ul>
</div>`,
      solutionCss: `* { box-sizing: border-box; margin: 0; padding: 0; }
body { font-family: system-ui, sans-serif; background: #0b0e14; color: #f8fafc; padding: 14px; }
.app { max-width: 560px; margin: 0 auto; background: #141a29; border: 1px solid #28324b; border-radius: 14px; padding: 16px; display: grid; gap: 12px; }
.top { display: flex; justify-content: space-between; align-items: center; gap: 8px; flex-wrap: wrap; }
.form-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(110px, 1fr)); gap: 8px; }
input, select { padding: 7px 9px; border-radius: 8px; border: 1px solid #334155; background: #0b1220; color: #f8fafc; font-size: 0.78rem; }
button { border: 0; border-radius: 8px; padding: 7px 12px; font-weight: 700; font-size: 0.76rem; cursor: pointer; background: #2dd4bf; color: #0b0e14; }
.list { list-style: none; display: grid; gap: 6px; }
.row { display: flex; justify-content: space-between; align-items: center; gap: 8px; padding: 9px 10px; background: #0f172a; border: 1px solid #243047; border-radius: 10px; font-size: 0.82rem; }
.row.overdue { border-color: #ef4444; }
.row.done .title { text-decoration: line-through; opacity: 0.55; }
.meta { font-size: 0.7rem; color: #94a3b8; display: flex; gap: 6px; margin-top: 2px; align-items: center; }
.prio { padding: 1px 6px; border-radius: 999px; font-weight: 700; text-transform: uppercase; font-size: 0.62rem; }
.prio.high { background: rgba(239, 68, 68, 0.25); color: #fca5a5; }
.prio.medium { background: rgba(245, 158, 11, 0.25); color: #fcd34d; }
.prio.low { background: rgba(45, 212, 191, 0.2); color: #5eead4; }
.acts { display: flex; gap: 4px; }
.acts button { padding: 3px 7px; background: #1e293b; color: #cbd5e1; }`,
      solutionJs: `const createStore = () => {
  const mem = new Map();
  return {
    get: (k) => { try { return localStorage.getItem(k); } catch { return mem.get(k) ?? null; } },
    set: (k, v) => { try { localStorage.setItem(k, v); } catch { mem.set(k, v); } }
  };
};

const storage = createStore();
const KEY = 'smart_tasks_v1';
const today = new Date().toISOString().slice(0, 10);

const seed = [
  { id: 1, title: 'Finish Async Module', priority: 'high', category: 'Study', dueDate: today, done: false },
  { id: 2, title: 'Refactor Utils', priority: 'medium', category: 'Work', dueDate: '2025-01-01', done: false }
];

let tasks = (() => {
  try { return JSON.parse(storage.get(KEY)) || seed; }
  catch { return seed; }
})();
let searchQuery = '';
let editingId = null;

const save = () => storage.set(KEY, JSON.stringify(tasks));
const isOverdue = ({ dueDate, done }) => Boolean(dueDate) && dueDate < today && !done;

const list = document.getElementById('taskList');
const form = document.getElementById('taskForm');
const titleInput = document.getElementById('titleInput');
const priorityInput = document.getElementById('priorityInput');
const categoryInput = document.getElementById('categoryInput');
const dueInput = document.getElementById('dueInput');
const searchInput = document.getElementById('searchInput');

function render() {
  if (!list) return;
  const q = searchQuery.toLowerCase();
  const visible = tasks.filter((t) => t.title.toLowerCase().includes(q));
  list.replaceChildren();
  visible.forEach((t) => {
    const overdue = isOverdue(t);
    const li = document.createElement('li');
    li.className = \`row\${t.done ? ' done' : ''}\${overdue ? ' overdue' : ''}\`;
    li.dataset.id = String(t.id);

    const left = document.createElement('div');
    const title = document.createElement('div');
    title.className = 'title';
    title.textContent = t.title;
    const meta = document.createElement('div');
    meta.className = 'meta';
    const prio = document.createElement('span');
    prio.className = \`prio \${t.priority}\`;
    prio.textContent = t.priority;
    const cat = document.createElement('span');
    cat.textContent = \`\${t.category}\${t.dueDate ? ' • Due ' + t.dueDate : ''}\${overdue ? ' (Overdue)' : ''}\`;
    meta.append(prio, cat);
    left.append(title, meta);

    const acts = document.createElement('div');
    acts.className = 'acts';
    [
      { label: t.done ? 'Undo' : 'Done', action: 'toggle' },
      { label: 'Edit', action: 'edit' },
      { label: 'Del', action: 'delete' }
    ].forEach(({ label, action }) => {
      const b = document.createElement('button');
      b.type = 'button';
      b.dataset.action = action;
      b.textContent = label;
      acts.appendChild(b);
    });
    li.append(left, acts);
    list.appendChild(li);
  });
}

if (form) {
  form.addEventListener('submit', (e) => {
    e.preventDefault();
    const title = titleInput.value.trim();
    if (!title) return;
    const payload = {
      title,
      priority: priorityInput.value,
      category: categoryInput.value,
      dueDate: dueInput.value || today
    };
    if (editingId !== null) {
      tasks = tasks.map((t) => (t.id === editingId ? { ...t, ...payload } : t));
      editingId = null;
      console.log('Updated task:', title);
    } else {
      tasks = [{ id: Date.now(), ...payload, done: false }, ...tasks];
      console.log('Created task:', title);
    }
    save();
    form.reset();
    render();
  });
}

if (list) {
  list.addEventListener('click', (e) => {
    const btn = e.target.closest('button[data-action]');
    if (!btn) return;
    const id = Number(btn.closest('li').dataset.id);
    const { action } = btn.dataset;
    if (action === 'toggle') {
      tasks = tasks.map((t) => (t.id === id ? { ...t, done: !t.done } : t));
    } else if (action === 'delete') {
      tasks = tasks.filter((t) => t.id !== id);
    } else if (action === 'edit') {
      const found = tasks.find((t) => t.id === id);
      if (found) {
        editingId = found.id;
        titleInput.value = found.title;
        priorityInput.value = found.priority;
        categoryInput.value = found.category;
        dueInput.value = found.dueDate;
      }
    }
    save();
    render();
  });
}

if (searchInput) {
  searchInput.addEventListener('input', (e) => {
    searchQuery = e.target.value;
    render();
  });
}

render();
console.log('Smart Tasks ready | Overdue:', tasks.filter(isOverdue).length);`,
    },
    {
      id: 'advanced',
      slug: 'task-manager-advanced',
      title: 'Async Task Service & Unit Tests',
      difficulty: 'Advanced',
      recommendedMode: 'js-focus',
      estimatedMinutes: 45,
      introduction:
        'Enterprise Task Engine architect karo: OOP `Task` aur `TaskService` classes, async/await simulated API operations, debounce search utility, error handling, aur lightweight unit test assertions.',
      realWorldUseCase:
        'Large web apps UI components ko service layer se alag rakhte hain aur unit tests se business logic verify karte hain.',
      objectives: [
        'Repository / Service design pattern implement karna.',
        'Async/await + Promises se error-safe CRUD likhna.',
        'Debounce & Throttle helpers banana.',
        'Zero-dependency unit test runner likhkar core methods test karna.',
      ],
      topics: [
        'Classes & OOP',
        'Closures',
        'Async / Await',
        'Promises',
        'Error Handling',
        'Debounce & Throttle',
        'Design Patterns',
        'Clean Architecture',
        'Unit Testing',
      ],
      requirements: [
        '`TaskService` class banao with `addAsync()`, `toggleAsync()`, `getStats()`.',
        'Empty title par custom error throw karo.',
        '`debounce(fn, delay)` closure implement karo.',
        'Minimum 3 unit test assertions (`assertEqual`) chalao aur pass/fail print karo.',
      ],
      expectedOutput:
        'Console mein task dashboard stats, debounced search log, aur saare Unit Tests PASS output dikhna chahiye.',
      hints: [
        '`debounce` ke andar `let timer;` closure rakho — har nayi call par `clearTimeout(timer)` karke fresh `setTimeout` schedule karo.',
        'Async delay helper: `const wait = (ms) => new Promise((r) => setTimeout(r, ms));`.',
      ],
      challenges: [
        'Throttle utility add karo (`throttle(fn, interval)`).',
        'Optimistic update + rollback on error implement karo.',
        'Bulk `completeAllAsync()` Promise.all se run karo.',
      ],
      completionCriteria: [
        'TaskService async methods work cleanly.',
        'Dashboard stats accurately calculate hote hain.',
        'Saare unit tests PASS hote hain.',
      ],
      starterHtml: `<div class="box"><h3>Async Task Engine</h3><p>Check Console for stats &amp; unit tests.</p></div>`,
      starterCss: `body { font-family: system-ui, sans-serif; background: #0b0e14; color: #f8fafc; padding: 20px; } .box { max-width: 360px; margin: 0 auto; background: #141a29; border: 1px solid #28324b; border-radius: 12px; padding: 16px; }`,
      starterJs: `// Advanced Level: OOP + Async/Await + Debounce + Unit Tests
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

function debounce(fn, delay = 150) {
  let timer;
  // TODO 1: clearTimeout + setTimeout closure return karo
  return (...args) => fn(...args);
}

class TaskService {
  #items = [];
  async add(title, priority = 'medium') {
    await wait(30);
    // TODO 2: Validate title & push new task
  }
  getStats() {
    // TODO 3: { total, completed, pending } return karo
    return { total: this.#items.length, completed: 0, pending: 0 };
  }
}

async function runTests() {
  const svc = new TaskService();
  console.log('Add tests here using assertEqual()!');
}
runTests();`,
      solutionHtml: `<div class="box"><h3>Async Task Engine</h3><p>Check Console for stats, debounce &amp; unit test results.</p></div>`,
      solutionCss: `body { font-family: system-ui, sans-serif; background: #0b0e14; color: #f8fafc; padding: 20px; } .box { max-width: 360px; margin: 0 auto; background: #141a29; border: 1px solid #28324b; border-radius: 12px; padding: 16px; }`,
      solutionJs: `const wait = (ms) => new Promise((r) => setTimeout(r, ms));

function debounce(fn, delay = 120) {
  let timer;
  return (...args) => {
    clearTimeout(timer);
    timer = setTimeout(() => fn(...args), delay);
  };
}

class TaskValidationError extends Error {
  constructor(msg) { super(msg); this.name = 'TaskValidationError'; }
}

class TaskService {
  #items = [];
  #seq = 1;

  async add(title, priority = 'medium') {
    await wait(25);
    const clean = String(title ?? '').trim();
    if (clean.length < 3) throw new TaskValidationError('Title must be at least 3 chars.');
    const task = { id: this.#seq++, title: clean, priority, done: false };
    this.#items = [...this.#items, task];
    return { ...task };
  }

  async toggle(id) {
    await wait(15);
    const found = this.#items.find((t) => t.id === id);
    if (!found) throw new Error(\`Task \${id} not found\`);
    this.#items = this.#items.map((t) => (t.id === id ? { ...t, done: !t.done } : t));
    return this.#items.find((t) => t.id === id);
  }

  search(query) {
    const q = query.trim().toLowerCase();
    return this.#items.filter((t) => t.title.toLowerCase().includes(q));
  }

  getStats() {
    const total = this.#items.length;
    const completed = this.#items.filter((t) => t.done).length;
    return { total, completed, pending: total - completed };
  }
}

function assertEqual(name, actual, expected) {
  const pass = JSON.stringify(actual) === JSON.stringify(expected);
  console[pass ? 'log' : 'error'](\`\${pass ? 'PASS' : 'FAIL'}: \${name}\`, pass ? '' : { actual, expected });
}

async function main() {
  const svc = new TaskService();
  const t1 = await svc.add('Write unit tests', 'high');
  await svc.add('Deploy staging build', 'medium');
  await svc.toggle(t1.id);

  assertEqual('Stats after toggle', svc.getStats(), { total: 2, completed: 1, pending: 1 });
  assertEqual('Search finds unit task', svc.search('unit').length, 1);

  try {
    await svc.add('Hi');
    console.error('FAIL: Validation should throw');
  } catch (err) {
    assertEqual('Rejects short title', err.name, 'TaskValidationError');
  }

  const debouncedLog = debounce((q) => console.log('Debounced search:', q, '-> matches:', svc.search(q).length), 80);
  debouncedLog('u');
  debouncedLog('un');
  debouncedLog('unit');
  console.log('Dashboard Stats:', svc.getStats());
}

main();`,
    },
  ],
};
