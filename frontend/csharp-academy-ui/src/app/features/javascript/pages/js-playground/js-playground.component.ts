import {
  Component,
  ElementRef,
  HostListener,
  OnDestroy,
  OnInit,
  ViewChild,
  computed,
  inject,
  signal,
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MonacoEditorComponent } from '../../../../shared/components/monaco-editor/monaco-editor.component';
import { JsProjectHubComponent } from '../../components/js-project-hub/js-project-hub.component';
import { GuideTab, JsProjectGuideComponent } from '../../components/js-project-guide/js-project-guide.component';
import { JsSandboxService } from '../../services/js-sandbox.service';
import { JsProgressService } from '../../services/js-progress.service';
import { ThemeService } from '../../../../core/Services/theme.service';
import {
  PlaygroundLevelId,
  PlaygroundLevelStatus,
  PlaygroundProject,
  PlaygroundProjectLevel,
  SandboxLogEntry,
} from '../../models/js-academy.models';
import { PLAYGROUND_PROJECTS } from '../../data/playground-projects';
import { PLAYGROUND_TRANSFER_KEY } from '../../components/js-playground-runner/js-playground-runner.component';

type PaneLang = 'html' | 'css' | 'js';
type WorkspaceMode = 'js-focus' | 'web-studio';
type PlaygroundView = 'hub' | 'workspace' | 'sandbox';

interface StudioTemplate {
  id: string;
  name: string;
  defaultMode: WorkspaceMode;
  html: string;
  css: string;
  js: string;
}

interface SavedStudioState {
  v?: number;
  name: string;
  html: string;
  css: string;
  js: string;
}

@Component({
  selector: 'app-js-playground',
  standalone: true,
  imports: [FormsModule, MonacoEditorComponent, JsProjectHubComponent, JsProjectGuideComponent],
  templateUrl: './js-playground.component.html',
  styleUrl: './js-playground.component.scss',
})
export class JsPlaygroundComponent implements OnInit, OnDestroy {
  @ViewChild('previewFrame') previewFrame?: ElementRef<HTMLIFrameElement>;
  @ViewChild('consoleScroll') consoleScroll?: ElementRef<HTMLDivElement>;
  @ViewChild('studioMain') studioMain?: ElementRef<HTMLDivElement>;

