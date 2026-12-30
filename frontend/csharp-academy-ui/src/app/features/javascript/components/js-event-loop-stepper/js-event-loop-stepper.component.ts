import { Component, OnDestroy, computed, signal } from '@angular/core';
import { JsMarkdownPipe } from '../../pipes/js-markdown.pipe';

export interface EventLoopStep {
  activeLine: number; // 1-based line number, 0 = none
  eventLoopState: string;
  callStack: string[];
  webApis: string[];
  microtaskQueue: string[];
  macrotaskQueue: string[];
  consoleOutput: string[];
  explanation: string;
}

export interface EventLoopScenario {
  id: string;
  label: string;
  code: string[];
  steps: EventLoopStep[];
}

const SCENARIOS: EventLoopScenario[] = [
  {
    id: 'classic',
    label: 'Classic: Promise vs setTimeout(0)',
    code: [
      'console.log("Start");',
      'setTimeout(() => {',
      '  console.log("Timeout");',
      '}, 0);',
      'Promise.resolve().then(() => {',
      '  console.log("Promise");',
      '});',
      'console.log("End");',
    ],
    steps: [
      {
        activeLine: 0,
        eventLoopState: 'Idle — Ready to execute global script',
        callStack: ['Global()'],
        webApis: [],
        microtaskQueue: [],
        macrotaskQueue: [],
        consoleOutput: [],
        explanation: 'Global Execution Context Call Stack par push hota hai. Line-by-line synchronous code pehle chalega.',
      },
      {
        activeLine: 1,
        eventLoopState: 'Executing synchronous code',
        callStack: ['Global()', 'console.log("Start")'],
        webApis: [],
        microtaskQueue: [],
        macrotaskQueue: [],
        consoleOutput: ['Start'],
        explanation: '`console.log("Start")` stack par aata hai, `"Start"` print karta hai, aur pop ho jata hai.',
      },
      {
        activeLine: 2,
        eventLoopState: 'Registering timer in Web APIs',
        callStack: ['Global()', 'setTimeout(cb, 0)'],
        webApis: ['Timer(0ms) → cbTimeout'],
        microtaskQueue: [],
        macrotaskQueue: [],
        consoleOutput: ['Start'],
        explanation: '`setTimeout` callback ko browser Web APIs ko handover kar deta hai. Main thread wait nahi karta!',
      },
      {
        activeLine: 4,
        eventLoopState: 'Timer expired → queued as Macrotask',
        callStack: ['Global()'],
        webApis: [],
        microtaskQueue: [],
        macrotaskQueue: ['cbTimeout()'],
        consoleOutput: ['Start'],
        explanation: '0ms timer complete hote hi `cbTimeout` **Macrotask Queue** mein line lagata hai, par abhi stack khali nahi hai.',
      },
      {
        activeLine: 5,
        eventLoopState: 'Queueing Promise callback as Microtask',
        callStack: ['Global()', 'Promise.then(cb)'],
        webApis: [],
        microtaskQueue: ['cbPromise()'],
        macrotaskQueue: ['cbTimeout()'],
        consoleOutput: ['Start'],
        explanation: '`Promise.resolve().then(...)` apna callback high-priority **Microtask Queue** mein dalta hai.',
      },
      {
        activeLine: 8,
        eventLoopState: 'Executing synchronous code',
        callStack: ['Global()', 'console.log("End")'],
        webApis: [],
        microtaskQueue: ['cbPromise()'],
        macrotaskQueue: ['cbTimeout()'],
        consoleOutput: ['Start', 'End'],
        explanation: 'Last synchronous line `"End"` print karti hai. Ab global script khatam hone wala hai.',
      },
      {
        activeLine: 0,
        eventLoopState: 'Call Stack empty → Draining Microtasks FIRST!',
        callStack: [],
        webApis: [],
        microtaskQueue: ['cbPromise()'],
        macrotaskQueue: ['cbTimeout()'],
        consoleOutput: ['Start', 'End'],
        explanation: 'Call Stack khali! **Event Loop** pehle saare **Microtasks** check karta hai — Macrotasks se pehle.',
      },
      {
        activeLine: 6,
        eventLoopState: 'Running Microtask callback',
        callStack: ['cbPromise()', 'console.log("Promise")'],
        webApis: [],
        microtaskQueue: [],
        macrotaskQueue: ['cbTimeout()'],
        consoleOutput: ['Start', 'End', 'Promise'],
        explanation: '`cbPromise` Microtask Queue se Call Stack par aata hai aur `"Promise"` print karta hai.',
      },
      {
        activeLine: 3,
        eventLoopState: 'Microtask Queue empty → Running Macrotask',
        callStack: ['cbTimeout()', 'console.log("Timeout")'],
        webApis: [],
        microtaskQueue: [],
        macrotaskQueue: [],
        consoleOutput: ['Start', 'End', 'Promise', 'Timeout'],
        explanation: 'Ab Microtask Queue khali hai, isliye Event Loop `cbTimeout` ko Macrotask Queue se uthata hai aur `"Timeout"` print hota hai!',
      },
      {
        activeLine: 0,
        eventLoopState: 'Done — All queues empty',
        callStack: [],
        webApis: [],
        microtaskQueue: [],
        macrotaskQueue: [],
        consoleOutput: ['Start', 'End', 'Promise', 'Timeout'],
        explanation: 'Execution complete! Final order: **Start → End → Promise → Timeout**.',
      },
    ],
  },
  {
    id: 'sync',
    label: 'Synchronous Execution (LIFO)',
    code: [
      'function multiply(a, b) {',
      '  return a * b;',
      '}',
      'function printSquare(n) {',
      '  const res = multiply(n, n);',
      '  console.log("Square:", res);',
      '}',
      'printSquare(4);',
    ],
    steps: [
      {
        activeLine: 8,
        eventLoopState: 'Calling printSquare(4)',
        callStack: ['Global()', 'printSquare(4)'],
        webApis: [],
        microtaskQueue: [],
        macrotaskQueue: [],
        consoleOutput: [],
        explanation: '`printSquare(4)` Call Stack ke top par push hota hai.',
      },
      {
        activeLine: 5,
        eventLoopState: 'Nested function pushed onto stack',
        callStack: ['Global()', 'printSquare(4)', 'multiply(4, 4)'],
        webApis: [],
        microtaskQueue: [],
        macrotaskQueue: [],
        consoleOutput: [],
        explanation: '`multiply(4, 4)` stack ke upar push hota hai (LIFO: Last In, First Out).',
      },
      {
        activeLine: 2,
        eventLoopState: 'Returning 16 & popping multiply',
        callStack: ['Global()', 'printSquare(4)'],
        webApis: [],
        microtaskQueue: [],
        macrotaskQueue: [],
        consoleOutput: [],
        explanation: '`multiply` `16` return karke stack se pop ho jata hai. Control `printSquare` par wapas aata hai.',
      },
      {
        activeLine: 6,
        eventLoopState: 'Printing output',
        callStack: ['Global()', 'printSquare(4)', 'console.log(...)'],
        webApis: [],
        microtaskQueue: [],
        macrotaskQueue: [],
        consoleOutput: ['Square: 16'],
        explanation: '`console.log` `"Square: 16"` print karta hai aur turant pop ho jata hai.',
      },
      {
        activeLine: 0,
        eventLoopState: 'Done — Stack empty',
        callStack: [],
        webApis: [],
        microtaskQueue: [],
        macrotaskQueue: [],
        consoleOutput: ['Square: 16'],
        explanation: 'Saare synchronous frames LIFO order mein pop ho gaye. Koi async queue use nahi hui.',
      },
    ],
  },
  {
    id: 'timeout-order',
    label: 'Multiple setTimeout Timers',
    code: [
      'console.log("A");',
      'setTimeout(() => console.log("Timer 50ms"), 50);',
      'setTimeout(() => console.log("Timer 0ms"), 0);',
      'console.log("B");',
    ],
    steps: [
      {
        activeLine: 1,
        eventLoopState: 'Executing sync line',
        callStack: ['Global()', 'console.log("A")'],
        webApis: [],
        microtaskQueue: [],
        macrotaskQueue: [],
        consoleOutput: ['A'],
        explanation: 'Pehli synchronous line `"A"` print hoti hai.',
      },
      {
        activeLine: 2,
        eventLoopState: 'Registering 50ms timer',
        callStack: ['Global()', 'setTimeout(50ms)'],
        webApis: ['Timer(50ms)'],
        microtaskQueue: [],
        macrotaskQueue: [],
        consoleOutput: ['A'],
        explanation: '50ms wala timer Web APIs mein start ho jata hai.',
      },
      {
        activeLine: 3,
        eventLoopState: 'Registering 0ms timer',
        callStack: ['Global()', 'setTimeout(0ms)'],
        webApis: ['Timer(50ms)', 'Timer(0ms)'],
        microtaskQueue: [],
        macrotaskQueue: [],
        consoleOutput: ['A'],
        explanation: '0ms wala timer pehle register nahi hua tha, par jaldi expire hoga.',
      },
      {
        activeLine: 4,
        eventLoopState: 'Executing sync line',
        callStack: ['Global()', 'console.log("B")'],
        webApis: ['Timer(50ms)'],
        microtaskQueue: [],
        macrotaskQueue: ['cb(Timer 0ms)'],
        consoleOutput: ['A', 'B'],
        explanation: '0ms timer expire hokar Macrotask Queue mein aa gaya, par pehle `"B"` print hoga.',
      },
      {
        activeLine: 3,
        eventLoopState: 'Event Loop picks first ready Macrotask',
        callStack: ['cb(Timer 0ms)'],
        webApis: ['Timer(50ms)'],
        microtaskQueue: [],
        macrotaskQueue: [],
        consoleOutput: ['A', 'B', 'Timer 0ms'],
        explanation: 'Stack khali hone par `Timer 0ms` execute hota hai.',
      },
      {
        activeLine: 2,
        eventLoopState: '50ms timer ready → Macrotask runs',
        callStack: ['cb(Timer 50ms)'],
        webApis: [],
        microtaskQueue: [],
        macrotaskQueue: [],
        consoleOutput: ['A', 'B', 'Timer 0ms', 'Timer 50ms'],
        explanation: '50ms baad doosra timer queue hokar execute hota hai. Output: **A → B → Timer 0ms → Timer 50ms**.',
      },
    ],
  },
  {
    id: 'nested-promise',
    label: 'Nested Promises (Microtask Priority)',
    code: [
      'setTimeout(() => console.log("Macro"), 0);',
      'Promise.resolve().then(() => {',
      '  console.log("Micro 1");',
      '  Promise.resolve().then(() => console.log("Micro 2"));',
      '});',
      'console.log("Sync");',
    ],
    steps: [
      {
        activeLine: 1,
        eventLoopState: 'Registering Macrotask timer',
        callStack: ['Global()', 'setTimeout(0)'],
        webApis: ['Timer(0ms)'],
        microtaskQueue: [],
        macrotaskQueue: [],
        consoleOutput: [],
        explanation: '`setTimeout` callback Web APIs mein register hua.',
      },
      {
        activeLine: 2,
        eventLoopState: 'Queueing Microtask 1',
        callStack: ['Global()', 'Promise.then(m1)'],
        webApis: [],
        microtaskQueue: ['m1()'],
        macrotaskQueue: ['Macro()'],
        consoleOutput: [],
        explanation: '`m1` Microtask Queue mein gaya, `Macro` Macrotask Queue mein wait kar raha hai.',
      },
      {
        activeLine: 6,
        eventLoopState: 'Synchronous log finishes',
        callStack: ['Global()', 'console.log("Sync")'],
        webApis: [],
        microtaskQueue: ['m1()'],
        macrotaskQueue: ['Macro()'],
        consoleOutput: ['Sync'],
        explanation: 'Sync code pehle `"Sync"` print karta hai.',
      },
      {
        activeLine: 3,
        eventLoopState: 'Running Microtask 1',
        callStack: ['m1()'],
        webApis: [],
        microtaskQueue: ['m2()'],
        macrotaskQueue: ['Macro()'],
        consoleOutput: ['Sync', 'Micro 1'],
        explanation: '`m1` `"Micro 1"` print karta hai aur ek NAYA Microtask `m2` queue mein dal deta hai!',
      },
      {
        activeLine: 4,
        eventLoopState: 'Draining newly added Microtask 2 BEFORE Macrotask!',
        callStack: ['m2()'],
        webApis: [],
        microtaskQueue: [],
        macrotaskQueue: ['Macro()'],
        consoleOutput: ['Sync', 'Micro 1', 'Micro 2'],
        explanation: 'Event Loop tab tak Microtask Queue khali karta rehta hai jab tak wo **bilkul empty** na ho — isliye `Micro 2` bhi `Macro` se pehle chalega!',
      },
      {
        activeLine: 1,
        eventLoopState: 'Now Macrotask runs',
        callStack: ['Macro()'],
        webApis: [],
        microtaskQueue: [],
        macrotaskQueue: [],
        consoleOutput: ['Sync', 'Micro 1', 'Micro 2', 'Macro'],
        explanation: 'Microtask Queue poori khali hone ke baad hi `"Macro"` print hota hai!',
      },
    ],
  },
  {
    id: 'timeout-with-promise',
    label: 'setTimeout with Promise Inside Callback',
    code: [
      'setTimeout(() => {',
      '  console.log("T1");',
      '  Promise.resolve().then(() => console.log("P inside T1"));',
      '}, 0);',
      'setTimeout(() => console.log("T2"), 0);',
      'console.log("Sync");',
    ],
    steps: [
      {
        activeLine: 5,
        eventLoopState: 'Both timers registered → queued as Macrotasks',
        callStack: ['Global()'],
        webApis: [],
        microtaskQueue: [],
        macrotaskQueue: ['T1()', 'T2()'],
        consoleOutput: [],
        explanation: 'Dono `setTimeout` callbacks Macrotask Queue mein FIFO order mein lage (`T1`, then `T2`).',
      },
      {
        activeLine: 6,
        eventLoopState: 'Executing sync code',
        callStack: ['Global()', 'console.log("Sync")'],
        webApis: [],
        microtaskQueue: [],
        macrotaskQueue: ['T1()', 'T2()'],
        consoleOutput: ['Sync'],
        explanation: 'Synchronous line `"Sync"` print karti hai.',
      },
      {
        activeLine: 2,
        eventLoopState: 'Executing first Macrotask (T1)',
        callStack: ['T1()'],
        webApis: [],
        microtaskQueue: ['P inside T1()'],
        macrotaskQueue: ['T2()'],
        consoleOutput: ['Sync', 'T1'],
        explanation: '`T1` `"T1"` print karta hai aur ek Promise Microtask queue karta hai.',
      },
      {
        activeLine: 3,
        eventLoopState: 'Draining Microtask right after T1 (BEFORE T2!)',
        callStack: ['P inside T1()'],
        webApis: [],
        microtaskQueue: [],
        macrotaskQueue: ['T2()'],
        consoleOutput: ['Sync', 'T1', 'P inside T1'],
        explanation: '**Har ek Macrotask ke baad** Event Loop Microtask Queue drain karta hai — isliye `"P inside T1"` **`T2` se pehle** chalta hai!',
      },
      {
        activeLine: 5,
        eventLoopState: 'Running next Macrotask (T2)',
        callStack: ['T2()'],
        webApis: [],
        microtaskQueue: [],
        macrotaskQueue: [],
        consoleOutput: ['Sync', 'T1', 'P inside T1', 'T2'],
        explanation: 'Ab agla Macrotask `T2` run hota hai. Final order: **Sync → T1 → P inside T1 → T2**!',
      },
    ],
  },
];

