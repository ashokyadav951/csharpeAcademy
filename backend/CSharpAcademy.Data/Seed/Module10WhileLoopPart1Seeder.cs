using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

/// <summary>
/// Module 10: C# While Loop — Part 1 (Lessons 1–5).
/// Covers Introduction to Loops, Understanding While Loop, Execution Flow,
/// Increment &amp; Decrement in While Loop, and Infinite While Loop Prevention.
/// Every lesson has 3 runnable examples, 1 graded exercise, and 3 balanced quiz questions.
/// Part 1 answer distribution: Pos1=4, Pos2=4, Pos3=4, Pos4=3 (total 15).
/// </summary>
public static class Module10WhileLoopPart1Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // 1. Introduction to Loops in C#
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 1,
            Title = "Introduction to Loops in C#",
            Slug = "csharp-loops-introduction",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 14,
            ShortSummary = "Repeated tasks ko clean, concise aur bug-free tareeke se execute karne ke liye C# loops ka foundation.",
            LearningObjectivesJson = Json(new[]
            {
                "Samajhna ki loops kyun zaroori hain aur copy-paste code se kaise bachate hain.",
                "C# ke main loop constructs (`while`, `do-while`, `for`, `foreach`) ka overview lena.",
                "`while` loop (condition-based) aur `for` loop (counter-based) ka basic difference samajhna."
            }),
            WhatIsConcept = "**Loop** ek control-flow structure hai jo kisi code block ko tab tak repeatedly execute karta hai jab tak di gayi Boolean condition `true` rehti hai.",
            WhyWeNeedIt = "Agar aapko 100 invoices print karni hon ya 10,000 database records process karne hon, to same line baar-baar copy-paste karna impossible hai. Loops ek hi logic ko cleanly repeat karte hain.",
            HinglishExplanation = "Sochiye aapko notebook mein 5 baar `Welcome to C#` likhna hai — haath se 5 lines likhne ke bajay ek **machine (loop)** ko bolo: *'Jab tak count 5 se kam ya barabar hai, print karte raho!'*\n\nC# mein 4 primary loops hote hain:\n- **`while`** → jab iteration count pehle se fixed na ho (condition-driven).\n- **`do-while`** → kam se kam ek baar zaroor chale.\n- **`for`** → jab exact start, stop aur step pehle se pata ho.\n- **`foreach`** → arrays/lists ke har item par loop karne ke liye.",
            EnglishTechnicalDefinition = "A loop in C# is an iteration statement that repeatedly executes a body of statements as long as a controlling Boolean condition holds true or until a collection is exhausted.",
            SyntaxCode = """
while (condition)
{
    // Code to repeat while condition is true
    // Update variable so condition eventually becomes false
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int step = 1;
        while (step <= 4)
        {
            Console.WriteLine($"Step {step}: Processing item");
            step++;
        }
        Console.WriteLine("All steps done!");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int step = 1;", "Loop control variable initialize hua value `1` se."),
                Line("while (step <= 4)", "Har iteration se pehle check hota hai ki `step` 4 ya usse kam hai ya nahi."),
                Line("Console.WriteLine(...);", "Condition `true` hone par current step print hota hai."),
                Line("step++;", "Har round ke baad `step` 1 se badhta hai taaki loop terminate ho sake."),
                Line("Console.WriteLine(\"All steps done!\");", "Condition `false` (`step == 5`) hote hi control loop ke bahar aa jaata hai.")
            }),
            ExpectedOutput = "Step 1: Processing item\nStep 2: Processing item\nStep 3: Processing item\nStep 4: Processing item\nAll steps done!",
            HowItWorksInternally = "C# compiler `while` loop ko MSIL branch instructions (`br` / `brtrue`) mein compile karta hai. Condition evaluate karke True par body execute hoti hai aur jump back hota hai; False par next instruction chal jaata hai.",
            AspNetCoreUsage = "ASP.NET Core background workers, queue polling services, retry policies aur pagination loops mein `while` loop real-world use hota hai.",
            AspNetCoreCodeExample = """
while (!stoppingToken.IsCancellationRequested)
{
    await ProcessNextJobAsync(stoppingToken);
    await Task.Delay(1000, stoppingToken);
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Same line copy-paste karna loop ke bajay", "Console.WriteLine(\"Hi 1\");\nConsole.WriteLine(\"Hi 2\");\nConsole.WriteLine(\"Hi 3\");", "int i = 1;\nwhile (i <= 3)\n{\n    Console.WriteLine($\"Hi {i}\");\n    i++;\n}", "Dynamic count (jaise API response size) ke liye copy-paste kaam nahi karta; loop maintainable aur scalable hai."),
                Mistake("Condition ke baad semicolon lagana", "while (step <= 4);\n{\n    step++;\n}", "while (step <= 4)\n{\n    step++;\n}", "Extra `;` se empty body infinite loop ban jaati hai aur `step++` kabhi run nahi hota!")
            }),
            BestPracticesJson = Json(new[]
            {
                "Condition-based repetition ke liye `while`, aur known fixed count ke liye `for` loop prefer karein.",
                "Har loop ke andar clear termination strategy rakhein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Loops eliminate repetitive boilerplate code.",
                "`while` is an entry-controlled loop (checks condition first)."
            }),
            Summary = "Loops repeated logic ko clean, reusable aur scalable banate hain. C# mein `while`, `do-while`, `for` aur `foreach` alag-alag scenarios solve karte hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int round = 1;
        while (round <= 3)
        {
            Console.WriteLine($"Round {round}");
            round++;
        }
    }
}
""",
            IsPublished = true,
            Examples =
            {
                Example(
                    "Daily Reminder Messages",
                    "Beginner",
                    "Ek hi message ko 3 baar cleanly print karne ke liye loop use karna.",
                    """
