using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

/// <summary>
/// Module 12: C# Break and Continue — Part 2 (Lessons 6–10).
/// Covers Break vs Continue Difference, Nested Loops, Conditions, Real-World Applications,
/// and Practical Challenge – Student Result Processing System.
/// Part 2 answer distribution: Pos1=4, Pos2=4, Pos3=3, Pos4=4 (total 15).
/// Combined M12 distribution: Pos1=8, Pos2=8, Pos3=7, Pos4=7 (total 30).
/// </summary>
public static class Module12BreakContinuePart2Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // 6. Break vs Continue – Difference
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 6,
            Title = "Break vs Continue – Difference",
            Slug = "csharp-break-vs-continue",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Ek clear side-by-side comparison — same input par `break` aur `continue` kitna alag output dete hain!",
            LearningObjectivesJson = Json(new[]
            {
                "`break` aur `continue` ka exact behavioral difference explain karna.",
                "Real-world scenario dekh kar turant decide karna ki `break` chahiye ya `continue`.",
                "Same dataset par dono statements ke output compare karna."
            }),
            WhatIsConcept = "Dono jump statements hain, lekin scope of effect bilkul alag hai:\n- **`break`** → **poora loop khatam** kar deta hai.\n- **`continue`** → **sirf current turn skip** karta hai, loop chalta rehta hai.",
            WhyWeNeedIt = "Beginners aksar filtering ke waqt galti se `break` likh dete hain jisse pehle invalid record par poora report cut jaata hai! Difference crystal-clear hona silent data-loss bugs rokta hai.",
            HinglishExplanation = "**Side-by-Side Comparison:**\n| Feature | `break` | `continue` |\n|---|---|---|\n| Effect | Poora loop stop | Sirf current round skip |\n| Remaining items | Process NAHI honge | Process HONGE |\n| `for` iterator (`i++`) | Skip hota hai | Run hota hai |\n| Use in `switch` | Haan (case end) | Nahi |\n| Best use case | First match / fatal error | Skip invalid / filter item |",
            EnglishTechnicalDefinition = "break terminates the enclosing loop entirely, halting all subsequent iterations, whereas continue aborts only the current iteration and proceeds with the next.",
            SyntaxCode = """
// With break (stops at 3 -> prints 1, 2)
for (int i = 1; i <= 5; i++) { if (i == 3) break; Console.Write(i); }

// With continue (skips 3 -> prints 1, 2, 4, 5)
for (int i = 1; i <= 5; i++) { if (i == 3) continue; Console.Write(i); }
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        Console.Write("break: ");
        for (int i = 1; i <= 5; i++)
        {
            if (i == 3) break;
            Console.Write($"{i} ");
        }
        Console.WriteLine();

        Console.Write("continue: ");
        for (int i = 1; i <= 5; i++)
        {
            if (i == 3) continue;
            Console.Write($"{i} ");
        }
        Console.WriteLine();
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("if (i == 3) break;", "`3`, `4` aur `5` teeno cancel — output `1 2`."),
                Line("if (i == 3) continue;", "Sirf `3` skip — output `1 2 4 5`.")
            }),
            ExpectedOutput = "break: 1 2 \ncontinue: 1 2 4 5 ",
            HowItWorksInternally = "Same `br` IL instruction, lekin target label alag: `break` jumps after the loop closing brace, `continue` jumps to the iterator/condition check.",
            AspNetCoreUsage = "CSV batch import mein corrupted single row ke liye `continue`, lekin DB connection failure par `break` — wrong choice data loss ya outage badha deti hai.",
            AspNetCoreCodeExample = """
if (!IsValidRow(row))
    continue; // skip only this bad row

if (errorCount >= maxAllowedErrors)
    break;    // abort entire batch for safety
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Invalid row skip karne ke liye galti se `break` use karna", "if (string.IsNullOrEmpty(email)) break;", "if (string.IsNullOrEmpty(email)) continue;", "`break` se baaki valid rows bhi skip ho jaati hain!")
            }),
            BestPracticesJson = Json(new[]
            {
                "Code review mein har `break`/`continue` par khud se poochhein: \"Poora loop stop karna hai ya sirf yeh item skip?\""
            }),
            QuickNotesJson = Json(new[]
            {
                "Only `break` can be used inside `switch` statements (not `continue`).",
                "`break` = stop the whole job; `continue` = skip this single item."
            }),
            Summary = "`break` poora loop band karta hai jabki `continue` sirf current item chhod kar aage badhta hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int[] data = { 10, 0, 20, 30 };
        for (int i = 0; i < data.Length; i++)
        {
            if (data[i] == 0) continue; // try changing to break
            Console.WriteLine(data[i]);
        }
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Same Orders: Break vs Continue", "E-commerce", "Cancelled order milne par dono behaviors ka live difference.", """
using System;

class Program
{
    static void Main()
    {
        string[] statuses = { "OK", "CANCELLED", "OK" };

        Console.WriteLine("-- continue --");
        for (int i = 0; i < statuses.Length; i++)
        {
            if (statuses[i] == "CANCELLED") continue;
            Console.WriteLine($"Order {i + 1}");
        }

        Console.WriteLine("-- break --");
        for (int i = 0; i < statuses.Length; i++)
        {
            if (statuses[i] == "CANCELLED") break;
            Console.WriteLine($"Order {i + 1}");
        }
    }
}
""", "-- continue --\nOrder 1\nOrder 3\n-- break --\nOrder 1", 1, true),
                Example("Break in Switch vs Continue in Loop", "Control Flow", "Classic rule demo: `switch` ke andar `break` sirf `switch` exit karta hai.", """
using System;

