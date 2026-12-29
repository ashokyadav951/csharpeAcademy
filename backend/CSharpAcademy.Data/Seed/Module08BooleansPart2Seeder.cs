using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

/// <summary>
/// Module 08: C# Booleans — Part 2 (Lessons 6–10).
/// Covers Logical OR (||), Logical NOT (!), Real Applications, Boolean Methods &amp; Return Values,
/// and the User Login &amp; Access Eligibility capstone challenge (simulation only — explicit security note).
/// Balanced quiz positions combine with Part 1 for exact 8/8/7/7 distribution across 30 questions.
/// </summary>
public static class Module08BooleansPart2Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // 6. Logical OR Operator (||)
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 6,
            Title = "Logical OR Operator (||)",
            Slug = "csharp-boolean-logical-or",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 20,
            ShortSummary = "|| truth table, observable short-circuit demo, | vs ||, XOR (^) intro aur fallback authorization checks.",
            LearningObjectivesJson = Json(new[]
            {
                "`||` truth table aur observable short-circuit behavior (`true || Right()` skips right) master karna.",
                "`||` (short-circuit) aur `|` (eager) ka difference samajhna.",
                "Exclusive OR (`^`) ko simple toggle/mutual-exclusivity rules mein use karna."
            }),
            WhatIsConcept = "**Logical OR (`||`)** `true` return karta hai jab **kam se kam ek operand `true`** ho. Left operand `true` milte hi right operand **skip** (short-circuit) ho jata hai!",
            WhyWeNeedIt = "Alternative access rules (Admin **OR** Owner), shipping promos (Prime Member **OR** order `>= 1000`), aur fallback checks (`isNullOrEmpty`) sab `||` se likhe jaate hain.",
            HinglishExplanation = "**Truth Table (`||`):**\n- `true || true` → `true` *(right skip!)*\n- `true || false` → `true` *(right skip!)*\n- `false || true` → `true`\n- `false || false` → **`false`**\n\n**Bonus Operator — XOR (`^`):** *Exactly one* true ho tabhi `true` (`true ^ true == false`, `true ^ false == true`)! Example: coupon YA loyalty points use karo, dono ek saath nahi.",
            EnglishTechnicalDefinition = "The conditional logical OR operator (||) yields true if at least one operand is true, short-circuiting right-hand evaluation when the left operand is true. Single | evaluates both operands unconditionally; ^ computes exclusive OR.",
            SyntaxCode = """
bool getsFreeShipping = isPrimeMember || orderTotal >= 1000m;
bool onlyOnePromo = hasCoupon ^ hasGiftCard; // XOR: true only if exactly one is true
""",
            BasicExampleCode = """
using System;

class Program
{
    static int calls = 0;

    static bool FallbackCheck()
    {
        calls++;
        return false;
    }

    static void Main()
    {
        bool isCached = true;

        // Short-circuit: FallbackCheck() is NOT called because left side is already true
        bool available = isCached || FallbackCheck();

        Console.WriteLine($"Available: {available}");
        Console.WriteLine($"Fallback Calls: {calls}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("bool isCached = true;", "Pehla check hi `true` mil gaya."),
                Line("isCached || FallbackCheck()", "Short-circuit ki wajah se right side skip ho jati hai."),
                Line("Console.WriteLine($\"Fallback Calls: {calls}\");", "`0` print hota hai — proof of short-circuiting!")
            }),
            ExpectedOutput = "Available: True\nFallback Calls: 0",
            HowItWorksInternally = "IL emits a conditional branch (`brtrue`) after the left operand, immediately pushing `true` onto the stack without evaluating the right operand.",
            AspNetCoreUsage = "ASP.NET Core fallback authorization (`isAdmin || isRecordOwner`) aur invalid input guards (`id <= 0 || string.IsNullOrWhiteSpace(name)`) `||` short-circuiting use karte hain.",
            AspNetCoreCodeExample = """
