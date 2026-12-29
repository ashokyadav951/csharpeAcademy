using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

/// <summary>
/// Module 09: C# Switch — Part 1 (Lessons 1–5).
/// Covers Introduction to Switch, Syntax/Case/Break/Default, Grouped Multiple Cases,
/// Switch with Strings &amp; Characters, and Switch with Enums.
/// Every lesson has 3 runnable examples, 1 graded exercise, and 3 balanced quiz questions.
/// </summary>
public static class Module09SwitchPart1Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // 1. Introduction to Switch Statement
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 1,
            Title = "Introduction to Switch Statement",
            Slug = "csharp-switch-introduction",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Single value ke against multiple discrete options ko cleanly route karne ke liye C# switch statement.",
            LearningObjectivesJson = Json(new[]
            {
                "Samajhna ki `switch` statement kya hota hai aur kab `if-else` se zyada readable hai.",
                "Day-of-week, payment mode, aur menu options jaise discrete cases model karna.",
                "Classic `switch` statement ke basic flow ko real Runner par execute karna."
            }),
            WhatIsConcept = "**`switch` statement** ek single expression ko evaluate karke uski value ko multiple fixed `case` labels ke saath match karta hai aur matching block execute karta hai.",
            WhyWeNeedIt = "Jab aapko ek hi variable (`orderStatus`, `paymentMethod`, `dayNumber`) ko 5–10 fixed values ke saath compare karna ho, to baar-baar `if (status == ...)` likhne se `switch` zyada clean, fast aur readable hota hai.",
            HinglishExplanation = "Sochiye ek **railway junction switch** — ek train (aapka value) aati hai aur track ke number (`case 1`, `case 2`, `case 3`) ke hisaab se exact platform par chali jaati hai!\n\n- **`switch (value)`** → jis value ko match karna hai.\n- **`case X:`** → specific constant value.\n- **`break;`** → block se bahar niklo (C# mein fall-through by default allowed **nahi** hai!).\n- **`default:`** → agar koi `case` match na ho (like final `else`).",
            EnglishTechnicalDefinition = "The C# switch statement evaluates a match expression once and transfers control to the matching constant or pattern case label, falling back to default when no case matches.",
            SyntaxCode = """
switch (expression)
{
    case value1:
        // code
        break;
    case value2:
        // code
        break;
    default:
        // fallback code
        break;
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int day = 3;

        switch (day)
        {
            case 1:
                Console.WriteLine("Monday");
                break;
            case 2:
                Console.WriteLine("Tuesday");
                break;
            case 3:
                Console.WriteLine("Wednesday");
                break;
            default:
                Console.WriteLine("Other Day");
                break;
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("switch (day)", "`day` expression sirf ek baar evaluate hota hai."),
                Line("case 3:", "`3` match milte hi yeh block execute hota hai."),
                Line("break;", "Switch block se immediately bahar exit karta hai.")
            }),
            ExpectedOutput = "Wednesday",
            HowItWorksInternally = "Zyada dense integer cases ke liye C# compiler/JIT jump table (`switch` IL instruction) generate karta hai — linear `if-else` checks ke muqable constant-time O(1) dispatch!",
            AspNetCoreUsage = "ASP.NET Core APIs mein HTTP status code labels, notification channels (`Email`, `SMS`, `Push`), aur payment gateway dispatch `switch` se clean likhe jaate hain.",
            AspNetCoreCodeExample = """
