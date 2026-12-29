using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

/// <summary>
/// Module 09: C# Switch — Part 2 (Lessons 6–10).
/// Covers Modern Switch Expressions, Pattern Matching &amp; when Guards, Switch vs if-else,
/// Real-World Applications, and the Order Status &amp; Fee Router capstone challenge.
/// Balanced quiz positions combine with Part 1 for exact 8/8/7/7 distribution across 30 questions.
/// </summary>
public static class Module09SwitchPart2Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // 6. Modern C# Switch Expressions (=>, _)
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 6,
            Title = "Modern C# Switch Expressions",
            Slug = "csharp-switch-expressions",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 25,
            ShortSummary = "C# 8+ concise switch expressions (`=>`), `_` discard fallback, exhaustiveness aur clean value mapping.",
            LearningObjectivesJson = Json(new[]
            {
                "Verbose classic `switch` statements ko concise C# 8+ **switch expressions** mein convert karna.",
                "Discard arm (`_`) aur comma-separated expression arms ka role samajhna.",
                "Notice karna ki `case`, `break`, aur `default` ki jagah sirf `pattern => result,` lagta hai."
            }),
            WhatIsConcept = "A **switch expression** directly returns a value from a compact lookup expression using `=>` arms and a `_` discard catch-all — no `case`, no `break`, no `default` boilerplate!",
            WhyWeNeedIt = "Modern .NET 8 codebases mein jab aapka goal ek value ko doosri value mein map karna ho (status → color, plan → price, code → label), classic `switch` 20 lines leta hai jabki switch expression sirf **5 crystal-clear lines**!",
            HinglishExplanation = "Classic `switch` vs Modern `switch expression`:\n```csharp\n// Classic (verbose)\nstring label;\nswitch (code) { case 1: label = \"Basic\"; break; default: label = \"Pro\"; break; }\n\n// Modern C# 8+ (.NET 8 standard!)\nstring label = code switch\n{\n    1 => \"Basic\",\n    2 => \"Standard\",\n    _ => \"Pro\"\n};\n```\n- Notice: variable **`switch` keyword ke PEHLE** aata hai (`code switch { ... }`)!\n- **`_`** discard pattern = `default:` fallback.\n- Compiler **warning** deta hai agar koi case miss ho (exhaustiveness check!).",
            EnglishTechnicalDefinition = "A switch expression evaluates an input expression and returns the result of the first matching arm (pattern => expression). The discard pattern (_) serves as the catch-all fallback, and the compiler warns about non-exhaustive expressions.",
            SyntaxCode = """
string tierName = planCode switch
{
    1 => "Free",
    2 => "Starter",
    3 => "Pro",
    _ => "Unknown"
};
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int planCode = 2;

        // Modern C# switch expression directly produces a value
        string planName = planCode switch
        {
            1 => "Free Plan",
            2 => "Pro Plan",
            3 => "Enterprise Plan",
            _ => "Invalid Plan"
        };

        Console.WriteLine($"Selected: {planName}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("planCode switch", "Variable keyword se pehle likha jata hai."),
                Line("2 => \"Pro Plan\",", "Match milte hi string return hoti hai — `break` ki zaroorat nahi!"),
                Line("_ => \"Invalid Plan\"", "Discard pattern fallback, aur closing brace ke baad semicolon `;` mandatory hai.")
            }),
            ExpectedOutput = "Selected: Pro Plan",
            HowItWorksInternally = "Switch expressions compile to the same efficient jump tables as switch statements, while additionally enforcing single-value exhaustiveness checks at compile time.",
            AspNetCoreUsage = "Modern ASP.NET Core APIs DTO mapping, HTTP status labels, role badges, aur discount rates ke liye switch expressions aggressively use karti hain.",
            AspNetCoreCodeExample = """