using System;

class Program
{
    static void Main()
    {
        int count = 1;
        while (count <= 3)
        {
            Console.WriteLine($"Reminder #{count}: Drink water");
            count++;
        }
    }
}
""",
                    "Reminder #1: Drink water\nReminder #2: Drink water\nReminder #3: Drink water",
                    1
                ),
                Example(
                    "Retry Queue Simulation",
                    "Real-World",
                    "Jab tak message deliver na ho (max 3 attempts), retry karte rehna.",
                    """
using System;

class Program
{
    static void Main()
    {
        int attempt = 1;
        bool delivered = false;

        while (!delivered && attempt <= 3)
        {
            Console.WriteLine($"Attempt {attempt}: Sending SMS...");
            if (attempt == 2)
            {
                delivered = true;
            }
            attempt++;
        }

        Console.WriteLine(delivered ? "Status: Delivered" : "Status: Failed");
    }
}
""",
                    "Attempt 1: Sending SMS...\nAttempt 2: Sending SMS...\nStatus: Delivered",
                    2,
                    true
                ),
                Example(
                    "Batch Page Fetcher",
                    "Enterprise",
                    "API pagination mein jab tak `remainingItems > 0` hai, batches process karna.",
                    """
using System;

class Program
{
    static void Main()
    {
        int remaining = 25;
        int batchSize = 10;
        int page = 1;

        while (remaining > 0)
        {
            int fetched = remaining >= batchSize ? batchSize : remaining;
            remaining -= fetched;
            Console.WriteLine($"Page {page}: fetched {fetched}, remaining {remaining}");
            page++;
        }
    }
}
""",
                    "Page 1: fetched 10, remaining 15\nPage 2: fetched 10, remaining 5\nPage 3: fetched 5, remaining 0",
                    3,
                    true
                )
            },
            Exercises =
            {
                Exercise(
                    "Print Task Queue Labels",
                    "Ek `while` loop likho jo `task` variable ko `1` se `5` tak chalakar `Task 1` se `Task 5` print kare aur end mein `Queue complete` print kare.",
                    """
using System;

class Program
{
    static void Main()
    {
        int task = 1;
        // TODO: while loop se Task 1..5 print karein

        Console.WriteLine("Queue complete");
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int task = 1;
        while (task <= 5)
        {
            Console.WriteLine($"Task {task}");
            task++;
        }
        Console.WriteLine("Queue complete");
    }
}
""",
                    "Task 1\nTask 2\nTask 3\nTask 4\nTask 5\nQueue complete",
                    "Condition `task <= 5` use karein aur body mein `task++;` karna na bhulein.",
                    1,
                    10,
                    DifficultyLevel.Beginner
                )
            },
            QuizQuestions =
            {
                Question(
                    "C# mein jab iteration count pehle se pata na ho aur sirf ek condition check karni ho, kaunsa loop best fit hota hai?",
                    "`while` loop condition-driven hota hai — jab tak condition `true` hai tab tak chalta hai, bhale hi total count pehle se fixed na ho.",
                    1,
                    ("`while` loop", true),
                    ("`switch` statement", false),
                    ("`const` declaration", false),
                    ("`using` directive", false)
                ),
                QuestionWithCode(
                    "Is code ka output kya hoga?",
                    """
int n = 1;
while (n <= 3)
{
    Console.Write(n + " ");
    n++;
}
""",
                    "`n` ki values 1, 2, aur 3 print hoti hain space ke saath. Jab `n` 4 banta hai, condition `false` ho jaati hai.",
                    2,
                    ("1 2", false),
                    ("1 2 3 ", true),
                    ("1 2 3 4 ", false),
                    ("Infinite loop", false)
                ),
                Question(
                    "`while` loop mein condition kab check hoti hai?",
                    "`while` ek entry-controlled loop hai, isliye har iteration se PEHLE condition check hoti hai.",
                    3,
                    ("Sirf loop khatam hone ke baad", false),
                    ("Sirf ek baar program start par", false),
                    ("Har iteration shuru hone se pehle", true),
                    ("Har iteration mein do baar", false)
                )
            }
        },

        // ============================================================
        // 2. Understanding While Loop
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 2,
            Title = "Understanding While Loop",
            Slug = "csharp-while-loop",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Condition-controlled `while` loop ki syntax, zero-iteration behavior aur `bool` expressions ko detail mein samjhein.",
            LearningObjectivesJson = Json(new[]
            {
                "`while` loop ke 3 essential parts — initialization, condition, update — likhna.",
                "Samajhna ki agar initial condition `false` ho to `while` loop 0 baar chalta hai.",
                "Compound Boolean conditions (`&&`, `||`) ke saath `while` loop design karna."
            }),
            WhatIsConcept = "`while` loop ek entry-controlled loop hai jiska test expression hamesha **`bool`** type (`true`/`false`) return karna chahiye.",
            WhyWeNeedIt = "Real apps mein bahut baar pehle check karna zaroori hota hai — jaise balance check karke hi installment deduct karna. Agar initial balance 0 hai, loop 0 baar chalna chahiye.",
            HinglishExplanation = "`while` ka seedha matlab hai **'jab tak'**.\n\n**3 Golden Parts of every `while` loop:**\n1. **Initialization** — loop ke bahar starting value (`int x = 1;`).\n2. **Condition** — `while (x <= 5)` (hamesha `bool` honi chahiye; C# mein `while (1)` compile error hai!).\n3. **Update** — body ke andar value badalna (`x++;`) taaki loop ruke.\n\nAgar pehli hi baar condition `false` ho (jaise `x = 10; while (x <= 5)`), to body **ek baar bhi run nahi** hoti (0 iterations).",
            EnglishTechnicalDefinition = "A C# while statement requires a Boolean expression evaluated before each iteration; if initially false, the body executes zero times.",
            SyntaxCode = """