switch (channel)
{
    case "Email": await _emailService.SendAsync(msg); break;
    case "SMS": await _smsService.SendAsync(msg); break;
    default: return BadRequest("Unsupported channel.");
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Non-empty case mein break bhoolna", "case 1:\n    Console.WriteLine(\"One\");\ncase 2:\n    Console.WriteLine(\"Two\");", "case 1:\n    Console.WriteLine(\"One\");\n    break;\ncase 2:\n    Console.WriteLine(\"Two\");\n    break;", "C# mein non-empty case ke baad `break`/`return` mandatory hai (CS0163).")
            }),
            BestPracticesJson = Json(new[]
            {
                "Ek hi variable ke fixed discrete values ke liye `switch` prefer karein.",
                "Hamesha ek clear `default` branch rakhein unexpected values handle karne ke liye."
            }),
            QuickNotesJson = Json(new[]
            {
                "Match expression evaluates once.",
                "Non-empty cases in C# require `break`, `return`, or `throw`."
            }),
            Summary = "`switch` single-value multi-way branching ko clean, safe aur high-performance banata hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int code = 2;
        switch (code)
        {
            case 1: Console.WriteLine("Start"); break;
            case 2: Console.WriteLine("Pause"); break;
            default: Console.WriteLine("Unknown"); break;
        }
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("E-Commerce Payment Mode Router", "E-commerce", "Selected payment method code ko readable gateway label mein route karna.", """
using System;

class Program
{
    static void Main()
    {
        int methodCode = 2;

        switch (methodCode)
        {
            case 1:
                Console.WriteLine("Gateway: UPI");
                break;
            case 2:
                Console.WriteLine("Gateway: Credit Card");
                break;
            case 3:
                Console.WriteLine("Gateway: Net Banking");
                break;
            default:
                Console.WriteLine("Invalid Payment Method");
                break;
        }
    }
}
""", "Gateway: Credit Card", 1, true),
                Example("Employee Role Dashboard", "Employee Management", "Role code ke hisaab se landing screen route karna.", """
using System;

class Program
{
    static void Main()
    {
        int roleId = 1;

        switch (roleId)
        {
            case 1:
                Console.WriteLine("Screen: Admin Console");
                break;
            case 2:
                Console.WriteLine("Screen: HR Portal");
                break;
            default:
                Console.WriteLine("Screen: Employee Home");
                break;
        }
    }
}
""", "Screen: Admin Console", 2),
                Example("Banking Account Tier", "Banking", "Numeric tier ID se account description return karna.", """
using System;

class Program
{
    static void Main()
    {
        int tier = 3;

        switch (tier)
        {
            case 1:
                Console.WriteLine("Savings Basic");
                break;
            case 2:
                Console.WriteLine("Savings Plus");
                break;
            case 3:
                Console.WriteLine("Current Business");
                break;
            default:
                Console.WriteLine("Unknown Tier");
                break;
        }
    }
}
""", "Current Business", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Route HTTP Status Message",
                    "`statusCode = 404` diya hai. `switch` statement se print karein:\n- `200` → `OK`\n- `401` → `Unauthorized`\n- `404` → `Not Found`\n- `default` → `Server Error`",
                    """
using System;

class Program
{
    static void Main()
    {
        int statusCode = 404;

        // switch statement se status message print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int statusCode = 404;

        switch (statusCode)
        {
            case 200:
                Console.WriteLine("OK");
                break;
            case 401:
                Console.WriteLine("Unauthorized");
                break;
            case 404:
                Console.WriteLine("Not Found");
                break;
            default:
                Console.WriteLine("Server Error");
                break;
        }
    }
}
""",
                    "Not Found",
                    "Har `case` ke end mein `break;` lagana mat bhoolna.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 1
                Question("C# `switch` statement mein `case` values ke baare mein kaunsa rule sahi hai?",
                    "`switch` ek expression ko fixed constants/patterns se compare karke matching branch run karta hai.",
                    1,
                    ("Match expression ek baar evaluate hota hai aur matching `case` chalta hai", true),
                    ("Har `case` hamesha top-to-bottom run hota hai", false),
                    ("Sirf `bool` values allowed hain", false),
                    ("`default` likhna compile error deta hai", false)),
                // Pos 2
                Question("Non-empty `case` block ke end mein `break;` (ya `return`/`throw`) miss hone par C# mein kya hota hai?",
                    "C# implicit fall-through block karta hai — compiler error (CS0163) deta hai.",
                    2,
                    ("Automatically next case run hota hai", false),
                    ("Compilation error (CS0163) aata hai", true),
                    ("Warning ignore hokar program run hota hai", false),
                    ("Loop start ho jata hai", false)),
                // Pos 3
                Question("`switch` statement `if-else` ladder se kab zyada readable hota hai?",
                    "Ek hi variable ko multiple fixed discrete values se match karte waqt `switch` best hai.",
                    3,
                    ("Jab 5 alag unrelated variables compare hon", false),
                    ("Jab infinite loop chahiye", false),
                    ("Jab ek hi value ko multiple fixed constants se compare karna ho", true),
                    ("Jab null safety skip karni ho", false))
            }
        },

        // ============================================================
        // 2. Switch Syntax, Case, Break and Default
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 2,
            Title = "Switch Syntax, Case, Break and Default",
            Slug = "csharp-switch-syntax-case-break-default",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 20,
            ShortSummary = "Case constants, duplicate-case errors, break vs return inside methods, aur default positioning.",
            LearningObjectivesJson = Json(new[]
            {
                "`case` label rules (compile-time constants, unique values) samajhna.",
                "`break;` vs `return;` inside a switch block ka exact difference dekhna.",
                "`default:` ki positioning aur unexpected-value fallback patterns apply karna."
            }),
            WhatIsConcept = "Classic `switch` statement 4 keywords par tika hai: **`switch`**, **`case`**, **`break`** (ya `return`), aur **`default`**. Har `case` unique compile-time constant hona chahiye.",
            WhyWeNeedIt = "Duplicate cases, variable case labels (`case limit:`), aur missing `default` common beginner compile errors ya silent bugs banate hain.",
            HinglishExplanation = "**Exact rules:**\n1. **`case` value compile-time constant honi chahiye** — `const int Vip = 1;` allowed ✅, normal `int vip = 1;` ❌!\n2. **Duplicate `case` labels forbidden:** do baar `case 1:` nahi likh sakte.\n3. **`break;` vs `return;`:**\n   - `break;` sirf `switch` se bahar nikalta hai (neeche ka code chalta hai).\n   - `return;` poore **method** se bahar nikal jata hai!\n4. **`default:`** kahin bhi likh sakte hain (top/middle/bottom), par best practice hai **sabse neeche** rakhna — aur yeh tabhi run hota hai jab koi bhi `case` match na ho!",
            EnglishTechnicalDefinition = "Switch case labels must be unique compile-time constant expressions (or patterns). break exits only the switch block, whereas return exits the enclosing method immediately; default executes only when no other label matches.",
            SyntaxCode = """
const int Express = 2;
switch (shippingCode)
{
    case 1: return 49m;       // exits method
    case Express: return 99m; // const allowed!
    default: return 0m;
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static string GetPriorityLabel(int level)
    {
        switch (level)
        {
            case 1:
                return "Low";
            case 2:
                return "Medium";
            case 3:
                return "High";
            default:
                return "Unknown";
        }
    }

    static void Main()
    {
        Console.WriteLine(GetPriorityLabel(2));
        Console.WriteLine(GetPriorityLabel(9));
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("return \"Medium\";", "Method se turant `\"Medium\"` return hota hai — `break` ki zaroorat nahi."),
                Line("default: return \"Unknown\";", "Unmatched value `9` safely fallback handle hota hai.")
            }),
            ExpectedOutput = "Medium\nUnknown",
            HowItWorksInternally = "Non-empty `case` statements verify control flow cannot fall through (unreachable end-point check by C# compiler). Duplicate constants fail CS0152 at compile time.",
            AspNetCoreUsage = "Service helper methods return domain descriptions/fees directly from `switch` using `return`, aur unknown codes par `default:` mein clear exception ya `BadRequest` return karti hain.",
            AspNetCoreCodeExample = """