string badgeClass = difficulty switch
{
    DifficultyLevel.Beginner => "bg-success",
    DifficultyLevel.Intermediate => "bg-info",
    DifficultyLevel.Advanced => "bg-warning",
    _ => "bg-secondary"
};
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Closing brace ke baad semicolon bhoolna", "string s = x switch { 1 => \"A\", _ => \"B\" }", "string s = x switch { 1 => \"A\", _ => \"B\" };", "Switch expression ek assignment statement ka part hai — end mein `;` mandatory hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Value mapping (`A → B`) ke liye hamesha switch expression prefer karein.",
                "Exhaustive arms + clear `_` fallback rakhein taaki CS8509 warning na aaye."
            }),
            QuickNotesJson = Json(new[]
            {
                "Format: `value switch { pattern => result, _ => fallback };`",
                "No `case`, no `break`, and don't forget the final `;`."
            }),
            Summary = "Switch expressions modern .NET 8 mein concise, exhaustive aur ultra-readable value mapping ka standard tareeka hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int stars = 5;
        string mood = stars switch
        {
            5 => "Excellent",
            4 => "Good",
            _ => "Average"
        };
        Console.WriteLine(mood);
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("E-Commerce Shipping Fee Expression", "E-commerce", "Delivery mode code ko `decimal` fee mein map karna.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        string mode = "EXPRESS";

        decimal fee = mode.Trim().ToUpperInvariant() switch
        {
            "STANDARD" => 49m,
            "EXPRESS" => 120m,
            "SAME_DAY" => 249m,
            _ => 99m
        };

        Console.WriteLine($"Fee: {fee.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""", "Fee: 120.00", 1, true),
                Example("HTTP Status Code Message Mapper", "Authentication", "Numeric HTTP status code se user-friendly text return karna.", """
using System;

class Program
{
    static void Main()
    {
        int status = 403;

        string message = status switch
        {
            200 => "Success",
            401 => "Please Login",
            403 => "Access Forbidden",
            404 => "Not Found",
            _ => "Unexpected Error"
        };

        Console.WriteLine($"{status}: {message}");
    }
}
""", "403: Access Forbidden", 2, true),
                Example("Enum to Interest Rate Expression", "Banking", "Account enum se annual interest rate directly map karna.", """
using System;
using System.Globalization;

class Program
{
    enum AccountType { Savings, Salary, Current, FixedDeposit }

    static void Main()
    {
        AccountType acc = AccountType.FixedDeposit;

        decimal rate = acc switch
        {
            AccountType.Savings => 3.5m,
            AccountType.Salary => 3.0m,
            AccountType.Current => 0.0m,
            AccountType.FixedDeposit => 6.8m,
            _ => 0.0m
        };

        Console.WriteLine($"Rate: {rate.ToString("F1", CultureInfo.InvariantCulture)}%");
    }
}
""", "Rate: 6.8%", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Subscription Plan Price Expression",
                    "`plan = \"PRO\"` diya hai. Modern switch expression se `decimal price` compute karein: `FREE` → `0`, `BASIC` → `299`, `PRO` → `799`, `_` → `0`. Exact output print karein (`InvariantCulture` F2):\n`Price: 799.00`",
                    """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        string plan = "PRO";
        // Switch expression se price compute aur print karein
    }
}
""",
                    """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        string plan = "PRO";
        decimal price = plan switch
        {
            "FREE" => 0m,
            "BASIC" => 299m,
            "PRO" => 799m,
            _ => 0m
        };

        Console.WriteLine($"Price: {price.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""",
                    "Price: 799.00",
                    "`decimal price = plan switch { \"FREE\" => 0m, ... _ => 0m };` likhein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 4
                Question("Modern C# switch expression mein `default:` ki jagah kaunsa symbol use hota hai?",
                    "Discard pattern `_` sab remaining unmatched values catch karta hai.",
                    1,
                    ("*", false),
                    ("else", false),
                    ("default", false),
                    ("_", true)),
                // Pos 1
                Question("Switch expression ka sahi syntax order kaunsa hai?",
                    "Input expression `switch` keyword se PEHLE likha jata hai (`x switch { ... };`).",
                    2,
                    ("x switch { 1 => \"A\", _ => \"B\" };", true),
                    ("switch (x) { 1 => \"A\", _ => \"B\" }", false),
                    ("switch x { case 1 => \"A\" }", false),
                    ("x => switch { 1: \"A\" }", false)),
                // Pos 2
                Question("Switch expression ke arms mein `break;` kyun nahi likha jata?",
                    "Har arm ek single expression return karta hai — fall-through exist hi nahi karta.",
                    3,
                    ("Kyunki C# compiler usse ignore karta hai", false),
                    ("Kyunki har arm directly ek expression evaluate karke return kar deta hai", true),
                    ("Kyunki sirf integers allowed hain", false),
                    ("Kyunki saare arms parallel run hote hain", false))
            }
        },

        // ============================================================
        // 7. Pattern Matching & when Guards in Switch
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 7,
            Title = "Pattern Matching & when Guards in Switch",
            Slug = "csharp-switch-pattern-matching",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 25,
            ShortSummary = "Relational patterns (>=, <, and/or), type patterns (`string s`) aur `when` guards in modern C# switch.",
            LearningObjectivesJson = Json(new[]
            {
                "Relational patterns (`>= 90`, `>= 1000m`, `is >= 0 and <= 100`) se clean numeric banding likhna.",
                "`or` / `and` combinators aur `when` guards se conditional rules refine karna.",
                "Type patterns (`object input` → `int n`, `string s`) safely dispatch karna."
            }),
            WhatIsConcept = "Modern C# `switch` sirf exact constants tak limited nahi — yeh **relational ranges** (`>= 90`), **logical combinators** (`and`, `or`), **type checks** (`string s`), aur **`when` guards** support karta hai!",
            WhyWeNeedIt = "Grades, tax slabs, tiered discounts, aur heterogeneous `object` validation ko nested `if-else` ki jagah flat, compiler-checked patterns mein likha ja sakta hai.",
            HinglishExplanation = "**3 Modern Pattern Superpowers:**\n1. **Relational Range:**\n   ```csharp\n   string grade = marks switch\n   {\n       < 0 or > 100 => \"Invalid\",\n       >= 90 => \"A\",\n       >= 75 => \"B\",\n       >= 40 => \"Pass\",\n       _ => \"Fail\"\n   };\n   ```\n2. **`when` Guard:** Extra condition attach karo (`decimal amt when amt >= 5000m => ...`).\n3. **Type Pattern:** `object data` ko ek step mein check + cast karo (`int n => ...`, `string s => ...`).\n\n*Important:* Order matters — narrow/high patterns pehle rakhein (warna compiler CS8510 unreachable pattern error dega!).",
            EnglishTechnicalDefinition = "C# switch supports relational patterns (<, <=, >, >=), combinators (and, or, not), type patterns, and when case guards. The compiler verifies pattern reachability top-to-bottom.",
            SyntaxCode = """
string grade = marks switch
{
    < 0 or > 100 => "Invalid",
    >= 90 => "A",
    >= 75 => "B",
    >= 40 => "Pass",
    _ => "Fail"
};
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int marks = 84;

        // Relational & combinator pattern matching
        string grade = marks switch
        {
            < 0 or > 100 => "Invalid",
            >= 90 => "A",
            >= 75 => "B",
            >= 60 => "C",
            >= 40 => "D",
            _ => "F"
        };

        Console.WriteLine($"Marks {marks} -> Grade {grade}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("< 0 or > 100 => \"Invalid\",", "Out-of-range values top par hi reject ho jaati hain."),
                Line(">= 75 => \"B\",", "`84` fits `>= 75` cleanly without redundant upper bound `&& < 90`.")
            }),
            ExpectedOutput = "Marks 84 -> Grade B",
            HowItWorksInternally = "Compiler checks pattern subsumption (reachability) at compile time and compiles numeric bands to optimal range comparisons.",
            AspNetCoreUsage = "ASP.NET Core exception mappers, shipping calculators, aur validation policies relational + `when` switch expressions extensively use karti hain.",
            AspNetCoreCodeExample = """
