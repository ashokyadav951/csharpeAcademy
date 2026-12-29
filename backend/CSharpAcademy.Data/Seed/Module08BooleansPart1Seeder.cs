using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

/// <summary>
/// Module 08: C# Booleans — Part 1 (Lessons 1–5).
/// Goes deeper than M03 Lesson 5 (basic bool type): covers System.Boolean internals,
/// bool.TryParse, nullable bool?, naming conventions, De Morgan's Laws, storing comparison
/// results, and observable short-circuit evaluation of &amp;&amp;.
/// Every lesson has 3 runnable examples, 1 graded exercise, and 3 balanced quiz questions.
/// </summary>
public static class Module08BooleansPart1Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // 1. Introduction to Boolean Data Type
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 1,
            Title = "Introduction to Boolean Data Type",
            Slug = "csharp-booleans-introduction",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "System.Boolean internals, TrueString/FalseString, safe bool.TryParse aur C# strict truth rules.",
            LearningObjectivesJson = Json(new[]
            {
                "Samajhna ki `bool` (`System.Boolean`) memory aur logical truth kaise represent karta hai.",
                "`bool.TrueString`, `bool.FalseString`, aur safe `bool.TryParse()` ko real config/input parsing mein use karna.",
                "Jaanna ki C# mein `0`/`1` ya strings implicitly `bool` kyun nahi ban sakte."
            }),
            WhatIsConcept = "C# mein **`bool`** (`System.Boolean` struct ka alias) sirf do exact logical values represent karta hai: **`true`** aur **`false`**. Yeh har condition, permission flag, feature toggle, aur validation rule ki foundation hai.",
            WhyWeNeedIt = "Module 03 mein aapne `bool` declare karna seekha tha. Production apps mein aapko text inputs (`\"true\"`, `\"FALSE\"`, `\"yes\"`) safely parse karna, feature flags evaluate karna, aur strong type-safety bugs rokna aana chahiye.",
            HinglishExplanation = "Real systems mein Booleans **ON/OFF switches** ki tarah kaam karte hain:\n- `isEmailVerified = true` → email confirmed\n- `isAccountLocked = false` → account accessible\n\n**M08 Depth — Important `System.Boolean` features:**\n- `bool` actually **`System.Boolean`** struct (1 byte logical value) hai.\n- `bool.TrueString` → `\"True\"`, `bool.FalseString` → `\"False\"`.\n- **Safe parsing:** `bool.TryParse(\"true\", out bool flag)` case-insensitive hai (`\"TRUE\"`, `\" false \"` works!), lekin `\"yes\"` ya `\"1\"` ke liye **`false`** return karta hai without crashing!\n- C# strict hai: `int` (`0`/`1`) ya `string` kabhi implicitly `bool` nahi bante — isse C/C++ jaise accidental bugs (`if (x = 1)`) compile-time par hi ruk jaate hain.",
            EnglishTechnicalDefinition = "System.Boolean (aliased as bool) is a 1-byte value type representing logical truth values (true or false). C# enforces strict boolean typing with no implicit conversions from numeric or string types.",
            SyntaxCode = """
bool isReady = true;
bool parsed = bool.TryParse("TRUE", out bool featureEnabled);
string label = bool.TrueString; // "True"
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        // Parse feature flag safely from text configuration
        string rawFlag = "TRUE";
        bool ok = bool.TryParse(rawFlag, out bool isFeatureEnabled);

        Console.WriteLine($"Parsed OK: {ok}");
        Console.WriteLine($"Feature Enabled: {isFeatureEnabled}");
        Console.WriteLine($"TrueString: {bool.TrueString}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("string rawFlag = \"TRUE\";", "Config ya query string se aayi raw text value."),
                Line("bool.TryParse(rawFlag, out bool isFeatureEnabled)", "Case-insensitive safe parse — bina exception ke `True` milta hai."),
                Line("bool.TrueString", "`System.Boolean` ka built-in constant `\"True\"`.")
            }),
            ExpectedOutput = "Parsed OK: True\nFeature Enabled: True\nTrueString: True",
            HowItWorksInternally = "CLR `bool` ko 1 byte (`sizeof(bool) == 1`) mein store karta hai: `0` means `false`, non-zero means `true` (normalized to `1`). `bool.TryParse` whitespace trim karke ordinal case-insensitive match karta hai.",
            AspNetCoreUsage = "ASP.NET Core query strings (`?includeInactive=true`) aur `appsettings.json` feature flags (`IConfiguration.GetValue<bool>(\"Features:Beta\")`) internally Boolean parsing use karti hain.",
            AspNetCoreCodeExample = """