default:
    return BadRequest($"Unsupported status code: {status}");
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Non-const variable ko case label banana", "int target = 5;\nswitch (x) { case target: break; }", "const int Target = 5;\nswitch (x) { case Target: break; }", "Case label compile-time constant hona zaroori hai (CS0150).")
            }),
            BestPracticesJson = Json(new[]
            {
                "`default:` ko hamesha sabse end mein rakhein readability ke liye.",
                "Method ke andar value return karni ho to `return` ya modern switch expression use karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`break` exits switch; `return` exits method.",
                "Constant (`const`) labels only — no mutable variables in classic cases."
            }),
            Summary = "Case uniqueness, `const` rules, `break` vs `return`, aur `default` fallbacks solid switch blocks banate hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        const int Admin = 1;
        int role = 1;
        switch (role)
        {
            case Admin: Console.WriteLine("Admin"); break;
            default: Console.WriteLine("User"); break;
        }
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Const Case Labels in Banking", "Banking", "`const` transaction type codes se fee routing.", """
using System;

class Program
{
    static void Main()
    {
        const int Deposit = 1;
        const int Withdraw = 2;
        int txType = 2;

        switch (txType)
        {
            case Deposit:
                Console.WriteLine("Fee: Free");
                break;
            case Withdraw:
                Console.WriteLine("Fee: 10.00");
                break;
            default:
                Console.WriteLine("Unknown Transaction");
                break;
        }
    }
}
""", "Fee: 10.00", 1, true),
                Example("Break Exits Switch Only", "Employee Management", "`break;` ke baad switch ke neeche wali statement hamesha chalti hai.", """
using System;

class Program
{
    static void Main()
    {
        int shift = 1;

        switch (shift)
        {
            case 1:
                Console.WriteLine("Morning Shift");
                break;
            case 2:
                Console.WriteLine("Evening Shift");
                break;
            default:
                Console.WriteLine("Unassigned");
                break;
        }

        Console.WriteLine("Roster Updated");
    }
}
""", "Morning Shift\nRoster Updated", 2),
                Example("Default Fallback for Unknown Code", "E-commerce", "Koi case match na hone par `default` branch cleanly execute hoti hai.", """
using System;

class Program
{
    static void Main()
    {
        int couponTier = 99;

        switch (couponTier)
        {
            case 1:
                Console.WriteLine("5% Off");
                break;
            case 2:
                Console.WriteLine("10% Off");
                break;
            default:
                Console.WriteLine("No Coupon Applied");
                break;
        }
    }
}
""", "No Coupon Applied", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Ticket Priority Helper with Return",
                    "Ek `static string GetSla(int priority)` method likhein jisme `switch` + `return` ho: `1` → `24 Hours`, `2` → `8 Hours`, `3` → `1 Hour`, `default` → `Unknown`. Print karein:\n`1 Hour`\n`Unknown`",
                    """
using System;

class Program
{
    // static string GetSla(int priority) yahan likhein

    static void Main()
    {
        // Console.WriteLine(GetSla(3));
        // Console.WriteLine(GetSla(7));
    }
}
""",
                    """
using System;

class Program
{
    static string GetSla(int priority)
    {
        switch (priority)
        {
            case 1: return "24 Hours";
            case 2: return "8 Hours";
            case 3: return "1 Hour";
            default: return "Unknown";
        }
    }