int httpStatus = ex switch
{
    ArgumentException => 400,
    KeyNotFoundException => 404,
    UnauthorizedAccessException => 403,
    _ => 500
};
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Broad pattern ko narrow se pehle rakhna", "marks switch { >= 40 => \"Pass\", >= 90 => \"A\", _ => \"Fail\" }", "marks switch { >= 90 => \"A\", >= 40 => \"Pass\", _ => \"Fail\" }", "Compiler error CS8510: `>= 90` unreachable ho jata hai `>= 40` ke neeche!")
            }),
            BestPracticesJson = Json(new[]
            {
                "Out-of-range guard (`< 0 or > 100`) top arm par rakhein.",
                "Tuple switch `(isMember, total) switch { ... }` aur `when` guards se clean decision tables banayein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Relational patterns: `<`, `<=`, `>`, `>=` + `and`, `or`, `not`.",
                "Compiler catches unreachable patterns automatically (CS8510)."
            }),
            Summary = "Pattern matching aur `when` guards C# `switch` ko ek expressive, compile-time-verified rules engine bana dete hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int temp = 32;
        string weather = temp switch
        {
            >= 35 => "Hot",
            >= 20 => "Warm",
            _ => "Cool"
        };
        Console.WriteLine(weather);
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Tuple + when Guard Discount Table", "E-commerce", "Membership flag aur cart amount ek saath match karke discount return karna.", """
using System;

class Program
{
    static void Main()
    {
        bool isMember = true;
        decimal total = 2500m;

        int discount = (isMember, total) switch
        {
            (true, >= 2000m) => 20,
            (true, >= 1000m) => 10,
            (false, >= 2000m) => 5,
            _ => 0
        };

        Console.WriteLine($"Discount: {discount}%");
    }
}
""", "Discount: 20%", 1, true),
                Example("Type Pattern Switch on object", "Employee Management", "`object` payload ko safe type matching se classify karna.", """
using System;

class Program
{
    static string Describe(object value) => value switch
    {
        int n when n > 0 => $"Positive ID: {n}",
        int => "Non-positive ID",
        string s when !string.IsNullOrWhiteSpace(s) => $"Name: {s}",
        null => "Missing Value",
        _ => "Other Type"
    };

    static void Main()
    {
        Console.WriteLine(Describe(105));
        Console.WriteLine(Describe("Priya"));
        Console.WriteLine(Describe(0));
    }
}
""", "Positive ID: 105\nName: Priya\nNon-positive ID", 2, true),
                Example("Banking Risk Tier Relational Match", "Banking", "Credit score relational patterns se loan approval band.", """
using System;

class Program
{
    static void Main()
    {
        int score = 760;

        string risk = score switch
        {
            < 300 or > 900 => "Invalid Score",
            >= 750 => "Low Risk",
            >= 650 => "Medium Risk",
            _ => "High Risk"
        };

        Console.WriteLine($"Risk Band: {risk}");
    }
}
""", "Risk Band: Low Risk", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Relational Grade Mapper",
                    "`marks = 92` diya hai. Relational pattern switch expression se exact grade compute & print karein (`< 0 or > 100` → `Invalid`, `>= 90` → `A`, `>= 75` → `B`, `>= 40` → `Pass`, `_` → `Fail`).",
                    """
using System;

class Program
{
    static void Main()
    {
        int marks = 92;
        // Relational pattern switch expression likhein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int marks = 92;
        string grade = marks switch
        {
            < 0 or > 100 => "Invalid",
            >= 90 => "A",
            >= 75 => "B",
            >= 40 => "Pass",
            _ => "Fail"
        };

        Console.WriteLine(grade);
    }
}
""",
                    "A",
                    "Guard `< 0 or > 100` top par aur `>= 90` uske neeche rakhein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 3
                Question("Switch pattern matching mein `when` keyword kis kaam aata hai?",
                    "`when` matched pattern par extra boolean guard condition attach karta hai.",
                    1,
                    ("Loop start karne ke liye", false),
                    ("Exception catch karne ke liye", false),
                    ("Case/arm par extra boolean guard condition lagane ke liye", true),
                    ("Variable constant banane ke liye", false)),
                // Pos 4
                Question("`marks switch { >= 40 => \"Pass\", >= 90 => \"A\", _ => \"Fail\" }` mein kya hoga?",
                    "Compiler subsumption check detect karta hai ki `>= 90` kabhi reach nahi hoga (CS8510).",
                    2,
                    ("95 par \"A\" return hoga", false),
                    ("95 par \"Fail\" return hoga", false),
                    ("Runtime crash hoga", false),
                    ("Compile error — `>= 90` unreachable pattern hai", true)),
                // Pos 1
                Question("Modern C# switch expression mein range `0` se kam YA `100` se zyada match karne ka concise pattern kya hai?",
                    "Pattern combinator `or` direct readable range likhne deta hai: `< 0 or > 100`.",
                    3,
                    ("`< 0 or > 100`", true),
                    ("`< 0 && > 100`", false),
                    ("`!= 0 || != 100`", false),
                    ("`between 0 and 100`", false))
            }
        },

        // ============================================================
        // 8. Switch vs if-else Ladder
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 8,
            Title = "Switch vs if-else Ladder",
            Slug = "csharp-switch-vs-if-else",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Clear engineering decision guide: kab switch, kab switch expression, aur kab if-else choose karein.",
            LearningObjectivesJson = Json(new[]
            {
                "Classic `switch`, modern `switch expression`, aur `if-else` ladder ke pros/cons compare karna.",
                "Unrelated multi-variable boolean rules vs single-value mapping pehchanna.",
                "Maintainability aur readability ke hisaab se best construct choose karna."
            }),
            WhatIsConcept = "`switch` aur `if-else` dono branching tools hain — **good architecture** matlab situation ke according sabse readable aur maintainable construct choose karna!",
            WhyWeNeedIt = "Forcefully har `if` ko `switch` mein badalna ya 12-case enum mapping ko `else-if` mein likhna code ko awkward aur error-prone banata hai.",
            HinglishExplanation = "**Simple Decision Cheat Sheet:**\n- **Single value → return mapped value** (`enum`, status code, plan) → ✅ **Switch Expression (`=>`)**\n- **Single value → run multi-line statements / side effects** → ✅ **Classic `switch` statement**\n- **Simple 2-way choice** → ✅ **`if-else`** (ya ternary `?:` for simple expression)\n- **Multiple unrelated variables / complex business steps** → ✅ **`if / else-if` with named booleans**!",
            EnglishTechnicalDefinition = "Choose switch expressions for concise value mappings, switch statements for multi-statement discrete dispatch, and if-else chains for complex multi-variable boolean predicates or asymmetric control flow.",
            SyntaxCode = """