bool includeInactive = bool.TryParse(Request.Query["includeInactive"], out bool flag) && flag;
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("bool.TryParse se \"yes\" ya \"1\" expect karna", "bool ok = bool.TryParse(\"1\", out bool enabled); // ok is False!", "bool enabled = input == \"1\" || (bool.TryParse(input, out bool b) && b);", "`bool.TryParse` sirf `\"true\"` aur `\"false\"` (case-insensitive) ko valid maanta hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Untrusted query/form strings ke liye `bool.Parse` ki jagah `bool.TryParse` use karein.",
                "Boolean logic ko `0`/`1` integers se replace na karein — clear `bool` type use karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`bool` = `System.Boolean` (`sizeof(bool) == 1`).",
                "`bool.TryParse` accepts `\"true\"`/`\"false\"` (case-insensitive), rejects `\"1\"`/`\"yes\"`."
            }),
            Summary = "Booleans strictly `true`/`false` store karte hain aur `bool.TryParse` config/user flags ko exception-free parse karta hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(bool.TryParse("false", out bool val) + " -> " + val);
        Console.WriteLine(bool.TryParse("yes", out bool val2) + " -> " + val2);
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Safe Config Feature Flag", "Authentication", "`bool.TryParse` se valid aur invalid text flags handle karna.", """
using System;

class Program
{
    static void Main()
    {
        // Valid uppercase flag
        bool ok1 = bool.TryParse("TRUE", out bool flag1);
        // Invalid text flag ("yes" is NOT accepted by bool.TryParse)
        bool ok2 = bool.TryParse("yes", out bool flag2);

        Console.WriteLine($"TRUE -> ok={ok1}, val={flag1}");
        Console.WriteLine($"yes -> ok={ok2}, val={flag2}");
    }
}
""", "TRUE -> ok=True, val=True\nyes -> ok=False, val=False", 1, true),
                Example("Employee Active Status Parse", "Employee Management", "Query string value `\" false \"` ko leading/trailing spaces ke saath safely parse karna.", """
using System;

class Program
{
    static void Main()
    {
        string rawQuery = "  false  ";
        bool parsed = bool.TryParse(rawQuery, out bool isActive);

        Console.WriteLine($"Parsed: {parsed}");
        Console.WriteLine($"IsActive: {isActive}");
    }
}
""", "Parsed: True\nIsActive: False", 2),
                Example("Size & Built-in Constants", "Banking", "`sizeof(bool)` aur `bool.FalseString` inspect karna.", """
using System;

class Program
{
    static void Main()
    {
        bool isBlocked = false;
        Console.WriteLine($"Size (bytes): {sizeof(bool)}");
        Console.WriteLine($"Equals FalseString: {isBlocked.ToString() == bool.FalseString}");
    }
}
""", "Size (bytes): 1\nEquals FalseString: True", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Safe Feature Flag Parser",
                    "`raw1 = \"False\"` aur `raw2 = \"1\"` ko `bool.TryParse` se parse karke exact 2 lines print karein:\n`raw1: ok=True, val=False`\n`raw2: ok=False, val=False`",
                    """
using System;

class Program
{
    static void Main()
    {
        string raw1 = "False";
        string raw2 = "1";

        // bool.TryParse use karke exact 2 lines print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        string raw1 = "False";
        string raw2 = "1";

        bool ok1 = bool.TryParse(raw1, out bool val1);
        bool ok2 = bool.TryParse(raw2, out bool val2);

        Console.WriteLine($"raw1: ok={ok1}, val={val1}");
        Console.WriteLine($"raw2: ok={ok2}, val={val2}");
    }
}
""",
                    "raw1: ok=True, val=False\nraw2: ok=False, val=False",
                    "`bool.TryParse(raw1, out bool val1)` aur `bool.TryParse(raw2, out bool val2)` use karein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 1
                Question("`bool.TryParse(\"1\", out bool result)` kya return karta hai?",
                    "`bool.TryParse` sirf `\"true\"` aur `\"false\"` (case-insensitive) accept karta hai — `\"1\"` ke liye `false` return hota hai.",
                    1,
                    ("false (aur result = false)", true),
                    ("true (aur result = true)", false),
                    ("FormatException throw karta hai", false),
                    ("true (aur result = false)", false)),
                // Pos 2
                Question("C# mein `bool` kis .NET type ka alias hai?",
                    "`bool` `System.Boolean` 1-byte value-type struct ka alias hai.",
                    2,
                    ("System.Bit", false),
                    ("System.Boolean", true),
                    ("System.Logical", false),
                    ("System.Int16", false)),
                // Pos 3
                Question("`sizeof(bool)` C# mein kitne bytes hota hai?",
                    "`System.Boolean` memory mein 1 byte occupy karta hai.",
                    3,
                    ("4 bytes", false),
                    ("8 bytes", false),
                    ("1 byte", true),
                    ("2 bytes", false))
            }
        },

        // ============================================================
        // 2. Boolean Variables – True and False
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 2,
            Title = "Boolean Variables – True and False",
            Slug = "csharp-boolean-variables",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Positive naming conventions (is/has/can), toggling, default(bool), aur 3-state nullable bool?.",
            LearningObjectivesJson = Json(new[]
            {
                "Boolean variables ko clear `is*`, `has*`, `can*`, `should*` prefixes ke saath name karna.",
                "Toggling (`flag = !flag`) aur `default(bool)` (`false`) behavior samajhna.",
                "Nullable `bool?` se 3-state data (`true`, `false`, `null` = unanswered) model karna."
            }),
            WhatIsConcept = "Boolean variables application states ko clearly represent karti hain. Normal `bool` 2 states rakhta hai (`true`/`false`), jabki nullable **`bool?`** 3 states rakhta hai (`true`, `false`, `null` = *unknown/not answered*).",
            WhyWeNeedIt = "Negative confusing names (`isNotDisabled`) double-negative bugs banate hain. Optional consent checkboxes (GDPR / survey / API partial update) mein `false` (*explicitly declined*) aur `null` (*not asked yet*) ka difference critical hota hai!",
            HinglishExplanation = "**Best naming habit:**\n- ✅ `isActive`, `hasVerifiedEmail`, `canWithdraw`, `shouldSendEmail`\n- ❌ `flag`, `status`, `isNotInactive`\n\n**State Toggle:** `isDarkMode = !isDarkMode;` ek hi line mein flip!\n\n**3-State Nullable `bool?`:**\n```csharp\nbool? acceptedTerms = null; // User ne abhi choose nahi kiya\nConsole.WriteLine(acceptedTerms == true);  // False (safe!)\nConsole.WriteLine(acceptedTerms.HasValue); // False\n```\n`default(bool)` hamesha **`false`** hota hai — fail-closed (safe by default)!",
            EnglishTechnicalDefinition = "Boolean variables conventionally use affirmative predicate prefixes (is, has, can, should). Nullable bool? adds a third null state distinguishing omitted/unknown values from explicit false.",
            SyntaxCode = """