if (user.Role == "Admin" || resource.OwnerId == user.Id)
{
    return Ok(resource);
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Invalid check mein && ki jagah || bhoolna", "if (age < 0 && age > 120) // Always FALSE!", "if (age < 0 || age > 120)", "Koi number ek saath `0` se chhota AND `120` se bada nahi ho sakta — range-outside check ke liye `||` chahiye!")
            }),
            BestPracticesJson = Json(new[]
            {
                "Most-likely-true aur cheapest checks ko `||` ke LEFT side par rakhein.",
                "Outside-range checks (`x < min || x > max`) mein `||` use karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`||` stops immediately on the first `true`.",
                "`^` (XOR) is `true` only when exactly ONE operand is `true`."
            }),
            Summary = "`||` flexible fallback/alternative rules express karta hai aur `true` milte hi right side skip karke performance bachata hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine($"T||F: {true || false}");
        Console.WriteLine($"F||F: {false || false}");
        Console.WriteLine($"T^T: {true ^ true}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Complete || Truth Table & XOR", "Authentication", "Chaaron `||` combinations aur XOR mutual exclusivity demo.", """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine($"true || false = {true || false}");
        Console.WriteLine($"false || false = {false || false}");
        Console.WriteLine($"true ^ true = {true ^ true}");
        Console.WriteLine($"true ^ false = {true ^ false}");
    }
}
""", "true || false = True\nfalse || false = False\ntrue ^ true = False\ntrue ^ false = True", 1),
                Example("Short-Circuit || vs Eager | Demo", "E-commerce", "Observable counter se `||` aur `|` ka evaluation difference.", """
using System;

class Program
{
    static int calls = 0;
    static bool Right() { calls++; return true; }

    static void Main()
    {
        bool r1 = true || Right();
        int afterShort = calls;

        bool r2 = true | Right();
        int afterEager = calls;

        Console.WriteLine($"After || calls: {afterShort}");
        Console.WriteLine($"After | calls: {afterEager}");
    }
}
""", "After || calls: 0\nAfter | calls: 1", 2, true),
                Example("Free Shipping Alternative Rule", "E-commerce", "Prime member YA high cart total — dono mein se koi ek true ho to free shipping.", """
using System;

class Program
{
    static void Main()
    {
        bool isPrime = false;
        decimal orderTotal = 1499m;
        bool freeShipping = isPrime || orderTotal >= 1000m;

        Console.WriteLine($"Free Shipping: {freeShipping}");
    }
}
""", "Free Shipping: True", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Outside-Range Invalid Marks Guard",
                    "`marks = 105` diya hai. `||` use karke check karein ki marks `0` se kam ya `100` se zyada hain (`marks < 0 || marks > 100`). Print karein:\n`Invalid Marks: True`",
                    """
using System;

class Program
{
    static void Main()
    {
        int marks = 105;

        // || se invalid check compute aur print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int marks = 105;
        bool isInvalid = marks < 0 || marks > 100;
        Console.WriteLine($"Invalid Marks: {isInvalid}");
    }
}
""",
                    "Invalid Marks: True",
                    "`marks < 0 || marks > 100` use karein (`&&` nahi!).",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 4
                Question("`true || ExpensiveQuery()` mein `ExpensiveQuery()` kitni baar run hoga?",
                    "`||` left side `true` milte hi short-circuit karta hai — right side `0` baar execute hota hai.",
                    1,
                    ("1 baar", false),
                    ("2 baar", false),
                    ("Compilation error", false),
                    ("0 baar", true)),
                // Pos 1
                Question("`marks` invalid hai (`< 0` ya `> 100`) check karne ka sahi expression kaunsa hai?",
                    "Koi number ek saath `< 0` aur `> 100` nahi ho sakta — outside-range check ke liye `||` use karein.",
                    2,
                    ("marks < 0 || marks > 100", true),
                    ("marks < 0 && marks > 100", false),
                    ("marks >= 0 || marks <= 100", false),
                    ("marks != 0 && marks != 100", false)),
                // Pos 2
                Question("XOR expression `true ^ true` kya return karta hai?",
                    "XOR sirf tab `true` deta hai jab dono operands alag hon; `true ^ true` is `false`.",
                    3,
                    ("true", false),
                    ("false", true),
                    ("null", false),
                    ("Compilation error", false))
            }
        },

        // ============================================================
        // 7. Logical NOT Operator (!)
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 7,
            Title = "Logical NOT Operator (!)",
            Slug = "csharp-boolean-logical-not",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "! negation operator, double negation (!!), De Morgan simplification aur readable guard clauses.",
            LearningObjectivesJson = Json(new[]
            {
                "`!` operator se boolean values aur predicate results invert karna.",
                "Double-negation anti-pattern (`!isNotActive`, `!!flag`) pehchan kar clean karna.",
                "Negated compound expressions ko readable form mein simplify karna."
            }),
            WhatIsConcept = "**Logical NOT (`!`)** ek unary operator hai jo kisi bhi boolean value ko ulta (invert) kar deta hai: `!true` = **`false`**, `!false` = **`true`**.",
            WhyWeNeedIt = "Negative guard checks (`!isAuthenticated`, `!string.IsNullOrWhiteSpace(email)`, `!isLocked`) code ko concise aur direct banate hain.",
            HinglishExplanation = "`!` operator simple switch flip hai:\n- `!true` → `false`\n- `!false` → `true`\n- `if (!isLoggedIn)` → *\"Agar logged in NAHI hai\"*\n\n**Readability trap:** Negative variable + `!` (`if (!isNotDisabled)`) dimaag ghooma deta hai! Positive variable rakhein (`isEnabled`) taaki `if (isEnabled)` ya `if (!isEnabled)` crystal clear padhe!",
            EnglishTechnicalDefinition = "The unary logical negation operator (!) inverts a System.Boolean operand (true to false and vice versa). It has higher precedence than && and ||.",
            SyntaxCode = """
bool isBlocked = !isActive;
if (!string.IsNullOrWhiteSpace(username)) { /* valid */ }
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        bool isLoggedIn = false;
        bool isLocked = false;

        if (!isLoggedIn)
        {
            Console.WriteLine("Redirect to Login");
        }

        bool canAttempt = !isLocked;
        Console.WriteLine($"Can Attempt: {canAttempt}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("if (!isLoggedIn)", "`!false` = `true`, so redirect message prints."),
                Line("bool canAttempt = !isLocked;", "Negative lock flag ko positive `canAttempt` mein flip kiya.")
            }),
            ExpectedOutput = "Redirect to Login\nCan Attempt: True",
            HowItWorksInternally = "Unary `!` compiles to a single IL zero-comparison (`ldc.i4.0; ceq`), inverting `0` ↔ `1` in one CPU cycle.",
            AspNetCoreUsage = "ASP.NET Core controllers mein `!ModelState.IsValid`, `!User.Identity.IsAuthenticated`, aur `!string.IsNullOrWhiteSpace(...)` sabse common guard lines hain.",
            AspNetCoreCodeExample = """
