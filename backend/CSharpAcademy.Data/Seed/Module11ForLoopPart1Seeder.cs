using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

/// <summary>
/// Module 11: C# For Loop — Part 1 (Lessons 1–5).
/// Covers Introduction to For Loop, Syntax &amp; Execution, Init/Condition/Increment,
/// Forward &amp; Reverse Counting, and Multiple Variables in For Loop.
/// Part 1 answer distribution: Pos1=4, Pos2=4, Pos3=4, Pos4=3 (total 15).
/// </summary>
public static class Module11ForLoopPart1Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // 1. Introduction to For Loop
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 1,
            Title = "Introduction to For Loop",
            Slug = "csharp-for-loop-introduction",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Fixed-count iteration ke liye sabse clean C# loop — `for` vs `while` ka clear comparison.",
            LearningObjectivesJson = Json(new[]
            {
                "Samajhna ki `for` loop kab choose karna chahiye aur `while` se kya difference hai.",
                "Initialization, condition aur update ek hi readable header line mein dekhna.",
                "Fixed-range counting, batch IDs aur invoice numbering `for` loop se likhna."
            }),
            WhatIsConcept = "**`for` loop** ek entry-controlled iteration statement hai jo **initialization, condition check aur counter update** ko ek hi compact header line mein rakhta hai.",
            WhyWeNeedIt = "`while` loop mein counter declare upar aur update neeche hota hai — kabhi-kabhi `i++` bhoolne se infinite loop ban jaata hai. `for` loop sab 3 parts ek jagah rakh kar yeh bug drastically kam karta hai!",
            HinglishExplanation = "**`while` vs `for` simple rule:**\n- **`while`** → jab iteration count pehle se pata na ho (user input retry, queue polling).\n- **`for`** → jab start, end aur step **pehle se fixed** ho (1 se 10 tak print, 12 months EMI, array indices `0..n-1`).\n\nEk hi line mein sab clear:\n```csharp\nfor (int i = 1; i <= 5; i++)\n{\n    Console.WriteLine(i);\n}\n```",
            EnglishTechnicalDefinition = "The for statement provides compact counter-controlled iteration by combining initializer, loop condition, and iterator expression in a single header.",
            SyntaxCode = """
for (initializer; condition; iterator)
{
    // Repeated body
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"Invoice #{i}");
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int i = 1;", "Loop start hone se pehle ek hi baar execute hota hai."),
                Line("i <= 5;", "Har iteration se pehle check hota hai; false par loop stop."),
                Line("i++", "Har iteration ki body ke baad `i` 1 se badhta hai.")
            }),
            ExpectedOutput = "Invoice #1\nInvoice #2\nInvoice #3\nInvoice #4\nInvoice #5",
            HowItWorksInternally = "IL level par `for` loop exact `while` loop jaisa branch sequence banata hai; difference sirf readability aur loop variable `i` ke tighter scope mein hai.",
            AspNetCoreUsage = "Batch report generation, multi-year amortization schedules, aur fixed-size seed data generation mein `for` loop standard choice hai.",
            AspNetCoreCodeExample = """