bool isActive = default;          // false
bool isDarkMode = false;
isDarkMode = !isDarkMode;         // true (toggled)
bool? emailOptIn = null;          // 3-state: true / false / null
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        bool isDarkMode = false;
        isDarkMode = !isDarkMode; // toggle ON

        bool? emailConsent = null; // not answered yet
        bool canSendMarketing = emailConsent == true;

        Console.WriteLine($"Dark Mode: {isDarkMode}");
        Console.WriteLine($"Consent Provided: {emailConsent.HasValue}");
        Console.WriteLine($"Can Send Email: {canSendMarketing}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("isDarkMode = !isDarkMode;", "`!` operator current boolean value invert karke save karta hai."),
                Line("bool? emailConsent = null;", "Nullable `bool?` explicitly 'no answer yet' represent karta hai."),
                Line("emailConsent == true", "Nullable comparison safe hai: `null == true` returns `False` bina exception ke.")
            }),
            ExpectedOutput = "Dark Mode: True\nConsent Provided: False\nCan Send Email: False",
            HowItWorksInternally = "Default value `false` ensures security flags (`isAdmin`, `isVerified`) fail closed. `bool?` compiles to `Nullable<bool>` struct containing `HasValue` and `Value` fields.",
            AspNetCoreUsage = "ASP.NET Core PATCH DTOs mein `bool? IsActive` allow karta hai distinguish karna ki client ne `IsActive: false` bheja ya field omit kar diya (`null` = don't update).",
            AspNetCoreCodeExample = """
if (dto.IsActive.HasValue)
{
    employee.IsActive = dto.IsActive.Value;
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Nullable bool?.Value bina HasValue check access karna", "bool? consent = null;\nConsole.WriteLine(consent.Value); // InvalidOperationException!", "Console.WriteLine(consent ?? false);", "Null par `.Value` throw karta hai; `== true` ya `?? false` use karein."),
                Mistake("Negative confusing boolean name", "bool isNotBlocked = false;\nif (!isNotBlocked) { }", "bool isBlocked = true;\nif (isBlocked) { }", "Positive names padhne aur review karne mein double-negation bugs hatate hain.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Hamesha positive prefixes (`is*`, `has*`, `can*`) use karein.",
                "Security/access booleans ko default `false` (fail-closed) initialize karein.",
                "Nullable `bool?` ke liye `== true` ya `?? false` use karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`default(bool)` is `false` (fail-closed).",
                "`bool?` represents `true`, `false`, or `null` (unknown)."
            }),
            Summary = "Clean positive naming, safe toggling, aur `bool?` 3-state handling state bugs aur accidental null crashes eliminate karte hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        bool isMuted = false;
        isMuted = !isMuted;
        Console.WriteLine($"Muted: {isMuted}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Account Permission Flags", "Authentication", "Positive naming conventions aur `default(bool)` fail-closed initialization.", """
using System;

class Program
{
    static void Main()
    {
        bool isAdmin = default;       // false (safe default)
        bool hasVerifiedEmail = true;
        bool canDelete = isAdmin && hasVerifiedEmail;

        Console.WriteLine($"IsAdmin: {isAdmin}");
        Console.WriteLine($"CanDelete: {canDelete}");
    }
}
""", "IsAdmin: False\nCanDelete: False", 1, true),
                Example("Theme Toggle Simulation", "Employee Management", "User preference flag ko do baar toggle karke behavior dekhna.", """
using System;

class Program
{
    static void Main()
    {
        bool isSidebarOpen = true;
        isSidebarOpen = !isSidebarOpen;
        Console.WriteLine($"After 1st toggle: {isSidebarOpen}");
        isSidebarOpen = !isSidebarOpen;
        Console.WriteLine($"After 2nd toggle: {isSidebarOpen}");
    }
}
""", "After 1st toggle: False\nAfter 2nd toggle: True", 2),
                Example("3-State Marketing Consent (bool?)", "E-commerce", "Nullable `bool?` mein `null` vs `false` vs `true` safely differentiate karna.", """