if (!ModelState.IsValid)
{
    return BadRequest(ModelState);
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Double negative (`!isNotActive`)", "bool isNotActive = false;\nif (!isNotActive) Console.WriteLine(\"Active\");", "bool isActive = true;\nif (isActive) Console.WriteLine(\"Active\");", "Double negation readability aur debugging ko unnecessarily confuse karti hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Variables hamesha positive name karein (`isActive`, `hasAccess`).",
                "`!(a == b)` ki jagah direct `a != b` likhein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`!` has higher precedence than `&&` and `||`.",
                "Prefer `a != b` over `!(a == b)`."
            }),
            Summary = "Unary `!` clean guard checks aur flag flipping ke liye essential hai jab positive variable names ke saath use ho.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        bool isMaintenance = false;
        Console.WriteLine($"Site Live: {!isMaintenance}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Authentication Guard with !", "Authentication", "Unauthenticated user ko login screen par redirect karna.", """
using System;

class Program
{
    static void Main()
    {
        bool isAuthenticated = false;

        if (!isAuthenticated)
        {
            Console.WriteLine("401: Login Required");
        }
        else
        {
            Console.WriteLine("200: Welcome");
        }
    }
}
""", "401: Login Required", 1, true),
                Example("Invert & Simplify Comparison", "Banking", "`!(balance < amount)` vs readable `balance >= amount`.", """
using System;

class Program
{
    static void Main()
    {
        decimal balance = 3000m;
        decimal amount = 3000m;

        bool negated = !(balance < amount);
        bool simplified = balance >= amount;

        Console.WriteLine($"Negated: {negated}");
        Console.WriteLine($"Simplified: {simplified}");
    }
}
""", "Negated: True\nSimplified: True", 2),
                Example("Inventory Out-of-Stock Check", "E-commerce", "`!hasStock` flag se disable-button state banana.", """
using System;

class Program
{
    static void Main()
    {
        int qty = 0;
        bool hasStock = qty > 0;
        bool showNotifyMe = !hasStock;

        Console.WriteLine($"Show Notify Me: {showNotifyMe}");
    }
}
""", "Show Notify Me: True", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Invert Maintenance Flag",
                    "`isMaintenance = true` diya hai. `!` operator se `isSiteOnline` compute karein aur agar `!isSiteOnline` ho to `Site Under Maintenance` print karein.\nExpected output:\n`Site Online: False`\n`Site Under Maintenance`",
                    """
using System;

class Program
{
    static void Main()
    {
        bool isMaintenance = true;

        // ! operator use karke exact 2 lines print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        bool isMaintenance = true;
        bool isSiteOnline = !isMaintenance;

        Console.WriteLine($"Site Online: {isSiteOnline}");
        if (!isSiteOnline)
        {
            Console.WriteLine("Site Under Maintenance");
        }
    }
}
""",
                    "Site Online: False\nSite Under Maintenance",
                    "`bool isSiteOnline = !isMaintenance;` aur `if (!isSiteOnline)` likhein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 3
                Question("`!(a == b)` ko clean C# mein kaise likhna chahiye?",
                    "Direct inequality operator `a != b` shorter aur zyada readable hai.",
                    1,
                    ("!(a != b)", false),
                    ("a = b", false),
                    ("a != b", true),
                    ("!!(a == b)", false)),
                // Pos 4
                Question("`!true && false` aur `!(true && false)` ke values kya hain?",
                    "`!` ki precedence higher hai: `(!true) && false` = `false`; `!(true && false)` = `!false` = `true`.",
                    2,
                    ("true, false", false),
                    ("Dono false", false),
                    ("Dono true", false),
                    ("false, true", true)),
                // Pos 1
                Question("`if (!isNotActive)` kyun avoid karna chahiye?",
                    "Double negation padhne walon ko confuse karti hai — positive variable `isActive` use karein.",
                    3,
                    ("Double negation readability aur bug risk badhata hai", true),
                    ("C# compiler ise reject karta hai", false),
                    ("Yeh slow loop chalata hai", false),
                    ("Memory leak hota hai", false))
            }
        },

        // ============================================================
        // 8. Boolean Conditions in Real Applications
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 8,
            Title = "Boolean Conditions in Real Applications",
            Slug = "csharp-boolean-real-applications",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 25,
            ShortSummary = "Boolean soup avoid karke Banking, E-commerce, Employee Mgmt aur Student domain rules ko clean compose karna.",
            LearningObjectivesJson = Json(new[]
            {
                "Real multi-flag domain rules ko clean named Boolean checkpoints mein decompose karna.",
                "Boolean soup (ek lambi unreadable line) ko refactor karna.",
                "E-commerce, Banking, aur Employee eligibility decisions ko transparent status messages ke saath output karna."
            }),
            WhatIsConcept = "Production applications mein **5–8 Boolean signals** ek decision control karte hain. Unhein named intermediate flags (`isAccountReady`, `meetsPolicy`, `hasPermission`) mein organize karna code ko audit-friendly banata hai.",
            WhyWeNeedIt = "Ek giant unreadable condition `if (a && !b && (c || d) && e >= f && !g)` debug karna namumkin sa hota hai — named Boolean layers har rule ko self-explaining banati hain.",
            HinglishExplanation = "**Refactoring Example — Boolean Soup → Clean Rules:**\n- `bool isAccountReady = isActive && !isLocked && isEmailVerified;`\n- `bool hasValidBalance = amount > 0m && amount <= balance;`\n- `bool canTransfer = isAccountReady && hasValidBalance && isOtpVerified;`\n\nJab bug aaye, aap debugger mein turant dekh sakte hain ki exact **kaunsa checkpoint** `false` hua!",
            EnglishTechnicalDefinition = "Composing multi-factor domain rules through named intermediate boolean predicates eliminates boolean soup, improves debuggability, and enables clear rule-level audit messages.",
            SyntaxCode = """
bool isAccountReady = isActive && !isLocked && isEmailVerified;
bool withinFunds = amount > 0m && amount <= balance;
bool canProceed = isAccountReady && withinFunds;
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        bool isActive = true;
        bool isLocked = false;
        bool hasVerifiedEmail = true;
        decimal balance = 12000m;
        decimal orderAmount = 4500m;

        bool accountReady = isActive && !isLocked && hasVerifiedEmail;
        bool canAfford = orderAmount > 0m && orderAmount <= balance;
        bool allowCheckout = accountReady && canAfford;

        Console.WriteLine($"Account Ready: {accountReady}");
        Console.WriteLine($"Can Afford: {canAfford}");
        Console.WriteLine($"Allow Checkout: {allowCheckout}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("bool accountReady = ...", "Account state ke 3 flags ek semantic concept mein grouped."),
                Line("bool canAfford = ...", "Financial rule alag isolated checkpoint hai."),
                Line("bool allowCheckout = accountReady && canAfford;", "Final rule literally plain English ban jata hai.")
            }),
            ExpectedOutput = "Account Ready: True\nCan Afford: True\nAllow Checkout: True",
            HowItWorksInternally = "Intermediate `bool` locals clear semantic boundaries create karte hain aur debugging watch windows mein exact truth state inspect karna aasan banate hain.",
            AspNetCoreUsage = "ASP.NET Core fraud engines, payroll approvals, aur e-commerce checkout validators named boolean checkpoints log/return karte hain audit transparency ke liye.",
            AspNetCoreCodeExample = """