int i = startValue; // 1. Initialization
while (boolCondition) // 2. Entry condition
{
    // Loop body
    i = nextValue; // 3. Update
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int fuel = 30;
        while (fuel > 0)
        {
            Console.WriteLine($"Fuel left: {fuel}L");
            fuel -= 10;
        }
        Console.WriteLine("Tank empty!");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int fuel = 30;", "Starting fuel level 30L set kiya."),
                Line("while (fuel > 0)", "Jab tak fuel 0 se bada hai tab tak drive continue."),
                Line("Console.WriteLine(...);", "Current fuel print karta hai."),
                Line("fuel -= 10;", "Har cycle mein 10L consume hota hai: 30 → 20 → 10 → 0.")
            }),
            ExpectedOutput = "Fuel left: 30L\nFuel left: 20L\nFuel left: 10L\nTank empty!",
            HowItWorksInternally = "C# strict type-safety enforce karta hai — `while` parentheses ke andar sirf `bool` expression (ya implicitly convertible to `bool`) allowed hai. Integer `0`/`1` directly C++ ki tarah use nahi ho sakta.",
            AspNetCoreUsage = "Background cache refresh, token renewal check, ya `while (reader.Read())` database row reading jaise patterns sab `while` par based hain.",
            AspNetCoreCodeExample = """
while (await reader.ReadAsync(ct))
{
    items.Add(reader.GetString(0));
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Integer ko condition mein dena", "int active = 1;\nwhile (active) { active = 0; }", "bool active = true;\nwhile (active) { active = false; }", "C# mein `while` condition strictly `bool` honi chahiye, `int` nahi (CS0029).")
            }),
            BestPracticesJson = Json(new[]
            {
                "Condition simple aur readable rakhein — complex logic ke liye `bool` variable ya helper method use karein.",
                "Loop variable ko body ke andar consistently update karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Minimum iterations of `while` loop = **0**.",
                "C# enforces Boolean condition (`bool`), not `0`/`1`."
            }),
            Summary = "`while` loop 3 parts par kaam karta hai: initialization, Boolean entry condition, aur update. Initial condition `false` hone par body 0 baar execute hoti hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int battery = 50;
        while (battery >= 20)
        {
            Console.WriteLine($"Battery: {battery}%");
            battery -= 15;
        }
    }
}
""",
            IsPublished = true,
            Examples =
            {
                Example(
                    "Zero-Iteration Safety",
                    "Beginner",
                    "Jab initial condition pehle hi `false` ho, body ek baar bhi nahi chalti.",
                    """
using System;

class Program
{
    static void Main()
    {
        int pendingOrders = 0;
        while (pendingOrders > 0)
        {
            Console.WriteLine("Shipping order...");
            pendingOrders--;
        }
        Console.WriteLine("No pending orders to ship.");
    }
}
""",
                    "No pending orders to ship.",
                    1
                ),
                Example(
                    "Compound Condition with &&",
                    "Real-World",
                    "Do conditions ek saath check karke wallet ya stock khatam hone par rukna.",
                    """
using System;

class Program
{
    static void Main()
    {
        int wallet = 120;
        int stock = 2;
        int price = 50;

        while (wallet >= price && stock > 0)
        {
            wallet -= price;
            stock--;
            Console.WriteLine($"Bought 1 item. Wallet: {wallet}, Stock: {stock}");
        }
    }
}
""",
                    "Bought 1 item. Wallet: 70, Stock: 1\nBought 1 item. Wallet: 20, Stock: 0",
                    2,
                    true
                ),
                Example(
                    "Loan Installment Deduction",
                    "Finance",
                    "Fixed EMI deduct karte hue remaining balance track karna.",
                    """
using System;

class Program
{
    static void Main()
    {
        int balance = 3000;
        int emi = 1000;
        int month = 1;

        while (balance > 0)
        {
            balance -= emi;
            Console.WriteLine($"Month {month}: Paid {emi}, Remaining {balance}");
            month++;
        }
    }
}
""",
                    "Month 1: Paid 1000, Remaining 2000\nMonth 2: Paid 1000, Remaining 1000\nMonth 3: Paid 1000, Remaining 0",
                    3,
                    true
                )
            },
            Exercises =
            {
                Exercise(
                    "Countdown Battery Alert",
                    "Ek `while` loop likho jo `battery = 60` se start kare aur jab tak `battery >= 20` hai, `Battery: {battery}%` print kare, phir `battery -= 20;` kare. End mein `Low battery!` print kare.",
                    """
using System;

class Program
{
    static void Main()
    {
        int battery = 60;
        // TODO: while loop likhein

        Console.WriteLine("Low battery!");
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int battery = 60;
        while (battery >= 20)
        {
            Console.WriteLine($"Battery: {battery}%");
            battery -= 20;
        }
        Console.WriteLine("Low battery!");
    }
}
""",
                    "Battery: 60%\nBattery: 40%\nBattery: 20%\nLow battery!",
                    "`while (battery >= 20)` condition lagayein aur har iteration mein `battery -= 20;` karein.",
                    1,
                    10,
                    DifficultyLevel.Beginner
                )
            },
            QuizQuestions =
            {
                QuestionWithCode(
                    "Is code mein loop body kitni baar chalegi?",
                    """
int count = 10;
while (count < 5)
{
    Console.WriteLine(count);
    count++;
}
""",
                    "`count` pehle se `10` hai jo `5` se chhota nahi hai, isliye entry condition `false` hote hi loop 0 baar chalta hai.",
                    1,
                    ("1 baar", false),
                    ("5 baar", false),
                    ("Compile error", false),
                    ("0 baar", true)
                ),
                Question(
                    "C# mein `while (condition)` ke andar `condition` ka type kya hona chahiye?",
                    "C# strictly typed language hai — `while` condition `bool` (`true`/`false`) honi zaroori hai.",
                    2,
                    ("`bool`", true),
                    ("`int`", false),
                    ("`string`", false),
                    ("`double`", false)
                ),
                Question(
                    "Har `while` loop ke 3 core components kaunse hain?",
                    "Safe aur terminating `while` loop ke liye initialization, Boolean condition, aur state update zaroori hain.",
                    3,
                    ("Class, Namespace, Method", false),
                    ("Initialization, Condition, Update", true),
                    ("Try, Catch, Finally", false),
                    ("Case, Break, Default", false)
                )
            }
        },

        // ============================================================
        // 3. While Loop Execution Flow
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 3,
            Title = "While Loop Execution Flow",
            Slug = "csharp-while-loop-execution-flow",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 16,
            ShortSummary = "Step-by-step dry run trace karke samjhein ki har iteration mein `while` condition aur variables kaise change hote hain.",
            LearningObjectivesJson = Json(new[]
            {
                "Dry-run trace table banakar har iteration ki exact value predict karna.",
                "Statement ordering (`update` print se pehle vs baad) ka output par asar samajhna.",
                "Off-by-one bugs (`<` vs `<=`) pehchanna aur fix karna."
            }),
            WhatIsConcept = "**Execution flow** ka matlab hai exact order jisme initialization, condition evaluation, body statements aur jump-back execute hote hain.",
            WhyWeNeedIt = "Real bugs aksar ek chhoti order mistake se aate hain — jaise `i++` print se pehle likhna ya `<=` ki jagah `<` likh dena (off-by-one error).",
            HinglishExplanation = "`while` loop ko step-by-step trace karna ek super-power hai:\n\n1. Initialization **ek hi baar** run hoti hai.\n2. Condition evaluate hoti hai (`true` ya `false`).\n3. Agar `true` → poori body top-to-bottom run hoti hai → phir **wapas step 2** par jump!\n4. Agar `false` → loop skip → next statement after `}` execute hota hai.\n\n**Dhyan dein:** Body ke andar `i++` print ke **pehle** hai ya **baad mein**, isse output completely badal jaata hai!",
            EnglishTechnicalDefinition = "Execution flow in a while loop alternates between Boolean condition testing and sequential execution of the loop body until the condition evaluates to false.",
            SyntaxCode = """
// Step 1: Initialize once
int i = 1;
// Step 2: Check condition before EVERY iteration
while (i <= 3)
{
    // Step 3: Execute body top-to-bottom
    Console.WriteLine($"Before update: {i}");
    i++;
    // Step 4: Jump back to Step 2
}
// Step 5: Continues here when condition is false
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int i = 1;
        while (i <= 3)
        {
            Console.WriteLine($"Check passed for i={i}");
            i++;
            Console.WriteLine($"After update i={i}");
        }
        Console.WriteLine($"Exited loop with i={i}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int i = 1;", "Start value `1` set hui (sirf ek baar)."),
                Line("while (i <= 3)", "Iteration 1 (`1<=3`), 2 (`2<=3`), 3 (`3<=3`) pass; Iteration 4 (`4<=3`) fail."),
                Line("i++;", "Body ke beech mein `i` update hota hai, isliye `After update` next value dikhata hai."),
                Line("Exited loop with i=4", "Loop khatam hone par `i` ki final value `4` hoti hai.")
            }),
            ExpectedOutput = "Check passed for i=1\nAfter update i=2\nCheck passed for i=2\nAfter update i=3\nCheck passed for i=3\nAfter update i=4\nExited loop with i=4",
            HowItWorksInternally = "Condition exit par hi check hoti hai, beech mein nahi! Agar body ke beech mein variable condition tod de, tab bhi baaki lines us iteration ki poori execute hoti hain jab tak closing `}` tak na pahunch jayein.",
            AspNetCoreUsage = "Debuggers (Visual Studio F10/F11) aur unit tests mein exact loop iteration counts & state transitions trace karne ke liye dry-run skill zaroori hai.",
            AspNetCoreCodeExample = """