for (int month = 1; month <= tenureMonths; month++)
{
    schedule.Add(BuildInstallmentRow(month, monthlyEmi));
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Off-by-one (`<` vs `<=`)", "for (int i = 1; i < 5; i++) // prints 1..4 only!", "for (int i = 1; i <= 5; i++) // prints 1..5", "1-based counting mein `<=` inclusive upper bound use karein; 0-based array indexing mein `< Length`.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Fixed count loops ke liye `while` ke bajay `for` use karein.",
                "Loop counter ka scope `for` header ke andar hi rakhein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Known count → `for`; unknown condition → `while`.",
                "0-based indexing uses `i < count`; 1-based uses `i <= count`."
            }),
            Summary = "`for` loop fixed-count iterations ko compact, safe aur easy-to-read banata hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"Round {i}");
        }
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("E-Commerce Coupon Batch IDs", "E-commerce", "1 se 4 tak promo coupon codes generate karna.", """
using System;

class Program
{
    static void Main()
    {
        for (int i = 1; i <= 4; i++)
        {
            Console.WriteLine($"PROMO-{i:D3}");
        }
    }
}
""", "PROMO-001\nPROMO-002\nPROMO-003\nPROMO-004", 1, true),
                Example("Employee Zero-Based Array Loop", "Employee Management", "0-based indexing (`< Length`) se employee names print karna.", """
using System;

class Program
{
    static void Main()
    {
        string[] staff = { "Aarav", "Meera", "Kabir" };

        for (int i = 0; i < staff.Length; i++)
        {
            Console.WriteLine($"Index {i}: {staff[i]}");
        }
    }
}
""", "Index 0: Aarav\nIndex 1: Meera\nIndex 2: Kabir", 2),
                Example("Same Task: For vs While Comparison", "Student Results", "1 se 3 tak sum calculate karke compact `for` clarity dikhana.", """
using System;

class Program
{
    static void Main()
    {
        int sum = 0;
        for (int n = 1; n <= 3; n++)
        {
            sum += n;
        }
        Console.WriteLine($"Sum: {sum}");
    }
}
""", "Sum: 6", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Generate 5 Ticket Numbers",
                    "`for` loop use karke `Ticket #1` se `Ticket #5` tak exact 5 lines print karein.",
                    """
using System;

class Program
{
    static void Main()
    {
        // for loop se Ticket #1 se Ticket #5 print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"Ticket #{i}");
        }
    }
}
""",
                    "Ticket #1\nTicket #2\nTicket #3\nTicket #4\nTicket #5",
                    "`for (int i = 1; i <= 5; i++)` likhein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 1
                Question("Jab start, end aur step count pehle se fixed ho, to kaunsa loop best choice hai?",
                    "Counter-based fixed repetition ke liye `for` loop sabse clean aur safe hai.",
                    1,
                    ("for loop", true),
                    ("while loop", false),
                    ("switch statement", false),
                    ("try-catch block", false)),
                // Pos 2
                QuestionWithCode("Is loop mein kitni lines print hongi?",
                    "for (int i = 1; i < 5; i++) Console.WriteLine(i);",
                    "`i = 1, 2, 3, 4` par condition `i < 5` true hoti hai — total `4` lines.",
                    2,
                    ("5 lines", false),
                    ("4 lines", true),
                    ("3 lines", false),
                    ("Infinite loop", false)),
                // Pos 3
                Question("`for (int i = 0; i < arr.Length; i++)` mein `<=` ki jagah `<` kyun use karte hain?",
                    "Arrays 0-based hote hain; last valid index `Length - 1` hota hai (`arr[Length]` throws `IndexOutOfRangeException`).",
                    3,
                    ("Kyunki arrays 1-based hote hain", false),
                    ("Sirf speed double karne ke liye", false),
                    ("Kyunki last valid index `Length - 1` hota hai", true),
                    ("Compiler `<=` reject karta hai", false))
            }
        },

        // ============================================================
        // 2. For Loop Syntax and Execution
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 2,
            Title = "For Loop Syntax and Execution",
            Slug = "csharp-for-loop-syntax",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Step-by-step execution trace: init (1×) → condition → body → iterator → condition.",
            LearningObjectivesJson = Json(new[]
            {
                "`for` loop ke 4 exact execution phases step-by-step trace karna.",
                "Samajhna ki condition false hone par body 0 baar execute ho sakti hai.",
                "Iterator update kab run hota hai (body ke BAAD, condition se PEHLE) clearly jaanna."
            }),
            WhatIsConcept = "Har `for` loop ek strict **4-step cycle** follow karta hai: **1) Initialize** (sirf ek baar) → **2) Check Condition** → **3) Execute Body** → **4) Run Iterator**, phir repeat Step 2!",
            WhyWeNeedIt = "Execution order clear hone se off-by-one bugs, unexpected final values aur empty-range skips turant samajh aate hain.",
            HinglishExplanation = "**Trace Table for `for (int i = 1; i <= 2; i++)`:**\n1. `i = 1` (init — sirf 1 baar!)\n2. `1 <= 2` is `true` → Body runs (`1`)\n3. `i++` → `i = 2`\n4. `2 <= 2` is `true` → Body runs (`2`)\n5. `i++` → `i = 3`\n6. `3 <= 2` is `false` → **LOOP EXIT!**\n\n*Important:* Agar initial condition hi `false` ho (`int i = 10; i <= 5; i++`), to body **0 baar** run hoti hai!",
            EnglishTechnicalDefinition = "A for loop executes its initializer once, then repeatedly evaluates the condition; if true, it executes the body followed by the iterator expression before re-evaluating the condition.",
            SyntaxCode = """
for (/* 1. once */ int i = 0; /* 2. check */ i < 3; /* 4. after body */ i++)
{
    /* 3. body runs when condition is true */
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Before Loop");

        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"Body i = {i}");
        }

        Console.WriteLine("After Loop");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("for (int i = 1; i <= 3; i++)", "Init runs once, body runs for `i = 1, 2, 3`, then `i = 4` fails condition."),
                Line("Console.WriteLine(\"After Loop\");", "Executes immediately after condition becomes false.")
            }),
            ExpectedOutput = "Before Loop\nBody i = 1\nBody i = 2\nBody i = 3\nAfter Loop",
            HowItWorksInternally = "Notice iterator (`i++`) runs **after** the entire body finishes — never before the first iteration.",
            AspNetCoreUsage = "Loop trace reasoning helps avoid subtle pagination bugs (`skip = page * size`) and off-by-one billing cycles.",
            AspNetCoreCodeExample = """