bool isHighRisk = amount > 50000m && !isKnownDevice;
bool requiresManualReview = isHighRisk || user.FlaggedCount > 0;
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Sab 6 rules ek giant if line mein bhar dena", "if (a && !b && (c || d) && e > 0 && f <= g && !h)", "/* Split into named bool checkpoints */", "Ek lambi line code reviews aur bug fixes mein easily broken ho jati hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "2–3 related checks ko ek meaningful named `bool` mein group karein.",
                "Audit-critical apps mein deny reason exact failed flag se derive karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Break boolean soup into semantic checkpoints.",
                "Debuggability & auditability improve with zero runtime cost."
            }),
            Summary = "Named Boolean checkpoints complex Banking, E-commerce aur HR business rules ko crystal clear aur maintainable rakhte hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        bool kycDone = true, isFrozen = false;
        decimal balance = 1000m, transfer = 500m;
        bool approved = kycDone && !isFrozen && transfer > 0m && transfer <= balance;
        Console.WriteLine($"Approved: {approved}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Banking Fraud & KYC Gate", "Banking", "KYC, freeze status, amount bounds aur known-device checks se decision.", """
using System;

class Program
{
    static void Main()
    {
        bool kycCompleted = true;
        bool isFrozen = false;
        decimal amount = 25000m;
        decimal balance = 40000m;
        bool isKnownDevice = true;

        bool accountValid = kycCompleted && !isFrozen;
        bool fundsOk = amount > 0m && amount <= balance;
        bool deviceTrusted = isKnownDevice || amount <= 5000m;
        bool approved = accountValid && fundsOk && deviceTrusted;

        Console.WriteLine($"AccountValid={accountValid}, FundsOk={fundsOk}, DeviceOk={deviceTrusted}");
        Console.WriteLine($"Approved: {approved}");
    }
}
""", "AccountValid=True, FundsOk=True, DeviceOk=True\nApproved: True", 1, true),
                Example("Employee Remote Work Eligibility", "Employee Management", "Tenure, probation status aur manager approval ko combine karna.", """
using System;

class Program
{
    static void Main()
    {
        int tenureMonths = 9;
        bool onProbation = false;
        bool managerApproved = true;

        bool meetsTenure = tenureMonths >= 6 && !onProbation;
        bool canWorkRemote = meetsTenure && managerApproved;

        Console.WriteLine($"Can Work Remote: {canWorkRemote}");
    }
}
""", "Can Work Remote: True", 2),
                Example("Student Exam Hall Ticket Gate", "Student Results", "Attendance, tuition clearance aur disciplinary status check.", """
using System;

class Program
{
    static void Main()
    {
        int attendance = 80;
        bool feesPaid = false;
        bool isSuspended = false;

        bool academicOk = attendance >= 75 && !isSuspended;
        bool hallTicketAllowed = academicOk && feesPaid;

        Console.WriteLine($"Hall Ticket Allowed: {hallTicketAllowed}");
    }
}
""", "Hall Ticket Allowed: False", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "E-Commerce Order Approval Checkpoints",
                    "`inStock = true`, `paymentOk = true`, `addressValid = false`, `isBlocked = false` diye hain. Named checkpoints banakar print karein:\n`Account OK: True`\n`Order Ready: False`",
                    """
using System;

class Program
{
    static void Main()
    {
        bool inStock = true;
        bool paymentOk = true;
        bool addressValid = false;
        bool isBlocked = false;

        // Named checkpoints banakar exact 2 lines print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        bool inStock = true;
        bool paymentOk = true;
        bool addressValid = false;
        bool isBlocked = false;

        bool accountOk = !isBlocked;
        bool orderReady = accountOk && inStock && paymentOk && addressValid;

        Console.WriteLine($"Account OK: {accountOk}");
        Console.WriteLine($"Order Ready: {orderReady}");
    }
}
""",
                    "Account OK: True\nOrder Ready: False",
                    "`bool accountOk = !isBlocked;` aur `orderReady` mein sab conditions combine karein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 2
                Question("6–8 Boolean conditions ko ek giant `if` line mein likhne ki jagah best refactor kya hai?",
                    "Named semantic `bool` checkpoints readability aur debugging clarity dramatically badhate hain.",
                    1,
                    ("Saare variables ko string bana dena", false),
                    ("Related checks ko meaningful named `bool` variables mein group karna", true),
                    ("Sab checks ko `try/catch` mein dalna", false),
                    ("Braces hata dena", false)),
                // Pos 3
                Question("Inmein se `deviceTrusted = isKnownDevice || amount <= 5000m` kab `False` hoga?",
                    "`||` sirf tab `False` hota hai jab dono sides `False` hon: unknown device AND amount `> 5000m`.",
                    2,
                    ("Known device aur amount 60000m", false),
                    ("Unknown device aur amount 3000m", false),
                    ("Unknown device aur amount 10000m", true),
                    ("Known device aur amount 500m", false)),
                // Pos 4
                Question("Audit-critical Banking approval flow mein failed decision ke saath kya return karna best hai?",
                    "Exact failed business rule/checkpoint batane se user action le sakta hai aur support team debug kar sakti hai.",
                    3,
                    ("Sirf generic `Error`", false),
                    ("Empty response", false),
                    ("Random numeric code", false),
                    ("Exact failed reason (e.g. `KYC Pending` ya `Account Frozen`)", true))
            }
        },

        // ============================================================
        // 9. Boolean Methods and Return Values
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 9,
            Title = "Boolean Methods and Return Values",
            Slug = "csharp-boolean-methods-return-values",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 25,
            ShortSummary = "Reusable static bool predicate methods, expression-bodied => predicates aur clean early-return style.",
            LearningObjectivesJson = Json(new[]
            {
                "Reusable Boolean predicate methods (`IsEligible`, `HasPermission`, `IsValidEmail`) design karna.",
                "Expression-bodied Boolean methods (`=>`) aur direct `return condition;` idioms use karna.",
                "Code duplication hata kar ek single source of truth banana."
            }),
            WhatIsConcept = "A **Boolean method (predicate)** returns `bool` (`true`/`false`), encapsulating a validation or business rule so it can be reused safely across the entire application.",
            WhyWeNeedIt = "Agar `age >= 21 && income >= 30000m && !hasDefaults` 5 alag files mein copy-paste hai, to rule change hone par 1 jagah miss hone se severe bug banega! Reusable `bool IsEligibleForLoan(...)` single source of truth deta hai.",
            HinglishExplanation = "**Clean Boolean Method Patterns:**\n1. **Expression-bodied (1-line rule):**\n   `static bool IsAdult(int age) => age >= 18;`\n2. **Multi-rule direct return:**\n   ```csharp\n   static bool IsValidEmail(string? email)\n   {\n       if (string.IsNullOrWhiteSpace(email)) return false;\n       return email.Contains('@') && email.Contains('.');\n   }\n   ```\n3. **Anti-pattern avoid karein:** ❌ `if (cond) return true; else return false;` → ✅ `return cond;`!",
            EnglishTechnicalDefinition = "A boolean-returning (predicate) method encapsulates domain truth logic into a reusable, testable unit with a bool return type, optionally expressed via expression-bodied member syntax (=>).",
            SyntaxCode = """
static bool IsAdult(int age) => age >= 18;

static bool CanWithdraw(decimal balance, decimal amount)
{
    return amount > 0m && amount <= balance;
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static bool IsValidEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;
        return email.Contains('@') && email.Contains('.');
    }

    static bool HasAdminAccess(bool isActive, string role) =>
        isActive && string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase);

    static void Main()
    {
        Console.WriteLine($"Email Valid: {IsValidEmail("rahul@demo.com")}");
        Console.WriteLine($"Admin Access: {HasAdminAccess(true, "admin")}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("static bool IsValidEmail(string? email)", "Reusable predicate taking nullable input safely."),
                Line("=> isActive && string.Equals(...)", "Concise expression-bodied Boolean method.")
            }),
            ExpectedOutput = "Email Valid: True\nAdmin Access: True",
            HowItWorksInternally = "Small predicate methods are routinely inlined by the .NET JIT compiler — clean modularity comes with effectively zero performance penalty.",
            AspNetCoreUsage = "ASP.NET Core policy handlers, validators, aur domain entities (`order.CanCancel()`, `user.HasRole(\"Admin\")`) readable Boolean methods expose karti hain.",
            AspNetCoreCodeExample = """