// Best: Switch Expression (value mapping)
string label = role switch { "Admin" => "Full", _ => "Limited" };

// Best: if-else (multi-variable condition)
if (isActive && balance >= amount && !isLocked) { /* transfer */ }
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        // Case A: Single-value mapping -> Switch Expression wins
        int code = 2;
        string channel = code switch
        {
            1 => "Email",
            2 => "SMS",
            _ => "None"
        };

        // Case B: Unrelated multi-variable condition -> if-else wins
        bool userOptedIn = true;
        decimal amount = 1500m;
        bool shouldAlert = userOptedIn && amount >= 1000m;

        Console.WriteLine($"Channel: {channel}");
        Console.WriteLine($"Send Alert: {shouldAlert}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("code switch { ... }", "1-to-1 discrete value mapping sabse clean switch expression mein hai."),
                Line("userOptedIn && amount >= 1000m", "Alag unrelated variables ke liye `if`/boolean expression natural fit hai.")
            }),
            ExpectedOutput = "Channel: SMS\nSend Alert: True",
            HowItWorksInternally = "Modern JIT optimizes both cleanly for small branch counts; readability and exhaustiveness checking drive the architectural choice.",
            AspNetCoreUsage = "Real controllers combine both: switch expressions for DTO status/badge mapping, `if` guard clauses for multi-field request validation.",
            AspNetCoreCodeExample = """
if (!ModelState.IsValid) return BadRequest(ModelState);
string label = dto.Status switch { "A" => "Active", _ => "Inactive" };
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Complex 3-variable conditions ko awkward switch mein force karna", "true switch { var _ when a && !b && c > 0 => ... }", "if (a && !b && c > 0) { ... }", "`true switch` readability kharab karta hai jab simple `if` crystal clear ho.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Readability aur intent ko clever syntax se upar rakhein.",
                "Team mein consistent conventions use karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Discrete value mapping → Switch Expression.",
                "Complex multi-variable rules → `if-else` + guard clauses."
            }),
            Summary = "Har branching tool ki apni strength hai — right tool choose karne se codebase clean aur effortless to review rehta hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        string role = "Admin";
        Console.WriteLine(role switch { "Admin" => "Dashboard", _ => "Home" });
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Enum Mapping (Switch Expression Wins)", "Employee Management", "Status enum ko UI badge label mein concisely map karna.", """
using System;

class Program
{
    enum EmpStatus { Active, OnLeave, Resigned }

    static void Main()
    {
        EmpStatus st = EmpStatus.OnLeave;
        string badge = st switch
        {
            EmpStatus.Active => "Working",
            EmpStatus.OnLeave => "Away",
            EmpStatus.Resigned => "Exited",
            _ => "Unknown"
        };
        Console.WriteLine($"Badge: {badge}");
    }
}
""", "Badge: Away", 1, true),
                Example("Multi-Variable Guard (if-else Wins)", "Banking", "PIN, balance aur daily limit alag variables check karne ke liye clean `if-else`.", """
using System;