    static void Main()
    {
        Console.WriteLine(GetSla(3));
        Console.WriteLine(GetSla(7));
    }
}
""",
                    "1 Hour\nUnknown",
                    "Method ke andar har `case` se seedha `return \"...\";` karein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 4
                Question("Classic `switch` ke `case` label mein kya use karna valid hai?",
                    "`case` label compile-time constant (`const` ya literal) hona chahiye.",
                    1,
                    ("Mutable local variable", false),
                    ("Method call ka return value", false),
                    ("User input `Console.ReadLine()`", false),
                    ("Literal ya `const` compile-time constant", true)),
                // Pos 1
                Question("`switch` ke andar `return` aur `break` mein kya difference hai?",
                    "`break` sirf `switch` block exit karta hai; `return` poore enclosing method se exit karta hai.",
                    2,
                    ("`break` sirf switch exit karta hai; `return` poora method exit karta hai", true),
                    ("Dono poora program band kar dete hain", false),
                    ("`return` sirf loops ke liye hai", false),
                    ("Koi difference nahi", false)),
                // Pos 2
                Question("`default:` block kab execute hota hai?",
                    "Position chahe kahin bhi ho, `default:` tabhi run hota hai jab koi bhi `case` match na ho.",
                    3,
                    ("Hamesha pehle run hota hai", false),
                    ("Sirf tab jab koi bhi `case` match na ho", true),
                    ("Har `case` ke baad run hota hai", false),
                    ("Sirf integer 0 ke liye", false))
            }
        },

        // ============================================================
        // 3. Grouping Multiple Cases (Fall-Through Labels)
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 3,
            Title = "Grouping Multiple Cases (Fall-Through Labels)",
            Slug = "csharp-switch-multiple-cases",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Multiple empty case labels stack karke shared logic likhna (weekdays/weekends, status groups, vowels).",
            LearningObjectivesJson = Json(new[]
            {
                "Multiple **empty** `case` labels stack karke DRY shared logic likhna.",
                "Samajhna ki C# empty fall-through allow karta hai lekin non-empty fall-through block karta hai.",
                "Weekend/weekday, HTTP 2xx/4xx groups, aur character sets cleanly group karna."
            }),
            WhatIsConcept = "Jab multiple values ka **exact same action** ho, aap empty `case` labels ko ek ke neeche ek stack kar sakte hain (intentional label grouping).",
            WhyWeNeedIt = "Saturday aur Sunday dono ke liye duplicate `Console.WriteLine(\"Weekend\");` likhne se code bloated hota hai — stacked case labels code ko compact aur DRY rakhte hain.",
            HinglishExplanation = "C# mein **empty** `case` labels stack karna bilkul valid hai:\n```csharp\ncase 6:\ncase 7:\n    Console.WriteLine(\"Weekend\");\n    break;\n```\nBas dhyan rakhein: **pehle case ke andar koi statement nahi honi chahiye** — warna C# compile error (CS0163) dega!",
            EnglishTechnicalDefinition = "C# permits stacking empty case labels so multiple constant values share a single statement block, while prohibiting implicit fall-through from any non-empty case section.",
            SyntaxCode = """
switch (day)
{
    case 1:
    case 2:
    case 3:
    case 4:
    case 5:
        Console.WriteLine("Workday");
        break;
    case 6:
    case 7:
        Console.WriteLine("Weekend");
        break;
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int dayNumber = 6;

        switch (dayNumber)
        {
            case 1:
            case 2:
            case 3:
            case 4:
            case 5:
                Console.WriteLine("Weekday - Office Open");
                break;
            case 6:
            case 7:
                Console.WriteLine("Weekend - Closed");
                break;
            default:
                Console.WriteLine("Invalid Day");
                break;
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("case 6:\ncase 7:", "Empty stacked labels — dono `Weekend - Closed` share karte hain."),
                Line("break;", "Shared block ke end mein sirf ek `break;`.")
            }),
            ExpectedOutput = "Weekend - Closed",
            HowItWorksInternally = "Compiler sab stacked labels ko ek hi IL branch target par map karta hai — zero duplicate code!",
            AspNetCoreUsage = "HTTP status families (`200/201/204` success vs `400/422` validation) aur order terminal states (`Delivered/Cancelled`) cleanly group karne ke liye.",
            AspNetCoreCodeExample = """
switch (statusCode)
{
    case 200:
    case 201:
    case 204:
        return "Success";
    default:
        return "Check Response";
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Pehle stacked case mein statement likhna", "case 1:\n    Log();\ncase 2:\n    Console.WriteLine(\"OK\");\n    break;", "case 1:\ncase 2:\n    Console.WriteLine(\"OK\");\n    break;", "Non-empty case se fall-through CS0163 compile error deta hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Shared behavior ke liye empty labels stack karein (modern C# switch expression mein `or` pattern bhi use kar sakte hain)."
            }),
            QuickNotesJson = Json(new[]
            {
                "Empty stacked `case` labels are allowed in C#.",
                "Never duplicate identical blocks across separate cases."
            }),
            Summary = "Stacked empty `case` labels shared outcomes ko DRY aur crystal clear banate hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        char grade = 'B';
        switch (grade)
        {
            case 'A':
            case 'B':
                Console.WriteLine("Excellent");
                break;
            default:
                Console.WriteLine("Keep Practicing");
                break;
        }
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("HTTP Status Category Grouping", "Authentication", "2xx success aur 4xx client errors group karna.", """
using System;

class Program
{
    static void Main()
    {
        int httpCode = 201;

        switch (httpCode)
        {
            case 200:
            case 201:
            case 204:
                Console.WriteLine("Category: Success");
                break;
            case 400:
            case 401:
            case 403:
            case 404:
                Console.WriteLine("Category: Client Error");
                break;
            default:
                Console.WriteLine("Category: Other");
                break;
        }
    }
}
""", "Category: Success", 1, true),
                Example("Season Grouping by Month", "E-commerce", "Months ko seasonal sale category mein map karna.", """
using System;