public bool CanCancel() => Status == "Pending" && !IsShipped;
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("if (cond) return true; else return false;", "static bool IsPass(int m)\n{\n    if (m >= 40) return true;\n    else return false;\n}", "static bool IsPass(int m) => m >= 40;", "Expression already `bool` hai — seedha return karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Predicate methods ko `Is*`, `Has*`, `Can*`, ya `Should*` se name karein.",
                "Side effects (DB write, Console print) predicate methods ke andar na rakhein — pure rakhein taaki unit test aasan ho."
            }),
            QuickNotesJson = Json(new[]
            {
                "Name predicates `Is*` / `Has*` / `Can*`.",
                "Keep predicate methods pure (no side effects)."
            }),
            Summary = "Reusable Boolean methods business rules ka single source of truth banate hain jo test karne aur maintain karne mein super easy hote hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static bool IsPassing(int marks) => marks >= 40;

    static void Main()
    {
        Console.WriteLine($"35: {IsPassing(35)}");
        Console.WriteLine($"72: {IsPassing(72)}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Banking Loan Eligibility Predicate", "Banking", "Reusable `IsLoanEligible` method ko multiple applicants ke liye call karna.", """
using System;

class Program
{
    static bool IsLoanEligible(int age, decimal income, bool hasDefaults) =>
        age >= 21 && income >= 30000m && !hasDefaults;

    static void Main()
    {
        Console.WriteLine($"Applicant A: {IsLoanEligible(28, 45000m, false)}");
        Console.WriteLine($"Applicant B: {IsLoanEligible(28, 45000m, true)}");
    }
}
""", "Applicant A: True\nApplicant B: False", 1, true),
                Example("Permission Checker Method", "Authentication", "`HasPermission` predicate with role equality and active status guard.", """
using System;

class Program
{
    static bool HasPermission(bool isActive, string role, string requiredRole) =>
        isActive && (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase)
            || string.Equals(role, requiredRole, StringComparison.OrdinalIgnoreCase));

    static void Main()
    {
        Console.WriteLine($"HR Edit: {HasPermission(true, "HR", "HR")}");
        Console.WriteLine($"Admin Override: {HasPermission(true, "Admin", "HR")}");
        Console.WriteLine($"Inactive Admin: {HasPermission(false, "Admin", "HR")}");
    }
}
""", "HR Edit: True\nAdmin Override: True\nInactive Admin: False", 2, true),
                Example("Pure Student Distinction Method", "Student Results", "Passing aur distinction rules reusable predicate methods mein.", """
using System;

class Program
{
    static bool IsValidMarks(int marks) => marks is >= 0 and <= 100;
    static bool IsDistinction(int marks) => IsValidMarks(marks) && marks >= 75;

    static void Main()
    {
        Console.WriteLine($"82 Distinction: {IsDistinction(82)}");
        Console.WriteLine($"120 Distinction: {IsDistinction(120)}");
    }
}
""", "82 Distinction: True\n120 Distinction: False", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Write Reusable IsEligibleForBonus Method",
                    "Ek `static bool IsEligibleForBonus(bool isActive, int yearsExp, int rating)` method likhein jo `true` return kare jab employee active ho AND `yearsExp >= 2` AND `rating >= 3`. Test karein:\n`(true, 3, 4)` → `Emp 1: True`\n`(true, 1, 5)` → `Emp 2: False`",
                    """
using System;

class Program
{
    // static bool IsEligibleForBonus(...) method yahan likhein

    static void Main()
    {
        // Console.WriteLine($"Emp 1: {IsEligibleForBonus(true, 3, 4)}");
        // Console.WriteLine($"Emp 2: {IsEligibleForBonus(true, 1, 5)}");
    }
}
""",
                    """
using System;

class Program
{
    static bool IsEligibleForBonus(bool isActive, int yearsExp, int rating) =>
        isActive && yearsExp >= 2 && rating >= 3;

    static void Main()
    {
        Console.WriteLine($"Emp 1: {IsEligibleForBonus(true, 3, 4)}");
        Console.WriteLine($"Emp 2: {IsEligibleForBonus(true, 1, 5)}");
    }
}
""",
                    "Emp 1: True\nEmp 2: False",
                    "`static bool IsEligibleForBonus(bool isActive, int yearsExp, int rating) => isActive && yearsExp >= 2 && rating >= 3;` likhein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 1
                Question("Boolean predicate method (`IsValid`, `CanLogin`) ko best design mein kaisa hona chahiye?",
                    "Pure predicate methods (no unexpected DB/Console side effects) predictable aur unit-testable hoti hain.",
                    1,
                    ("Pure (no side effects) aur `Is*`/`Has*`/`Can*` se named", true),
                    ("Har call par database delete karne wala", false),
                    ("Hamesha `void` return type wala", false),
                    ("Global mutable variables overwrite karne wala", false)),
                // Pos 2
                Question("`static bool IsEven(int n) => n % 2 == 0;` syntax kya kehlata hai?",
                    "Single-expression arrow `=>` method ko expression-bodied member kehte hain.",
                    2,
                    ("Lambda loop", false),
                    ("Expression-bodied method", true),
                    ("Recursive constructor", false),
                    ("Nullable cast", false)),
                // Pos 3
                Question("`if (x > 10) return true; else return false;` ka cleanest replacement kya hai?",
                    "Comparison expression `x > 10` already `bool` hai — seedha return karein.",
                    3,
                    ("return x = 10;", false),
                    ("return (x > 10) ? true : false;", false),
                    ("return x > 10;", true),
                    ("return x;", false))
            }
        },

        // ============================================================
        // 10. Practical Code Challenge – User Login & Access Eligibility
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 10,
            Title = "Practical Code Challenge – User Login & Access Eligibility",
            Slug = "csharp-boolean-login-challenge",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 35,
            ShortSummary = "Module 08 capstone: reusable Boolean methods se User Login & Access Eligibility Checker (4 deterministic test cases).",
            LearningObjectivesJson = Json(new[]
            {
                "Reusable Boolean predicate methods (`CanAdminAccess`, `CanUserLogin`, `EvaluateAccess`) design karna.",
                "Sabhi 6 login/access business rules aur meaningful deny reasons implement karna.",
                "Real authentication security basics samajhna (no hardcoded secrets; password hashing & policy authorization in ASP.NET Core)."
            }),
            WhatIsConcept = "Yeh Module 08 ka **capstone challenge** hai jisme aap reusable Boolean methods ke saath ek complete **User Login & Access Eligibility Simulator** banate hain jo credentials validity, account status, email verification, aur admin role rules evaluate karta hai.",
            WhyWeNeedIt = "Real authentication/authorization pipelines bilkul isi Boolean rule flow par chalti hain — clear reusable predicates aur explicit deny reasons security aur debugging dono ko strong banate hain.",
            HinglishExplanation = "### Business Rules (Login & Access Eligibility Simulator)\nInputs: `username`, `isPasswordValid`, `isAccountActive`, `isEmailVerified`, `isAdmin`.\n1. **Blank username ya `!isPasswordValid`** → **`Denied: Invalid credentials`**\n2. **`!isAccountActive`** → **`Denied: Account is inactive`** *(normal aur admin dono blocked!)*\n3. **`isAdmin`** (valid credentials + active account) → **`Allowed: Admin Access`** *(email verification optional rule for admin check per spec!)*\n4. **Normal user (`!isAdmin`) with `!isEmailVerified`** → **`Denied: Email not verified`**\n5. **Normal user with valid credentials + active + verified email** → **`Allowed: Standard Login`**\n\n> **Security Disclaimer:** Yeh sirf **learning simulation** hai! Production ASP.NET Core mein **kabhi plaintext passwords store ya compare mat karein** — hamesha **ASP.NET Core Identity / salted PBKDF2/Argon2 hashing** aur `[Authorize]` policy-based authorization use karein.",
            EnglishTechnicalDefinition = "A simulated access-control engine implementing composable boolean predicates for credential validation, account state, email verification, and role precedence. Production systems must replace simulated flags with cryptographic password hashing and framework authorization policies.",
            SyntaxCode = """
static bool HasValidCredentials(string? user, bool isPasswordValid) =>
    !string.IsNullOrWhiteSpace(user) && isPasswordValid;

static bool CanAdminAccess(bool credsValid, bool isActive, bool isAdmin) =>
    credsValid && isActive && isAdmin;

static bool CanStandardAccess(bool credsValid, bool isActive, bool isEmailVerified) =>
    credsValid && isActive && isEmailVerified;
""",
            BasicExampleCode = """
using System;

class Program
{
    static bool HasValidCredentials(string? username, bool isPasswordValid) =>
        !string.IsNullOrWhiteSpace(username) && isPasswordValid;

    static string EvaluateAccess(string username, bool isPasswordValid, bool isActive, bool isEmailVerified, bool isAdmin)
    {
        if (!HasValidCredentials(username, isPasswordValid))
            return "Denied: Invalid credentials";
        if (!isActive)
            return "Denied: Account is inactive";
        if (isAdmin)
            return "Allowed: Admin Access";
        if (!isEmailVerified)
            return "Denied: Email not verified";
        return "Allowed: Standard Login";
    }

    static void Main()
    {
        // Case 1: Valid standard user (active + verified)
        Console.WriteLine(EvaluateAccess("neha", true, true, true, false));
        // Case 2: Invalid credentials
        Console.WriteLine(EvaluateAccess("neha", false, true, true, false));
        // Case 3: Inactive admin account (must be denied!)
        Console.WriteLine(EvaluateAccess("admin", true, false, true, true));
        // Case 4: Unverified standard user
        Console.WriteLine(EvaluateAccess("rohit", true, true, false, false));
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("HasValidCredentials(username, isPasswordValid)", "Reusable predicate: non-blank username AND valid password simulation flag."),
                Line("if (!isActive) return \"Denied: Account is inactive\";", "Rule 2 & 5: inactive account blocks both normal users and admins."),
                Line("if (isAdmin) return \"Allowed: Admin Access\";", "Rule 5: active admin with valid credentials gains access."),
                Line("if (!isEmailVerified) return \"Denied: Email not verified\";", "Rule 3: normal user must have verified email.")
            }),
            ExpectedOutput = "Allowed: Standard Login\nDenied: Invalid credentials\nDenied: Account is inactive\nDenied: Email not verified",
            HowItWorksInternally = "Each check short-circuits via early `return` in strict security precedence order: identity → account status → role/verification. No real secret or password is ever stored.",
            AspNetCoreUsage = "Real ASP.NET Core apps use ASP.NET Core Identity (`SignInManager.PasswordSignInAsync` verifying salted password hashes), JWT/cookie sessions, and `[Authorize(Policy = \"AdminOnly\")]`.",
            AspNetCoreCodeExample = """