class Program
{
    static void Main()
    {
        bool pinOk = true;
        decimal balance = 5000m;
        decimal amount = 2000m;

        if (!pinOk) Console.WriteLine("Wrong PIN");
        else if (amount > balance) Console.WriteLine("Low Balance");
        else Console.WriteLine("Approved");
    }
}
""", "Approved", 2),
                Example("Combining Both in One Flow", "E-commerce", "Guard clause `if` + switch expression fee mapping.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal subtotal = 1200m;
        string tier = "EXPRESS";

        if (subtotal <= 0m)
        {
            Console.WriteLine("Invalid Cart");
            return;
        }

        decimal fee = tier switch
        {
            "EXPRESS" => 99m,
            "STANDARD" => 49m,
            _ => 0m
        };

        Console.WriteLine($"Total: {(subtotal + fee).ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""", "Total: 1299.00", 3, true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Choose Best Branching Style",
                    "`subtotal = 500m` aur `country = \"IN\"` diye hain. Early `if (subtotal <= 0m)` guard rakhein, aur switch expression se tax rate map karein (`IN` → `0.18m`, `US` → `0.08m`, `_` → `0.10m`). Final total print karein (`InvariantCulture` F2):\n`Total: 590.00`",
                    """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal subtotal = 500m;
        string country = "IN";

        // if guard + switch expression se exact total print karein
    }
}
""",
                    """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal subtotal = 500m;
        string country = "IN";

        if (subtotal <= 0m)
        {
            Console.WriteLine("Invalid Subtotal");
            return;
        }

        decimal taxRate = country switch
        {
            "IN" => 0.18m,
            "US" => 0.08m,
            _ => 0.10m
        };

        decimal total = Math.Round(subtotal * (1m + taxRate), 2, MidpointRounding.AwayFromZero);
        Console.WriteLine($"Total: {total.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""",
                    "Total: 590.00",
                    "`taxRate` switch expression se nikal kar `subtotal * (1m + taxRate)` print karein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 2
                Question("6-value `OrderStatus` enum ko display text mein map karne ke liye sabse clean C# construct kaunsa hai?",
                    "Exhaustive switch expression sabse compact aur compiler-checked choice hai.",
                    1,
                    ("Nested `if` statements", false),
                    ("Modern switch expression (`=>`)", true),
                    ("`while` loop", false),
                    ("String concatenation", false)),
                // Pos 3
                Question("Jab condition 3 alag unrelated variables (`isActive && amount > 100 && !isBlocked`) par depend ho, kya best hai?",
                    "Simple `if` (with named booleans) awkward `true switch` se kahin zyada readable hai.",
                    2,
                    ("Classic `switch (true)`", false),
                    ("Empty switch statement", false),
                    ("Readable `if / else-if` guard clauses", true),
                    ("Array sorting", false)),
                // Pos 4
                Question("Switch vs `if-else` choose karte waqt sabse important engineering factor kya hai?",
                    "Clear readability, intent, aur easy maintenance (exhaustiveness included) priority honi chahiye.",
                    3,
                    ("Sabse zyada lines likhna", false),
                    ("Sirf classic C syntax copy karna", false),
                    ("`default` kabhi na likhna", false),
                    ("Code readability, exhaustiveness aur maintainability", true))
            }
        },

        // ============================================================
        // 9. Real-World Switch Applications
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 9,
            Title = "Real-World Switch Applications",
            Slug = "csharp-switch-real-world",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 25,
            ShortSummary = "Practical .NET switches: E-commerce order lifecycle, Banking transaction fees, aur Notification routing.",
            LearningObjectivesJson = Json(new[]
            {
                "Multi-domain enterprise routing flows (`OrderLifecycle`, `BankingFees`, `NotificationRouter`) design karna.",
                "Invalid states aur transitions ko cleanly guard/report karna.",
                "Reusable helper methods mein switch expressions encapsulate karna."
            }),
            WhatIsConcept = "Production .NET systems use `switch` everywhere: order state machines, payment fee tables, API error mappers, and message routers.",
            WhyWeNeedIt = "Real apps require deterministic state transitions and zero silent fallbacks when unexpected states arrive.",
            HinglishExplanation = "Is lesson mein hum 3 real-world patterns dekhenge jo seedha enterprise projects mein kaam aate hain:\n1. **E-commerce Order Lifecycle:** `Pending → Paid`, `Paid → Shipped`, invalid transitions blocked!\n2. **Banking Fee Table:** Account type + transaction type tuple switch.\n3. **Notification Router:** Priority/Channel enum mapping to delivery target.",
            EnglishTechnicalDefinition = "Real-world switch patterns encapsulate state-transition validation, composite tuple fee tables, and typed dispatch routing inside pure, testable helper methods.",
            SyntaxCode = """
bool canTransition = (currentStatus, nextStatus) switch
{
    (OrderStatus.Pending, OrderStatus.Paid) => true,
    (OrderStatus.Paid, OrderStatus.Shipped) => true,
    _ => false
};
""",
            BasicExampleCode = """
using System;

class Program
{
    enum OrderStatus { Pending, Paid, Shipped, Delivered, Cancelled }

    static bool CanTransition(OrderStatus current, OrderStatus next) => (current, next) switch
    {
        (OrderStatus.Pending, OrderStatus.Paid) => true,
        (OrderStatus.Pending, OrderStatus.Cancelled) => true,
        (OrderStatus.Paid, OrderStatus.Shipped) => true,
        (OrderStatus.Shipped, OrderStatus.Delivered) => true,
        _ => false
    };

    static void Main()
    {
        Console.WriteLine($"Pending -> Paid: {CanTransition(OrderStatus.Pending, OrderStatus.Paid)}");
        Console.WriteLine($"Pending -> Delivered: {CanTransition(OrderStatus.Pending, OrderStatus.Delivered)}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("(current, next) switch", "Tuple pattern dono states ek saath match karta hai."),
                Line("_ => false", "Baaki sab invalid transitions safely blocked!")
            }),
            ExpectedOutput = "Pending -> Paid: True\nPending -> Delivered: False",
            HowItWorksInternally = "Tuple switch expression compiles directly to nested comparisons without allocating a heap tuple object.",
            AspNetCoreUsage = "Real Order APIs `PUT /orders/{id}/status` endpoints mein exact isi `CanTransition` switch table se illegal state jumps reject karti hain (`409 Conflict`).",
            AspNetCoreCodeExample = """