for (int page = 1; page <= totalPages; page++)
{
    var batch = await FetchPageAsync(page, ct);
    allRows.AddRange(batch);
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Header ke baad extra semicolon lagana", "for (int i = 1; i <= 3; i++);\n{\n    Console.WriteLine(i);\n}", "for (int i = 1; i <= 3; i++)\n{\n    Console.WriteLine(i);\n}", "Extra `;` loop body ko empty bana deta hai aur neeche block ko out-of-scope error ya 1× run deta hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Hamesha curly braces `{ }` lagayein aur header ke baad semicolon mat lagayein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Order: Init → Condition → Body → Iterator → Condition.",
                "If condition is initially `false`, body executes 0 times."
            }),
            Summary = "4-step execution trace samajhne se har `for` loop predict aur debug karna effortless ho jaata hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        for (int i = 5; i <= 3; i++)
        {
            Console.WriteLine("Won't print");
        }
        Console.WriteLine("Loop skipped cleanly");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Initially False Condition (0 Runs)", "E-commerce", "Starting value bound se bada ho to loop body bilkul run nahi hoti.", """
using System;

class Program
{
    static void Main()
    {
        int pendingCount = 0;

        for (int i = 1; i <= pendingCount; i++)
        {
            Console.WriteLine($"Dispatch #{i}");
        }

        Console.WriteLine("No pending orders");
    }
}
""", "No pending orders", 1, true),
                Example("Custom Step Size (+2)", "Student Results", "Even roll numbers `2, 4, 6, 8` iterate karna.", """
using System;

class Program
{
    static void Main()
    {
        for (int roll = 2; roll <= 8; roll += 2)
        {
            Console.WriteLine($"Even Roll: {roll}");
        }
    }
}
""", "Even Roll: 2\nEven Roll: 4\nEven Roll: 6\nEven Roll: 8", 2),
                Example("Scope of Loop Variable", "Employee Management", "Header mein declared `i` sirf loop ke andar valid hota hai.", """
using System;

class Program
{
    static void Main()
    {
        int totalProcessed = 0;
        for (int i = 1; i <= 3; i++)
        {
            totalProcessed++;
        }
        Console.WriteLine($"Total Processed: {totalProcessed}");
    }
}
""", "Total Processed: 3", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Print Even Numbers 2 to 10",
                    "`for` loop (`step += 2`) use karke `2`, `4`, `6`, `8`, `10` alag-alag lines par print karein.",
                    """
using System;