class Program
{
    static void Main()
    {
        for (int code = 1; code <= 3; code++)
        {
            switch (code)
            {
                case 2:
                    Console.WriteLine("Switch handled 2");
                    break; // exits switch only, NOT for loop!
                default:
                    Console.WriteLine($"Default {code}");
                    break;
            }
        }
    }
}
""", "Default 1\nSwitch handled 2\nDefault 3", 2),
                Example("Batch Error Threshold Pattern", "Backend Jobs", "Ek hi loop mein `continue` (bad item) aur `break` (too many errors) combine karna.", """
using System;

class Program
{
    static void Main()
    {
        int[] codes = { 200, 400, 400, 200, 200 };
        int errors = 0;

        for (int i = 0; i < codes.Length; i++)
        {
            if (codes[i] != 200)
            {
                errors++;
                if (errors >= 2)
                {
                    Console.WriteLine("Aborting batch");
                    break;
                }
                continue;
            }
            Console.WriteLine($"OK item #{i + 1}");
        }
    }
}
""", "OK item #1\nAborting batch", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Count Valid Items Until Stop Sentinel",
                    "`int[] vals = { 10, -1, 20, 999, 30 };` — negative numbers ko `continue` se skip karein, `999` aate hi `break` karein, aur valid items ka count print karein.",
                    """
using System;

class Program
{
    static void Main()
    {
        int[] vals = { 10, -1, 20, 999, 30 };
        int count = 0;
        for (int i = 0; i < vals.Length; i++)
        {
            // -1 skip, 999 break, warna count++
        }
        Console.WriteLine($"Valid: {count}");
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int[] vals = { 10, -1, 20, 999, 30 };
        int count = 0;
        for (int i = 0; i < vals.Length; i++)
        {
            if (vals[i] < 0) continue;
            if (vals[i] == 999) break;
            count++;
        }
        Console.WriteLine($"Valid: {count}");
    }
}
""",
                    "Valid: 2",
                    "`if (vals[i] < 0) continue;` aur `if (vals[i] == 999) break;` likhein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 4
                Question("CSV file import karte waqt ek invalid row skip karke baaki rows process karne ke liye kya use karein?",
                    "Invalid row skip karke loop continue rakhne ke liye `continue` use hota hai.",
                    4,
                    ("`break;`", false),
                    ("`return;`", false),
                    ("`throw;`", false),
                    ("`continue;`", true)),
                // Pos 1
                Question("`for` loop ke andar ek `switch` statement mein `break;` likhne par kya exit hota hai?",
                    "`break` hamesha closest enclosing `switch` ya loop exit karta hai — outer `for` chalta rahega!",
                    1,
                    ("Sirf `switch` statement exit hota hai", true),
                    ("Poora `for` loop bhi exit ho jaata hai", false),
                    ("Poora method exit ho jaata hai", false),
                    ("Compiler error aata hai", false)),
                // Pos 2
                Question("`break` aur `continue` mein kaunsa statement `switch` case terminate karne mein valid hai?",
                    "Sirf `break` `switch` case close karta hai; `continue` `switch` mein jump to enclosing loop karta hai.",
                    2,
                    ("Sirf `continue`", false),
                    ("`break`", true),
                    ("Dono same kaam karte hain", false),
                    ("Koi bhi nahi", false))
            }
        },

        // ============================================================
        // 7. Break and Continue in Nested Loops
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 7,
            Title = "Break and Continue in Nested Loops",
            Slug = "csharp-break-continue-nested-loops",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 20,
            ShortSummary = "`break` aur `continue` sirf INNER loop par lagte hain — dono loops exit karne ke clean patterns (`bool found` / helper method `return`).",
            LearningObjectivesJson = Json(new[]
            {
                "Samajhna ki nested loop ke andar `break` sirf innermost loop exit karta hai.",
                "Outer loop bhi exit karne ke liye `bool found` flag pattern use karna.",
                "Cleanest C# idiom: helper method + `return` se nested search exit karna."
            }),
            WhatIsConcept = "Nested loops mein **`break`** aur **`continue`** sirf apne **immediately enclosing (innermost)** loop par kaam karte hain. Outer loop automatically chalta rehta hai!",
            WhyWeNeedIt = "2D grids, seating maps aur department-employee lists mein jab target mil jaaye, sirf inner `break` lagane se outer loop uselessly baaqi rows scan karta rahega — flag ya helper `return` lagana zaroori hota hai.",
            HinglishExplanation = "**Both Loops Exit Karne Ke 2 Clean Tareeqe:**\n1. **Boolean flag:**\n```csharp\nbool found = false;\nfor (...) { for (...) { if (match) { found = true; break; } } if (found) break; }\n```\n2. **Helper method + `return` (Most readable!):**\n```csharp\n(int r, int c) FindSeat(...) { for (...) for (...) if (match) return (r, c); }\n```",
            EnglishTechnicalDefinition = "Inside nested loops, break and continue affect only the innermost enclosing loop. To exit multiple loop levels cleanly, use a flag variable or extract the loops into a method and return.",
            SyntaxCode = """