class Program
{
    static void Main()
    {
        int month = 12;

        switch (month)
        {
            case 12:
            case 1:
            case 2:
                Console.WriteLine("Winter Sale");
                break;
            case 3:
            case 4:
            case 5:
                Console.WriteLine("Summer Sale");
                break;
            default:
                Console.WriteLine("Regular Season");
                break;
        }
    }
}
""", "Winter Sale", 2),
                Example("Vowel Check with Stacked Chars", "Student Results", "Lowercase vowel characters ko stack karke single print.", """
using System;

class Program
{
    static void Main()
    {
        char ch = 'e';

        switch (char.ToLowerInvariant(ch))
        {
            case 'a':
            case 'e':
            case 'i':
            case 'o':
            case 'u':
                Console.WriteLine("Vowel");
                break;
            default:
                Console.WriteLine("Consonant");
                break;
        }
    }
}
""", "Vowel", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Classify Order State Group",
                    "`status = \"Delivered\"` diya hai. Grouped `case` labels use karein:\n- `Pending` / `Processing` → `Active Order`\n- `Delivered` / `Cancelled` → `Closed Order`\n- `default` → `Unknown`",
                    """
using System;

class Program
{
    static void Main()
    {
        string status = "Delivered";

        // Grouped cases se print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        string status = "Delivered";

        switch (status)
        {
            case "Pending":
            case "Processing":
                Console.WriteLine("Active Order");
                break;
            case "Delivered":
            case "Cancelled":
                Console.WriteLine("Closed Order");
                break;
            default:
                Console.WriteLine("Unknown");
                break;
        }
    }
}
""",
                    "Closed Order",
                    "`case \"Delivered\":` aur `case \"Cancelled\":` ko stack karke ek shared block dein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 3
                Question("C# mein kis type ka fall-through allowed hai?",
                    "Sirf **empty** `case` labels stack karke same block share kar sakti hain.",
                    1,
                    ("Har case automatically next mein girta hai", false),
                    ("Koi bhi fall-through allowed nahi hai", false),
                    ("Sirf empty `case` labels stack ki ja sakti hain", true),
                    ("Sirf `default` fall-through kar sakta hai", false)),
                // Pos 4
                QuestionWithCode("Is code ka exact output kya hoga?",
                    "int x = 1;\nswitch (x) { case 1: case 2: Console.WriteLine(\"Pair\"); break; }",
                    "Empty `case 1:` directly `case 2:` ke shared block mein jata hai → `Pair`.",
                    2,
                    ("Nothing", false),
                    ("Compilation error", false),
                    ("1", false),
                    ("Pair", true)),
                // Pos 1
                Question("Multiple values ko same block mein group karne ka sabse bada fayda kya hai?",
                    "Duplicate logic hatane (DRY principle) se code concise aur maintain karna aasan hota hai.",
                    3,
                    ("Code duplication kam hota hai (DRY) aur maintenance easy hoti hai", true),
                    ("Variables automatic global ban jaate hain", false),
                    ("`default` likhna mana ho jata hai", false),
                    ("Integer overflow rukta hai", false))
            }
        },

        // ============================================================
        // 4. Switch with Strings and Characters
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 4,
            Title = "Switch with Strings and Characters",
            Slug = "csharp-switch-strings-chars",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 20,
            ShortSummary = "Case-sensitive string switch trap, Trim().ToUpperInvariant() normalization, null safety aur char grades.",
            LearningObjectivesJson = Json(new[]
            {
                "`string` aur `char` expressions ke saath `switch` reliably use karna.",
                "Case-sensitivity trap (`\"admin\"` vs `\"Admin\"`) ko `Trim().ToUpperInvariant()` se solve karna.",
                "`null` string input ko `case null:` ya `?.Trim()` se safely guard karna."
            }),
            WhatIsConcept = "C# `switch` numeric types ke alawa **`string`** (exact ordinal case-sensitive match) aur **`char`** (`'A'`, `'B'`, single quotes) ko bhi natively support karta hai.",
            WhyWeNeedIt = "User commands, promo codes, currency codes (`\"INR\"`, `\"USD\"`), aur student grades (`'A'`, `'B'`, `'C'`) string/char form mein hi aate hain.",
            HinglishExplanation = "**String Switch Golden Rule:** C# `switch` **case-sensitive** hai (`\"upi\"` ≠ `\"UPI\"`).\n\nSafe normalization pattern:\n```csharp\nswitch (paymentInput?.Trim().ToUpperInvariant())\n{\n    case \"UPI\": ...\n    case \"CARD\": ...\n    case null:\n    case \"\":\n        Console.WriteLine(\"Missing Payment Method\");\n        break;\n}\n```\n**Note:** `char` ke liye **single quotes** (`'A'`) aur `string` ke liye **double quotes** (`\"A\"`) lagayein!",
            EnglishTechnicalDefinition = "String switch statements perform exact ordinal, case-sensitive equality checks. Normalizing inputs with ?.Trim().ToUpperInvariant() avoids case mismatches and null errors; char switches match UTF-16 code units.",
            SyntaxCode = """