class Program
{
    static void Main()
    {
        // Step +2 for loop likhein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        for (int i = 2; i <= 10; i += 2)
        {
            Console.WriteLine(i);
        }
    }
}
""",
                    "2\n4\n6\n8\n10",
                    "`for (int i = 2; i <= 10; i += 2)` use karein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 4
                Question("`for` loop ka iterator (`i++`) kab execute hota hai?",
                    "Body poori run hone ke BAAD aur next condition check se PEHLE `i++` execute hota hai.",
                    1,
                    ("Initialization ke turant baad", false),
                    ("Sirf loop exit hone par", false),
                    ("Condition check se pehle first round mein", false),
                    ("Har iteration ki body execute hone ke baad", true)),
                // Pos 1
                Question("`for (int i = 10; i <= 5; i++)` mein loop body kitni baar chalegi?",
                    "Initial condition `10 <= 5` false hai, isliye body `0` baar execute hoti hai.",
                    2,
                    ("0 baar", true),
                    ("1 baar", false),
                    ("5 baar", false),
                    ("Infinite baar", false)),
                // Pos 2
                Question("`for (int i = 1; i <= 3; i++)` ke bahar `i` access karne par kya hoga?",
                    "`i` ka scope sirf `for` loop ke andar hai — bahar compile error (CS0103) aata hai.",
                    3,
                    ("i == 4 print hoga", false),
                    ("Compilation error (out of scope)", true),
                    ("i == 3 print hoga", false),
                    ("i == 0 print hoga", false))
            }
        },

        // ============================================================
        // 3. Initialization, Condition and Increment
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 3,
            Title = "Initialization, Condition and Increment",
            Slug = "csharp-for-loop-components",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 18,
            ShortSummary = "Optional clauses (`for (; cond; )`), custom step updates (`+= 5`, `*= 2`), aur safe termination.",
            LearningObjectivesJson = Json(new[]
            {
                "`for` header ke 3 parts (initialization, condition, iterator) ko customize karna.",
                "Step increments (`+= 5`), geometric growth (`*= 2`), aur omitted parts safely use karna.",
                "Infinite `for (;;)` risk aur proper exit conditions samajhna."
            }),
            WhatIsConcept = "C# `for` loop header ke **teeno clauses optional** hain (semicolons `; ;` mandatory hain!), aur iterator koi bhi valid assignment (`i += 5`, `i *= 2`, `i -= 3`) ho sakta hai.",
            WhyWeNeedIt = "Real calculations hamesha `+1` se nahi chaltin — kabhi 5-minute slots, kabhi powers of 2 (`1, 2, 4, 8`), ya pre-initialized variables use karne padte hain.",
            HinglishExplanation = "**Flexible Updates:**\n- `i++` → +1 step\n- `i += 5` → 5-5 jump (jaise discount slabs `5%, 10%, 15%`)\n- `i *= 2` → double every round (exponential backoff retry delays `1s, 2s, 4s, 8s`!)\n- `for (; cond; )` → jab init already upar ho (rare; usually `while` better hai).",
            EnglishTechnicalDefinition = "Each of the three clauses in a C# for header may be omitted (retaining both semicolons). Iterator expressions support arbitrary compound assignments including addition, subtraction, and multiplication.",
            SyntaxCode = """
for (int delay = 1; delay <= 8; delay *= 2)
{
    Console.WriteLine($"Retry in {delay}s");
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        // Exponential retry delays: 1s, 2s, 4s, 8s
        for (int delaySec = 1; delaySec <= 8; delaySec *= 2)
        {
            Console.WriteLine($"Retry backoff: {delaySec}s");
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int delaySec = 1;", "Start with 1 second backoff."),
                Line("delaySec *= 2", "Each retry doubles the wait time (`1, 2, 4, 8`).")
            }),
            ExpectedOutput = "Retry backoff: 1s\nRetry backoff: 2s\nRetry backoff: 4s\nRetry backoff: 8s",
            HowItWorksInternally = "Omitting the condition (`for (int i = 0; ; i++)`) compiles as an unconditional loop unless exited via `break` or `return`.",
            AspNetCoreUsage = "Exponential backoff retry loops (`1s, 2s, 4s, 8s`) external HTTP/payment APIs call karte waqt standard resilience pattern hain.",
            AspNetCoreCodeExample = """
for (int attempt = 1; attempt <= 3; attempt++)
{
    if (await TryCallGatewayAsync()) break;
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Multiplicative update ko 0 se start karna", "for (int x = 0; x <= 16; x *= 2) { } // 0 * 2 = 0 FOREVER!", "for (int x = 1; x <= 16; x *= 2) { }", "`0 * 2` hamesha `0` hi rehta hai → infinite loop!")
            }),
            BestPracticesJson = Json(new[]
            {
                "Hamesha verify karein ki iterator variable ko condition ki FALSE direction mein move karta hai."
            }),
            QuickNotesJson = Json(new[]
            {
                "Both `;` in `for (;;)` are mandatory.",
                "Never start `x *= 2` loops from `0`!"
            }),
            Summary = "Custom steps (`+=`, `*=`) aur clean termination rules `for` loop ko real engineering schedules aur retries ke liye versatile banate hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        for (int pct = 5; pct <= 20; pct += 5)
        {
            Console.WriteLine($"Discount: {pct}%");
        }
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Discount Tier Slabs (+5%)", "E-commerce", "5% se 20% tak 5-step promo bands.", """
using System;