bool found = false;
for (int r = 0; r < rows; r++)
{
    for (int c = 0; c < cols; c++)
    {
        if (match) { found = true; break; }
    }
    if (found) break;
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        for (int row = 1; row <= 3; row++)
        {
            for (int col = 1; col <= 3; col++)
            {
                if (col == 2)
                {
                    break; // exits INNER loop only!
                }
                Console.WriteLine($"R{row}C{col}");
            }
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("if (col == 2) break;", "Sirf inner `col` loop band hota hai; `row = 2` aur `row = 3` normally chalte hain."),
                Line("Console.WriteLine($\"R{row}C{col}\");", "Har row se sirf `C1` print hota hai.")
            }),
            ExpectedOutput = "R1C1\nR2C1\nR3C1",
            HowItWorksInternally = "C# does not support Java-style labeled breaks (`break outer;`); structured flags or early `return` from a helper method are preferred for readability.",
            AspNetCoreUsage = "Warehouse bin lookup, calendar conflict checking aur multi-sheet Excel scans mein early `return` helper methods clean aur testable code banate hain.",
            AspNetCoreCodeExample = """
static (int Row, int Col)? FindBin(string[,] grid, string sku)
{
    for (int r = 0; r < grid.GetLength(0); r++)
        for (int c = 0; c < grid.GetLength(1); c++)
            if (grid[r, c] == sku) return (r, c);
    return null;
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Expect karna ki inner `break` outer loop bhi rok dega", "for (int r=0; r<3; r++)\n  for (int c=0; c<3; c++)\n    if (hit) break; // outer STILL runs!", "if (hit) { found = true; break; }\n// after inner: if (found) break;", "Outer loop ko rokne ke liye `found` flag ya helper `return` lagayein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Nested search ko dedicated helper method mein extract karke `return` se exit karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`break`/`continue` in nested loops ONLY affect the innermost loop.",
                "C# has no labeled `break outer;` — use a `bool found` flag or helper `return`."
            }),
            Summary = "Inner `break`/`continue` sirf inner loop ko control karte hain; dono levels exit karne ke liye `bool` flag ya helper `return` use karein.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        for (int r = 1; r <= 2; r++)
        {
            for (int c = 1; c <= 3; c++)
            {
                if (c == 2) continue;
                Console.Write($"R{r}C{c} ");
            }
            Console.WriteLine();
        }
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Exit Both Loops Using Flag", "Matrix Search", "2D grid mein target milte hi dono loops cleanly exit karna.", """
using System;

class Program
{
    static void Main()
    {
        int[,] grid = { { 1, 2, 3 }, { 4, 5, 6 } };
        int target = 5;
        bool found = false;

        for (int r = 0; r < 2; r++)
        {
            for (int c = 0; c < 3; c++)
            {
                if (grid[r, c] == target)
                {
                    Console.WriteLine($"Found at ({r},{c})");
                    found = true;
                    break;
                }
            }
            if (found) break;
        }
    }
}
""", "Found at (1,1)", 1, true),
                Example("Skip Diagonal Elements", "Math Grid", "Inner `continue` se diagonal `(r == c)` cells skip karna.", """
using System;

class Program
{
    static void Main()
    {
        for (int r = 1; r <= 2; r++)
        {
            for (int c = 1; c <= 2; c++)
            {
                if (r == c) continue;
                Console.WriteLine($"Pair ({r},{c})");
            }
        }
    }
}
""", "Pair (1,2)\nPair (2,1)", 2),
                Example("Clean Helper Method Return", "Warehouse", "Flag variable ke bina `return` se dono loops ek line mein exit karna.", """
using System;

class Program
{
    static string FindSlot(string[,] bins, string item)
    {
        for (int r = 0; r < bins.GetLength(0); r++)
        {
            for (int c = 0; c < bins.GetLength(1); c++)
            {
                if (bins[r, c] == item)
                    return $"Row {r + 1}, Col {c + 1}";
            }
        }
        return "Not Found";
    }

    static void Main()
    {
        string[,] bins = { { "A", "B" }, { "C", "D" } };
        Console.WriteLine(FindSlot(bins, "C"));
    }
}
""", "Row 2, Col 1", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Find First Cell Equal to 7",
                    "2D array `{ { 2, 4 }, { 7, 9 } }` search karke `Found at (1,0)` print karein aur flag pattern se dono loops exit karein.",
                    """
using System;