int page = 0;
while (hasMore)
{
    page++;
    var batch = await _repo.GetPageAsync(page, 50);
    hasMore = batch.Count == 50;
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Off-by-one error (< vs <=)", "int i = 1;\nwhile (i < 5) { Console.WriteLine(i); i++; }", "int i = 1;\nwhile (i <= 5) { Console.WriteLine(i); i++; }", "`< 5` sirf 1..4 print karega; agar 5 tak print chahiye to `<= 5` likhein."),
                Mistake("Update ko print se pehle rakhna", "int i = 0;\nwhile (i < 3) { Console.WriteLine(i); i++; }", "int i = 0;\nwhile (i < 3) { i++; Console.WriteLine(i); }", "Order badalne se output `0,1,2` se `1,2,3` ban jaata hai — intentionally choose karein!")
            }),
            BestPracticesJson = Json(new[]
            {
                "Complex loops ko pen-paper ya table par 3 iterations ke liye dry run karein.",
                "Loop boundary `<` vs `<=` aur starting value `0` vs `1` consistently match karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Condition is NOT re-checked mid-body; only at the top of each iteration.",
                "After exit, the loop variable holds the first value that made the condition `false`."
            }),
            Summary = "Execution flow aur dry-run trace se off-by-one aur statement-order bugs pehle hi pakde jaate hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int x = 0;
        while (x < 3)
        {
            x++;
            Console.WriteLine($"x is now {x}");
        }
        Console.WriteLine($"Final x = {x}");
    }
}
""",
            IsPublished = true,
            Examples =
            {
                Example(
                    "Update Before Print vs After Print",
                    "Beginner",
                    "Statement order badalne se output kaise shift hota hai.",
                    """