class Program
{
    static void Main()
    {
        for (int discount = 5; discount <= 20; discount += 5)
        {
            Console.WriteLine($"Tier Discount: {discount}%");
        }
    }
}
""", "Tier Discount: 5%\nTier Discount: 10%\nTier Discount: 15%\nTier Discount: 20%", 1, true),
                Example("Powers of 2 Memory Sizes (*= 2)", "Employee Management", "Server cache sizes `16, 32, 64, 128` MB print karna.", """
using System;

class Program
{
    static void Main()
    {
        for (int mb = 16; mb <= 128; mb *= 2)
        {
            Console.WriteLine($"Cache: {mb} MB");
        }
    }
}
""", "Cache: 16 MB\nCache: 32 MB\nCache: 64 MB\nCache: 128 MB", 2),
                Example("Omitted Initializer Clause", "Banking", "Pre-declared variable ke saath `for (; year <= 2027; year++)`.", """
using System;

class Program
{
    static void Main()
    {
        int year = 2025;
        for (; year <= 2027; year++)
        {
            Console.WriteLine($"FY {year}");
        }
    }
}
""", "FY 2025\nFY 2026\nFY 2027", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Print Multiples of 5 (5 to 25)",
                    "`for` loop (`+= 5`) use karke `5`, `10`, `15`, `20`, `25` print karein.",
                    """
using System;

class Program
{
    static void Main()
    {
        // i += 5 loop likhein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        for (int i = 5; i <= 25; i += 5)
        {
            Console.WriteLine(i);
        }
    }
}
""",
                    "5\n10\n15\n20\n25",
                    "`for (int i = 5; i <= 25; i += 5)` use karein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 3
                Question("`for (int x = 0; x <= 10; x *= 2)` mein kya problem hogi?",
                    "`0 * 2` hamesha `0` rehta hai, so `0 <= 10` kabhi false nahi hoga (infinite loop).",
                    1,
                    ("Sirf 1 baar chalega", false),
                    ("Compilation error aayega", false),
                    ("Infinite loop ban jayega kyunki `0 * 2 == 0`", true),
                    ("Skip ho jayega", false)),
                // Pos 4
                Question("`for ( ; i < 5; i++)` ke baare mein kaunsa statement sahi hai?",
                    "Teeno clauses optional hain jab tak dono semicolons `; ;` present hon.",
                    2,
                    ("Syntax error hai", false),
                    ("Sirf C mein valid hai", false),
                    ("Automatic infinite loop hai", false),
                    ("Bilkul valid hai agar `i` pehle declared ho", true)),
                // Pos 1
                Question("Exponential backoff delays `1s, 2s, 4s, 8s` generate karne ke liye best iterator kaunsa hai?",
                    "`delay *= 2` har iteration mein value double karta hai.",
                    3,
                    ("delay *= 2", true),
                    ("delay += 2", false),
                    ("delay++", false),
                    ("delay -= 2", false))
            }
        },

        // ============================================================
        // 4. Forward Counting and Reverse Counting
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 4,
            Title = "Forward Counting and Reverse Counting",
            Slug = "csharp-for-loop-counting",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Forward (`i++`) aur reverse (`i--`) counting: countdown timers, recent logs, aur reverse array scan.",
            LearningObjectivesJson = Json(new[]
            {
                "Forward counting (`0..n-1` / `1..n`) aur reverse counting (`n..1` / `Length-1..0`) likhna.",
                "Reverse loop mein `>=` aur `i--` use karke wrong-direction infinite loops avoid karna."
            }),
            WhatIsConcept = "Forward counting start se upar jaata hai (`i++`), jabki **reverse counting** high value se neeche aata hai (`i--`) — jaise rocket countdown, recent activity logs, ya reverse array printing.",
            WhyWeNeedIt = "Latest transactions pehle dikhana (`Length - 1` down to `0`) aur OTP expiry countdown (`5..1`) real apps mein daily patterns hain.",
            HinglishExplanation = "**Reverse Loop Formula:**\n- 1-based countdown: `for (int i = 5; i >= 1; i--)` → `5, 4, 3, 2, 1`\n- Array reverse: `for (int i = arr.Length - 1; i >= 0; i--)`\n\n*Danger:* `for (int i = 5; i >= 1; i++)` ❌ — condition `>= 1` aur update `i++` (ulta!) lagane se infinite/overflow bug ho jaata hai!",
            EnglishTechnicalDefinition = "Reverse iteration initializes the loop variable at the upper bound (e.g. Length - 1), checks a lower-bound condition (>= 0), and decrements the counter each pass (i--).",
            SyntaxCode = """