if (!CanTransition(order.Status, request.NextStatus))
{
    return Conflict($"Invalid transition from {order.Status} to {request.NextStatus}.");
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Illegal state transitions allow karna", "order.Status = request.NextStatus; // Delivered -> Pending allowed!", "if (!CanTransition(order.Status, request.NextStatus)) return Conflict();", "Tuple switch state-machine table exact allowed transitions lock karti hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "State transitions ko pure `(current, next) switch` helper mein isolate karein taaki unit test trivial ho.",
                "Fee tables aur mappings ke liye `decimal` + `CultureInfo.InvariantCulture` use karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Tuple switch models state transitions cleanly with zero allocation.",
                "Default `_ => false` makes state machines fail-closed."
            }),
            Summary = "Tuple switches aur pure mapping helpers real order state machines, fee calculators aur dispatchers ko rock solid banate hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        string tx = "NEFT";
        decimal fee = tx switch { "IMPS" => 5m, "NEFT" => 0m, _ => 10m };
        Console.WriteLine($"Fee: {fee}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Banking Fee Table (Tuple Switch)", "Banking", "Account type + transfer channel se exact fee lookup.", """
using System;
using System.Globalization;

class Program
{
    static decimal GetFee(string account, string channel) => (account, channel) switch
    {
        ("Salary", _) => 0m,
        ("Savings", "IMPS") => 5m,
        ("Savings", "RTGS") => 25m,
        ("Current", "IMPS") => 10m,
        _ => 15m
    };

    static void Main()
    {
        Console.WriteLine($"Salary IMPS: {GetFee("Salary", "IMPS").ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Savings RTGS: {GetFee("Savings", "RTGS").ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""", "Salary IMPS: 0.00\nSavings RTGS: 25.00", 1, true),
                Example("Employee Bonus Role Table", "Employee Management", "Department + performance rating switch lookup.", """
using System;

class Program
{
    static int GetBonusPercent(string dept, int rating) => (dept, rating) switch
    {
        ("Engineering", >= 4) => 18,
        ("Engineering", 3) => 10,
        ("Sales", >= 4) => 22,
        (_, >= 4) => 12,
        _ => 5
    };

    static void Main()
    {
        Console.WriteLine($"Eng R5: {GetBonusPercent("Engineering", 5)}%");
        Console.WriteLine($"Sales R4: {GetBonusPercent("Sales", 4)}%");
        Console.WriteLine($"HR R3: {GetBonusPercent("HR", 3)}%");
    }
}
""", "Eng R5: 18%\nSales R4: 22%\nHR R3: 5%", 2, true),
                Example("Notification Priority Dispatcher", "Authentication", "Alert type se delivery channel choose karna.", """
using System;

class Program
{
    enum AlertType { Security, Billing, Promo }

    static string GetChannel(AlertType alert) => alert switch
    {
        AlertType.Security => "SMS + Email",
        AlertType.Billing => "Email",
        AlertType.Promo => "In-App Banner",
        _ => "Log Only"
    };

    static void Main()
    {
        Console.WriteLine($"Security -> {GetChannel(AlertType.Security)}");
    }
}
""", "Security -> SMS + Email", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Order State Transition Guard",
                    "`static bool CanMove(string from, string to)` likhein using tuple switch:\n- `(\"Pending\", \"Paid\")` → `true`\n- `(\"Paid\", \"Shipped\")` → `true`\n- `_` → `false`\nPrint:\n`Pending->Paid: True`\n`Pending->Shipped: False`",
                    """
using System;

class Program
{
    // static bool CanMove(string from, string to) yahan likhein

    static void Main()
    {
        // Console.WriteLine($"Pending->Paid: {CanMove("Pending", "Paid")}");
        // Console.WriteLine($"Pending->Shipped: {CanMove("Pending", "Shipped")}");
    }
}
""",
                    """
using System;

class Program
{
    static bool CanMove(string from, string to) => (from, to) switch
    {
        ("Pending", "Paid") => true,
        ("Paid", "Shipped") => true,
        _ => false
    };

    static void Main()
    {
        Console.WriteLine($"Pending->Paid: {CanMove("Pending", "Paid")}");
        Console.WriteLine($"Pending->Shipped: {CanMove("Pending", "Shipped")}");
    }
}
""",
                    "Pending->Paid: True\nPending->Shipped: False",
                    "Tuple switch `(from, to) switch { (\"Pending\", \"Paid\") => true, ... _ => false }` use karein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 1
                Question("Order state machine `(current, next) switch` mein `_ => false` rakhne ka kya fayda hai?",
                    "Fail-closed default guarantees sirf explicitly listed legal transitions allow hon.",
                    1,
                    ("Fail-closed safety — unlisted illegal transitions automatically block hoti hain", true),
                    ("Har transition allow ho jata hai", false),
                    ("Heap memory double hoti hai", false),
                    ("Database table drop hoti hai", false)),
                // Pos 2
                Question("Tuple switch `(account, channel) switch { (\"Salary\", _) => 0m, ... }` mein `_` kya match karta hai?",
                    "Discard `_` us position par kisi bhi value ko match karta hai (any channel for Salary account).",
                    2,
                    ("Sirf empty string", false),
                    ("Kisi bhi value ko (wildcard)", true),
                    ("Sirf null ko", false),
                    ("Sirf integer 0 ko", false)),
                // Pos 3
                Question("State-transition guard helper methods ko pure rakhne ka main benefit kya hai?",
                    "Pure methods bina database/UI dependencies ke trivially unit-test hoti hain.",
                    3,
                    ("Sirf Windows par chalti hain", false),
                    ("Async ban jaati hain", false),
                    ("Isolated, deterministic aur easy to unit test hoti hain", true),
                    ("Enums disable ho jaate hain", false))
            }
        },

        // ============================================================
        // 10. Practical Challenge – Order Status & Fee Router
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 10,
            Title = "Practical Challenge – Order Status & Fee Router",
            Slug = "csharp-switch-code-challenge",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 30,
            ShortSummary = "Module 09 capstone: enum, switch expressions, relational guards aur tuple routing se Order Status & Fee Router.",
            LearningObjectivesJson = Json(new[]
            {
                "Enums, modern switch expressions, relational patterns aur `when` guards ko ek complete router mein combine karna.",
                "Invalid order subtotal (`<= 0`) aur unknown status/mode safely reject karna.",
                "Deterministic fee, status label aur final payable output 3+ test cases par verify karna."
            }),
            WhatIsConcept = "Yeh Module 09 ka **capstone coding challenge** hai jisme aap ek E-commerce **Order Status & Fee Router** banate hain jo order status message, shipping fee (mode + free-shipping threshold), aur final total compute karta hai.",
            WhyWeNeedIt = "Real checkout APIs mein ek hi router service order status mapping, delivery mode fee rules, aur invalid-amount guards cleanly handle karti hai.",
            HinglishExplanation = "### Business Rules (Order Status & Fee Router)\n1. **Guard:** `subtotal <= 0m` → return **`Invalid Order`**.\n2. **Status Message (Enum Switch Expression):**\n   - `Pending` → `Awaiting Payment`\n   - `Paid` → `Preparing Package`\n   - `Shipped` → `In Transit`\n   - `Delivered` → `Completed`\n   - `Cancelled` → `Refund Initiated`\n3. **Shipping Fee (Tuple + Relational Guard):**\n   - `Cancelled` → `0.00`\n   - `(\"EXPRESS\", _)` → `120.00`\n   - `(\"STANDARD\", >= 1000m)` → `0.00` (free shipping!)\n   - `(\"STANDARD\", _)` → `49.00`\n   - `_` → `99.00`\n4. **Total:** `Cancelled` ke liye `0.00`, warna `subtotal + fee` (`CultureInfo.InvariantCulture` `F2`).",
            EnglishTechnicalDefinition = "A capstone order routing module uniting strongly-typed enums, exhaustive switch expressions, tuple patterns, relational guards, and locale-independent monetary formatting.",
            SyntaxCode = """
decimal fee = (status, mode, subtotal) switch
{
    (OrderStatus.Cancelled, _, _) => 0m,
    (_, "EXPRESS", _) => 120m,
    (_, "STANDARD", >= 1000m) => 0m,
    (_, "STANDARD", _) => 49m,
    _ => 99m
};
""",
            BasicExampleCode = """
using System;
using System.Globalization;

class Program
{
    enum OrderStatus { Pending, Paid, Shipped, Delivered, Cancelled }

    static string GetStatusMessage(OrderStatus status) => status switch
    {
        OrderStatus.Pending => "Awaiting Payment",
        OrderStatus.Paid => "Preparing Package",
        OrderStatus.Shipped => "In Transit",
        OrderStatus.Delivered => "Completed",
        OrderStatus.Cancelled => "Refund Initiated",
        _ => "Unknown Status"
    };

    static decimal GetShippingFee(OrderStatus status, string mode, decimal subtotal) =>
        (status, mode.Trim().ToUpperInvariant(), subtotal) switch
        {
            (OrderStatus.Cancelled, _, _) => 0m,
            (_, "EXPRESS", _) => 120m,
            (_, "STANDARD", >= 1000m) => 0m,
            (_, "STANDARD", _) => 49m,
            _ => 99m
        };

    static void Main()
    {
        OrderStatus status = OrderStatus.Paid;
        string mode = "STANDARD";
        decimal subtotal = 1200m;

        decimal fee = GetShippingFee(status, mode, subtotal);
        decimal total = status == OrderStatus.Cancelled ? 0m : subtotal + fee;

        Console.WriteLine($"Status: {GetStatusMessage(status)}");
        Console.WriteLine($"Shipping: {fee.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Total: {total.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("GetStatusMessage(status)", "Clean enum switch expression."),
                Line("GetShippingFee(status, mode, subtotal)", "3-tuple pattern match + relational threshold `>= 1000m`."),
                Line("mode.Trim().ToUpperInvariant()", "Case- and whitespace-safe shipping mode normalization.")
            }),
            ExpectedOutput = "Status: Preparing Package\nShipping: 0.00\nTotal: 1200.00",
            HowItWorksInternally = "Tuple + relational pattern matching compiles cleanly to flat compare/branch instructions with zero heap allocation.",
            AspNetCoreUsage = "Checkout endpoints encapsulate exact status/fee switch routers inside domain services (`OrderRoutingService`) returning clean response DTOs.",
            AspNetCoreCodeExample = """