using System;

class Program
{
    static void Main()
    {
        int a = 0;
        Console.WriteLine("Update AFTER print:");
        while (a < 3)
        {
            Console.Write(a + " ");
            a++;
        }

        Console.WriteLine("\nUpdate BEFORE print:");
        int b = 0;
        while (b < 3)
        {
            b++;
            Console.Write(b + " ");
        }
        Console.WriteLine();
    }
}
""",
                    "Update AFTER print:\n0 1 2 \nUpdate BEFORE print:\n1 2 3",
                    1
                ),
                Example(
                    "Mid-Body Value Change Still Finishes Body",
                    "Intermediate",
                    "Condition body ke beech mein false ho jaaye phir bhi baaki lines run hoti hain.",
                    """
using System;

class Program
{
    static void Main()
    {
        int score = 1;
        while (score <= 2)
        {
            Console.WriteLine($"Start: {score}");
            score += 2;
            Console.WriteLine($"End of body still ran! score={score}");
        }
    }
}
""",
                    "Start: 1\nEnd of body still ran! score=3",
                    2,
                    true
                ),
                Example(
                    "Trace Table Output for Doubling",
                    "Real-World",
                    "Memory buffer capacity doubling trace karna (`16 -> 32 -> 64 -> 128`).",
                    """
using System;

class Program
{
    static void Main()
    {
        int capacity = 16;
        int target = 100;
        int resizeCount = 0;

        while (capacity < target)
        {
            capacity *= 2;
            resizeCount++;
            Console.WriteLine($"Resize #{resizeCount}: capacity={capacity}");
        }
        Console.WriteLine($"Ready with capacity={capacity}");
    }
}
""",
                    "Resize #1: capacity=32\nResize #2: capacity=64\nResize #3: capacity=128\nReady with capacity=128",
                    3,
                    true
                )
            },
            Exercises =
            {
                Exercise(
                    "Fix Off-by-One Trace",
                    "Ek `while` loop likho jo `i = 1` se `4` tak print kare (`Run 1`..`Run 4`) aur loop exit hone ke baad `Exit i=5` print kare.",
                    """
using System;

class Program
{
    static void Main()
    {
        int i = 1;
        // TODO: loop likhein taaki Run 1..4 aur Exit i=5 print ho
        Console.WriteLine($"Exit i={i}");
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int i = 1;
        while (i <= 4)
        {
            Console.WriteLine($"Run {i}");
            i++;
        }
        Console.WriteLine($"Exit i={i}");
    }
}
""",
                    "Run 1\nRun 2\nRun 3\nRun 4\nExit i=5",
                    "Condition `i <= 4` rakhein aur print ke baad `i++;` karein.",
                    1,
                    10,
                    DifficultyLevel.Beginner
                )
            },
            QuizQuestions =
            {
                QuestionWithCode(
                    "Is code ke end mein `i` ki value kya print hogi?",
                    """
int i = 2;
while (i < 6)
{
    i += 2;
}
Console.WriteLine(i);
""",
                    "Trace: 2 -> 4 -> 6. Jab `i == 6` hota hai tab `6 < 6` false hai, isliye loop exit par `6` print hota hai.",
                    1,
                    ("4", false),
                    ("5", false),
                    ("6", true),
                    ("8", false)
                ),
                QuestionWithCode(
                    "Is code ka output kya hoga?",
                    """
int x = 1;
while (x <= 2)
{
    x++;
    Console.Write(x + " ");
}
""",
                    "`x++` print se pehle hai: jab `x=1` → `2` print; jab `x=2` → `3` print.",
                    2,
                    ("1 2 ", false),
                    ("1 2 3 ", false),
                    ("2 ", false),
                    ("2 3 ", true)
                ),
                Question(
                    "Agar loop body ke beech mein variable update hokar condition `false` ho jaye, to kya hota hai?",
                    "`while` condition sirf iteration start par check hoti hai, isliye current body ki remaining lines poori run hoti hain.",
                    3,
                    ("Current iteration poori hoti hai, phir next top check par exit hota hai", true),
                    ("Usi millisecond program crash ho jaata hai", false),
                    ("Compiler automatically `break` insert karta hai", false),
                    ("Loop pichli line par reverse jaata hai", false)
                )
            }
        },

        // ============================================================
        // 4. Increment and Decrement in While Loop
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 4,
            Title = "Increment and Decrement in While Loop",
            Slug = "csharp-while-loop-increment-decrement",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 14,
            ShortSummary = "`++`, `--`, `+=`, `-=`, step sizes aur pre vs post increment/decrement ka `while` loop mein exact behavior.",
            LearningObjectivesJson = Json(new[]
            {
                "Counting up (`i++`, `i += 2`) aur counting down (`i--`, `i -= 5`) likhna.",
                "Pre-increment (`++i`) aur post-increment (`i++`) ka difference `while` condition mein samajhna.",
                "Even/odd number sequences aur countdown timers banana."
            }),
            WhatIsConcept = "Loop progression ke liye increment (`++`, `+=`) aur decrement (`--`, `-=`) operators control variable ko termination condition ki taraf move karte hain.",
            WhyWeNeedIt = "Kabhi 1-1 step chahiye, kabhi even numbers (`+= 2`), aur kabhi rocket launch countdown (`--`). Right step size aur direction se exact sequence banta hai.",
            HinglishExplanation = "- **`i++`** (post-increment): pehle current value use karo, phir 1 badhao.\n- **`++i`** (pre-increment): pehle 1 badhao, phir new value use karo.\n- **`i += step`** / **`i -= step`**: 1 se zyada step lene ke liye (`2, 4, 6` ya `100, 90, 80`).\n- **Warning:** Agar condition `i <= 10` ho aur aap galti se `i--` kar do, to `i` ulta `0, -1, -2...` jaakar infinite loop ban jayega!",
            EnglishTechnicalDefinition = "Increment and decrement operators adjust the loop control variable by one (or by a custom delta via compound assignment), advancing execution toward loop termination.",
            SyntaxCode = """