for (int i = items.Length - 1; i >= 0; i--)
{
    Console.WriteLine(items[i]);
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        for (int sec = 5; sec >= 1; sec--)
        {
            Console.WriteLine($"Countdown: {sec}");
        }
        Console.WriteLine("Launch!");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int sec = 5;", "Starts at upper bound `5`."),
                Line("sec >= 1; sec--", "Stops cleanly right after printing `1`.")
            }),
            ExpectedOutput = "Countdown: 5\nCountdown: 4\nCountdown: 3\nCountdown: 2\nCountdown: 1\nLaunch!",
            HowItWorksInternally = "Reverse counting decrements the loop register down to zero/lower bound — exact mirror of forward counting.",
            AspNetCoreUsage = "Showing newest-first audit logs or removing matching items safely from a `List<T>` by index uses reverse `for` loops (removing forward shifts indices!).",
            AspNetCoreCodeExample = """
for (int i = list.Count - 1; i >= 0; i--)
{
    if (list[i].IsExpired) list.RemoveAt(i);
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Reverse loop mein i++ likh dena", "for (int i = 5; i >= 1; i++) { }", "for (int i = 5; i >= 1; i--) { }", "Increment counter ko bound se door le jaata hai!")
            }),
            BestPracticesJson = Json(new[]
            {
                "Reverse array loop hamesha `Length - 1` se start aur `i >= 0` par end karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Reverse array: `i = arr.Length - 1; i >= 0; i--`.",
                "Removing from a `List<T>` by index is safest in reverse order."
            }),
            Summary = "Reverse `for` loops countdowns, newest-first displays aur safe in-place removals ke liye essential hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        for (int i = 3; i >= 1; i--)
        {
            Console.WriteLine(i);
        }
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Recent Banking Transactions (Newest First)", "Banking", "Array ko reverse order mein print karna.", """
using System;

class Program
{
    static void Main()
    {
        string[] tx = { "TX-101", "TX-102", "TX-103" };

        for (int i = tx.Length - 1; i >= 0; i--)
        {
            Console.WriteLine(tx[i]);
        }
    }
}
""", "TX-103\nTX-102\nTX-101", 1, true),
                Example("Reverse Step by -2", "Student Results", "10 se 2 tak even numbers descending order mein.", """
using System;

class Program
{
    static void Main()
    {
        for (int n = 10; n >= 2; n -= 2)
        {
            Console.WriteLine(n);
        }
    }
}
""", "10\n8\n6\n4\n2", 2),
                Example("Forward & Reverse Pair Check", "E-commerce", "1..3 forward aur 3..1 reverse order.", """
using System;

class Program
{
    static void Main()
    {
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"Up: {i}");
        }
        for (int i = 3; i >= 1; i--)
        {
            Console.WriteLine($"Down: {i}");
        }
    }
}
""", "Up: 1\nUp: 2\nUp: 3\nDown: 3\nDown: 2\nDown: 1", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Reverse Countdown 5 to 1",
                    "`for` loop (`i--`) se `5`, `4`, `3`, `2`, `1` aur end mein `Go!` print karein.",
                    """
using System;