var fee = _router.GetShippingFee(order.Status, request.Mode, order.Subtotal);
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Cancelled order ko shipping fee charge karna", "(_, \"EXPRESS\", _) => 120m, // before Cancelled check!", "(OrderStatus.Cancelled, _, _) => 0m, // FIRST!", "Broad arm pehle rakhne se cancelled order par bhi `120` charge lag jata hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Highest-priority exception arm (`Cancelled`) sabse top par rakhein.",
                "Har routing method ko pure aur small rakhein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Put `Cancelled => 0m` before general mode rules.",
                "Use `CultureInfo.InvariantCulture` for all formatted totals."
            }),
            Summary = "Is capstone mein aapne enums, switch expressions, tuple patterns, relational guards aur input normalization ko real checkout router mein combine kiya.",
            StarterPlaygroundCode = """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal subtotal = 800m;
        string mode = "EXPRESS";
        decimal fee = mode switch { "EXPRESS" => 120m, "STANDARD" => subtotal >= 1000m ? 0m : 49m, _ => 99m };
        Console.WriteLine($"Total: {(subtotal + fee).ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Test Case 1: Paid Standard Free Shipping (>= 1000)", "E-commerce", "Order subtotal `1250m` qualifies for free standard shipping.", """
using System;
using System.Globalization;

class Program
{
    enum OrderStatus { Pending, Paid, Shipped, Delivered, Cancelled }

    static decimal GetFee(OrderStatus s, string m, decimal sub) => (s, m.Trim().ToUpperInvariant(), sub) switch
    {
        (OrderStatus.Cancelled, _, _) => 0m,
        (_, "EXPRESS", _) => 120m,
        (_, "STANDARD", >= 1000m) => 0m,
        (_, "STANDARD", _) => 49m,
        _ => 99m
    };