// Forward by 1
i++;
// Reverse by 1
j--;
// Custom step size
k += 2;
m -= 10;
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int even = 2;
        while (even <= 10)
        {
            Console.Write(even + " ");
            even += 2;
        }
        Console.WriteLine();

        int timer = 3;
        while (timer >= 1)
        {
            Console.WriteLine($"Launch in {timer}...");
            timer--;
        }
        Console.WriteLine("Liftoff!");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("even += 2;", "`2, 4, 6, 8, 10` — custom step size 2."),
                Line("timer--;", "`3, 2, 1` — reverse countdown using decrement operator.")
            }),
            ExpectedOutput = "2 4 6 8 10 \nLaunch in 3...\nLaunch in 2...\nLaunch in 1...\nLiftoff!",
            HowItWorksInternally = "`i++` aur `++i` standalone statement ke roop mein same IL emit karte hain, par expression ke andar (`while (i++ < 3)` vs `while (++i < 3)`) evaluate order alag hota hai.",
            AspNetCoreUsage = "Exponential backoff retries (`delay *= 2`), reverse history scan (`index--`), aur chunk offsets (`offset += pageSize`) daily ASP.NET Core patterns hain.",
            AspNetCoreCodeExample = """
int delayMs = 200;
while (delayMs <= 1600)
{
    // wait & retry
    delayMs *= 2;
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Ulte direction mein update karna", "int i = 1;\nwhile (i <= 5) { Console.WriteLine(i); i--; }", "int i = 1;\nwhile (i <= 5) { Console.WriteLine(i); i++; }", "`i--` se value condition se door jaati hai aur infinite loop ban jaata hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Readability ke liye `while (i++ < 5)` jaise tricky side-effects avoid karein — update ko body ke andar clear line par likhein.",
                "Step direction (`+` vs `-`) ko condition (`<` vs `>`) se hamesha verify karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`i++` uses old value then increments; `++i` increments first.",
                "Prefer explicit update lines inside the loop body for clarity."
            }),
            Summary = "`++`, `--`, `+=`, `-=` aur `*=` loop control variable ko forward, reverse ya custom steps mein move karte hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int n = 10;
        while (n >= 2)
        {
            Console.Write(n + " ");
            n -= 2;
        }
        Console.WriteLine();
    }
}
""",
            IsPublished = true,
            Examples =
            {
                Example(
                    "Pre vs Post Increment in Condition",
                    "Intermediate",
                    "`while (a++ < 3)` vs `while (++b < 3)` ka exact difference run karke dekhein.",
                    """
using System;

class Program
{
    static void Main()
    {
        int a = 0;
        Console.Write("Post (a++ < 3): ");
        while (a++ < 3)
        {
            Console.Write(a + " ");
        }

        int b = 0;
        Console.Write("\nPre (++b < 3): ");
        while (++b < 3)
        {
            Console.Write(b + " ");
        }
        Console.WriteLine();
    }
}
""",
                    "Post (a++ < 3): 1 2 3 \nPre (++b < 3): 1 2",
                    1
                ),
                Example(
                    "Custom Step Price Tiers",
                    "Real-World",
                    "Discount slabs ko 5% step se print karna.",
                    """
using System;

class Program
{
    static void Main()
    {
        int discount = 5;
        while (discount <= 25)
        {
            Console.WriteLine($"Tier Discount: {discount}%");
            discount += 5;
        }
    }
}
""",
                    "Tier Discount: 5%\nTier Discount: 10%\nTier Discount: 15%\nTier Discount: 20%\nTier Discount: 25%",
                    2,
                    true
                ),
                Example(
                    "Exponential Backoff Schedule",
                    "Enterprise",
                    "API retry delays ko `*= 2` se double karte jaana.",
                    """
using System;

class Program
{
    static void Main()
    {
        int delayMs = 250;
        int retry = 1;
        while (delayMs <= 2000)
        {
            Console.WriteLine($"Retry {retry}: wait {delayMs}ms");
            delayMs *= 2;
            retry++;
        }
    }
}
""",
                    "Retry 1: wait 250ms\nRetry 2: wait 500ms\nRetry 3: wait 1000ms\nRetry 4: wait 2000ms",
                    3,
                    true
                )
            },
            Exercises =
            {
                Exercise(
                    "Reverse Countdown by 5",
                    "Ek `while` loop likho jo `20` se start karke `5` ke step se reverse count kare (`20`, `15`, `10`, `5`) aur end mein `Done` print kare.",
                    """
using System;

class Program
{
    static void Main()
    {
        int value = 20;
        // TODO: while loop se 20, 15, 10, 5 print karein

        Console.WriteLine("Done");
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int value = 20;
        while (value >= 5)
        {
            Console.WriteLine(value);
            value -= 5;
        }
        Console.WriteLine("Done");
    }
}
""",
                    "20\n15\n10\n5\nDone",
                    "`while (value >= 5)` ke andar `Console.WriteLine(value);` aur `value -= 5;` likhein.",
                    1,
                    10,
                    DifficultyLevel.Beginner
                )
            },
            QuizQuestions =
            {
                QuestionWithCode(
                    "Is code ka output kya hoga?",
                    """
int x = 1;
while (x <= 9)
{
    Console.Write(x + " ");
    x += 4;
}
""",
                    "`x` values 1, 5, aur 9 print hoti hain; next value 13 par loop ruk jaata hai.",
                    1,
                    ("1 5 ", false),
                    ("1 5 9 ", true),
                    ("5 9 13 ", false),
                    ("1 4 9 ", false)
                ),
                Question(
                    "`while (++i < 3)` mein agar `i` ki initial value `0` ho to loop body kitni baar chalegi?",
                    "Check 1: `++i` = 1 (`1 < 3` true). Check 2: `++i` = 2 (`2 < 3` true). Check 3: `++i` = 3 (`3 < 3` false). Total 2 baar!",
                    2,
                    ("0 baar", false),
                    ("1 baar", false),
                    ("2 baar", true),
                    ("3 baar", false)
                ),
                Question(
                    "Agar condition `while (count <= 10)` ho aur body mein galti se `count--` likh dein, to kya problem hogi?",
                    "`count` 10 ki taraf badhne ke bajay neeche girta jayega, isliye condition hamesha `true` rehkar infinite loop bana degi.",
                    3,
                    ("Loop 10 baar chalega", false),
                    ("Compile error aayega", false),
                    ("Loop 0 baar chalega", false),
                    ("Infinite loop (integer underflow tak)", true)
                )
            }
        },

        // ============================================================
        // 5. Infinite While Loop and How to Avoid It
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 5,
            Title = "Infinite While Loop and How to Avoid It",
            Slug = "csharp-infinite-while-loop",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Infinite loops kyun bante hain, unhe safely guard kaise karein, aur intentional `while (true)` + exit guard pattern.",
            LearningObjectivesJson = Json(new[]
            {
                "Unintentional infinite loop ke 4 common causes pehchanna.",
                "Max-iteration safety guard (`maxAttempts`) pattern apply karna.",
                "Controlled `while (true)` loop ko clear exit condition se safely terminate karna."
            }),
            WhatIsConcept = "**Infinite loop** aisa loop hai jiski terminating condition kabhi `false` nahi hoti, jisse program hang, timeout ya high CPU consume karta hai.",
            WhyWeNeedIt = "Production servers aur APIs mein ek accidental infinite loop poore thread pool ko freeze kar sakta hai. Iska detection aur prevention har developer ke liye must-know hai.",
            HinglishExplanation = "**Accidental infinite loop ke top causes:**\n1. Update line (`i++`) bhool jaana.\n2. Galat direction (`i--` jab condition `i <= 10` ho).\n3. `while (x == 10)` jaise strict equality check jisme `x` `10` ko skip karke `11` ban jaata hai!\n4. Extra semicolon: `while (x < 5);`.\n\n**Safe Prevention:**\n- Hamesha `maxIterations` safety counter lagayein.\n- Equality (`!=`) ke bajay inequality (`<`, `<=`, `>=`) prefer karein.\n- Note: Controlled `while (true)` server/menu loops mein **intentional** hota hai — jab andar clear exit condition (`break` / `return` / `CancellationToken`) ho!",
            EnglishTechnicalDefinition = "An infinite loop repeats indefinitely because its exit condition never becomes false. Defensive bounds checks, inequality operators, and explicit exit guards prevent runaway execution.",
            SyntaxCode = """
// Safe guarded loop pattern
int iterations = 0;
const int maxIterations = 10;

while (!done && iterations < maxIterations)
{
    iterations++;
    // work...
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int attempts = 0;
        const int maxAttempts = 4;
        bool connected = false;

        while (!connected && attempts < maxAttempts)
        {
            attempts++;
            Console.WriteLine($"Connecting (attempt {attempts}/{maxAttempts})...");
            if (attempts == 3)
            {
                connected = true;
            }
        }

        Console.WriteLine(connected ? "Connected!" : "Timed out safely.");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("const int maxAttempts = 4;", "Hard safety cap taaki loop kabhi infinite na ban sake."),
                Line("while (!connected && attempts < maxAttempts)", "Ya to connection mil jaaye ya max attempts poori ho — dono mein loop rukega."),
                Line("attempts++;", "Sabse pehle counter badhaya taaki guard hamesha progress kare.")
            }),
            ExpectedOutput = "Connecting (attempt 1/4)...\nConnecting (attempt 2/4)...\nConnecting (attempt 3/4)...\nConnected!",
            HowItWorksInternally = "Isolated runners aur cloud containers timeout limits (`5s`/`25s`) lagate hain taaki infinite loop CPU/RAM exhaust na kare. Real apps mein `CancellationToken` aur `maxIterations` se proactive guard rakha jaata hai.",
            AspNetCoreUsage = "BackgroundService workers `while (!stoppingToken.IsCancellationRequested)` use karte hain — shutdown signal milte hi loop cleanly exit karta hai.",
            AspNetCoreCodeExample = """