class Program
{
    static void Main()
    {
        // Reverse loop + Go! print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        for (int i = 5; i >= 1; i--)
        {
            Console.WriteLine(i);
        }
        Console.WriteLine("Go!");
    }
}
""",
                    "5\n4\n3\n2\n1\nGo!",
                    "`for (int i = 5; i >= 1; i--)` aur loop ke bahar `Go!` likhein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 2
                Question("Array `items` ko reverse order mein iterate karne ka sahi `for` header kaunsa hai?",
                    "Last valid index `Length - 1` hota hai aur first valid index `0` (`>= 0`).",
                    1,
                    ("for (int i = items.Length; i > 0; i--)", false),
                    ("for (int i = items.Length - 1; i >= 0; i--)", true),
                    ("for (int i = items.Length - 1; i <= 0; i--)", false),
                    ("for (int i = 0; i >= items.Length; i++)", false)),
                // Pos 3
                Question("`for (int i = 5; i >= 1; i++)` kya bug create karta hai?",
                    "Counter `1` se aur upar jaata rehta hai (`6, 7, 8...`), condition false nahi hoti jab tak integer overflow na ho.",
                    2,
                    ("Ek baar chalta hai", false),
                    ("Compilation error", false),
                    ("Runaway/overflow loop kyunki `i++` lower bound se door jaata hai", true),
                    ("Reverse order mein print hota hai", false)),
                // Pos 4
                Question("`List<T>` se index ke through items remove karte waqt reverse loop kyun safe hai?",
                    "End se remove karne par abhi tak visit nahi kiye gaye lower indices shift nahi hote.",
                    3,
                    ("Faster sorting hoti hai", false),
                    ("Strings immutable ban jaati hain", false),
                    ("Memory double ho jaati hai", false),
                    ("Unvisited lower indices shift nahi hote", true))
            }
        },

        // ============================================================
        // 5. For Loop with Multiple Variables
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 5,
            Title = "For Loop with Multiple Variables",
            Slug = "csharp-for-loop-multiple-variables",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 20,
            ShortSummary = "Ek hi for header mein do pointers/counters (`int i = 0, j = n - 1; ...; i++, j--`) — two-pointer technique!",
            LearningObjectivesJson = Json(new[]
            {
                "Comma `,` separator se multiple same-type loop variables initialize aur update karna.",
                "Interview-favorite **two-pointer technique** (palindrome check, converging bounds) apply karna."
            }),
            WhatIsConcept = "C# `for` loop comma `,` se multiple loop variables initialize aur update karne deta hai: `for (int i = 0, j = 4; i < j; i++, j--)`.",
            WhyWeNeedIt = "Palindrome checks, reversing arrays in-place, aur parallel counter pairs (row/remaining budget) bina nested loop ke O(n) single pass mein solve hote hain!",
            HinglishExplanation = "**Two-Pointer Magic:**\n```csharp\nfor (int left = 0, right = text.Length - 1; left < right; left++, right--)\n{\n    // left aage badhta hai, right peeche aata hai!\n}\n```\n*Rule:* Initialization mein comma se declared variables **same type** ke hone chahiye (`int i = 0, j = 5`).",
            EnglishTechnicalDefinition = "A C# for header supports comma-separated declarators of a single type in the initializer and comma-separated iterator expressions, enabling two-pointer algorithms in O(n) time.",
            SyntaxCode = """