class Program
{
    static void Main()
    {
        int[,] m = { { 2, 4 }, { 7, 9 } };
        bool found = false;
        for (int r = 0; r < 2; r++)
        {
            for (int c = 0; c < 2; c++)
            {
                // match par print + found = true + break
            }
            if (found) break;
        }
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int[,] m = { { 2, 4 }, { 7, 9 } };
        bool found = false;
        for (int r = 0; r < 2; r++)
        {
            for (int c = 0; c < 2; c++)
            {
                if (m[r, c] == 7)
                {
                    Console.WriteLine($"Found at ({r},{c})");
                    found = true;
                    break;
                }
            }
            if (found) break;
        }
    }
}
""",
                    "Found at (1,0)",
                    "Inner loop mein `found = true; break;` set karein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 3
                Question("Nested loops mein inner loop ke andar `break;` likhne par kya hota hai?",
                    "`break` sirf innermost loop exit karta hai; outer loop apna next iteration continue rakhta hai.",
                    3,
                    ("Dono loops turant exit ho jaate hain", false),
                    ("Outer loop skip hota hai", false),
                    ("Sirf inner loop exit hota hai", true),
                    ("Compile error aata hai", false)),
                // Pos 4
                Question("Nested loops se cleanly dono levels exit karne ka sabse idiomatic C# pattern kaunsa hai?",
                    "Helper method mein loops extract karke `return` use karna sabse clean aur readable hai.",
                    4,
                    ("Labeled `break outer;`", false),
                    ("Infinite loop lagana", false),
                    ("Empty catch block", false),
                    ("Helper method se `return` karna (ya `bool found` flag)", true)),
                // Pos 1
                QuestionWithCode("Inner loop mein `continue` se kitni lines print hongi?",
                    "for (int r = 1; r <= 2; r++) for (int c = 1; c <= 3; c++) { if (c == 2) continue; Console.WriteLine(c); }",
                    "Har row par `c = 1` aur `c = 3` print hota hai → `2 × 2 = 4` lines.",
                    1,
                    ("4 lines", true),
                    ("2 lines", false),
                    ("3 lines", false),
                    ("6 lines", false))
            }
        },

        // ============================================================
        // 8. Using Break and Continue with Conditions
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 8,
            Title = "Using Break and Continue with Conditions",
            Slug = "csharp-break-continue-conditions",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 15,
            ShortSummary = "Compound boolean guards (`&&`, `||`), condition ordering bugs aur clean readable rules.",
            LearningObjectivesJson = Json(new[]
            {
                "Compound conditions (`&&`, `||`, `!`) ke saath `break` aur `continue` likhna.",
                "Condition ordering matters — critical `break` condition ko skip condition se pehle rakhna.",
                "Long conditions ko meaningful `bool` variables mein extract karke self-documenting code likhna."
            }),
            WhatIsConcept = "Real business rules rare hi single condition (`i == 3`) hote hain. Hum aksar **compound boolean expressions** (`&&`, `||`, `!`) aur ordered guard checks ke saath `break`/`continue` lagate hain.",
            WhyWeNeedIt = "Agar aap `continue` wali condition ko emergency `break` condition se pehle rakh dein, to emergency exit **kabhi trigger nahi hoga**! Sahi condition ordering life-saving bug prevention hai.",
            HinglishExplanation = "**Ordering Rule:**\n1. Sabse pehle **fatal / stop (`break`)** conditions check karein.\n2. Phir **skip (`continue`)** conditions check karein.\n3. End mein normal happy-path logic likhein!\n\nAur readable boolean names use karein:\n```csharp\nbool isCorrupted = row.Status == \"ERR\";\nbool isQuotaFull = processed >= limit;\n```",
            EnglishTechnicalDefinition = "Combining break and continue with compound boolean guards requires careful ordering: place terminating conditions before skip conditions to avoid masking critical exits.",
            SyntaxCode = """
if (isCriticalStop) break;      // 1. Check stop first
if (isSkippable) continue;      // 2. Check skip second
ProcessItem(item);              // 3. Happy path
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int[] readings = { 22, -5, 120, 30 };
        for (int i = 0; i < readings.Length; i++)
        {
            int t = readings[i];
            if (t >= 100)
            {
                Console.WriteLine($"ALARM at {t}C - Stop!");
                break;
            }
            if (t < 0 || t > 60)
            {
                Console.WriteLine($"Ignored sensor glitch: {t}C");
                continue;
            }
            Console.WriteLine($"Normal: {t}C");
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("if (t >= 100) { ... break; }", "Critical alarm sabse pehle check hota hai — `t > 60` use hide nahi kar sakta!"),
                Line("if (t < 0 || t > 60) { ... continue; }", "Minor sensor glitches skip ho jaate hain."),
                Line("Console.WriteLine($\"Normal: {t}C\");", "Sirf safe range (`0..60`) normally process hoti hai.")
            }),
            ExpectedOutput = "Normal: 22C\nIgnored sensor glitch: -5C\nALARM at 120C - Stop!",
            HowItWorksInternally = "Short-circuit evaluation (`&&`, `||`) ensures safe null/range checks run left-to-right before subsequent property accesses.",
            AspNetCoreUsage = "Background payment reconciliation aur IoT telemetry ingestion pipelines critical-stop before skip ordering strictly follow karte hain.",
            AspNetCoreCodeExample = """
foreach (var evt in events)
{
    if (evt.Severity == "CRITICAL") { TriggerAlert(evt); break; }
    if (evt.IsDuplicate || evt.AgeSeconds > 300) continue;
    await HandleAsync(evt);
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Broad `continue` ko specific `break` se pehle rakhna", "if (t > 60) continue; // masks 120!\nif (t >= 100) break;  // never reached!", "if (t >= 100) break;\nif (t > 60) continue;", "Narrow critical `break` condition hamesha broad `continue` se pehle check karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Order: Critical `break` → Skip `continue` → Normal processing.",
                "Complex boolean checks ko descriptive `bool` variables mein extract karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Always check narrow critical `break` BEFORE broad `continue`.",
                "Descriptive `bool` variables make guard clauses read like plain English."
            }),
            Summary = "Sahi condition ordering aur named boolean variables `break`/`continue` rules ko bug-free aur readable banate hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int[] values = { 5, 10, 50, 99, 15 };
        foreach (int v in values)
        {
            if (v >= 90) break;
            if (v < 10) continue;
            Console.WriteLine(v);
        }
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Order Priority Processing", "E-commerce", "Fraud flag par `break`, draft/cancelled par `continue`.", """
using System;

class Program
{
    static void Main()
    {
        string[] statuses = { "PAID", "DRAFT", "FRAUD", "PAID" };
        for (int i = 0; i < statuses.Length; i++)
        {
            string s = statuses[i];
            if (s == "FRAUD")
            {
                Console.WriteLine("Fraud detected - Halted");
                break;
            }
            if (s == "DRAFT" || s == "CANCELLED")
            {
                continue;
            }
            Console.WriteLine($"Shipped order #{i + 1}");
        }
    }
}
""", "Shipped order #1\nFraud detected - Halted", 1, true),
                Example("Null-Safe Short-Circuit Guard", "Data Cleaning", "Null ya short strings ko crash kiye bina skip karna.", """
using System;