using System;

class Program
{
    static void Main()
    {
        bool? newsletterOptIn = null;
        string state = newsletterOptIn switch
        {
            true => "Subscribed",
            false => "Unsubscribed",
            null => "Not Asked"
        };

        Console.WriteLine($"Status: {state}");
        Console.WriteLine($"Send Now: {newsletterOptIn == true}");
    }
}
""", "Status: Not Asked\nSend Now: False", 3, true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Toggle & Nullable Consent Guard",
                    "`isNotificationsOn = false` ko ek baar toggle karein (`!`). Saath hi `bool? marketingConsent = null;` ko `?? false` se safe default dein.\nExpected output:\n`Notifications: True`\n`Marketing: False`",
                    """
using System;

class Program
{
    static void Main()
    {
        bool isNotificationsOn = false;
        bool? marketingConsent = null;

        // Toggle aur null-coalesce karke exact 2 lines print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        bool isNotificationsOn = false;
        bool? marketingConsent = null;

        isNotificationsOn = !isNotificationsOn;
        bool canSendMarketing = marketingConsent ?? false;

        Console.WriteLine($"Notifications: {isNotificationsOn}");
        Console.WriteLine($"Marketing: {canSendMarketing}");
    }
}
""",
                    "Notifications: True\nMarketing: False",
                    "`isNotificationsOn = !isNotificationsOn;` aur `marketingConsent ?? false` use karein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 4
                Question("`bool? flag = null;` par `flag.Value` directly call karne se kya hoga?",
                    "`Nullable<T>.Value` jab `HasValue` `false` ho to `InvalidOperationException` throw karta hai.",
                    1,
                    ("false return hoga", false),
                    ("true return hoga", false),
                    ("Null return hoga", false),
                    ("InvalidOperationException throw hoga", true)),
                // Pos 1
                Question("C# mein `default(bool)` ki value kya hoti hai?",
                    "Default value `false` hoti hai (safe fail-closed default).",
                    2,
                    ("false", true),
                    ("true", false),
                    ("null", false),
                    ("0", false)),
                // Pos 2
                Question("Inmein se kaunsa Boolean variable name best practice follow karta hai?",
                    "Positive predicate prefix `hasVerifiedEmail` readable aur double-negative-free hai.",
                    3,
                    ("flag1", false),
                    ("hasVerifiedEmail", true),
                    ("isNotUnverified", false),
                    ("emailStatusBool", false))
            }
        },

        // ============================================================
        // 3. Boolean Expressions
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 3,
            Title = "Boolean Expressions",
            Slug = "csharp-boolean-expressions",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 20,
            ShortSummary = "Named Boolean expressions, redundant == true/false hatana, aur De Morgan's Laws simplification.",
            LearningObjectivesJson = Json(new[]
            {
                "Complex conditions ko self-documenting named `bool` expressions mein extract karna.",
                "Redundant `if (flag == true)` aur `if (flag == false)` anti-patterns clean karna.",
                "**De Morgan's Laws** (`!(a && b) == !a || !b`) se negated conditions simplify karna."
            }),
            WhatIsConcept = "A **Boolean expression** is any valid C# expression — comparison, method call, or logical combination — that evaluates to a single `true` or `false` value.",
            WhyWeNeedIt = "Inline 5-condition `if` statements ko padhna aur maintain karna mushkil hota hai. Unhein named Boolean expressions mein store karne se code plain English ki tarah padhta hai.",
            HinglishExplanation = "**Clean Boolean Expression Habits:**\n1. **Direct boolean check:**\n   - ❌ `if (isActive == true)` → ✅ `if (isActive)`\n   - ❌ `if (isLocked == false)` → ✅ `if (!isLocked)`\n2. **Named expressions:**\n   ```csharp\n   bool meetsAge = age >= 21;\n   bool meetsIncome = salary >= 30000m;\n   bool isEligible = meetsAge && meetsIncome;\n   ```\n3. **De Morgan's Laws** (negation simplify karne ke golden rules!):\n   - `!(a && b)` **==** `!a || !b`\n   - `!(a || b)` **==** `!a && !b`",
            EnglishTechnicalDefinition = "A boolean expression evaluates to System.Boolean. Factoring sub-predicates into named variables and applying De Morgan's Laws improves readability and eliminates double-negation defects.",
            SyntaxCode = """