@Component({
  selector: 'app-js-event-loop-stepper',
  standalone: true,
  imports: [JsMarkdownPipe],
  templateUrl: './js-event-loop-stepper.component.html',
  styleUrl: './js-event-loop-stepper.component.scss',
})
export class JsEventLoopStepperComponent implements OnDestroy {
  readonly scenarios = SCENARIOS;
  readonly selectedScenarioId = signal<string>(SCENARIOS[0].id);
  readonly stepIndex = signal<number>(0);
  readonly isPlaying = signal<boolean>(false);

  private playTimer?: ReturnType<typeof setInterval>;

  readonly activeScenario = computed<EventLoopScenario>(
    () => this.scenarios.find((s) => s.id === this.selectedScenarioId()) ?? this.scenarios[0]
  );

  readonly currentStep = computed<EventLoopStep>(
    () => this.activeScenario().steps[this.stepIndex()] ?? this.activeScenario().steps[0]
  );

  readonly totalSteps = computed(() => this.activeScenario().steps.length);

  readonly progressPct = computed(() => {
    const total = this.totalSteps();
    if (total <= 1) return 100;
    return Math.round((this.stepIndex() / (total - 1)) * 100);
  });

  selectScenario(id: string): void {
    this.stopAutoPlay();
    this.selectedScenarioId.set(id);
    this.stepIndex.set(0);
  }

  nextStep(): void {
    if (this.stepIndex() < this.totalSteps() - 1) {
      this.stepIndex.update((i) => i + 1);
    } else {
      this.stopAutoPlay();
    }
  }

  prevStep(): void {
    this.stopAutoPlay();
    if (this.stepIndex() > 0) {
      this.stepIndex.update((i) => i - 1);
    }
  }

  reset(): void {
    this.stopAutoPlay();
    this.stepIndex.set(0);
  }

  toggleAutoPlay(): void {
    if (this.isPlaying()) {
      this.stopAutoPlay();
      return;
    }
    if (this.stepIndex() >= this.totalSteps() - 1) {
      this.stepIndex.set(0);
    }
    this.isPlaying.set(true);
    this.playTimer = setInterval(() => {
      if (this.stepIndex() < this.totalSteps() - 1) {
        this.stepIndex.update((i) => i + 1);
      } else {
        this.stopAutoPlay();
      }
    }, 1500);
  }

  private stopAutoPlay(): void {
    this.isPlaying.set(false);
    if (this.playTimer) {
      clearInterval(this.playTimer);
      this.playTimer = undefined;
    }
  }

  ngOnDestroy(): void {
    this.stopAutoPlay();
  }
}