class Program
{
    static void Main()
    {
        string?[] codes = { "AB-1", null, "X", "CD-2" };
        for (int i = 0; i < codes.Length; i++)
        {
            if (codes[i] == null || codes[i]!.Length < 3)
            {
                continue;
            }
            Console.WriteLine($"Accepted: {codes[i]}");
        }
    }
}
""", "Accepted: AB-1\nAccepted: CD-2", 2),
                Example("Named Boolean Guards", "Banking", "Fraud risk aur dormant skip checks ko readable `bool` names dena.", """
using System;

class Program
{
    static void Main()
    {
        int[] amounts = { 500, 0, 50000, 1000 };
        for (int i = 0; i < amounts.Length; i++)
        {
            bool isSuspicious = amounts[i] >= 25000;
            bool isZeroValue = amounts[i] <= 0;

            if (isSuspicious) { Console.WriteLine("Review hold!"); break; }
            if (isZeroValue) continue;
            Console.WriteLine($"Cleared: {amounts[i]}");
        }
    }
}
""", "Cleared: 500\nReview hold!", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Critical Break Before Skip",
                    "`int[] scores = { 45, 10, 99, 60 };` — agar `score >= 95` ho to `Peak!` print karke `break` karein; agar `score < 20` ho to `continue` karein; warna `Score: {s}` print karein.",
                    """
using System;

class Program
{
    static void Main()
    {
        int[] scores = { 45, 10, 99, 60 };
        for (int i = 0; i < scores.Length; i++)
        {
            // pehle >= 95 break, phir < 20 continue, warna print
        }
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int[] scores = { 45, 10, 99, 60 };
        for (int i = 0; i < scores.Length; i++)
        {
            if (scores[i] >= 95)
            {
                Console.WriteLine("Peak!");
                break;
            }
            if (scores[i] < 20) continue;
            Console.WriteLine($"Score: {scores[i]}");
        }
    }
}
""",
                    "Score: 45\nPeak!",
                    "`if (scores[i] >= 95)` ko `if (scores[i] < 20)` se pehle rakhein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 2
                Question("Agar `if (t > 60) continue;` ko `if (t >= 100) break;` se PEHLE rakhein, to `t = 120` par kya hoga?",
                    "`120 > 60` pehle true hokar `continue` chala dega — `break` kabhi reach hi nahi hoga!",
                    2,
                    ("Alarm trigger hokar loop stop ho jaayega", false),
                    ("`continue` chalega aur `break` kabhi reach nahi hoga", true),
                    ("Compile error aayega", false),
                    ("Dono lines run hongi", false)),
                // Pos 3
                Question("Guard clauses check karne ka recommended order kya hai?",
                    "Critical stop (`break`) pehle, skippable (`continue`) uske baad, happy path sabse end mein.",
                    3,
                    ("Normal work → continue → break", false),
                    ("continue → break → normal work", false),
                    ("Critical break → skip continue → normal work", true),
                    ("Order se koi farak nahi padta", false)),
                // Pos 4
                Question("Long `if (a && b || !c)` expressions ko readable banane ka best tareeqa kya hai?",
                    "Meaningful `bool` variables extract karke self-documenting code banayein.",
                    4,
                    ("Saare brackets hata dein", false),
                    ("Nested `while` mein daal dein", false),
                    ("Single letter variable `x` use karein", false),
                    ("Descriptive `bool` variables mein extract karein", true))
            }
        },

        // ============================================================
        // 9. Real-World Loop Control Applications
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 9,
            Title = "Real-World Loop Control Applications",
            Slug = "csharp-loop-control-real-world",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 20,
            ShortSummary = "Rate-limited notifications, log scanning, cart stock validation aur retry loops in production C#.",
            LearningObjectivesJson = Json(new[]
            {
                "Production domains (notifications, logs, inventory, banking) mein `break`/`continue` apply karna.",
                "Rate-limiting / batch quota caps clean loop code se implement karna.",
                "Readable summary metrics (processed, skipped, haltedReason) print karna."
            }),
            WhatIsConcept = "Production backend jobs mein loops sirf numbers nahi print karte — wo **quotas enforce karte hain, invalid records filter karte hain, aur SLA limit par cleanly stop** hote hain.",
            WhyWeNeedIt = "Real systems mein always partial failures, opt-out users aur quota limits hote hain. `break` aur `continue` ke bina aap har job ko ya to fragile bana denge ya deep nested spaghetti code mein.",
            HinglishExplanation = "**4 Everyday Production Patterns:**\n1. **Email Batcher:** unsubscribed users → `continue`, daily limit hit → `break`.\n2. **Log Scanner:** info/debug lines → `continue`, fatal error → `break`.\n3. **Cart Validator:** optional gift note → `continue`, out-of-stock item → `break`.\n4. **Retry Loop:** transient error → `continue`, HTTP 200 success → `break`.",
            EnglishTechnicalDefinition = "Real-world C# batch processors combine continue for fault-tolerant record filtering with break for early exits on matches, errors, or throughput caps.",
            SyntaxCode = """