    static void Main()
    {
        decimal fee = GetFee(OrderStatus.Paid, "standard", 1250m);
        Console.WriteLine($"Shipping: {fee.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Total: {(1250m + fee).ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""", "Shipping: 0.00\nTotal: 1250.00", 1, true),
                Example("Test Case 2: Shipped Express Order", "E-commerce", "Express delivery charges `120.00` regardless of subtotal.", """
using System;
using System.Globalization;

class Program
{
    enum OrderStatus { Pending, Paid, Shipped, Delivered, Cancelled }

    static decimal GetFee(OrderStatus s, string m, decimal sub) => (s, m.Trim().ToUpperInvariant(), sub) switch
    {
        (OrderStatus.Cancelled, _, _) => 0m,
        (_, "EXPRESS", _) => 120m,
        (_, "STANDARD", >= 1000m) => 0m,
        (_, "STANDARD", _) => 49m,
        _ => 99m
    };

    static void Main()
    {
        decimal fee = GetFee(OrderStatus.Shipped, "EXPRESS", 700m);
        Console.WriteLine($"Shipping: {fee.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Total: {(700m + fee).ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""", "Shipping: 120.00\nTotal: 820.00", 2, true),
                Example("Test Case 3: Cancelled Order Zero Fee & Refund", "Banking", "Cancelled order par shipping fee `0.00` aur total `0.00`.", """
using System;
using System.Globalization;

class Program
{
    enum OrderStatus { Pending, Paid, Shipped, Delivered, Cancelled }

    static decimal GetFee(OrderStatus s, string m, decimal sub) => (s, m.Trim().ToUpperInvariant(), sub) switch
    {
        (OrderStatus.Cancelled, _, _) => 0m,
        (_, "EXPRESS", _) => 120m,
        (_, "STANDARD", >= 1000m) => 0m,
        (_, "STANDARD", _) => 49m,
        _ => 99m
    };

    static void Main()
    {
        OrderStatus s = OrderStatus.Cancelled;
        decimal fee = GetFee(s, "EXPRESS", 900m);
        decimal total = s == OrderStatus.Cancelled ? 0m : 900m + fee;
        Console.WriteLine($"Shipping: {fee.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Total: {total.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""", "Shipping: 0.00\nTotal: 0.00", 3, true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Build Order Status & Fee Router",
                    "`status = OrderStatus.Shipped`, `mode = \"  standard \"`, `subtotal = 800m` diye hain.\nSwitch expressions + tuple guard implement karke exact 3 lines print karein (`InvariantCulture` F2):\n`Status: In Transit`\n`Shipping: 49.00`\n`Total: 849.00`",
                    """
using System;
using System.Globalization;

class Program
{
    enum OrderStatus { Pending, Paid, Shipped, Delivered, Cancelled }

    // GetStatusMessage aur GetShippingFee helper methods yahan likhein

    static void Main()
    {
        OrderStatus status = OrderStatus.Shipped;
        string mode = "  standard ";
        decimal subtotal = 800m;

        // Exact 3 lines print karein
    }
}
""",
                    """
using System;
using System.Globalization;

class Program
{
    enum OrderStatus { Pending, Paid, Shipped, Delivered, Cancelled }

    static string GetStatusMessage(OrderStatus status) => status switch
    {
        OrderStatus.Pending => "Awaiting Payment",
        OrderStatus.Paid => "Preparing Package",
        OrderStatus.Shipped => "In Transit",
        OrderStatus.Delivered => "Completed",
        OrderStatus.Cancelled => "Refund Initiated",
        _ => "Unknown Status"
    };

    static decimal GetShippingFee(OrderStatus status, string mode, decimal subtotal) =>
        (status, mode.Trim().ToUpperInvariant(), subtotal) switch
        {
            (OrderStatus.Cancelled, _, _) => 0m,
            (_, "EXPRESS", _) => 120m,
            (_, "STANDARD", >= 1000m) => 0m,
            (_, "STANDARD", _) => 49m,
            _ => 99m
        };

    static void Main()
    {
        OrderStatus status = OrderStatus.Shipped;
        string mode = "  standard ";
        decimal subtotal = 800m;

        decimal fee = GetShippingFee(status, mode, subtotal);
        decimal total = status == OrderStatus.Cancelled ? 0m : subtotal + fee;

        Console.WriteLine($"Status: {GetStatusMessage(status)}");
        Console.WriteLine($"Shipping: {fee.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Total: {total.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""",
                    "Status: In Transit\nShipping: 49.00\nTotal: 849.00",
                    "`mode.Trim().ToUpperInvariant()` aur tuple switch `(_, \"STANDARD\", _) => 49m` use karein.",
                    1,
                    30,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 4
                Question("Is capstone router mein `(OrderStatus.Cancelled, _, _) => 0m` arm ko sabse TOP par rakhna kyun zaroori hai?",
                    "First-match-wins: agar `EXPRESS` arm upar hota to cancelled express order par `120` charge lag jata.",
                    1,
                    ("Sirf alphabetical order ke liye", false),
                    ("Colors match karne ke liye", false),
                    ("Decimals fast round hone ke liye", false),
                    ("Taaki cancelled order ko mode-based shipping fee na lage (first-match-wins)", true)),
                // Pos 1
                Question("`STANDARD` mode aur `subtotal = 800m` ke liye `GetShippingFee` kya return karega?",
                    "`800m < 1000m`, isliye free-shipping arm miss hokar `49m` return hota hai.",
                    2,
                    ("49.00", true),
                    ("0.00", false),
                    ("120.00", false),
                    ("99.00", false)),
                // Pos 2
                Question("Shipping mode string `\"  standard \"` ko safely match karne se pehle kya call karna chahiye?",
                    "`Trim().ToUpperInvariant()` extra spaces aur lowercase mismatch dono eliminate karta hai.",
                    3,
                    ("ToString()", false),
                    ("Trim().ToUpperInvariant()", true),
                    ("PadLeft(10)", false),
                    ("GetHashCode()", false))
            }
        }
    };
}