switch (role?.Trim().ToUpperInvariant())
{
    case "ADMIN": ...
    case "USER": ...
    case null:
    case "": ...
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        string? rawCode = "  upi ";

        // Normalize before switching to avoid whitespace and casing bugs
        switch (rawCode?.Trim().ToUpperInvariant())
        {
            case "UPI":
                Console.WriteLine("Instant UPI Selected");
                break;
            case "CARD":
                Console.WriteLine("Card Selected");
                break;
            case null:
            case "":
                Console.WriteLine("Empty Method");
                break;
            default:
                Console.WriteLine("Unsupported Method");
                break;
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("rawCode?.Trim().ToUpperInvariant()", "Null-safe trim + culture-safe uppercase → `\"UPI\"`."),
                Line("case null:\ncase \"\":", "Null aur empty string dono gracefully handle hote hain.")
            }),
            ExpectedOutput = "Instant UPI Selected",
            HowItWorksInternally = "Modern C# compiler small string switches ko direct ordinal comparisons aur larger switches ko optimized hash-based dispatch mein compile karta hai.",
            AspNetCoreUsage = "CLI command handlers, webhook event routers (`\"payment.succeeded\"`, `\"payment.failed\"`), aur currency formatters normalized string switches use karte hain.",
            AspNetCoreCodeExample = """
switch (evt.Type?.Trim().ToLowerInvariant())
{
    case "payment.succeeded": await MarkPaidAsync(evt.OrderId); break;
    case "payment.failed": await MarkFailedAsync(evt.OrderId); break;
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Case mismatch ignore karna", "string mode = \"upi\";\nswitch (mode) { case \"UPI\": ... }", "switch (mode?.Trim().ToUpperInvariant()) { case \"UPI\": ... }", "Bina normalize kiye `\"upi\"` default branch mein chala jayega.")
            }),
            BestPracticesJson = Json(new[]
            {
                "User-entered strings switch karne se pehle `?.Trim().ToUpperInvariant()` (ya `ToLowerInvariant()`) karein.",
                "Explicitly `case null:` handle karein agar input nullable ho."
            }),
            QuickNotesJson = Json(new[]
            {
                "String `switch` is case-sensitive by default.",
                "`char` uses `'A'`; `string` uses `\"A\"`."
            }),
            Summary = "Normalized `string` aur `char` switches user commands, codes aur grades ko crash-free aur case-safe route karti hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        char grade = 'a';
        switch (char.ToUpperInvariant(grade))
        {
            case 'A': Console.WriteLine("Top Performer"); break;
            default: Console.WriteLine("Good Effort"); break;
        }
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Currency Symbol Router", "Banking", "Normalized ISO currency codes (`INR`, `USD`, `EUR`) route karna.", """
using System;

class Program
{
    static void Main()
    {
        string currency = " inr ";

        switch (currency.Trim().ToUpperInvariant())
        {
            case "INR":
                Console.WriteLine("Indian Rupee (INR)");
                break;
            case "USD":
                Console.WriteLine("US Dollar (USD)");
                break;
            case "EUR":
                Console.WriteLine("Euro (EUR)");
                break;
            default:
                Console.WriteLine("Unsupported Currency");
                break;
        }
    }
}
""", "Indian Rupee (INR)", 1, true),
                Example("Student Char Grade Remarks", "Student Results", "Single character grade ko remarks mein map karna.", """
using System;

class Program
{
    static void Main()
    {
        char grade = 'b';

        switch (char.ToUpperInvariant(grade))
        {
            case 'A':
                Console.WriteLine("Outstanding");
                break;
            case 'B':
                Console.WriteLine("Very Good");
                break;
            case 'C':
                Console.WriteLine("Satisfactory");
                break;
            default:
                Console.WriteLine("Needs Improvement");
                break;
        }
    }
}
""", "Very Good", 2),
                Example("Null String Safety in Switch", "Authentication", "`null` input ko `case null:` se safely handle karna.", """
using System;

class Program
{
    static void Main()
    {
        string? role = null;

        switch (role?.Trim().ToUpperInvariant())
        {
            case "ADMIN":
                Console.WriteLine("Admin");
                break;
            case null:
            case "":
                Console.WriteLine("Guest (No Role)");
                break;
            default:
                Console.WriteLine("Standard User");
                break;
        }
    }
}
""", "Guest (No Role)", 3, true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Case-Safe Role Router",
                    "`string? role = \"  manager \";` diya hai. Normalize (`?.Trim().ToUpperInvariant()`) karke `switch` se print karein: `ADMIN` → `Full Access`, `MANAGER` → `Team Access`, `null`/`\"\"` → `No Role`, `default` → `Basic Access`.",
                    """
using System;