int sent = 0, skipped = 0;
foreach (var user in users)
{
    if (!user.OptedIn) { skipped++; continue; }
    if (sent >= maxLimit) break;
    sent++;
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        bool[] optedIn = { true, false, true, true, true };
        int maxEmails = 2;
        int sent = 0;
        int skipped = 0;

        for (int i = 0; i < optedIn.Length; i++)
        {
            if (!optedIn[i])
            {
                skipped++;
                continue;
            }
            if (sent >= maxEmails)
            {
                Console.WriteLine("Daily quota reached");
                break;
            }
            sent++;
            Console.WriteLine($"Sent to user #{i + 1}");
        }
        Console.WriteLine($"Summary -> Sent: {sent}, Skipped: {skipped}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("if (!optedIn[i]) { skipped++; continue; }", "Opt-out users ko skip karke metric track hota hai."),
                Line("if (sent >= maxEmails) { ... break; }", "Quota limit hit hote hi remaining sends ruk jaate hain."),
                Line("Summary line", "Job observability ke liye sent aur skipped counts print hote hain.")
            }),
            ExpectedOutput = "Sent to user #1\nSent to user #3\nDaily quota reached\nSummary -> Sent: 2, Skipped: 1",
            HowItWorksInternally = "Single-pass O(n) execution with minimal memory allocation and explicit metrics counters.",
            AspNetCoreUsage = "Hangfire / BackgroundService jobs email dispatch, webhook retries aur audit log processing mein exact yehi pattern use karti hain.",
            AspNetCoreCodeExample = """
foreach (var msg in pendingMessages)
{
    if (cancellationToken.IsCancellationRequested) break;
    if (msg.IsExpired) { expired++; continue; }
    await sender.SendAsync(msg, cancellationToken);
    sent++;
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Skipped count track na karna", "if (!optedIn[i]) continue;", "if (!optedIn[i]) { skipped++; continue; }", "Production observability ke liye skip aur abort counts zaroor log karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Har batch loop ke end par summary metrics (`processed`, `skipped`, `stoppedEarly`) emit karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Track metrics (`sent`, `skipped`) right before `continue` or `break`.",
                "Stop early on quota caps or cancellation tokens."
            }),
            Summary = "`break` aur `continue` real-world batch jobs ko fault-tolerant, quota-safe aur observable banate hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        string[] logs = { "INFO", "DEBUG", "ERROR", "INFO" };
        foreach (string log in logs)
        {
            if (log != "ERROR") continue;
            Console.WriteLine($"Alert: {log}");
            break;
        }
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Server Log First-Error Finder", "DevOps", "INFO/WARN skip karke pehla ERROR line par alert + stop karna.", """
using System;

class Program
{
    static void Main()
    {
        string[] logs = { "INFO: Boot", "WARN: High CPU", "ERROR: DB down", "INFO: Retry" };
        for (int i = 0; i < logs.Length; i++)
        {
            if (!logs[i].StartsWith("ERROR"))
            {
                continue;
            }
            Console.WriteLine($"Line {i + 1} -> {logs[i]}");
            break;
        }
    }
}
""", "Line 3 -> ERROR: DB down", 1, true),
                Example("Cart Checkout Stock Gate", "E-commerce", "Digital items skip karke pehle out-of-stock physical item par block karna.", """
using System;

class Program
{
    static void Main()
    {
        string[] types = { "DIGITAL", "PHYSICAL", "PHYSICAL" };
        int[] stock = { 0, 4, 0 };
        bool canCheckout = true;

        for (int i = 0; i < types.Length; i++)
        {
            if (types[i] == "DIGITAL") continue;
            if (stock[i] <= 0)
            {
                canCheckout = false;
                Console.WriteLine($"Out of stock at item #{i + 1}");
                break;
            }
        }
        Console.WriteLine($"Can Checkout: {canCheckout}");
    }
}
""", "Out of stock at item #3\nCan Checkout: False", 2),
                Example("API Retry With Immediate Success", "Backend", "Non-200 par continue aur HTTP 200 milte hi break karna.", """
using System;

class Program
{
    static void Main()
    {
        int[] responses = { 503, 502, 200, 200 };
        bool success = false;

        for (int attempt = 0; attempt < responses.Length; attempt++)
        {
            if (responses[attempt] != 200)
            {
                Console.WriteLine($"Retry {attempt + 1} failed ({responses[attempt]})");
                continue;
            }
            success = true;
            Console.WriteLine($"Succeeded on attempt {attempt + 1}");
            break;
        }
        Console.WriteLine($"Final Success: {success}");
    }
}
""", "Retry 1 failed (503)\nRetry 2 failed (502)\nSucceeded on attempt 3\nFinal Success: True", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Send Max 2 Active Alerts",
                    "`bool[] active = { false, true, true, true };` — inactive users ko `continue` se skip karein aur max `2` alerts bhejne ke baad `break` karein, print `Alerts Sent: {sent}`.",
                    """
using System;