for (int left = 0, right = n - 1; left < right; left++, right--)
{
    // Both pointers converge toward the center
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        for (int i = 1, j = 5; i <= 5; i++, j--)
        {
            Console.WriteLine($"i={i}, j={j}");
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int i = 1, j = 5;", "Dono integer counters ek saath initialized."),
                Line("i++, j--", "Har iteration ke baad `i` up aur `j` down move hota hai.")
            }),
            ExpectedOutput = "i=1, j=5\ni=2, j=4\ni=3, j=3\ni=4, j=2\ni=5, j=1",
            HowItWorksInternally = "All comma-separated initializers run left-to-right once; all iterator expressions run left-to-right after each body pass.",
            AspNetCoreUsage = "Two-pointer loops optimize string validation (palindromes), symmetric checksum comparisons, and sliding-window analytics.",
            AspNetCoreCodeExample = """
for (int l = 0, r = chars.Length - 1; l < r; l++, r--)
    if (chars[l] != chars[r]) return false;
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Initializer mein alag data types likhna", "for (int i = 0, double d = 1.0; i < 3; i++) { }", "double d = 1.0;\nfor (int i = 0; i < 3; i++, d += 0.5) { }", "Ek C# declaration statement mein comma se sirf same type variables declare ho sakte hain.")
            }),
            BestPracticesJson = Json(new[]
            {
                "2 converging pointers tak crisp aur readable rehta hai; 3+ unrelated variables ko clear alag lines mein rakhein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Multiple variables in `for (int i = 0, j = 4; ...)` must share one type.",
                "Two-pointer checks solve palindromes in O(n) time."
            }),
            Summary = "Multi-variable `for` loops classic two-pointer algorithms aur paired counters ko single-pass O(n) simplicity mein express karte hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        for (int a = 0, b = 10; a <= b; a += 2, b -= 2)
        {
            Console.WriteLine($"{a} + {b} = {a + b}");
        }
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Two-Pointer Palindrome Check", "Authentication", "Code string palindrome check bina reverse copy banaye.", """
using System;

class Program
{
    static void Main()
    {
        string word = "MADAM";
        bool isPalindrome = true;

        for (int left = 0, right = word.Length - 1; left < right; left++, right--)
        {
            if (word[left] != word[right])
            {
                isPalindrome = false;
                break;
            }
        }

        Console.WriteLine($"{word} Palindrome: {isPalindrome}");
    }
}
""", "MADAM Palindrome: True", 1, true),
                Example("Day & Remaining Countdown Pair", "Employee Management", "Elapsed days aur remaining sprint days ek saath track karna.", """
using System;

class Program
{
    static void Main()
    {
        for (int day = 1, remaining = 3; remaining >= 1; day++, remaining--)
        {
            Console.WriteLine($"Day {day} | Left: {remaining}");
        }
    }
}
""", "Day 1 | Left: 3\nDay 2 | Left: 2\nDay 3 | Left: 1", 2),
                Example("Balanced Sum Pairs = 10", "Banking", "0..10 se aise pairs print karna jinka sum 10 hai.", """
using System;

class Program
{
    static void Main()
    {
        for (int a = 0, b = 10; a <= 4; a += 2, b -= 2)
        {
            Console.WriteLine($"{a} + {b} = {a + b}");
        }
    }
}
""", "0 + 10 = 10\n2 + 8 = 10\n4 + 6 = 10", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Paired Counter Convergence",
                    "Multi-variable `for` loop (`int up = 1, down = 4; up <= 4; up++, down--`) se print karein:\n`1 - 4`\n`2 - 3`\n`3 - 2`\n`4 - 1`",
                    """
using System;

class Program
{
    static void Main()
    {
        // Multi-variable for loop likhein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        for (int up = 1, down = 4; up <= 4; up++, down--)
        {
            Console.WriteLine($"{up} - {down}");
        }
    }
}
""",
                    "1 - 4\n2 - 3\n3 - 2\n4 - 1",
                    "`for (int up = 1, down = 4; up <= 4; up++, down--)` likhein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 1
                Question("`for (int i = 0, j = 4; i < j; i++, j--)` mein kitni iterations chalengi?",
                    "Pairs: `(0,4)` → true, `(1,3)` → true, `(2,2)` → false (`2 < 2` false) → total `2` iterations.",
                    1,
                    ("2 iterations", true),
                    ("4 iterations", false),
                    ("5 iterations", false),
                    ("3 iterations", false)),
                // Pos 2
                Question("`for (int i = 0, double d = 1.0; i < 3; i++)` kyun fail hota hai?",
                    "Comma-separated declarations in a single statement must share the same data type.",
                    2,
                    ("`double` loops mein allowed nahi", false),
                    ("Ek single declaration mein mixed types allowed nahi hain", true),
                    ("Semicolon missing hai", false),
                    ("`d` uninitialized hai", false)),
                // Pos 3
                Question("Two-pointer `for` loop palindrome check ka time complexity kya hota hai?",
                    "Ek single pass mein dono ends center ki taraf milte hain → O(n) time aur O(1) extra space!",
                    3,
                    ("O(n^2)", false),
                    ("O(2^n)", false),
                    ("O(n)", true),
                    ("O(log n)", false))
            }
        }
    };
}