bool isAdult = age >= 18;
bool hasAccess = isActive && !isSuspended;
bool denied = !(isActive && isVerified); // equivalent to (!isActive || !isVerified)
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int age = 24;
        decimal salary = 35000m;
        bool hasDefaults = false;

        // Self-documenting named boolean expressions
        bool meetsAge = age >= 21;
        bool meetsSalary = salary >= 30000m;
        bool isEligibleForLoan = meetsAge && meetsSalary && !hasDefaults;

        Console.WriteLine($"Loan Eligible: {isEligibleForLoan}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("bool meetsAge = age >= 21;", "Comparison result ko meaningful variable mein store kiya."),
                Line("bool meetsSalary = salary >= 30000m;", "Second business rule clearly isolated."),
                Line("meetsAge && meetsSalary && !hasDefaults", "Plain English sentence ki tarah readable final expression.")
            }),
            ExpectedOutput = "Loan Eligible: True",
            HowItWorksInternally = "Named local boolean variables typically compile away into CPU registers via JIT optimization — readability zero runtime cost par milti hai!",
            AspNetCoreUsage = "ASP.NET Core business validators (`CanRefund`, `CanArchive`, `IsOrderDispatchable`) multi-rule conditions ko named expressions se readable banate hain.",
            AspNetCoreCodeExample = """
bool canRefund = order.IsPaid && !order.IsShipped && daysSinceOrder <= 7;
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Redundant == true / == false likhna", "if (isActive == true && isBlocked == false) { }", "if (isActive && !isBlocked) { }", "Boolean variable already `bool` hai — `== true` noise add karta hai (note: nullable `bool?` par `== true` valid hota hai!)."),
                Mistake("De Morgan negation galat distribute karna", "bool denied = !(a && b); // Wrongly rewritten as !a && !b", "bool denied = !a || !b; // Correct De Morgan law!", "Negation `&&` ko `||` aur `||` ko `&&` mein flip karta hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Non-nullable `bool` par kabhi `== true` ya `== false` mat likhein.",
                "Complex conditions ko named `bool` expressions mein break karein.",
                "Negated compound expressions par De Morgan's Laws verify karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`!(a && b)` == `!a || !b`.",
                "`!(a || b)` == `!a && !b`."
            }),
            Summary = "Named Boolean expressions aur De Morgan's Laws complex business logic ko readable, testable aur bug-free rakhte hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        bool a = true, b = false;
        Console.WriteLine(!(a && b) == (!a || !b));
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("De Morgan's Laws Proof", "Authentication", "Code mein dono De Morgan equivalences verify karna.", """
using System;

class Program
{
    static void Main()
    {
        bool isActive = true;
        bool isVerified = false;

        bool left1 = !(isActive && isVerified);
        bool right1 = !isActive || !isVerified;

        bool left2 = !(isActive || isVerified);
        bool right2 = !isActive && !isVerified;

        Console.WriteLine($"Law 1 Match: {left1 == right1} ({left1})");
        Console.WriteLine($"Law 2 Match: {left2 == right2} ({left2})");
    }
}
""", "Law 1 Match: True (True)\nLaw 2 Match: True (False)", 1, true),
                Example("E-Commerce Refund Eligibility Expression", "E-commerce", "Multi-part refund policy ko single named `bool canRefund` expression mein rakhna.", """
using System;

class Program
{
    static void Main()
    {
        bool isPaid = true;
        bool isShipped = false;
        int daysSinceOrder = 4;

        bool canRefund = isPaid && !isShipped && daysSinceOrder <= 7;
        Console.WriteLine($"Refund Allowed: {canRefund}");
    }
}
""", "Refund Allowed: True", 2, true),
                Example("Student Exam Clearance", "Student Results", "Attendance + fee status se named clearance expression.", """
using System;

class Program
{
    static void Main()
    {
        int attendance = 78;
        bool feesPaid = true;
        bool isSuspended = false;

        bool hasExamClearance = attendance >= 75 && feesPaid && !isSuspended;
        Console.WriteLine($"Exam Clearance: {hasExamClearance}");
    }
}
""", "Exam Clearance: True", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Named Refund Eligibility Expression",
                    "`isPaid = true`, `isShipped = false`, `daysOld = 10` diye hain. Named `bool canRefund = isPaid && !isShipped && daysOld <= 7;` banakar print karein:\n`Can Refund: False`",
                    """
using System;