class Program
{
    static void Main()
    {
        bool[] active = { false, true, true, true };
        int sent = 0;
        for (int i = 0; i < active.Length; i++)
        {
            // inactive skip, sent == 2 par break, warna sent++
        }
        Console.WriteLine($"Alerts Sent: {sent}");
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        bool[] active = { false, true, true, true };
        int sent = 0;
        for (int i = 0; i < active.Length; i++)
        {
            if (!active[i]) continue;
            if (sent == 2) break;
            sent++;
        }
        Console.WriteLine($"Alerts Sent: {sent}");
    }
}
""",
                    "Alerts Sent: 2",
                    "`if (!active[i]) continue;` aur `if (sent == 2) break;` likhein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 1
                Question("Background email batcher mein opt-out users aur daily quota limit kaise handle hote hain?",
                    "Opt-out users ko `continue` se skip karte hain aur quota hit hone par `break` se batch rokte hain.",
                    1,
                    ("Opt-out → `continue`, quota reached → `break`", true),
                    ("Opt-out → `break`, quota reached → `continue`", false),
                    ("Dono ke liye sirf `break`", false),
                    ("Dono ke liye sirf `continue`", false)),
                // Pos 2
                Question("Batch loop mein `skipped++` kahan increment karna chahiye?",
                    "`continue;` statement se pehle, kyunki uske baad wala code run nahi hota!",
                    2,
                    ("`continue;` ke turant baad", false),
                    ("`continue;` se pehle", true),
                    ("Loop khatam hone ke baad bina counter", false),
                    ("Program ke end mein", false)),
                // Pos 4
                Question("HTTP retry loop mein `200 OK` milte hi kya karna chahiye?",
                    "`success = true;` mark karke `break;` se remaining retries avoid karni chahiye.",
                    4,
                    ("Saare retries complete karne chahiye", false),
                    ("`continue;` se next retry chalani chahiye", false),
                    ("Counter zero kar dena chahiye", false),
                    ("`success = true` set karke `break;` karna chahiye", true))
            }
        },

        // ============================================================
        // 10. Practical Challenge – Student Result Processing System
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 10,
            Title = "Practical Challenge – Student Result Processing System",
            Slug = "csharp-loop-control-student-results",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 25,
            ShortSummary = "Capstone Challenge: Absent students skip karo, invalid marks guard par stop karo, aur Pass/Fail/Topper summary calculate karo!",
            LearningObjectivesJson = Json(new[]
            {
                "Ek realistic multi-rule console processor mein `break` aur `continue` combine karna.",
                "Invalid sentinel record (`marks < 0`) par safe early abort implement karna.",
                "Absent (`\"ABSENT\"`) records skip karke exact `Processed`, `Skipped`, `Passed`, `Failed`, aur `Average` report print karna."
            }),
            WhatIsConcept = "Is capstone challenge mein aap ek **Student Result Processing System** banayenge jo real exam-board batch processing jaisa behave karta hai — bad records skip, invalid sentinel par halt, aur accurate invariant-culture summary!",
            WhyWeNeedIt = "Ab tak seekhe saare loop-control concepts (`for`, `while`, `if` ordering, `continue` filtering, `break` halting, summary metrics) ek hi end-to-end working program mein solidify honge.",
            HinglishExplanation = "**Business Rules (Exact Order):**\n1. Status `\"STOP\"` ya marks `< 0` → **`break`** (corrupt/sentinel record — halt batch!).\n2. Status `\"ABSENT\"` → `absentCount++` aur **`continue`** (skip grading).\n3. Marks `>= 40` → `PASS` (`passed++`), warna `FAIL` (`failed++`).\n4. Loop ke baad **`Processed`, `Absent`, `Passed`, `Failed`, `Average`** (`CultureInfo.InvariantCulture`) print karein!",
            EnglishTechnicalDefinition = "A capstone batch-processing challenge integrating early termination (break), record skipping (continue), ordered validation guards, and deterministic invariant-culture summary reporting.",
            SyntaxCode = """