// Production pattern (NOT hardcoded booleans):
// var result = await _signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Admin check ko isActive check se pehle rakhna", "if (isAdmin && isPasswordValid) return \"Allowed\";\nif (!isActive) return \"Denied\";", "if (!isActive) return \"Denied: Account is inactive\";\nif (isAdmin) return \"Allowed: Admin Access\";", "Inactive admin ko allow karna severe security vulnerability hai!")
            }),
            BestPracticesJson = Json(new[]
            {
                "Always check credentials and account-active status BEFORE role privileges.",
                "Never hardcode real passwords or secrets in source code.",
                "Keep authentication simulation clearly separated from production Identity/hashing."
            }),
            QuickNotesJson = Json(new[]
            {
                "Simulation only — production uses salted password hashing + Identity.",
                "Order: Credentials → Active → Admin → Email Verified → Standard Login."
            }),
            Summary = "Is capstone mein aapne reusable Boolean predicate methods aur strict security check order ke saath 4-case login eligibility simulator banaya.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static bool CanAdminAccess(bool pwdValid, bool active, bool isAdmin) =>
        pwdValid && active && isAdmin;

    static void Main()
    {
        Console.WriteLine($"Active Admin: {CanAdminAccess(true, true, true)}");
        Console.WriteLine($"Inactive Admin: {CanAdminAccess(true, false, true)}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Test Cases 1 & 2: Standard Login vs Invalid Credentials", "Authentication", "Valid active verified user allowed; invalid password denied.", """
using System;

class Program
{
    static string EvaluateAccess(string username, bool isPasswordValid, bool isActive, bool isEmailVerified, bool isAdmin)
    {
        if (string.IsNullOrWhiteSpace(username) || !isPasswordValid) return "Denied: Invalid credentials";
        if (!isActive) return "Denied: Account is inactive";
        if (isAdmin) return "Allowed: Admin Access";
        if (!isEmailVerified) return "Denied: Email not verified";
        return "Allowed: Standard Login";
    }

    static void Main()
    {
        Console.WriteLine($"Case 1: {EvaluateAccess("ananya", true, true, true, false)}");
        Console.WriteLine($"Case 2: {EvaluateAccess("ananya", false, true, true, false)}");
    }
}
""", "Case 1: Allowed: Standard Login\nCase 2: Denied: Invalid credentials", 1, true),
                Example("Test Case 3: Inactive Account Blocks Normal & Admin", "Authentication", "Suspended/inactive account par standard user aur admin dono denied.", """
using System;

class Program
{
    static string EvaluateAccess(string username, bool isPasswordValid, bool isActive, bool isEmailVerified, bool isAdmin)
    {
        if (string.IsNullOrWhiteSpace(username) || !isPasswordValid) return "Denied: Invalid credentials";
        if (!isActive) return "Denied: Account is inactive";
        if (isAdmin) return "Allowed: Admin Access";
        if (!isEmailVerified) return "Denied: Email not verified";
        return "Allowed: Standard Login";
    }

    static void Main()
    {
        Console.WriteLine($"User Inactive: {EvaluateAccess("rohan", true, false, true, false)}");
        Console.WriteLine($"Admin Inactive: {EvaluateAccess("admin", true, false, true, true)}");
    }
}
""", "User Inactive: Denied: Account is inactive\nAdmin Inactive: Denied: Account is inactive", 2, true),
                Example("Test Case 4: Unverified Email (Standard vs Active Admin)", "Authentication", "Unverified normal user denied; active admin with valid credentials allowed.", """
using System;

class Program
{
    static string EvaluateAccess(string username, bool isPasswordValid, bool isActive, bool isEmailVerified, bool isAdmin)
    {
        if (string.IsNullOrWhiteSpace(username) || !isPasswordValid) return "Denied: Invalid credentials";
        if (!isActive) return "Denied: Account is inactive";
        if (isAdmin) return "Allowed: Admin Access";
        if (!isEmailVerified) return "Denied: Email not verified";
        return "Allowed: Standard Login";
    }

    static void Main()
    {
        Console.WriteLine($"Standard Unverified: {EvaluateAccess("meera", true, true, false, false)}");
        Console.WriteLine($"Admin Active: {EvaluateAccess("admin", true, true, false, true)}");
    }
}
""", "Standard Unverified: Denied: Email not verified\nAdmin Active: Allowed: Admin Access", 3, true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Build Complete User Login & Access Eligibility Checker",
                    "Reusable Boolean helper methods use karke `EvaluateAccess(username, isPasswordValid, isActive, isEmailVerified, isAdmin)` implement karein aur exact 4 test cases print karein:\n1. `(\"neha\", true, true, true, false)` → `Allowed: Standard Login`\n2. `(\"neha\", false, true, true, false)` → `Denied: Invalid credentials`\n3. `(\"admin\", true, false, true, true)` → `Denied: Account is inactive`\n4. `(\"rohit\", true, true, false, false)` → `Denied: Email not verified`",
                    """
using System;

class Program
{
    // Reusable boolean predicate methods aur EvaluateAccess yahan likhein

    static void Main()
    {
        // Exact 4 test cases run aur print karein
    }
}
""",
                    """
using System;

class Program
{
    static bool HasValidCredentials(string? username, bool isPasswordValid) =>
        !string.IsNullOrWhiteSpace(username) && isPasswordValid;

    static string EvaluateAccess(string username, bool isPasswordValid, bool isActive, bool isEmailVerified, bool isAdmin)
    {
        if (!HasValidCredentials(username, isPasswordValid))
            return "Denied: Invalid credentials";
        if (!isActive)
            return "Denied: Account is inactive";
        if (isAdmin)
            return "Allowed: Admin Access";
        if (!isEmailVerified)
            return "Denied: Email not verified";
        return "Allowed: Standard Login";
    }

    static void Main()
    {
        Console.WriteLine(EvaluateAccess("neha", true, true, true, false));
        Console.WriteLine(EvaluateAccess("neha", false, true, true, false));
        Console.WriteLine(EvaluateAccess("admin", true, false, true, true));
        Console.WriteLine(EvaluateAccess("rohit", true, true, false, false));
    }
}
""",
                    "Allowed: Standard Login\nDenied: Invalid credentials\nDenied: Account is inactive\nDenied: Email not verified",
                    "Check order rakhein: `HasValidCredentials` → `isActive` → `isAdmin` → `isEmailVerified` → Standard Login.",
                    1,
                    30,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 4
                Question("Is capstone spec ke hisaab se agar `isAdmin = true`, `isPasswordValid = true`, aur `isActive = false` ho, to kya hona chahiye?",
                    "Account inactive hone par admin aur normal user dono ko deny kiya jaana chahiye.",
                    1,
                    ("Allowed: Admin Access", false),
                    ("Allowed: Standard Login", false),
                    ("Skip check", false),
                    ("Denied: Account is inactive", true)),
                // Pos 1
                Question("Real ASP.NET Core production authentication mein hardcoded passwords/boolean flags ki jagah kya use karna chahiye?",
                    "Production auth mein salted cryptographic password hashing (ASP.NET Core Identity / PBKDF2 / Argon2) aur policy-based authorization zaroori hai.",
                    2,
                    ("Salted password hashing (Identity/PBKDF2/Argon2) aur `[Authorize]` policies", true),
                    ("Plaintext passwords SQL table mein", false),
                    ("Client-side JavaScript boolean flag", false),
                    ("Static global `bool isLoggedIn`", false)),
                // Pos 2
                Question("Access evaluation mein kaunsa precedence order safest hai?",
                    "Pehle credentials validate hon, phir account active check ho, uske baad role aur email verification.",
                    3,
                    ("Admin check → Email check → Password check", false),
                    ("Credentials → Account Active → Role/Email Verification", true),
                    ("Email check → Admin check → Password check", false),
                    ("Order se koi farak nahi padta", false))
            }
        }
    };
}