class Program
{
    static void Main()
    {
        string? role = "  manager ";

        // Normalized switch likhein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        string? role = "  manager ";

        switch (role?.Trim().ToUpperInvariant())
        {
            case "ADMIN":
                Console.WriteLine("Full Access");
                break;
            case "MANAGER":
                Console.WriteLine("Team Access");
                break;
            case null:
            case "":
                Console.WriteLine("No Role");
                break;
            default:
                Console.WriteLine("Basic Access");
                break;
        }
    }
}
""",
                    "Team Access",
                    "`role?.Trim().ToUpperInvariant()` par `switch` karein aur `case \"MANAGER\":` match karein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 2
                QuestionWithCode("Is string switch ka output kya hoga?",
                    "string cmd = \"start\";\nswitch (cmd) { case \"START\": Console.WriteLine(\"Go\"); break; default: Console.WriteLine(\"Other\"); break; }",
                    "String switch case-sensitive hai — `\"start\"` ≠ `\"START\"`, isliye `Other` print hota hai.",
                    1,
                    ("Go", false),
                    ("Other", true),
                    ("Nothing", false),
                    ("Compilation error", false)),
                // Pos 3
                Question("User input string ko switch karne se pehle kaunsa normalization pattern sabse safe hai?",
                    "`?.Trim().ToUpperInvariant()` null, whitespace aur locale/case mismatches teeno handle karta hai.",
                    2,
                    ("input.ToString()", false),
                    ("input.Length", false),
                    ("input?.Trim().ToUpperInvariant()", true),
                    ("input + \"\"", false)),
                // Pos 4
                Question("`char` switch mein `'A'` aur `\"A\"` ke baare mein kya sahi hai?",
                    "`char` literals hamesha single quotes (`'A'`) mein hote hain; double quotes `string` banate hain.",
                    3,
                    ("Dono `char` hain", false),
                    ("Dono `string` hain", false),
                    ("`\"A\"` valid `char` case hai", false),
                    ("`'A'` `char` literal hai aur `\"A\"` `string` literal hai", true))
            }
        },

        // ============================================================
        // 5. Switch with Enums
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 5,
            Title = "Switch with Enums",
            Slug = "csharp-switch-enums",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 20,
            ShortSummary = "Magic strings hata kar strongly-typed enums ke saath safe, refactor-friendly switch statements.",
            LearningObjectivesJson = Json(new[]
            {
                "Magic strings (`\"Pending\"`, `\"Shipped\"`) ko strongly-typed `enum` se replace karna.",
                "`enum` values ke saath `switch` likhkar typo bugs compile-time par pakadna.",
                "Invalid cast enum values ke liye defensive `default` branch rakhna."
            }),
            WhatIsConcept = "An **`enum`** defines a fixed set of named constants (e.g., `OrderStatus.Pending`, `OrderStatus.Shipped`, `OrderStatus.Delivered`). Pairing enums with `switch` eliminates typo bugs!",
            WhyWeNeedIt = "Agar aap `\"Deliverd\"` typo string likh dein to compiler kuch nahi bolega — silent bug! `OrderStatus.Deliverd` immediately **compile error** dekar bug rok leta hai.",
            HinglishExplanation = "Production .NET code mein `switch` ka **best friend** `enum` hai!\n```csharp\nenum OrderStatus { Pending, Paid, Shipped, Delivered, Cancelled }\n```\n- No typos (`OrderStatus.Paid`, magic string nahi!).\n- IntelliSense sab cases suggest karta hai.\n- **Defensive tip:** C# mein `(OrderStatus)99` cast valid hota hai — isliye `default:` mein unexpected value zaroor handle karein!",
            EnglishTechnicalDefinition = "Switching over enums enforces compile-time type safety and eliminates magic-string typos. A default branch remains necessary because underlying integer casts can produce undefined enum values at runtime.",
            SyntaxCode = """
enum OrderStatus { Pending, Paid, Shipped, Delivered }

switch (status)
{
    case OrderStatus.Pending: ... break;
    case OrderStatus.Paid: ... break;
    default: ... break;
}
""",
            BasicExampleCode = """
using System;

class Program
{
    enum OrderStatus { Pending, Paid, Shipped, Delivered, Cancelled }

    static void Main()
    {
        OrderStatus status = OrderStatus.Shipped;

        switch (status)
        {
            case OrderStatus.Pending:
                Console.WriteLine("Awaiting Payment");
                break;
            case OrderStatus.Paid:
                Console.WriteLine("Preparing Shipment");
                break;
            case OrderStatus.Shipped:
                Console.WriteLine("In Transit");
                break;
            case OrderStatus.Delivered:
                Console.WriteLine("Order Completed");
                break;
            case OrderStatus.Cancelled:
                Console.WriteLine("Order Cancelled");
                break;
            default:
                Console.WriteLine("Unknown Order Status");
                break;
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("enum OrderStatus { ... }", "Finite strongly-typed states define karta hai."),
                Line("case OrderStatus.Shipped:", "Compile-time verified case — typo impossible!"),
                Line("default:", "Undefined numeric casts (e.g. `(OrderStatus)99`) ko safely catch karta hai.")
            }),
            ExpectedOutput = "In Transit",
            HowItWorksInternally = "Enums compile down to their underlying integer type (default `int`), so enum switches enjoy fast IL jump-table dispatch with full type safety.",
            AspNetCoreUsage = "Our own `CSharpLearningAcademy` uses `DifficultyLevel`, `ExecutionStatus`, and `ProgressStatus` enums across APIs, DTOs, and services!",
            AspNetCoreCodeExample = """
switch (result.Status)
{
    case ExecutionStatus.Timeout: hint = "Infinite loop check karein!"; break;
    case ExecutionStatus.CompilationError: hint = "Syntax error fix karein."; break;
    default: hint = null; break;
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Undefined cast value ko ignore karna", "OrderStatus s = (OrderStatus)99;\n// No default branch -> silent skip!", "default:\n    Console.WriteLine(\"Unknown Order Status\");\n    break;", "DB corruption ya bad API input invalid enum integer la sakta hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Fixed domain states (`OrderStatus`, `UserRole`) ke liye magic strings ki jagah `enum` use karein.",
                "Hamesha `default:` branch mein safe fallback ya explicit exception rakhein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Enums kill magic-string typos at compile time.",
                "Still keep `default:` for unexpected integer casts."
            }),
            Summary = "Enums aur `switch` ka combination enterprise C# mein type-safe, self-documenting state handling ka gold standard hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    enum Role { Guest, User, Admin }

    static void Main()
    {
        Role r = Role.Admin;
        switch (r)
        {
            case Role.Admin: Console.WriteLine("Full Access"); break;
            default: Console.WriteLine("Limited Access"); break;
        }
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Employee Leave Status Workflow", "Employee Management", "Strongly-typed `LeaveStatus` enum se approval text.", """
using System;

class Program
{
    enum LeaveStatus { Pending, Approved, Rejected }