int maxPolls = 1000;
int polls = 0;
while (!ct.IsCancellationRequested && polls++ < maxPolls)
{
    await HandleMessageAsync(ct);
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Exact equality (!=) se step skip hona", "int x = 1;\nwhile (x != 10) { x += 2; }", "int x = 1;\nwhile (x < 10) { x += 2; }", "`1,3,5,7,9,11` — `10` kabhi hit nahi hota, isliye `!=` infinite loop bana deta hai! `<` safe hai."),
                Mistake("Update statement bhool jaana", "int i = 0;\nwhile (i < 5) { Console.WriteLine(i); }", "int i = 0;\nwhile (i < 5) { Console.WriteLine(i); i++; }", "Missing `i++` se `i` hamesha `0` rehta hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Hamesha `!=` ke bajay `<`, `<=`, `>`, `>=` range conditions prefer karein.",
                "External/network retry loops par `maxAttempts` guard mandatory rakhein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Check for: missing update, wrong direction, `!=` skipping, and stray `;`.",
                "Intentional `while (true)` is fine ONLY with a guaranteed exit path."
            }),
            Summary = "Defensive bounds (`maxAttempts`), proper update direction, aur range checks (`<`/`<=`) accidental infinite loops se bachate hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int x = 1;
        while (x <= 9)
        {
            Console.WriteLine(x);
            x += 2;
        }
    }
}
""",
            IsPublished = true,
            Examples =
            {
                Example(
                    "Avoiding != Skip Bug",
                    "Beginner",
                    "`x != 10` ki jagah `x < 10` use karke odd increments ko safe banana.",
                    """