  private readonly sandbox = inject(JsSandboxService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  readonly progress = inject(JsProgressService);
  readonly themeService = inject(ThemeService);

  // Exactly 4 progressive projects × 3 levels = 12 experiences
  readonly projects: PlaygroundProject[] = PLAYGROUND_PROJECTS;
  readonly levelMeta: { id: PlaygroundLevelId; label: string; short: string }[] = [
    { id: 'basic', label: 'Basic', short: 'B' },
    { id: 'intermediate', label: 'Intermediate', short: 'I' },
    { id: 'advanced', label: 'Advanced', short: 'A' },
  ];

  // Existing free-form sandbox templates (preserved 100%)
  readonly templates: StudioTemplate[] = [
    {
      id: 'profile-card',
      name: 'Interactive Profile Card',
      defaultMode: 'web-studio',
      html: `<div class="card">
  <div class="avatar">JS</div>
  <h2>Aarav Sharma</h2>
  <p class="role">Frontend Engineer • Hinglish Dev</p>
  <div class="stats">
    <div><strong id="followers">1280</strong><span>Followers</span></div>
    <div><strong>80</strong><span>Lessons</span></div>
    <div><strong>20</strong><span>Projects</span></div>
  </div>
  <button id="followBtn" class="btn">Follow</button>
</div>`,
      css: `* { box-sizing: border-box; margin: 0; padding: 0; }
body {
  min-height: 100vh; display: grid; place-items: center; padding: 12px;
  font-family: system-ui, -apple-system, sans-serif;
  background: radial-gradient(circle at top, #1e1b4b, #090e1a 72%);
  color: #f8fafc;
}
.card {
  width: 100%; max-width: 310px; padding: 16px 20px; border-radius: 16px;
  text-align: center; background: rgba(15, 23, 42, 0.92);
  border: 1px solid rgba(129, 140, 248, 0.35);
  box-shadow: 0 16px 40px rgba(0, 0, 0, 0.42);
}
.avatar {
  width: 48px; height: 48px; margin: 0 auto 8px; border-radius: 14px;
  display: grid; place-items: center; font-weight: 900; font-size: 1.1rem;
  background: #f7df1e; color: #0f172a;
}
h2 { font-size: 1.1rem; margin-bottom: 2px; }
.role { font-size: 0.78rem; color: #94a3b8; margin-bottom: 12px; }
.stats {
  display: grid; grid-template-columns: repeat(3, 1fr); gap: 8px;
  padding: 10px 0; margin-bottom: 12px;
  border-top: 1px solid #1e293b; border-bottom: 1px solid #1e293b;
}
.stats strong { display: block; font-size: 0.98rem; color: #2dd4bf; }
.stats span { font-size: 0.68rem; color: #94a3b8; }
.btn {
  width: 100%; padding: 8px 14px; border: 0; border-radius: 9px;
  font-weight: 700; font-size: 0.85rem; cursor: pointer;
  background: linear-gradient(135deg, #818cf8, #2dd4bf);
  color: #090e1a; transition: transform 0.14s ease, filter 0.14s ease;
}
.btn:hover { filter: brightness(1.08); transform: translateY(-1px); }
.btn.following { background: #1e293b; color: #2dd4bf; border: 1px solid #2dd4bf; }`,
      js: `const btn = document.getElementById('followBtn');
const countEl = document.getElementById('followers');

let followers = 1280;
let isFollowing = false;

if (btn && countEl) {
  btn.addEventListener('click', () => {
    isFollowing = !isFollowing;
    followers += isFollowing ? 1 : -1;
    countEl.textContent = followers;
    btn.textContent = isFollowing ? 'Following ✓' : 'Follow';
    btn.classList.toggle('following', isFollowing);
    console.log(isFollowing ? 'Followed!' : 'Unfollowed', '| Followers:', followers);
  });

  console.log('Profile card studio ready! Click Follow in Preview.');
} else {
  console.info('HTML & CSS are not loaded in JS Focus mode. Switch to Web Studio to use Profile Card.');
}`,
    },
    {
      id: 'counter',
      name: 'Interactive Counter',
      defaultMode: 'web-studio',
      html: `<div class="box">
  <span class="label">Live DOM Counter</span>
  <div id="num" class="num">0</div>
  <div class="row">
    <button id="dec" class="ghost">-1</button>
    <button id="rst" class="ghost">Reset</button>
    <button id="inc">+1</button>
  </div>
</div>`,
      css: `body { min-height: 100vh; margin: 0; display: grid; place-items: center; font-family: system-ui, sans-serif; background: #0f172a; color: #f8fafc; }
.box { background: #1e293b; border: 1px solid #334155; border-radius: 16px; padding: 20px 26px; text-align: center; min-width: 240px; }
.label { font-size: 11px; text-transform: uppercase; letter-spacing: 0.08em; color: #94a3b8; }
.num { font-size: 2.8rem; font-weight: 800; color: #2dd4bf; margin: 8px 0 14px; }
.row { display: flex; justify-content: center; gap: 8px; }
button { border: 0; border-radius: 9px; padding: 8px 16px; font-weight: 700; cursor: pointer; background: #818cf8; color: #090e1a; }
button.ghost { background: #334155; color: #f8fafc; }`,
      js: `let count = 0;
const num = document.getElementById('num');
const inc = document.getElementById('inc');
const dec = document.getElementById('dec');
const rst = document.getElementById('rst');

const render = (next) => {
  count = next;
  if (num) num.textContent = count;
  console.log('Counter ->', count);
};

if (num && inc && dec && rst) {
  inc.addEventListener('click', () => render(count + 1));
  dec.addEventListener('click', () => render(count - 1));
  rst.addEventListener('click', () => render(0));
  console.log('Counter ready!');
} else {
  console.info('HTML & CSS are not loaded in JS Focus mode. Switch to Web Studio to use Counter.');
}`,
    },
    {
      id: 'cart',
      name: 'E-Commerce Cart',
      defaultMode: 'js-focus',
      html: `<div class="wrap">
  <h3>Cart Summary</h3>
  <ul id="items"></ul>
  <div class="total"><span>Grand Total</span><strong id="total">Rs.0</strong></div>
</div>`,
      css: `body { min-height: 100vh; margin: 0; padding: 16px; display: grid; place-items: center; font-family: system-ui, sans-serif; background: #0f172a; color: #f1f5f9; }
.wrap { width: 100%; max-width: 340px; background: #1e293b; border: 1px solid #334155; border-radius: 14px; padding: 16px; }
h3 { margin: 0 0 10px; font-size: 1rem; color: #f7df1e; }
ul { list-style: none; margin: 0 0 10px; padding: 0; display: grid; gap: 6px; }
li { display: flex; justify-content: space-between; font-size: 0.85rem; padding: 7px 10px; background: #0f172a; border-radius: 8px; }
.total { display: flex; justify-content: space-between; border-top: 1px solid #334155; padding-top: 10px; color: #2dd4bf; }`,
      js: `const cart = [
  { name: 'Mechanical Keyboard', price: 2499, qty: 1 },
  { name: 'USB-C Hub', price: 899, qty: 2 },
  { name: 'Desk Mat', price: 499, qty: 1 }
];

console.table(cart);

const list = document.getElementById('items');
if (list) {
  cart.forEach((item) => {
    const li = document.createElement('li');
    const label = document.createElement('span');
    label.textContent = item.name + ' × ' + item.qty;
    const amt = document.createElement('strong');
    amt.textContent = 'Rs.' + (item.price * item.qty);
    li.append(label, amt);
    list.appendChild(li);
  });
}

const subtotal = cart.reduce((s, i) => s + i.price * i.qty, 0);
const discount = subtotal >= 3000 ? subtotal * 0.1 : 0;
const grandTotal = subtotal - discount;

const totalEl = document.getElementById('total');
if (totalEl) totalEl.textContent = 'Rs.' + grandTotal.toFixed(2);

console.log('Subtotal: Rs.' + subtotal);
console.log('Discount: Rs.' + discount.toFixed(2));
console.log('Grand Total: Rs.' + grandTotal.toFixed(2));`,
    },
    {
      id: 'event-loop',
      name: 'Event Loop Lab',
      defaultMode: 'js-focus',
      html: `<div class="lab">
  <h3>Event Loop Visualizer</h3>
  <ol id="steps"></ol>
  <button id="replay">Replay Trace</button>
</div>`,
      css: `body { min-height: 100vh; margin: 0; display: grid; place-items: center; font-family: system-ui, sans-serif; background: #0f172a; color: #f8fafc; }
.lab { width: 310px; background: #1e293b; border: 1px solid #334155; border-radius: 14px; padding: 16px; }
h3 { margin: 0 0 8px; font-size: 0.96rem; color: #818cf8; }
ol { padding-left: 20px; margin: 0 0 12px; display: grid; gap: 5px; font-size: 0.84rem; }
button { width: 100%; padding: 8px; border: 0; border-radius: 8px; background: #2dd4bf; color: #090e1a; font-weight: 700; cursor: pointer; }`,
      js: `const steps = document.getElementById('steps');
function add(txt) {
  if (steps) {
    const li = document.createElement('li');
    li.textContent = txt;
    steps.appendChild(li);
  }
  console.log(txt);
}
function runTrace() {
  if (steps) steps.replaceChildren();
  add('1. Sync Start');
  setTimeout(() => add('4. Macrotask (setTimeout 0ms)'), 0);
  Promise.resolve().then(() => add('3. Microtask (Promise.then)'));
  add('2. Sync End');
}
document.getElementById('replay')?.addEventListener('click', runTrace);
runTrace();`,
    },
    {
      id: 'error-demo',
      name: 'Error Handling Demo',
      defaultMode: 'js-focus',
      html: `<div class="err-box">
  <h3>Safe Error Recovery</h3>
  <p id="out">Running...</p>
</div>`,
      css: `body { min-height: 100vh; margin: 0; display: grid; place-items: center; font-family: system-ui, sans-serif; background: #0f172a; color: #f8fafc; }
.err-box { width: 310px; background: #1e293b; border: 1px solid #f87171; border-radius: 14px; padding: 18px; text-align: center; }
h3 { margin: 0 0 6px; color: #fca5a5; }
p { margin: 0; font-size: 0.86rem; color: #cbd5e1; }`,
      js: `function divide(a, b) {
  if (b === 0) throw new Error('Zero se divide nahi kar sakte!');
  return a / b;
}
try {
  console.log('10 / 2 =', divide(10, 2));
  console.log('10 / 0 =', divide(10, 0));
} catch (err) {
  const out = document.getElementById('out');
  if (out) out.textContent = 'Caught safely: ' + err.message;
  console.error('Caught safely:', err.message);
} finally {
  console.info('Cleanup complete.');
}`,
    },
  ];

  // Top-level Playground view state
  readonly viewMode = signal<PlaygroundView>('hub');
  readonly activeProjectId = signal<string | null>(null);
  readonly activeLevelId = signal<PlaygroundLevelId>('basic');
  readonly guideOpen = signal<boolean>(true);
  readonly guideTab = signal<GuideTab>('overview');
  readonly hintsRevealed = signal<number>(0);
  readonly solutionRevealed = signal<boolean>(false);
  readonly justCompletedBanner = signal<boolean>(false);
  readonly lockToast = signal<string | null>(null);

  // Free sandbox template state
  readonly activeTemplateId = signal<string>(this.templates[0].id);
  readonly workspaceMode = signal<WorkspaceMode>(this.templates[0].defaultMode);
  readonly projectName = signal<string>(this.templates[0].name);
  readonly htmlCode = signal<string>(this.templates[0].html);
  readonly cssCode = signal<string>(this.templates[0].css);
  readonly jsCode = signal<string>(this.templates[0].js);

  // Studio UI controls
  readonly mobileTab = signal<PaneLang>('html');
  readonly maximizedPane = signal<PaneLang | null>(null);
  readonly autoRun = signal<boolean>(true);
  readonly consoleOpen = signal<boolean>(false);
  readonly fullscreenPreview = signal<boolean>(false);
  readonly editorSplitPct = signal<number>(46);
  readonly savedToast = signal<boolean>(false);

  // Console state
  readonly logs = signal<SandboxLogEntry[]>([]);
  readonly logFilter = signal<'all' | 'error'>('all');
  readonly status = signal<'idle' | 'running' | 'success' | 'error' | 'timeout' | 'stopped'>('idle');
  readonly durationMs = signal<number | null>(null);

  // Computed signals
  readonly activeProject = computed<PlaygroundProject | null>(() => {
    const id = this.activeProjectId();
    if (!id) return null;
    return this.projects.find((p) => p.id === id) ?? null;
  });

  readonly activeLevel = computed<PlaygroundProjectLevel | null>(() => {
    const proj = this.activeProject();
    if (!proj) return null;
    return proj.levels.find((l) => l.id === this.activeLevelId()) ?? proj.levels[0];
  });

  readonly totalCompletedLevels = computed(() => {
    // Subscribe to reactive progress map
    this.progress.playgroundProjects();
    return this.projects.reduce((acc, p) => acc + this.progress.getProjectStats(p.id).completed, 0);
  });

  readonly overallProjectPct = computed(() =>
    Math.round((this.totalCompletedLevels() / (this.projects.length * 3)) * 100)
  );

  readonly nextUnlockedLevelId = computed<PlaygroundLevelId | null>(() => {
    const cur = this.activeLevelId();
    if (cur === 'basic') return 'intermediate';
    if (cur === 'intermediate') return 'advanced';
    return null;
  });

  readonly activeLevelStatus = computed<PlaygroundLevelStatus>(() => {
    this.progress.playgroundProjects();
    const proj = this.activeProject();
    if (!proj) return 'available';
    return this.progress.getPlaygroundLevelStatus(proj.id, this.activeLevelId());
  });

  readonly activeTemplate = computed(
    () => this.templates.find((t) => t.id === this.activeTemplateId()) ?? this.templates[0]
  );

  readonly showDomHint = computed(() => {
    if (this.workspaceMode() !== 'js-focus') return false;
    const usesDom =
      /\bdocument\.(getElementById|querySelector|querySelectorAll|getElementsBy)/.test(
        this.jsCode()
      );
    if (!usesDom) return false;
    if (this.viewMode() === 'workspace') {
      return this.activeLevel()?.recommendedMode === 'web-studio';
    }
    return this.activeTemplate().defaultMode === 'web-studio';
  });

  readonly issueCount = computed(() =>
    this.logs().filter((l) => l.level === 'error' || l.level === 'system' || l.level === 'warn').length
  );

  readonly filteredLogs = computed(() => {
    const list = this.logs();
    if (this.logFilter() === 'error') {
      return list.filter((l) => l.level === 'error' || l.level === 'system' || l.level === 'warn');
    }
    return list;
  });

  readonly jsLineCount = computed(() => {
    const text = this.jsCode();
    return text ? text.split('\n').length : 1;
  });

  private activeRunId: string | null = null;
  private watchdog?: ReturnType<typeof setTimeout>;
  private autoRunTimer?: ReturnType<typeof setTimeout>;
  private pendingRunTimer?: ReturnType<typeof setTimeout>;
  private draggingSplit = false;
  private savedTimer?: ReturnType<typeof setTimeout>;
  private lockToastTimer?: ReturnType<typeof setTimeout>;
  private isImportedDraft = false;

  ngOnInit(): void {
    const qp = this.route.snapshot.queryParamMap;
    const projectParam = qp.get('project');
    const levelParam = qp.get('level') as PlaygroundLevelId | null;
    const modeParam = qp.get('mode');

    if (projectParam) {
      const found = this.projects.find(
        (p) => p.id === projectParam || p.slug === projectParam
      );
      if (found) {
        this.openProject(found.id, levelParam ?? undefined);
        return;
      }
    }

    if (modeParam === 'sandbox') {
      if (qp.get('from') === 'tutorial' && this.loadTransferredSnippet()) {
        return;
      }
      this.openFreeSandbox();
      return;
    }

    this.viewMode.set('hub');
  }

  private loadTransferredSnippet(): boolean {
    try {
      const raw = sessionStorage.getItem(PLAYGROUND_TRANSFER_KEY);
      if (!raw) return false;
      sessionStorage.removeItem(PLAYGROUND_TRANSFER_KEY);
      const data = JSON.parse(raw) as {
        title?: string;
        code?: string;
        html?: string;
        css?: string;
        mode?: 'js' | 'dom';
      };
      if (typeof data.code !== 'string') return false;

      this.cancelPendingTimers();
      this.activeProjectId.set(null);
      this.activeRunId = null;
      this.logs.set([]);
      this.logFilter.set('all');
      this.status.set('idle');
      this.durationMs.set(null);
      this.justCompletedBanner.set(false);
      this.viewMode.set('sandbox');
      this.isImportedDraft = true;
      this.workspaceMode.set(data.mode === 'dom' ? 'web-studio' : 'js-focus');
      this.consoleOpen.set(false);
      this.projectName.set(`Imported: ${data.title || 'Tutorial Snippet'}`);
      this.htmlCode.set(typeof data.html === 'string' ? data.html : '');
      this.cssCode.set(typeof data.css === 'string' ? data.css : '');
      this.jsCode.set(data.code);
      this.scheduleDeferredRun(90);
      return true;
    } catch {
      return false;
    }
  }

  // ==================== HUB & NAVIGATION ====================
  readonly getProjectCardStats = (
    projectId: string
  ): {
    completed: number;
    total: number;
    pct: number;
    nextLevelId: PlaygroundLevelId;
  } => {
    this.progress.playgroundProjects();
    return this.progress.getProjectStats(projectId);
  };

  readonly getLevelStatus = (
    projectId: string,
    levelId: PlaygroundLevelId
  ): PlaygroundLevelStatus => {
    this.progress.playgroundProjects();
    return this.progress.getPlaygroundLevelStatus(projectId, levelId);
  };

  openProjectHub(): void {
    this.cancelPendingTimers();
    this.activeRunId = null;
    this.fullscreenPreview.set(false);
    this.justCompletedBanner.set(false);
    this.viewMode.set('hub');
    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: {},
      replaceUrl: true,
    });
  }

  openFreeSandbox(): void {
    this.cancelPendingTimers();
    this.activeProjectId.set(null);
    this.isImportedDraft = false;
    this.justCompletedBanner.set(false);
    this.viewMode.set('sandbox');
    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: { mode: 'sandbox' },
      replaceUrl: true,
    });
    this.loadTemplate(this.activeTemplateId(), true);
  }

  openProject(projectId: string, requestedLevel?: PlaygroundLevelId): void {
    const project = this.projects.find((p) => p.id === projectId);
    if (!project) return;

    const stats = this.progress.getProjectStats(project.id);
    const chosen: PlaygroundLevelId =
      requestedLevel && this.progress.isPlaygroundLevelUnlocked(project.id, requestedLevel)
        ? requestedLevel
        : stats.nextLevelId;

    this.activeProjectId.set(project.id);
    this.viewMode.set('workspace');
    this.guideOpen.set(true);
    this.loadProjectLevel(project, chosen);
  }

  selectLevel(levelId: PlaygroundLevelId): void {
    const project = this.activeProject();
    if (!project) return;

    if (!this.progress.isPlaygroundLevelUnlocked(project.id, levelId)) {
      const req = levelId === 'intermediate' ? 'Basic' : 'Intermediate';
      this.showLockToast(`Complete ${req} level first to unlock ${this.capitalize(levelId)}.`);
      return;
    }

    this.loadProjectLevel(project, levelId);
  }

  private loadProjectLevel(project: PlaygroundProject, levelId: PlaygroundLevelId): void {
    this.cancelPendingTimers();
    this.activeRunId = null;
    this.logs.set([]);
    this.logFilter.set('all');
    this.status.set('idle');
    this.durationMs.set(null);
    this.justCompletedBanner.set(false);
    this.maximizedPane.set(null);
    this.fullscreenPreview.set(false);
    this.guideTab.set('overview');

    const level = project.levels.find((l) => l.id === levelId) ?? project.levels[0];
    this.activeLevelId.set(level.id);
    this.workspaceMode.set(level.recommendedMode);
    if (level.recommendedMode === 'web-studio') {
      this.consoleOpen.set(false);
    }

    this.progress.markPlaygroundLevelStarted(project.id, level.id, false);
    const savedRec = this.progress.getPlaygroundLevelProgress(project.id, level.id);
    this.hintsRevealed.set(savedRec?.hintsRevealed ?? 0);
    this.solutionRevealed.set(Boolean(savedRec?.solutionViewed));

    const saved = this.readSavedKey(`pg:${project.id}:${level.id}`);
    if (saved) {
      this.projectName.set(`${project.title} — ${this.capitalize(level.id)}`);
      this.htmlCode.set(saved.html);
      this.cssCode.set(saved.css);
      this.jsCode.set(saved.js);
    } else {
      this.projectName.set(`${project.title} — ${this.capitalize(level.id)}`);
      this.htmlCode.set(level.starterHtml);
      this.cssCode.set(level.starterCss);
      this.jsCode.set(level.starterJs);
    }

    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: { project: project.slug, level: level.id },
      replaceUrl: true,
    });

    this.scheduleDeferredRun(90);
  }

  // ==================== GUIDE PANEL ACTIONS ====================
  toggleGuide(): void {
    this.guideOpen.update((v) => !v);
  }

  setGuideTab(tab: GuideTab): void {
    this.guideTab.set(tab);
  }

  revealNextHint(): void {
    const project = this.activeProject();
    const level = this.activeLevel();
    if (!project || !level) return;
    const next = Math.min(level.hints.length, this.hintsRevealed() + 1);
    this.hintsRevealed.set(next);
    this.progress.recordPlaygroundHint(project.id, level.id, next);
  }

  revealSolution(): void {
    const project = this.activeProject();
    const level = this.activeLevel();
    if (!project || !level) return;
    this.solutionRevealed.set(true);
    this.progress.recordPlaygroundSolutionViewed(project.id, level.id);
  }

  loadSolutionIntoEditor(): void {
    const level = this.activeLevel();
    if (!level) return;
    this.htmlCode.set(level.solutionHtml);
    this.cssCode.set(level.solutionCss);
    this.jsCode.set(level.solutionJs);
    this.saveProject();
    this.run();
  }

  completeCurrentLevel(): void {
    const project = this.activeProject();
    const level = this.activeLevel();
    if (!project || !level) return;
    this.progress.markPlaygroundLevelCompleted(project.id, level.id);
    this.justCompletedBanner.set(true);
  }

  goToNextLevel(): void {
    const next = this.nextUnlockedLevelId();
    if (!next) return;
    this.selectLevel(next);
  }

  // ==================== EDITOR & MODE CONTROLS ====================
  setWorkspaceMode(mode: WorkspaceMode): void {
    if (this.workspaceMode() === mode) return;
    this.cancelPendingTimers();
    this.activeRunId = null;
    this.logs.set([]);
    this.logFilter.set('all');
    this.status.set('idle');
    this.durationMs.set(null);

    this.workspaceMode.set(mode);
    this.maximizedPane.set(null);
    if (mode === 'js-focus') {
      this.fullscreenPreview.set(false);
    }
    this.scheduleDeferredRun(60);
  }

  onTemplateSelect(id: string): void {
    this.isImportedDraft = false;
    this.loadTemplate(id, true);
  }

  loadTemplate(id: string, preferSaved = false): void {
    this.cancelPendingTimers();
    this.activeRunId = null;
    this.logs.set([]);
    this.logFilter.set('all');
    this.status.set('idle');
    this.durationMs.set(null);

    const tpl = this.templates.find((t) => t.id === id) ?? this.templates[0];
    this.activeTemplateId.set(tpl.id);
    this.workspaceMode.set(tpl.defaultMode);
    this.maximizedPane.set(null);
    if (tpl.defaultMode === 'web-studio') {
      this.consoleOpen.set(false);
    }

    if (preferSaved) {
      const saved = this.readSaved(tpl);
      if (saved) {
        this.projectName.set(saved.name);
        this.htmlCode.set(saved.html);
        this.cssCode.set(saved.css);
        this.jsCode.set(saved.js);
        this.scheduleDeferredRun(90);
        return;
      }
    }
    this.projectName.set(tpl.name);
    this.htmlCode.set(tpl.html);
    this.cssCode.set(tpl.css);
    this.jsCode.set(tpl.js);
    this.scheduleDeferredRun(90);
  }

  onCodeEdit(lang: PaneLang, next: string): void {
    if (lang === 'html') {
      if (this.htmlCode() === next) return;
      this.htmlCode.set(next);
    } else if (lang === 'css') {
      if (this.cssCode() === next) return;
      this.cssCode.set(next);
    } else {
      if (this.jsCode() === next) return;
      this.jsCode.set(next);
    }

    if (this.autoRun()) {
      this.scheduleAutoRun();
    }
  }

  toggleAutoRun(): void {
    this.autoRun.update((v) => !v);
    if (!this.autoRun() && this.autoRunTimer) {
      clearTimeout(this.autoRunTimer);
      this.autoRunTimer = undefined;
    }
  }

  toggleMaximize(pane: PaneLang): void {
    this.maximizedPane.update((cur) => (cur === pane ? null : pane));
  }

  toggleConsole(): void {
    this.consoleOpen.update((v) => !v);
  }

  toggleFullscreen(): void {
    if (this.workspaceMode() !== 'web-studio') return;
    this.fullscreenPreview.update((v) => !v);
  }

  setLogFilter(filter: 'all' | 'error'): void {
    this.logFilter.set(filter);
  }

  saveProject(): void {
    const key = this.getActiveStorageKey();
    const payload: SavedStudioState = {
      v: 3,
      name: this.projectName().trim() || 'Untitled Studio Project',
      html: this.htmlCode(),
      css: this.cssCode(),
      js: this.jsCode(),
    };
    this.progress.saveSnippet(key, JSON.stringify(payload));
    this.savedToast.set(true);
    if (this.savedTimer) clearTimeout(this.savedTimer);
    this.savedTimer = setTimeout(() => this.savedToast.set(false), 1600);
  }

  resetProject(): void {
    this.cancelPendingTimers();
    this.activeRunId = null;
    this.logs.set([]);
    this.logFilter.set('all');
    this.status.set('idle');
    this.durationMs.set(null);

    if (this.viewMode() === 'workspace') {
      const project = this.activeProject();
      const level = this.activeLevel();
      if (project && level) {
        this.projectName.set(`${project.title} — ${this.capitalize(level.id)}`);
        this.htmlCode.set(level.starterHtml);
        this.cssCode.set(level.starterCss);
        this.jsCode.set(level.starterJs);
        this.progress.saveSnippet(
          `pg:${project.id}:${level.id}`,
          JSON.stringify({
            v: 3,
            name: this.projectName(),
            html: level.starterHtml,
            css: level.starterCss,
            js: level.starterJs,
          })
        );
      }
    } else {
      const tpl = this.templates.find((t) => t.id === this.activeTemplateId()) ?? this.templates[0];
      this.projectName.set(tpl.name);
      this.htmlCode.set(tpl.html);
      this.cssCode.set(tpl.css);
      this.jsCode.set(tpl.js);
      this.progress.saveSnippet(
        `studio:${tpl.id}`,
        JSON.stringify({ v: 3, name: tpl.name, html: tpl.html, css: tpl.css, js: tpl.js })
      );
    }

    if (this.previewFrame?.nativeElement) {
      this.previewFrame.nativeElement.srcdoc = '';
    }
  }

  clearConsole(): void {
    this.logs.set([]);
    this.logFilter.set('all');
  }

  // ==================== SANDBOX EXECUTION ====================
  run(): void {
    this.cancelPendingTimers();
    const iframe = this.previewFrame?.nativeElement;
    if (!iframe) {
      this.scheduleDeferredRun(40, 1);
      return;
    }

    const runId = `studio-${Date.now()}-${Math.random().toString(36).slice(2, 8)}`;
    this.activeRunId = runId;
    this.logs.set([]);
    this.status.set('running');
    this.durationMs.set(null);
    this.progress.recordRun();

    if (this.viewMode() === 'workspace' && this.activeProject()) {
      this.progress.markPlaygroundLevelStarted(
        this.activeProject()!.id,
        this.activeLevelId(),
        true
      );
    }

    const timeoutMs = 4000;
    this.watchdog = setTimeout(() => {
      if (this.activeRunId !== runId) return;
      this.activeRunId = null;
      this.status.set('timeout');
      this.logs.update((prev) => [
        ...prev,
        {
          level: 'system',
          message: `Execution stopped after ${timeoutMs}ms (infinite loop protection).`,
          timestampMs: timeoutMs,
        },
      ]);
      if (this.workspaceMode() === 'web-studio') this.consoleOpen.set(true);
      iframe.srcdoc = '';
    }, timeoutMs);

    iframe.srcdoc = this.sandbox.buildSrcdoc(
      {
        html: this.htmlCode(),
        css: this.cssCode(),
        code: this.jsCode(),
        mode: this.workspaceMode() === 'web-studio' ? 'dom' : 'js',
      },
      runId
    );
  }

  stop(): void {
    this.clearWatchdog();
    this.activeRunId = null;
    if (this.previewFrame?.nativeElement) {
      this.previewFrame.nativeElement.srcdoc = '';
    }
    this.status.set('stopped');
    this.logs.update((prev) => [
      ...prev,
      { level: 'system', message: 'Execution stopped by user.', timestampMs: 0 },
    ]);
  }

  startSplitDrag(evt: MouseEvent): void {
    evt.preventDefault();
    this.draggingSplit = true;
    document.body.style.cursor = 'ns-resize';
  }

  @HostListener('window:mousemove', ['$event'])
  onWindowMouseMove(evt: MouseEvent): void {
    if (!this.draggingSplit || !this.studioMain?.nativeElement) return;
    const rect = this.studioMain.nativeElement.getBoundingClientRect();
    const pct = ((evt.clientY - rect.top) / rect.height) * 100;
    this.editorSplitPct.set(Math.min(72, Math.max(24, Math.round(pct))));
  }

  @HostListener('window:mouseup')
  onWindowMouseUp(): void {
    if (!this.draggingSplit) return;
    this.draggingSplit = false;
    document.body.style.cursor = '';
  }

  @HostListener('window:keydown', ['$event'])
  onWindowKeydown(evt: KeyboardEvent): void {
    if (evt.key === 'Escape' && this.fullscreenPreview()) {
      this.fullscreenPreview.set(false);
    }
  }

  @HostListener('window:message', ['$event'])
  onSandboxMessage(evt: MessageEvent): void {
    const iframe = this.previewFrame?.nativeElement;
    if (!iframe || evt.source !== iframe.contentWindow) return;
    const data = evt.data;
    if (!data || data.source !== 'jsa-sandbox' || data.runId !== this.activeRunId) return;

    if (data.type === 'log') {
      this.logs.update((prev) => [
        ...prev,
        {
          level: data.level,
          message: String(data.message ?? ''),
          timestampMs: Number(data.timestampMs ?? 0),
        },
      ]);
      if (data.level === 'error' && this.workspaceMode() === 'web-studio') {
        this.consoleOpen.set(true);
      }
      this.scrollConsoleToBottom();
    } else if (data.type === 'error') {
      this.logs.update((prev) => [
        ...prev,
        {
          level: 'error',
          message: String(data.message ?? 'Runtime Error'),
          timestampMs: Number(data.timestampMs ?? 0),
        },
      ]);
      this.status.set('error');
      if (this.workspaceMode() === 'web-studio') {
        this.consoleOpen.set(true);
      }
      this.scrollConsoleToBottom();
    } else if (data.type === 'done') {
      this.clearWatchdog();
      this.durationMs.set(Number(data.durationMs ?? 0));
      const hasError = this.logs().some((l) => l.level === 'error');
      this.status.set(data.status === 'error' || hasError ? 'error' : 'success');
    }
  }

  // ==================== HELPERS ====================
  private getActiveStorageKey(): string {
    if (this.viewMode() === 'workspace' && this.activeProject()) {
      return `pg:${this.activeProject()!.id}:${this.activeLevelId()}`;
    }
    if (this.isImportedDraft) {
      return 'imported:tutorial';
    }
    return `studio:${this.activeTemplateId()}`;
  }

  private showLockToast(msg: string): void {
    this.lockToast.set(msg);
    if (this.lockToastTimer) clearTimeout(this.lockToastTimer);
    this.lockToastTimer = setTimeout(() => this.lockToast.set(null), 2600);
  }

  private capitalize(s: string): string {
    return s.charAt(0).toUpperCase() + s.slice(1);
  }

  private scheduleAutoRun(): void {
    if (this.autoRunTimer) clearTimeout(this.autoRunTimer);
    this.autoRunTimer = setTimeout(() => this.run(), 600);
  }

  private scheduleDeferredRun(delayMs: number, retriesLeft = 3): void {
    if (this.pendingRunTimer) clearTimeout(this.pendingRunTimer);
    this.pendingRunTimer = setTimeout(() => {
      this.pendingRunTimer = undefined;
      if (!this.previewFrame?.nativeElement) {
        if (retriesLeft > 0) this.scheduleDeferredRun(40, retriesLeft - 1);
        return;
      }
      this.run();
    }, delayMs);
  }

  private cancelPendingTimers(): void {
    if (this.autoRunTimer) {
      clearTimeout(this.autoRunTimer);
      this.autoRunTimer = undefined;
    }
    if (this.pendingRunTimer) {
      clearTimeout(this.pendingRunTimer);
      this.pendingRunTimer = undefined;
    }
    this.clearWatchdog();
  }

  private scrollConsoleToBottom(): void {
    setTimeout(() => {
      requestAnimationFrame(() => {
        const el = this.consoleScroll?.nativeElement;
        if (el) el.scrollTop = el.scrollHeight;
      });
    }, 0);
  }

  private readSavedKey(key: string): SavedStudioState | null {
    const raw = this.progress.getSavedSnippet(key);
    if (!raw) return null;
    try {
      const parsed = JSON.parse(raw) as SavedStudioState;
      if (
        typeof parsed.html !== 'string' ||
        typeof parsed.css !== 'string' ||
        typeof parsed.js !== 'string'
      ) {
        return null;
      }
      return parsed;
    } catch {
      return null;
    }
  }

  private readSaved(tpl: StudioTemplate): SavedStudioState | null {
    const parsed = this.readSavedKey(`studio:${tpl.id}`);
    if (!parsed) return null;

    if (!parsed.v && tpl.defaultMode === 'js-focus') {
      const isLegacyDomOnly =
        parsed.js.includes("getElementById('out').textContent") ||
        parsed.js.includes("getElementById('total').textContent") ||
        parsed.js.includes("getElementById('replay').addEventListener");
      if (isLegacyDomOnly) {
        return { v: 3, name: parsed.name || tpl.name, html: parsed.html, css: parsed.css, js: tpl.js };
      }
    }

    if ((!parsed.v || parsed.v < 3) && tpl.defaultMode === 'web-studio') {
      const isLegacyProfileCard =
        tpl.id === 'profile-card' &&
        parsed.js.includes("const btn = document.getElementById('followBtn');") &&
        parsed.js.includes("btn.addEventListener('click', () => {") &&
        !parsed.js.includes('if (btn');
      const isLegacyCounter =
        tpl.id === 'counter' &&
        parsed.js.includes("document.getElementById('inc').addEventListener('click'") &&
        !parsed.js.includes('if (num && inc');
      if (isLegacyProfileCard || isLegacyCounter) {
        return { v: 3, name: parsed.name || tpl.name, html: parsed.html, css: parsed.css, js: tpl.js };
      }
    }

    return { v: parsed.v, name: parsed.name || tpl.name, html: parsed.html, css: parsed.css, js: parsed.js };
  }

  private clearWatchdog(): void {
    if (this.watchdog) {
      clearTimeout(this.watchdog);
      this.watchdog = undefined;
    }
  }

  ngOnDestroy(): void {
    this.cancelPendingTimers();
    if (this.savedTimer) clearTimeout(this.savedTimer);
    if (this.lockToastTimer) clearTimeout(this.lockToastTimer);
    document.body.style.cursor = '';
  }
}