for (int i = 0; i < names.Length; i++)
{
    if (marks[i] < 0) { halted = true; break; }
    if (statuses[i] == "ABSENT") { absent++; continue; }
    // Grade & aggregate
}
""",
            BasicExampleCode = """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        string[] names = { "Aarav", "Diya", "Kabir", "Meera", "Rohan" };
        string[] statuses = { "PRESENT", "ABSENT", "PRESENT", "PRESENT", "STOP" };
        int[] marks = { 82, 0, 34, 68, -1 };

        int processed = 0, absent = 0, passed = 0, failed = 0, total = 0;
        bool halted = false;

        for (int i = 0; i < names.Length; i++)
        {
            if (statuses[i] == "STOP" || marks[i] < 0)
            {
                halted = true;
                Console.WriteLine($"Halted at {names[i]} (invalid/stop record)");
                break;
            }
            if (statuses[i] == "ABSENT")
            {
                absent++;
                continue;
            }

            processed++;
            total += marks[i];
            if (marks[i] >= 40)
            {
                passed++;
                Console.WriteLine($"{names[i]}: {marks[i]} (PASS)");
            }
            else
            {
                failed++;
                Console.WriteLine($"{names[i]}: {marks[i]} (FAIL)");
            }
        }

        double avg = processed > 0 ? (double)total / processed : 0.0;
        Console.WriteLine($"Processed={processed}, Absent={absent}, Passed={passed}, Failed={failed}, Halted={halted}");
        Console.WriteLine($"Average={avg.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("if (statuses[i] == \"STOP\" || marks[i] < 0)", "Sabse pehle critical abort rule check hota hai (`halted = true; break;`)."),
                Line("if (statuses[i] == \"ABSENT\")", "Absent record skip hota hai — `Average` ko distort nahi karta!"),
                Line("double avg = processed > 0 ? ...", "Division-by-zero safe guard aur `CultureInfo.InvariantCulture` formatting.")
            }),
            ExpectedOutput = "Aarav: 82 (PASS)\nKabir: 34 (FAIL)\nMeera: 68 (PASS)\nHalted at Rohan (invalid/stop record)\nProcessed=3, Absent=1, Passed=2, Failed=1, Halted=True\nAverage=61.33",
            HowItWorksInternally = "Single deterministic O(n) pass accumulates exact counters with ordered validation guards before any grading or division occurs.",
            AspNetCoreUsage = "Exam portals, payroll runs aur ERP imports exact is guard-skip-abort-summarize pipeline par bulk records validate aur persist karte hain.",
            AspNetCoreCodeExample = """
foreach (var rec in batch.Records)
{
    if (rec.Score < 0) { report.Halted = true; break; }
    if (rec.IsAbsent) { report.Absent++; continue; }
    report.ApplyScore(rec);
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Absent students ko average denominator mein count karna", "double avg = (double)total / names.Length;", "double avg = processed > 0 ? (double)total / processed : 0.0;", "Skip kiye records average mein count nahi hone chahiye aur zero-division guard lagayein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "`CultureInfo.InvariantCulture` use karein decimal formatting ke liye.",
                "`processed > 0` check hamesha divide karne se pehle lagayein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Order: STOP/invalid (`break`) → ABSENT (`continue`) → grade & count.",
                "Always guard against `processed == 0` before computing an average."
            }),
            Summary = "Aapne Module 12 complete kar liya! `break` aur `continue` ab aapko production-grade loops, search, filtering aur batch result processors mein cleanly use karna aa gaya.",
            StarterPlaygroundCode = """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        int[] marks = { 70, 0, 50, -1, 90 };
        bool[] absent = { false, true, false, false, false };
        int sum = 0, count = 0;

        for (int i = 0; i < marks.Length; i++)
        {
            if (marks[i] < 0) break;
            if (absent[i]) continue;
            sum += marks[i];
            count++;
        }
        double avg = count > 0 ? (double)sum / count : 0.0;
        Console.WriteLine($"Count={count}, Avg={avg.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("All Valid With One Absent", "Student Results", "Absent skip karke exact pass/fail aur average nikalna.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        int[] marks = { 60, 0, 80, 30 };
        bool[] absent = { false, true, false, false };
        int sum = 0, count = 0, pass = 0, fail = 0;

        for (int i = 0; i < marks.Length; i++)
        {
            if (marks[i] < 0) break;
            if (absent[i]) continue;
            sum += marks[i];
            count++;
            if (marks[i] >= 40) pass++; else fail++;
        }
        double avg = count > 0 ? (double)sum / count : 0.0;
        Console.WriteLine($"Pass={pass}, Fail={fail}, Avg={avg.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""", "Pass=2, Fail=1, Avg=56.67", 1, true),
                Example("Early Halt on Corrupt Mark", "Student Results", "Negative mark par `break` karke subsequent records ignore karna.", """
using System;

class Program
{
    static void Main()
    {
        int[] marks = { 75, -5, 95 };
        int processed = 0;
        bool halted = false;

        for (int i = 0; i < marks.Length; i++)
        {
            if (marks[i] < 0)
            {
                halted = true;
                break;
            }
            processed++;
        }
        Console.WriteLine($"Processed={processed}, Halted={halted}");
    }
}
""", "Processed=1, Halted=True", 2),
                Example("Graceful Zero-Processed Guard", "Student Results", "Pehle hi record invalid hone par divide-by-zero se bachna.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        int[] marks = { -1, 80 };
        int total = 0, count = 0;

        for (int i = 0; i < marks.Length; i++)
        {
            if (marks[i] < 0) break;
            total += marks[i];
            count++;
        }
        double avg = count > 0 ? (double)total / count : 0.0;
        Console.WriteLine($"Count={count}, Avg={avg.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""", "Count=0, Avg=0.00", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Build Mini Student Result Processor",
                    "`int[] marks = { 55, 0, 35, 85, -1, 90 };` aur `bool[] absent = { false, true, false, false, false, false };` process karein. Negative mark par `break`, absent par `continue`, pass threshold `>= 40`. Print exact line: `Processed=3, Passed=2, Failed=1, Absent=1`.",
                    """
using System;

class Program
{
    static void Main()
    {
        int[] marks = { 55, 0, 35, 85, -1, 90 };
        bool[] absent = { false, true, false, false, false, false };
        int processed = 0, passed = 0, failed = 0, absentCount = 0;

        for (int i = 0; i < marks.Length; i++)
        {
            // Rule 1: marks < 0 -> break
            // Rule 2: absent -> absentCount++, continue
            // Rule 3: grade >= 40 pass else fail
        }
        Console.WriteLine($"Processed={processed}, Passed={passed}, Failed={failed}, Absent={absentCount}");
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int[] marks = { 55, 0, 35, 85, -1, 90 };
        bool[] absent = { false, true, false, false, false, false };
        int processed = 0, passed = 0, failed = 0, absentCount = 0;

        for (int i = 0; i < marks.Length; i++)
        {
            if (marks[i] < 0) break;
            if (absent[i]) { absentCount++; continue; }
            processed++;
            if (marks[i] >= 40) passed++; else failed++;
        }
        Console.WriteLine($"Processed={processed}, Passed={passed}, Failed={failed}, Absent={absentCount}");
    }
}
""",
                    "Processed=3, Passed=2, Failed=1, Absent=1",
                    "`marks[i] < 0` check pehle, `absent[i]` check doosra, phir `processed++` aur pass/fail count.",
                    1,
                    20,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 1
                Question("Student Result Processor mein `marks < 0` (corrupt record) aane par sahi action kya hai?",
                    "Corrupt/sentinel record par batch safely rokna chahiye (`halted = true; break;`).",
                    1,
                    ("`halted = true; break;` karke batch roko", true),
                    ("Use pass count mein add karo", false),
                    ("Loop ko 0 se restart karo", false),
                    ("Negative marks ko 100 maan lo", false)),
                // Pos 2
                Question("Agar saare students skip ho jayein (`processed == 0`), to average calculate karte waqt kya guard chahiye?",
                    "`processed > 0 ? (double)total / processed : 0.0` divide-by-zero / `NaN` prevent karta hai.",
                    2,
                    ("Koi guard zaroori nahi", false),
                    ("`processed > 0` check before dividing", true),
                    ("`break;` ko average line par likho", false),
                    ("`int` ko `string` cast karo", false)),
                // Pos 3
                Question("Absent student ko skip karke exact `absentCount` track karne ka sahi code kaunsa hai?",
                    "`continue;` se pehle `absentCount++;` increment karna zaroori hai.",
                    3,
                    ("`if (absent) { continue; absentCount++; }`", false),
                    ("`if (absent) break;`", false),
                    ("`if (absent) { absentCount++; continue; }`", true),
                    ("`if (!absent) absentCount++;`", false))
            }
        }
    };
}