using System;

class Program
{
    static void Main()
    {
        int x = 1;
        while (x < 10)
        {
            Console.Write(x + " ");
            x += 2;
        }
        Console.WriteLine($"\nSafely stopped at x={x}");
    }
}
""",
                    "1 3 5 7 9 \nSafely stopped at x=11",
                    1
                ),
                Example(
                    "Max Retry Safety Cap",
                    "Real-World",
                    "Agar server kabhi respond na kare tab bhi loop exact 3 attempts par gracefully stop ho.",
                    """
using System;

class Program
{
    static void Main()
    {
        int retries = 0;
        const int maxRetries = 3;
        bool ok = false;

        while (!ok && retries < maxRetries)
        {
            retries++;
            Console.WriteLine($"Ping #{retries}: Timeout");
        }
        Console.WriteLine("Aborted after max retries.");
    }
}
""",
                    "Ping #1: Timeout\nPing #2: Timeout\nPing #3: Timeout\nAborted after max retries.",
                    2,
                    true
                ),
                Example(
                    "Safety Guard Inside Polling Loop",
                    "Enterprise",
                    "Intentional loop state flag ke saath max cycle limit lagana.",
                    """
using System;

class Program
{
    static void Main()
    {
        bool running = true;
        int cycles = 0;

        while (running)
        {
            cycles++;
            Console.WriteLine($"Worker cycle {cycles}");
            if (cycles >= 3)
            {
                running = false;
            }
        }
        Console.WriteLine("Worker stopped cleanly.");
    }
}
""",
                    "Worker cycle 1\nWorker cycle 2\nWorker cycle 3\nWorker stopped cleanly.",
                    3,
                    true
                )
            },
            Exercises =
            {
                Exercise(
                    "Safe Connection Guard",
                    "Ek `while` loop likho jo `attempts = 0`, `maxAttempts = 3`, `bool ready = false` use kare. Har round mein `Try {attempts}` print kare jab tak `!ready && attempts < maxAttempts`, aur end mein `Stopped safely` print kare.",
                    """
using System;

class Program
{
    static void Main()
    {
        int attempts = 0;
        const int maxAttempts = 3;
        bool ready = false;
        // TODO: safe guarded while loop likhein

        Console.WriteLine("Stopped safely");
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int attempts = 0;
        const int maxAttempts = 3;
        bool ready = false;
        while (!ready && attempts < maxAttempts)
        {
            attempts++;
            Console.WriteLine($"Try {attempts}");
        }
        Console.WriteLine("Stopped safely");
    }
}
""",
                    "Try 1\nTry 2\nTry 3\nStopped safely",
                    "Body ki shuruat mein `attempts++;` karein, phir `Console.WriteLine($\"Try {attempts}\");` print karein.",
                    1,
                    15,
                    DifficultyLevel.Beginner
                )
            },
            QuizQuestions =
            {
                QuestionWithCode(
                    "Ye loop infinite kyun ban jaata hai?",
                    """
int x = 1;
while (x != 6)
{
    x += 2;
}
""",
                    "`x` ki values `1, 3, 5, 7, 9...` hoti hain — `6` kabhi nahi aata, isliye `x != 6` hamesha `true` rehta hai.",
                    1,
                    ("`x` odd values se `6` ko skip kar jaata hai", true),
                    ("`+=` `while` mein invalid hai", false),
                    ("`int` 6 hold nahi kar sakta", false),
                    ("`while` mein `!=` compile error hai", false)
                ),
                Question(
                    "Kaunsi coding habit unintentional infinite loops ko sabse zyada prevent karti hai?",
                    "Max-iteration safety cap (`attempts < maxAttempts`) aur clear update logic infinite hangs rokta hai.",
                    2,
                    ("Sirf `double` variable use karna", false),
                    ("Max-iteration guard + range condition (`<`/`<=`) lagana", true),
                    ("Semicolon `while (cond);` lagana", false),
                    ("`default` branch add karna", false)
                ),
                Question(
                    "Intentional `while (true)` loop kab valid aur safe maana jaata hai?",
                    "Jab loop body ke andar guaranteed exit path (`break`, `return`, ya `CancellationToken`/flag check) maujood ho.",
                    3,
                    ("Kabhi nahi — C# compile error deta hai", false),
                    ("Sirf jab uske andar koi variable na ho", false),
                    ("Jab body mein clear aur reachable exit condition ho", true),
                    ("Jab `Console.WriteLine` na likha ho", false)
                )
            }
        }
    };
}