    static void Main()
    {
        LeaveStatus status = LeaveStatus.Approved;

        switch (status)
        {
            case LeaveStatus.Pending:
                Console.WriteLine("Waiting for Manager");
                break;
            case LeaveStatus.Approved:
                Console.WriteLine("Leave Granted");
                break;
            case LeaveStatus.Rejected:
                Console.WriteLine("Leave Declined");
                break;
            default:
                Console.WriteLine("Invalid Status");
                break;
        }
    }
}
""", "Leave Granted", 1, true),
                Example("Defensive Default on Casted Enum", "Banking", "`(TxState)99` undefined enum value ko `default:` se catch karna.", """
using System;

class Program
{
    enum TxState { Initiated, Completed, Failed }

    static void Main()
    {
        TxState state = (TxState)99;

        switch (state)
        {
            case TxState.Initiated:
                Console.WriteLine("Processing");
                break;
            case TxState.Completed:
                Console.WriteLine("Done");
                break;
            case TxState.Failed:
                Console.WriteLine("Failed");
                break;
            default:
                Console.WriteLine("Unknown State Detected");
                break;
        }
    }
}
""", "Unknown State Detected", 2, true),
                Example("Support Ticket Channel Enum", "E-commerce", "Channel enum ko SLA response message mein map karna.", """
using System;

class Program
{
    enum SupportChannel { Email, Chat, Phone }

    static void Main()
    {
        SupportChannel ch = SupportChannel.Phone;

        switch (ch)
        {
            case SupportChannel.Email:
                Console.WriteLine("Reply in 24h");
                break;
            case SupportChannel.Chat:
                Console.WriteLine("Reply in 5m");
                break;
            case SupportChannel.Phone:
                Console.WriteLine("Immediate Callback");
                break;
            default:
                Console.WriteLine("Unknown Channel");
                break;
        }
    }
}
""", "Immediate Callback", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Enum Payment Status Switch",
                    "`enum PaymentState { Pending, Paid, Refunded }` define karein, `state = PaymentState.Refunded;` set karein, aur `switch` se exact output print karein: `Amount Returned` (Pending=`Awaiting`, Paid=`Confirmed`, default=`Invalid`).",
                    """
using System;

class Program
{
    enum PaymentState { Pending, Paid, Refunded }

    static void Main()
    {
        PaymentState state = PaymentState.Refunded;
        // switch likhkar exact message print karein
    }
}
""",
                    """
using System;

class Program
{
    enum PaymentState { Pending, Paid, Refunded }

    static void Main()
    {
        PaymentState state = PaymentState.Refunded;

        switch (state)
        {
            case PaymentState.Pending:
                Console.WriteLine("Awaiting");
                break;
            case PaymentState.Paid:
                Console.WriteLine("Confirmed");
                break;
            case PaymentState.Refunded:
                Console.WriteLine("Amount Returned");
                break;
            default:
                Console.WriteLine("Invalid");
                break;
        }
    }
}
""",
                    "Amount Returned",
                    "`case PaymentState.Refunded:` mein `Amount Returned` print karein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 1
                Question("Magic strings (`\"Shipped\"`) ke muqable `enum` ke saath `switch` ka sabse bada fayda kya hai?",
                    "Typos compile-time par hi pakde jaate hain aur IntelliSense sab valid cases dikhata hai.",
                    1,
                    ("Compile-time typo safety aur clear finite state definitions", true),
                    ("Code bina compile kiye run hota hai", false),
                    ("`default:` kabhi likhna nahi padta", false),
                    ("Strings ki memory double ho jati hai", false)),
                // Pos 2
                Question("`enum` switch mein phir bhi `default:` rakhna kyun acchi practice hai?",
                    "Because `(MyEnum)99` jaisi integer casts runtime par undefined values la sakti hain.",
                    2,
                    ("Sirf syntax requirement ke liye", false),
                    ("Kyunki integer cast ya bad DB data undefined enum value produce kar sakta hai", true),
                    ("Enum hamesha null hota hai", false),
                    ("`break` remove karne ke liye", false)),
                // Pos 3
                Question("Internally C# `enum` default kis numeric type par based hota hai?",
                    "Default underlying type of C# enums `int` (`System.Int32`) hota hai.",
                    3,
                    ("string", false),
                    ("bool", false),
                    ("int", true),
                    ("decimal", false))
            }
        }
    };
}
