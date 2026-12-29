import { PlaygroundProject } from '../../models/js-academy.models';

export const PROFILE_PORTFOLIO_PROJECT: PlaygroundProject = {
  id: 'profile-portfolio',
  slug: 'interactive-profile-portfolio',
  number: 1,
  title: 'Interactive Profile & Portfolio',
  shortDescription:
    'Ek simple developer profile card se shuru karke dynamic skills manager, LocalStorage persistence, aur modular OOP portfolio architecture banao.',
  category: 'UI & Architecture',
  icon: 'bi-person-badge-fill',
  accentColor: '#818cf8',
  difficultyRange: 'Beginner → Advanced',
  topicsPreview: ['DOM & Events', 'Arrays & LocalStorage', 'Closures & OOP', 'XSS Safety'],
  levels: [
    {
      id: 'basic',
      slug: 'profile-portfolio-basic',
      title: 'Profile Card Essentials',
      difficulty: 'Beginner',
      recommendedMode: 'web-studio',
      estimatedMinutes: 25,
      introduction:
        'Is Basic level mein aap apna pehla interactive Developer Profile Card banayenge — jahan user naam, bio, theme aur extra info dynamically update kar sakta hai bina page reload kiye.',
      realWorldUseCase:
        'LinkedIn, GitHub profile card, aur personal portfolio sites mein instant inline profile editing aur theme toggle har jagah use hota hai.',
      objectives: [
        'let aur const ka sahi use karke profile state manage karna.',
        'DOM selection (getElementById) aur textContent se UI safely update karna.',
        'Click events aur basic form validation implement karna.',
        'Template literals se formatted profile summary log karna.',
      ],
      topics: [
        'Variables (let, const)',
        'Data Types',
        'Operators',
        'Strings & Template Literals',
        'Functions',
        'Objects',
        'DOM Selection & Manipulation',
        'Click Events',
        'Basic Form Validation',
      ],
      requirements: [
        'Profile data ko ek JavaScript object mein store karo (`name`, `bio`, `role`, `followers`, `showExtra`).',
        'Update button click par input fields validate karo (name kam se kam 2 characters ka ho).',
        'Valid input hone par card ke naam aur bio ko `textContent` se update karo.',
        'Theme toggle button se card par `light` class toggle karo.',
        'Show/Hide Info button se extra details section ko toggle karo aur button label badlo.',
      ],
      expectedOutput:
        'Update Profile par validation error (agar khali ho) ya updated naam/bio card mein dikhe; Theme button se card dark/light badle; More Info button extra details show/hide kare. Console: "Profile updated: <Name>" aur theme status log ho.',
      hints: [
        'Input ki value `.trim()` karke check karo ki `name.length < 2` to nahi hai.',
        '`classList.toggle("light")` return karta hai boolean (`true` agar class add hui, `false` agar remove).',
        '`hidden` attribute ya `classList.toggle("d-none")` se extra details safely show/hide kar sakte ho.',
      ],
      challenges: [
        'Bio ke liye 120 characters ki maximum limit lagao aur remaining count dikhao.',
        'Ek "Reset Profile" button add karo jo initial object values restore kare.',
        'Followers count par "+1 Follow" toggle add karo.',
      ],
      completionCriteria: [
        'Profile naam aur bio validate hokar card par update hota hai.',
        'Theme toggle card appearance switch karta hai.',
        'Extra info section button se show/hide hota hai.',
        'Code bina runtime error ke Run hota hai.',
      ],
      starterHtml: `<div id="card" class="profile-card">
  <div class="avatar" id="avatar">AS</div>
  <h2 id="profileName">Aarav Sharma</h2>
  <p id="profileBio" class="bio">Frontend learner building real JavaScript apps in Hinglish.</p>

  <div id="extraInfo" class="extra hidden">
    <span><strong>Role:</strong> JS Developer</span>
    <span><strong>Location:</strong> Bengaluru, IN</span>
  </div>

  <div class="btn-row">
    <button id="toggleInfoBtn" type="button" class="ghost">Show Details</button>
    <button id="themeBtn" type="button" class="ghost">Light Theme</button>
  </div>

  <form id="profileForm" class="edit-form" novalidate>
    <input id="nameInput" type="text" placeholder="Enter profile name" value="Aarav Sharma" />
    <input id="bioInput" type="text" placeholder="Enter short bio" value="Frontend learner building real JavaScript apps in Hinglish." />
    <p id="formError" class="error hidden"></p>
    <button type="submit" class="primary">Update Profile</button>
  </form>
</div>`,
      starterCss: `* { box-sizing: border-box; margin: 0; padding: 0; }
body {
  min-height: 100vh; display: grid; place-items: center; padding: 16px;
  font-family: system-ui, sans-serif; background: #0b0e14; color: #f8fafc;
}
.profile-card {
  width: 100%; max-width: 340px; padding: 20px; border-radius: 16px;
  background: #151b2b; border: 1px solid #2b354f; text-align: center;
  transition: background 0.2s, color 0.2s, border-color 0.2s;
}
.profile-card.light { background: #f8fafc; color: #0f172a; border-color: #cbd5e1; }
.avatar {
  width: 56px; height: 56px; margin: 0 auto 10px; border-radius: 14px;
  display: grid; place-items: center; font-weight: 800; font-size: 1.15rem;
  background: linear-gradient(135deg, #818cf8, #2dd4bf); color: #0b0e14;
}
.bio { font-size: 0.84rem; opacity: 0.82; margin: 6px 0 12px; line-height: 1.4; }
.extra {
  display: grid; gap: 4px; padding: 10px; margin-bottom: 12px; font-size: 0.78rem;
  border-radius: 10px; background: rgba(129, 140, 248, 0.12);
}
.btn-row { display: grid; grid-template-columns: 1fr 1fr; gap: 8px; margin-bottom: 12px; }
button {
  border: 0; border-radius: 8px; padding: 8px 10px; font-weight: 700;
  font-size: 0.78rem; cursor: pointer;
}
button.ghost { background: #26314a; color: #f1f5f9; }
.profile-card.light button.ghost { background: #e2e8f0; color: #0f172a; }
button.primary { background: #818cf8; color: #0b0e14; width: 100%; margin-top: 4px; }
.edit-form { display: grid; gap: 8px; text-align: left; }
input {
  width: 100%; padding: 8px 10px; border-radius: 8px;
  border: 1px solid #334155; background: #0f172a; color: #f8fafc; font-size: 0.8rem;
}
.profile-card.light input { background: #ffffff; color: #0f172a; border-color: #cbd5e1; }
.error { font-size: 0.75rem; color: #f87171; }
.hidden { display: none !important; }`,
      starterJs: `// Basic Level: Interactive Profile Card
const profile = {
  name: 'Aarav Sharma',
  bio: 'Frontend learner building real JavaScript apps in Hinglish.',
  isLight: false,
  showExtra: false
};

const card = document.getElementById('card');
const profileName = document.getElementById('profileName');
const profileBio = document.getElementById('profileBio');
const avatar = document.getElementById('avatar');
const extraInfo = document.getElementById('extraInfo');
const toggleInfoBtn = document.getElementById('toggleInfoBtn');
const themeBtn = document.getElementById('themeBtn');
const form = document.getElementById('profileForm');
const nameInput = document.getElementById('nameInput');
const bioInput = document.getElementById('bioInput');
const formError = document.getElementById('formError');

// TODO 1: Ek helper function banao getInitials(fullName) jo "Aarav Sharma" -> "AS" return kare.
function getInitials(fullName) {
  return fullName.trim().slice(0, 2).toUpperCase() || 'JS';
}

// TODO 2: Form submit par validate karo (name >= 2 chars, bio >= 5 chars)
// aur profile object + DOM ko update karo.
if (form) {
  form.addEventListener('submit', (e) => {
    e.preventDefault();
    const nextName = nameInput.value.trim();
    const nextBio = bioInput.value.trim();
    console.log('Form submitted:', nextName, '|', nextBio);
    // Validation aur UI update yahan complete karo
  });
}

// TODO 3: toggleInfoBtn click par extraInfo show/hide karo.
// TODO 4: themeBtn click par card.classList.toggle('light') lagao.

console.log(\`Starter ready for \${profile.name} (\${getInitials(profile.name)})\`);`,
      solutionHtml: `<div id="card" class="profile-card">
  <div class="avatar" id="avatar">AS</div>
  <h2 id="profileName">Aarav Sharma</h2>
  <p id="profileBio" class="bio">Frontend learner building real JavaScript apps in Hinglish.</p>

  <div id="extraInfo" class="extra hidden">
    <span><strong>Role:</strong> JS Developer</span>
    <span><strong>Location:</strong> Bengaluru, IN</span>
  </div>

  <div class="btn-row">
    <button id="toggleInfoBtn" type="button" class="ghost">Show Details</button>
    <button id="themeBtn" type="button" class="ghost">Light Theme</button>
  </div>

  <form id="profileForm" class="edit-form" novalidate>
    <input id="nameInput" type="text" placeholder="Enter profile name" value="Aarav Sharma" />
    <input id="bioInput" type="text" placeholder="Enter short bio" value="Frontend learner building real JavaScript apps in Hinglish." />
    <p id="formError" class="error hidden"></p>
    <button type="submit" class="primary">Update Profile</button>
  </form>
</div>`,
      solutionCss: `* { box-sizing: border-box; margin: 0; padding: 0; }
body {
  min-height: 100vh; display: grid; place-items: center; padding: 16px;
  font-family: system-ui, sans-serif; background: #0b0e14; color: #f8fafc;
}
.profile-card {
  width: 100%; max-width: 340px; padding: 20px; border-radius: 16px;
  background: #151b2b; border: 1px solid #2b354f; text-align: center;
  transition: background 0.2s, color 0.2s, border-color 0.2s;
}
.profile-card.light { background: #f8fafc; color: #0f172a; border-color: #cbd5e1; }
.avatar {
  width: 56px; height: 56px; margin: 0 auto 10px; border-radius: 14px;
  display: grid; place-items: center; font-weight: 800; font-size: 1.15rem;
  background: linear-gradient(135deg, #818cf8, #2dd4bf); color: #0b0e14;
}
.bio { font-size: 0.84rem; opacity: 0.82; margin: 6px 0 12px; line-height: 1.4; }
.extra {
  display: grid; gap: 4px; padding: 10px; margin-bottom: 12px; font-size: 0.78rem;
  border-radius: 10px; background: rgba(129, 140, 248, 0.12);
}
.btn-row { display: grid; grid-template-columns: 1fr 1fr; gap: 8px; margin-bottom: 12px; }
button {
  border: 0; border-radius: 8px; padding: 8px 10px; font-weight: 700;
  font-size: 0.78rem; cursor: pointer;
}
button.ghost { background: #26314a; color: #f1f5f9; }
.profile-card.light button.ghost { background: #e2e8f0; color: #0f172a; }
button.primary { background: #818cf8; color: #0b0e14; width: 100%; margin-top: 4px; }
.edit-form { display: grid; gap: 8px; text-align: left; }
input {
  width: 100%; padding: 8px 10px; border-radius: 8px;
  border: 1px solid #334155; background: #0f172a; color: #f8fafc; font-size: 0.8rem;
}
.profile-card.light input { background: #ffffff; color: #0f172a; border-color: #cbd5e1; }
.error { font-size: 0.75rem; color: #f87171; }
.hidden { display: none !important; }`,
      solutionJs: `const profile = {
  name: 'Aarav Sharma',
  bio: 'Frontend learner building real JavaScript apps in Hinglish.',
  isLight: false,
  showExtra: false
};

const card = document.getElementById('card');
const profileName = document.getElementById('profileName');
const profileBio = document.getElementById('profileBio');
const avatar = document.getElementById('avatar');
const extraInfo = document.getElementById('extraInfo');
const toggleInfoBtn = document.getElementById('toggleInfoBtn');
const themeBtn = document.getElementById('themeBtn');
const form = document.getElementById('profileForm');
const nameInput = document.getElementById('nameInput');
const bioInput = document.getElementById('bioInput');
const formError = document.getElementById('formError');

function getInitials(fullName) {
  const parts = fullName.trim().split(/\\s+/).filter(Boolean);
  if (parts.length === 0) return 'JS';
  if (parts.length === 1) return parts[0].slice(0, 2).toUpperCase();
  return (parts[0][0] + parts[parts.length - 1][0]).toUpperCase();
}

function renderProfile() {
  if (!profileName || !profileBio || !avatar) return;
  profileName.textContent = profile.name;
  profileBio.textContent = profile.bio;
  avatar.textContent = getInitials(profile.name);
  if (extraInfo && toggleInfoBtn) {
    extraInfo.classList.toggle('hidden', !profile.showExtra);
    toggleInfoBtn.textContent = profile.showExtra ? 'Hide Details' : 'Show Details';
  }
  if (card && themeBtn) {
    card.classList.toggle('light', profile.isLight);
    themeBtn.textContent = profile.isLight ? 'Dark Theme' : 'Light Theme';
  }
}

if (form) {
  form.addEventListener('submit', (e) => {
    e.preventDefault();
    const nextName = nameInput.value.trim();
    const nextBio = bioInput.value.trim();

    if (nextName.length < 2) {
      formError.textContent = 'Name kam se kam 2 characters ka hona chahiye.';
      formError.classList.remove('hidden');
      return;
    }
    if (nextBio.length < 5) {
      formError.textContent = 'Bio kam se kam 5 characters ka likho.';
      formError.classList.remove('hidden');
      return;
    }

    formError.classList.add('hidden');
    profile.name = nextName;
    profile.bio = nextBio;
    renderProfile();
    console.log(\`Profile updated: \${profile.name} (\${getInitials(profile.name)})\`);
  });
}

if (toggleInfoBtn) {
  toggleInfoBtn.addEventListener('click', () => {
    profile.showExtra = !profile.showExtra;
    renderProfile();
    console.log('Extra info visible:', profile.showExtra);
  });
}

if (themeBtn) {
  themeBtn.addEventListener('click', () => {
    profile.isLight = !profile.isLight;
    renderProfile();
    console.log('Theme changed to:', profile.isLight ? 'Light' : 'Dark');
  });
}

renderProfile();
console.log(\`Profile ready: \${profile.name} | Role: JS Developer\`);`,
    },
    {
      id: 'intermediate',
      slug: 'profile-portfolio-intermediate',
      title: 'Skills Manager & LocalStorage',
      difficulty: 'Intermediate',
      recommendedMode: 'web-studio',
      estimatedMinutes: 35,
      introduction:
        'Ab apne Profile Card ko ek real Portfolio Manager mein upgrade karo — dynamic skills add/remove, project gallery rendering, JSON serialization, aur sandbox-safe LocalStorage persistence ke saath.',
      realWorldUseCase:
        'Developer portfolio builders aur resume editors user skills/projects ko client-side state + LocalStorage mein save karke seamless editing experience dete hain.',
      objectives: [
        'forEach, map, filter, aur find se skills aur projects manage karna.',
        'Destructuring aur spread/rest operators se immutable updates karna.',
        'Event delegation se dynamically added delete buttons handle karna.',
        'JSON.stringify / JSON.parse + LocalStorage wrapper se state persist karna.',
      ],
      topics: [
        'Arrays & Array Methods',
        'forEach, map, filter, find',
        'Destructuring',
        'Spread / Rest Operators',
        'LocalStorage',
        'JSON',
        'Event Delegation',
        'Form Handling',
      ],
      requirements: [
        'Profile, `skills[]`, aur `projects[]` ko ek structured state object mein rakho.',
        'Skill add form mein duplicate check karo (`find` ya `some` se) aur spread operator se add karo.',
        'Skills list par **event delegation** use karke remove button handle karo.',
        'Har change ke baad safe storage wrapper ke through `JSON.stringify` karke save karo.',
        'Dynamic project gallery ko `filter` (category) ke saath render karo.',
      ],
      expectedOutput:
        'User nayi skill add/remove kar sakta hai bina duplicate ke, projects category filter hote hain, aur har action console mein structured log dikhata hai.',
      hints: [
        'Inside `<iframe sandbox="allow-scripts">`, direct `localStorage` access SecurityError deta hai — isliye `try/catch` ke saath in-memory fallback zaroor rakho.',
        'Parent container (`#skillsList`) par ek hi click listener lagao aur `e.target.closest("[data-remove]")` check karo.',
        'Remove ke liye `state.skills = state.skills.filter((s) => s !== targetSkill)` immutable pattern best hai.',
      ],
      challenges: [
        'Naya project add karne ka mini form banao (`title`, `category`).',
        'Skills ke saath proficiency level (`Beginner` / `Pro`) save karo.',
        'Export JSON button banao jo portfolio state ko console mein pretty JSON print kare.',
      ],
      completionCriteria: [
        'Duplicate skill prevention aur event delegation work karta hai.',
        'Projects dynamic rendering aur category filter kaam karta hai.',
        'Safe LocalStorage JSON save/load cleanly work karta hai.',
      ],
      starterHtml: `<div class="app">
  <header class="head">
    <div>
      <h2 id="pName">Aarav Sharma</h2>
      <p id="pRole" class="sub">Full-Stack JS Learner</p>
    </div>
    <span id="skillCount" class="pill">0 skills</span>
  </header>

  <form id="skillForm" class="row-form">
    <input id="skillInput" type="text" placeholder="Add skill (e.g. TypeScript)" />
    <button type="submit">Add Skill</button>
  </form>
  <div id="skillsList" class="skills"></div>

  <div class="gallery-head">
    <h3>Projects</h3>
    <select id="catFilter">
      <option value="all">All Categories</option>
      <option value="DOM">DOM</option>
      <option value="Async">Async</option>
    </select>
  </div>
  <div id="projectGrid" class="projects"></div>
</div>`,
      starterCss: `* { box-sizing: border-box; margin: 0; padding: 0; }
body { font-family: system-ui, sans-serif; background: #0b0e14; color: #f8fafc; padding: 14px; }
.app { max-width: 520px; margin: 0 auto; background: #141a29; border: 1px solid #28324b; border-radius: 14px; padding: 16px; display: grid; gap: 12px; }
.head { display: flex; justify-content: space-between; align-items: center; }
.sub { font-size: 0.78rem; color: #94a3b8; }
.pill { font-size: 0.72rem; padding: 3px 9px; border-radius: 999px; background: rgba(45, 212, 191, 0.16); color: #2dd4bf; font-weight: 700; }
.row-form { display: flex; gap: 8px; }
input, select { background: #0b1220; border: 1px solid #334155; color: #f8fafc; border-radius: 8px; padding: 7px 10px; font-size: 0.8rem; }
.row-form input { flex: 1; }
button { background: #818cf8; color: #0b0e14; border: 0; border-radius: 8px; padding: 7px 12px; font-weight: 700; font-size: 0.78rem; cursor: pointer; }
.skills { display: flex; flex-wrap: wrap; gap: 6px; }
.chip { display: inline-flex; align-items: center; gap: 6px; padding: 4px 9px; border-radius: 999px; background: #1e293b; border: 1px solid #334155; font-size: 0.75rem; }
.chip button { padding: 0 4px; font-size: 0.72rem; background: transparent; color: #fca5a5; }
.gallery-head { display: flex; justify-content: space-between; align-items: center; }
.gallery-head h3 { font-size: 0.9rem; }
.projects { display: grid; grid-template-columns: repeat(auto-fill, minmax(150px, 1fr)); gap: 8px; }
.proj { background: #0f172a; border: 1px solid #26314a; border-radius: 10px; padding: 10px; }
.proj h4 { font-size: 0.82rem; margin-bottom: 4px; }
.proj span { font-size: 0.68rem; color: #818cf8; }`,
      starterJs: `// Sandbox-safe LocalStorage wrapper (falls back to memory inside opaque iframes)
function createSafeStorage() {
  const mem = new Map();
  return {
    get(key) {
      try { return window.localStorage.getItem(key); }
      catch { return mem.get(key) ?? null; }
    },
    set(key, val) {
      try { window.localStorage.setItem(key, val); }
      catch { mem.set(key, val); }
    }
  };
}

const storage = createSafeStorage();
const KEY = 'portfolio_intermediate_v1';

const defaultState = {
  name: 'Aarav Sharma',
  role: 'Full-Stack JS Learner',
  skills: ['JavaScript', 'HTML', 'CSS'],
  projects: [
    { id: 1, title: 'Profile Card', category: 'DOM' },
    { id: 2, title: 'Weather Fetcher', category: 'Async' },
    { id: 3, title: 'Task Filter UI', category: 'DOM' }
  ]
};

let state = loadState();

function loadState() {
  try {
    const raw = storage.get(KEY);
    return raw ? { ...defaultState, ...JSON.parse(raw) } : { ...defaultState };
  } catch {
    return { ...defaultState };
  }
}

function saveState() {
  storage.set(KEY, JSON.stringify(state));
}

// TODO 1: renderSkills() banao aur #skillCount update karo.
// TODO 2: #skillForm submit par duplicate check karke spread operator se skill add karo.
// TODO 3: #skillsList par event delegation se delete button handle karo.
// TODO 4: renderProjects(category) filter() ke saath implement karo.

console.log('Loaded portfolio:', state.name, '| Skills:', state.skills.length);`,
      solutionHtml: `<div class="app">
  <header class="head">
    <div>
      <h2 id="pName">Aarav Sharma</h2>
      <p id="pRole" class="sub">Full-Stack JS Learner</p>
    </div>
    <span id="skillCount" class="pill">0 skills</span>
  </header>

  <form id="skillForm" class="row-form">
    <input id="skillInput" type="text" placeholder="Add skill (e.g. TypeScript)" />
    <button type="submit">Add Skill</button>
  </form>
  <div id="skillsList" class="skills"></div>

  <div class="gallery-head">
    <h3>Projects</h3>
    <select id="catFilter">
      <option value="all">All Categories</option>
      <option value="DOM">DOM</option>
      <option value="Async">Async</option>
    </select>
  </div>
  <div id="projectGrid" class="projects"></div>
</div>`,
      solutionCss: `* { box-sizing: border-box; margin: 0; padding: 0; }
body { font-family: system-ui, sans-serif; background: #0b0e14; color: #f8fafc; padding: 14px; }
.app { max-width: 520px; margin: 0 auto; background: #141a29; border: 1px solid #28324b; border-radius: 14px; padding: 16px; display: grid; gap: 12px; }
.head { display: flex; justify-content: space-between; align-items: center; }
.sub { font-size: 0.78rem; color: #94a3b8; }
.pill { font-size: 0.72rem; padding: 3px 9px; border-radius: 999px; background: rgba(45, 212, 191, 0.16); color: #2dd4bf; font-weight: 700; }
.row-form { display: flex; gap: 8px; }
input, select { background: #0b1220; border: 1px solid #334155; color: #f8fafc; border-radius: 8px; padding: 7px 10px; font-size: 0.8rem; }
.row-form input { flex: 1; }
button { background: #818cf8; color: #0b0e14; border: 0; border-radius: 8px; padding: 7px 12px; font-weight: 700; font-size: 0.78rem; cursor: pointer; }
.skills { display: flex; flex-wrap: wrap; gap: 6px; }
.chip { display: inline-flex; align-items: center; gap: 6px; padding: 4px 9px; border-radius: 999px; background: #1e293b; border: 1px solid #334155; font-size: 0.75rem; }
.chip button { padding: 0 4px; font-size: 0.72rem; background: transparent; color: #fca5a5; }
.gallery-head { display: flex; justify-content: space-between; align-items: center; }
.gallery-head h3 { font-size: 0.9rem; }
.projects { display: grid; grid-template-columns: repeat(auto-fill, minmax(150px, 1fr)); gap: 8px; }
.proj { background: #0f172a; border: 1px solid #26314a; border-radius: 10px; padding: 10px; }
.proj h4 { font-size: 0.82rem; margin-bottom: 4px; }
.proj span { font-size: 0.68rem; color: #818cf8; }`,
      solutionJs: `function createSafeStorage() {
  const mem = new Map();
  return {
    get(key) {
      try { return window.localStorage.getItem(key); }
      catch { return mem.get(key) ?? null; }
    },
    set(key, val) {
      try { window.localStorage.setItem(key, val); }
      catch { mem.set(key, val); }
    }
  };
}

const storage = createSafeStorage();
const KEY = 'portfolio_intermediate_v1';

const defaultState = {
  name: 'Aarav Sharma',
  role: 'Full-Stack JS Learner',
  skills: ['JavaScript', 'HTML', 'CSS'],
  projects: [
    { id: 1, title: 'Profile Card', category: 'DOM' },
    { id: 2, title: 'Weather Fetcher', category: 'Async' },
    { id: 3, title: 'Task Filter UI', category: 'DOM' }
  ]
};

const loadState = () => {
  try {
    const raw = storage.get(KEY);
    return raw ? { ...defaultState, ...JSON.parse(raw) } : { ...defaultState };
  } catch {
    return { ...defaultState };
  }
};

let state = loadState();
const saveState = () => storage.set(KEY, JSON.stringify(state));

const skillsList = document.getElementById('skillsList');
const skillCount = document.getElementById('skillCount');
const skillForm = document.getElementById('skillForm');
const skillInput = document.getElementById('skillInput');
const projectGrid = document.getElementById('projectGrid');
const catFilter = document.getElementById('catFilter');

function renderSkills() {
  const { skills } = state;
  if (skillCount) skillCount.textContent = \`\${skills.length} skill\${skills.length === 1 ? '' : 's'}\`;
  if (!skillsList) return;
  skillsList.replaceChildren();
  skills.forEach((skill) => {
    const chip = document.createElement('span');
    chip.className = 'chip';
    const label = document.createElement('span');
    label.textContent = skill;
    const del = document.createElement('button');
    del.type = 'button';
    del.dataset.remove = skill;
    del.textContent = '×';
    chip.append(label, del);
    skillsList.appendChild(chip);
  });
}

function renderProjects(category = 'all') {
  if (!projectGrid) return;
  const visible = category === 'all'
    ? state.projects
    : state.projects.filter((p) => p.category === category);
  projectGrid.replaceChildren();
  visible.forEach(({ title, category: cat }) => {
    const card = document.createElement('div');
    card.className = 'proj';
    const h = document.createElement('h4');
    h.textContent = title;
    const tag = document.createElement('span');
    tag.textContent = cat;
    card.append(h, tag);
    projectGrid.appendChild(card);
  });
}

if (skillForm) {
  skillForm.addEventListener('submit', (e) => {
    e.preventDefault();
    const next = skillInput.value.trim();
    if (!next) return;
    const exists = state.skills.find((s) => s.toLowerCase() === next.toLowerCase());
    if (exists) {
      console.warn('Duplicate skill skipped:', next);
      return;
    }
    state = { ...state, skills: [...state.skills, next] };
    saveState();
    skillInput.value = '';
    renderSkills();
    console.log('Added skill:', next, '| Total:', state.skills.length);
  });
}

if (skillsList) {
  skillsList.addEventListener('click', (e) => {
    const btn = e.target.closest('[data-remove]');
    if (!btn) return;
    const target = btn.dataset.remove;
    state = { ...state, skills: state.skills.filter((s) => s !== target) };
    saveState();
    renderSkills();
    console.log('Removed skill:', target);
  });
}

if (catFilter) {
  catFilter.addEventListener('change', (e) => {
    renderProjects(e.target.value);
    console.log('Filtered category:', e.target.value);
  });
}

renderSkills();
renderProjects('all');
console.log('Portfolio ready:', state.name, '| Skills:', state.skills.join(', '));`,
    },
    {
      id: 'advanced',
      slug: 'profile-portfolio-advanced',
      title: 'Modular OOP Portfolio Engine',
      difficulty: 'Advanced',
      recommendedMode: 'js-focus',
      estimatedMinutes: 45,
      introduction:
        'Production-grade portfolio architecture design karo using ES module-style factory patterns, closures, higher-order functions, OOP classes, memoized rendering, aur XSS-safe sanitization.',
      realWorldUseCase:
        'Real SaaS portfolio engines mein reusable components, secure user-input escaping (XSS defense), aur predictable class-based state stores maintain kiye jaate hain.',
      objectives: [
        'Closure-based private store aur higher-order subscriber middleware banana.',
        'OOP classes (`PortfolioProfile`, `ThemeController`) se clean architecture design karna.',
        'XSS attacks block karne ke liye strict HTML escaping & safe text rendering likhna.',
        'Dirty-check / batch render se unnecessary DOM updates avoid karna.',
      ],
      topics: [
        'ES Modules Pattern',
        'Closures',
        'Higher-Order Functions',
        'Classes & OOP',
        'Clean Code',
        'Reusable Architecture',
        'Performance Optimization',
        'XSS Prevention & Safe DOM Updates',
      ],
      requirements: [
        '`sanitizeText(str)` helper likho jo `<script>`, `<img onerror>`, quotes etc. neutralize kare.',
        '`createStore(initial)` closure banao jo `getState()`, `setState(updater)`, aur `subscribe(fn)` expose kare.',
        '`ThemeController` class banao jo allowed themes validate kare aur change notify kare.',
        '`withLogger(fn)` higher-order function banao jo har profile action ka timing log kare.',
      ],
      expectedOutput:
        'Console mein sanitized bio (no executable script tags), store subscriber updates, theme switches, aur action timing clearly print hona chahiye.',
      hints: [
        'Escape order important hai: `&` ko sabse pehle `&amp;` se replace karo, phir `<`, `>`, `"`, `\'`.',
        '`createStore` mein `state` variable closure ke andar hidden rahega — external code direct mutate nahi kar sakta.',
        '`Object.freeze()` se `getState()` snapshot immutable bana sakte ho.',
      ],
      challenges: [
        'Undo/Redo history stack closure ke andar implement karo.',
        '`memoize(fn)` HOF add karke repeated portfolio stats calculation cache karo.',
        'Custom `ValidationError` class throw karo jab unsafe ya empty input aaye.',
      ],
      completionCriteria: [
        'XSS payload safely escape hota hai.',
        'Closure store subscribers ko clean updates deta hai.',
        'OOP classes aur HOF logger cleanly execute hote hain.',
      ],
      starterHtml: `<div id="mount" class="shell"></div>`,
      starterCss: `body { font-family: system-ui, sans-serif; background: #0b0e14; color: #f8fafc; padding: 16px; }
.shell { max-width: 440px; margin: 0 auto; background: #151b2b; border: 1px solid #2b354f; border-radius: 14px; padding: 16px; }`,
      starterJs: `// Advanced Level: Modular OOP Portfolio Architecture (Pure JS focus)
// Note: Works in both JS Focus and Web Studio!

function sanitizeText(input) {
  // TODO 1: &, <, >, ", ' ko safely escape karo
  return String(input ?? '');
}

function createStore(initialState) {
  let state = { ...initialState };
  const listeners = new Set();
  // TODO 2: getState, setState(updater), subscribe(fn) return karo
  return {
    getState: () => Object.freeze({ ...state }),
    setState: (updater) => {
      state = typeof updater === 'function' ? updater(state) : { ...state, ...updater };
      listeners.forEach((fn) => fn(Object.freeze({ ...state })));
    },
    subscribe: (fn) => {
      listeners.add(fn);
      return () => listeners.delete(fn);
    }
  };
}

class ThemeController {
  #allowed = new Set(['midnight', 'ocean', 'light']);
  #current = 'midnight';
  // TODO 3: setTheme(name) with validation + getter currentTheme
}

// TODO 4: withLogger(actionName, fn) higher-order wrapper likho

const store = createStore({ name: 'Aarav', bio: '<img src=x onerror=alert(1)> JS Engineer' });
console.log('Raw unsafe bio:', store.getState().bio);
console.log('Sanitized bio:', sanitizeText(store.getState().bio));`,
      solutionHtml: `<div id="mount" class="shell"></div>`,
      solutionCss: `body { font-family: system-ui, sans-serif; background: #0b0e14; color: #f8fafc; padding: 16px; }
.shell { max-width: 440px; margin: 0 auto; background: #151b2b; border: 1px solid #2b354f; border-radius: 14px; padding: 16px; display: grid; gap: 6px; }
.badge { display: inline-block; width: fit-content; font-size: 0.72rem; padding: 2px 8px; border-radius: 999px; background: rgba(129, 140, 248, 0.2); color: #a5b4fc; }`,
      solutionJs: `// Module 1: Security Utility (XSS Prevention)
const SecurityModule = {
  sanitizeText(input) {
    return String(input ?? '')
      .replace(/&/g, '&amp;')
      .replace(/</g, '&lt;')
      .replace(/>/g, '&gt;')
      .replace(/"/g, '&quot;')
      .replace(/'/g, '&#39;');
  }
};

// Module 2: Closure-based Immutable Store
function createStore(initialState) {
  let state = { ...initialState };
  const listeners = new Set();
  return {
    getState: () => Object.freeze({ ...state }),
    setState(updater) {
      const next = typeof updater === 'function' ? updater(state) : { ...state, ...updater };
      if (JSON.stringify(next) === JSON.stringify(state)) return; // skip redundant render
      state = next;
      const snapshot = Object.freeze({ ...state });
      listeners.forEach((fn) => fn(snapshot));
    },
    subscribe(fn) {
      listeners.add(fn);
      return () => listeners.delete(fn);
    }
  };
}

// Module 3: Higher-Order Function (Action Logger)
function withLogger(actionName, fn) {
  return (...args) => {
    const start = performance.now();
    const result = fn(...args);
    console.info(\`[\${actionName}] completed in \${(performance.now() - start).toFixed(2)}ms\`);
    return result;
  };
}

// Module 4: OOP Classes
class ThemeController {
  #allowed = new Set(['midnight', 'ocean', 'light']);
  #current;
  constructor(initial = 'midnight') {
    this.#current = this.#allowed.has(initial) ? initial : 'midnight';
  }
  get current() { return this.#current; }
  setTheme(next) {
    if (!this.#allowed.has(next)) {
      throw new Error(\`Invalid theme: \${next}\`);
    }
    this.#current = next;
    return this.#current;
  }
}

class PortfolioProfile {
  constructor(store, themeCtrl) {
    this.store = store;
    this.themeCtrl = themeCtrl;
  }
  updateBio = withLogger('updateBio', (rawBio) => {
    const safeBio = SecurityModule.sanitizeText(rawBio);
    this.store.setState((prev) => ({ ...prev, bio: safeBio }));
    return safeBio;
  });
  switchTheme = withLogger('switchTheme', (theme) => {
    const active = this.themeCtrl.setTheme(theme);
    this.store.setState((prev) => ({ ...prev, theme: active }));
  });
}

// Bootstrap
const store = createStore({ name: 'Aarav Sharma', bio: '', theme: 'midnight', skills: ['JS', 'OOP'] });
const themeCtrl = new ThemeController('midnight');
const portfolio = new PortfolioProfile(store, themeCtrl);

const mount = document.getElementById('mount');
const render = (snap) => {
  console.log('State snapshot:', snap);
  if (!mount) return;
  mount.replaceChildren();
  const h = document.createElement('h3');
  h.textContent = snap.name;
  const p = document.createElement('p');
  p.textContent = snap.bio;
  const b = document.createElement('span');
  b.className = 'badge';
  b.textContent = \`Theme: \${snap.theme}\`;
  mount.append(h, p, b);
};

store.subscribe(render);
portfolio.updateBio('<script>alert("xss")</script> Senior JS Learner');
portfolio.switchTheme('ocean');`,
    },
  ],
};