class Program
{
    static void Main()
    {
        bool isPaid = true;
        bool isShipped = false;
        int daysOld = 10;

        // Named boolean expression likhkar print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        bool isPaid = true;
        bool isShipped = false;
        int daysOld = 10;

        bool canRefund = isPaid && !isShipped && daysOld <= 7;
        Console.WriteLine($"Can Refund: {canRefund}");
    }
}
""",
                    "Can Refund: False",
                    "`bool canRefund = isPaid && !isShipped && daysOld <= 7;` print karein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 3
                Question("De Morgan's Law ke according `!(a && b)` kis expression ke equivalent hai?",
                    "Negation `&&` ko `||` mein flip karta hai: `!(a && b) == !a || !b`.",
                    1,
                    ("!a && !b", false),
                    ("a || b", false),
                    ("!a || !b", true),
                    ("a && !b", false)),
                // Pos 4
                Question("Non-nullable `bool isActive` check karne ka sabse clean C# syntax kaunsa hai?",
                    "`== true` redundant hai; direct `if (isActive)` clean standard C# hai.",
                    2,
                    ("if (isActive == true)", false),
                    ("if (isActive != false)", false),
                    ("if (isActive.Equals(true))", false),
                    ("if (isActive)", true)),
                // Pos 1
                Question("De Morgan's Law ke according `!(isAdmin || isOwner)` kis ke equivalent hai?",
                    "Negation `||` ko `&&` mein flip karta hai: `!isAdmin && !isOwner`.",
                    3,
                    ("!isAdmin && !isOwner", true),
                    ("!isAdmin || !isOwner", false),
                    ("isAdmin && !isOwner", false),
                    ("isAdmin || isOwner", false))
            }
        },

        // ============================================================
        // 4. Comparison Operators and Boolean Results
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 4,
            Title = "Comparison Operators and Boolean Results",
            Slug = "csharp-boolean-comparison-results",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 20,
            ShortSummary = "Comparison expressions se bool capture karna, range checks, OrdinalIgnoreCase equality aur decimal safety.",
            LearningObjectivesJson = Json(new[]
            {
                "Comparison expressions (`==`, `!=`, `>`, `<`, `>=`, `<=`) ke direct `bool` results capture aur compose karna.",
                "Modern C# pattern matching syntax (`score is >= 0 and <= 100`) ka concise intro dekhna.",
                "String aur decimal comparisons ke safe Boolean idioms apply karna."
            }),
            WhatIsConcept = "Har comparison operation direct **`bool`** value return karta hai — usse `if` mein likhna zaroori nahi! Aap directly `bool isAdult = age >= 18;` assign, store, log ya return kar sakte hain.",
            WhyWeNeedIt = "Comparison results ko Boolean variables mein capture karne se duplicate comparisons bachte hain aur audit logs / DTO flags (`IsOverBudget`, `IsLowStock`) easily populate hote hain.",
            HinglishExplanation = "Direct Boolean assignment super clean hota hai:\n```csharp\nbool isLowStock = stock <= reorderPoint;\nbool isInRange = qty is >= 1 and <= 50; // Modern C# pattern!\nbool isAdminRole = string.Equals(role, \"Admin\", StringComparison.OrdinalIgnoreCase);\n```\n\n**Remember:** `=` assign karta hai, `==` compare karta hai, aur financial comparisons hamesha **`decimal`** (`m`) par karein!",
            EnglishTechnicalDefinition = "Relational and equality operators directly yield System.Boolean results that can be assigned to variables, passed as arguments, or expressed concisely with C# relational patterns (is >= a and <= b).",
            SyntaxCode = """
bool isLowStock = quantity <= minThreshold;
bool isValidScore = score is >= 0 and <= 100;
bool roleMatches = string.Equals(role, "HR", StringComparison.OrdinalIgnoreCase);
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int stock = 4;
        int reorderLevel = 5;
        int rating = 4;

        bool needsReorder = stock <= reorderLevel;
        bool isValidRating = rating is >= 1 and <= 5;

        Console.WriteLine($"Needs Reorder: {needsReorder}");
        Console.WriteLine($"Valid Rating: {isValidRating}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("bool needsReorder = stock <= reorderLevel;", "Direct boolean result bina kisi `if-else` wrapper ke."),
                Line("rating is >= 1 and <= 5", "Modern C# relational pattern range check (`1` se `5` inclusive).")
            }),
            ExpectedOutput = "Needs Reorder: True\nValid Rating: True",
            HowItWorksInternally = "Compiler relational operators aur relational patterns dono ko minimal integer/decimal compare IL instructions mein compile karta hai — zero overhead.",
            AspNetCoreUsage = "API response DTOs aur alert engines direct comparison booleans (`IsExpired = expiryDate < utcNow`, `IsLowStock = stock <= threshold`) return karte hain.",
            AspNetCoreCodeExample = """
bool isValidPage = page is >= 1 and <= 1000;
bool isOverdue = invoice.BalanceDue > 0m && invoice.DueDate < today;
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("if-else se true/false manually assign karna", "bool isAdult;\nif (age >= 18) isAdult = true;\nelse isAdult = false;", "bool isAdult = age >= 18;", "Direct assignment cleaner, shorter aur zero-redundancy hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Kabhi `if (cond) return true; else return false;` na likhein — seedha `return cond;` likhein.",
                "Range checks ke liye `is >= min and <= max` relational pattern consider karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Avoid `if (cond) x = true; else x = false;` — write `x = cond;`.",
                "`val is >= 1 and <= 5` checks inclusive bounds cleanly."
            }),
            Summary = "Comparison operators se direct Boolean values capture karna noisy `if-else` boilerplate hata kar expressive code deta hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int temp = 37;
        bool isFever = temp >= 38;
        Console.WriteLine($"Fever: {isFever}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Banking Daily Limit Flag", "Banking", "Transaction amount vs balance aur daily limit booleans capture karna.", """
using System;

class Program
{
    static void Main()
    {
        decimal balance = 10000m;
        decimal limit = 5000m;
        decimal request = 6500m;

        bool hasBalance = request <= balance;
        bool withinLimit = request <= limit;

        Console.WriteLine($"Has Balance: {hasBalance}");
        Console.WriteLine($"Within Limit: {withinLimit}");
    }
}
""", "Has Balance: True\nWithin Limit: False", 1, true),
                Example("E-Commerce Stock & Price Flags", "E-commerce", "Direct comparison results se DTO flags populate karna.", """
using System;

class Program
{
    static void Main()
    {
        int stock = 0;
        decimal price = 1499.99m;

        bool isOutOfStock = stock == 0;
        bool qualifiesFreeShip = price >= 1000m;

        Console.WriteLine($"OutOfStock: {isOutOfStock}");
        Console.WriteLine($"FreeShip: {qualifiesFreeShip}");
    }
}
""", "OutOfStock: True\nFreeShip: True", 2),
                Example("Role Equality (OrdinalIgnoreCase)", "Employee Management", "Case-insensitive string equality result directly boolean mein capture karna.", """
using System;

class Program
{
    static void Main()
    {
        string userRole = "hr";
        bool isHr = string.Equals(userRole, "HR", StringComparison.OrdinalIgnoreCase);
        bool isNotGuest = !string.Equals(userRole, "Guest", StringComparison.OrdinalIgnoreCase);

        Console.WriteLine($"Is HR: {isHr}");
        Console.WriteLine($"Not Guest: {isNotGuest}");
    }
}
""", "Is HR: True\nNot Guest: True", 3, true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Capture Direct Comparison Booleans",
                    "`marks = 82` aur `stock = 3` diye hain. Bina `if-else` likhe exact 2 booleans compute & print karein:\n`Passed: True`\n`Low Stock: True`",
                    """
using System;

class Program
{
    static void Main()
    {
        int marks = 82;
        int stock = 3;

        // Direct boolean assignments likhein (passing >= 40, low stock <= 5)
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int marks = 82;
        int stock = 3;

        bool passed = marks >= 40;
        bool lowStock = stock <= 5;

        Console.WriteLine($"Passed: {passed}");
        Console.WriteLine($"Low Stock: {lowStock}");
    }
}
""",
                    "Passed: True\nLow Stock: True",
                    "`bool passed = marks >= 40;` aur `bool lowStock = stock <= 5;` likhein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 2
                Question("`if (age >= 18) isAdult = true; else isAdult = false;` ka cleanest equivalent kya hai?",
                    "Comparison operator seedha `bool` return karta hai, isliye extra `if-else` redundant hai.",
                    1,
                    ("bool isAdult = (age >= 18) ? true : false;", false),
                    ("bool isAdult = age >= 18;", true),
                    ("bool isAdult = age = 18;", false),
                    ("bool isAdult = age > 18;", false)),
                // Pos 3
                QuestionWithCode("Is C# relational pattern expression ka output kya hoga?",
                    "int rating = 5;\nConsole.WriteLine(rating is >= 1 and <= 5);",
                    "`5` inclusive range `1..5` ke andar hai, isliye `True` print hota hai.",
                    2,
                    ("False", false),
                    ("Compilation error", false),
                    ("True", true),
                    ("5", false)),
                // Pos 4
                Question("Kaunsa comparison expression check karta hai ki `status` `\"Cancelled\"` nahi hai?",
                    "`!=` inequality operator check karta hai ki dono values alag hain.",
                    3,
                    ("status == \"Cancelled\"", false),
                    ("status = \"Cancelled\"", false),
                    ("status >= \"Cancelled\"", false),
                    ("status != \"Cancelled\"", true))
            }
        },

        // ============================================================
        // 5. Logical AND Operator (&&)
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 5,
            Title = "Logical AND Operator (&&)",
            Slug = "csharp-boolean-logical-and",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 20,
            ShortSummary = "&& truth table, observable short-circuit evaluation demo, & vs && difference aur safety guards.",
            LearningObjectivesJson = Json(new[]
            {
                "`&&` truth table (`true && true == true`, baaki sab `false`) master karna.",
                "**Short-circuit evaluation** live side-effect method call se prove karna.",
                "`&&` (short-circuit) aur `&` (always evaluates both sides) ka difference samajhna."
            }),
            WhatIsConcept = "**Logical AND (`&&`)** sirf tab `true` return karta hai jab **dono operands `true`** hon. Left operand `false` milte hi right operand **skip** (short-circuit) ho jata hai!",
            WhyWeNeedIt = "Strict security policies (valid password **AND** active account **AND** verified email) aur crash prevention (null check **AND** dereference) `&&` par rely karte hain.",
            HinglishExplanation = "**Truth Table (`&&`):**\n- `true && true` → **`true`**\n- `true && false` → `false`\n- `false && true` → `false` *(right side skip!)*\n- `false && false` → `false` *(right side skip!)*\n\n**`&&` vs `&`:**\n- `&&` (conditional AND) → **short-circuit** (production default!).\n- `&` (eager boolean AND) → dono sides hamesha run hoti hain (null guard mein dangerous!).",
            EnglishTechnicalDefinition = "The conditional logical AND operator (&&) returns true iff both operands evaluate to true, short-circuiting right-hand evaluation when the left-hand operand is false. Single & evaluates both operands unconditionally.",
            SyntaxCode = """
bool canLogin = hasValidPassword && isAccountActive && isEmailVerified;
bool safeCheck = text != null && text.Length > 0;
""",
            BasicExampleCode = """
using System;

class Program
{
    static int calls = 0;

    static bool ExpensiveCheck()
    {
        calls++;
        return true;
    }

    static void Main()
    {
        bool firstCondition = false;

        // Short-circuit: ExpensiveCheck() is NOT called because left side is false
        bool result = firstCondition && ExpensiveCheck();

        Console.WriteLine($"Result: {result}");
        Console.WriteLine($"Right Side Calls: {calls}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("bool firstCondition = false;", "Left operand pehle hi `false` hai."),
                Line("firstCondition && ExpensiveCheck()", "Short-circuit ki wajah se `ExpensiveCheck()` execute hi nahi hota!"),
                Line("Console.WriteLine($\"Right Side Calls: {calls}\");", "`0` print hota hai — proof of short-circuiting!")
            }),
            ExpectedOutput = "Result: False\nRight Side Calls: 0",
            HowItWorksInternally = "Compiler `a && b` ko `a ? b : false` branching sequence mein emit karta hai. Fast/cheap checks aur null checks hamesha LEFT par rakhne se CPU aur memory bach jaate hain.",
            AspNetCoreUsage = "Authorization checks (`isAuthenticated && hasClaim`) aur query/entity null guards har ASP.NET Core controller mein `&&` short-circuiting use karte hain.",
            AspNetCoreCodeExample = """
bool canApprove = user != null && user.IsActive && user.ApprovalLimit >= amount;
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Single & ko null guard ke saath use karna", "if (name != null & name.Length > 3) { } // CRASHES on null!", "if (name != null && name.Length > 3) { }", "Single `&` short-circuit nahi karta, isliye `null.Length` throw hota hai!")
            }),
            BestPracticesJson = Json(new[]
            {
                "Hamesha cheap aur safety checks (null, zero, bounds) LEFT side par rakhein.",
                "Logical conditions ke liye `&` ki jagah hamesha `&&` use karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`&&` stops immediately on the first `false`.",
                "Put null/zero checks on the LEFT of `&&`."
            }),
            Summary = "`&&` strict multi-condition rules enforce karta hai aur short-circuiting se performance aur null safety dono deta hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine($"T&&T: {true && true}");
        Console.WriteLine($"T&&F: {true && false}");
        Console.WriteLine($"F&&T: {false && true}");
        Console.WriteLine($"F&&F: {false && false}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Complete && Truth Table", "Authentication", "Chaaron Boolean combinations print karke verify karna.", """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine($"true && true = {true && true}");
        Console.WriteLine($"true && false = {true && false}");
        Console.WriteLine($"false && true = {false && true}");
        Console.WriteLine($"false && false = {false && false}");
    }
}
""", "true && true = True\ntrue && false = False\nfalse && true = False\nfalse && false = False", 1),
                Example("Short-Circuit && vs Eager & Demo", "Employee Management", "Observable counter se `&&` (skips right) aur `&` (runs right) ka exact difference.", """
using System;

class Program
{
    static int counter = 0;
    static bool Right() { counter++; return true; }

    static void Main()
    {
        bool r1 = false && Right();
        int afterShort = counter;

        bool r2 = false & Right();
        int afterEager = counter;

        Console.WriteLine($"After && calls: {afterShort}");
        Console.WriteLine($"After & calls: {afterEager}");
    }
}
""", "After && calls: 0\nAfter & calls: 1", 2, true),
                Example("Banking Secure Withdrawal Gate", "Banking", "PIN valid, account active aur sufficient balance teeno required.", """
using System;

class Program
{
    static void Main()
    {
        bool pinValid = true;
        bool accountActive = true;
        decimal balance = 5000m;
        decimal amount = 2500m;

        bool canWithdraw = pinValid && accountActive && amount > 0m && amount <= balance;
        Console.WriteLine($"Withdraw Allowed: {canWithdraw}");
    }
}
""", "Withdraw Allowed: True", 3, true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Short-Circuit Email Guard",
                    "`string? email = null;` diya hai. Safe `&&` guard likhein: `email != null && email.Contains('@')`. Print karein:\n`Valid Email: False`",
                    """
using System;

class Program
{
    static void Main()
    {
        string? email = null;

        // Safe && guard likhkar print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        string? email = null;
        bool isValid = email != null && email.Contains('@');
        Console.WriteLine($"Valid Email: {isValid}");
    }
}
""",
                    "Valid Email: False",
                    "`email != null` ko `&&` ke LEFT side par rakhein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 1
                Question("`false && CheckDb()` mein `CheckDb()` kitni baar call hoga?",
                    "Short-circuit evaluation: left operand `false` milte hi right side skip ho jata hai (`0` calls).",
                    1,
                    ("0 baar", true),
                    ("1 baar", false),
                    ("2 baar", false),
                    ("Compile error", false)),
                // Pos 2
                Question("`&&` aur `&` (booleans par) mein main difference kya hai?",
                    "`&&` short-circuit karta hai; `&` dono operands unconditionally evaluate karta hai.",
                    2,
                    ("`&` sirf strings par kaam karta hai", false),
                    ("`&&` short-circuit karta hai jabki `&` dono sides hamesha evaluate karta hai", true),
                    ("Dono bilkul identical hain", false),
                    ("`&&` bitwise operator hai", false)),
                // Pos 3
                Question("Null safety ke liye `&&` ke LEFT side par kya rakhna chahiye?",
                    "Null check pehle rakhne se null hone par right side ki member access skip ho jaati hai.",
                    3,
                    ("`text.Length > 0`", false),
                    ("`text.Trim()`", false),
                    ("`text != null`", true),
                    ("Koi farak nahi padta", false))
            }
        }
    };
}
