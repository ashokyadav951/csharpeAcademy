using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

/// <summary>
/// Module 07: C# If...Else (Conditional Statements) — Part 1 (Lessons 1–5).
/// Covers Introduction to Conditional Statements, if, if-else, else-if ladder, and nested if.
/// Every lesson has 3 runnable examples, 1 graded exercise, and 3 balanced quiz questions.
/// All decimal outputs use CultureInfo.InvariantCulture for locale independence.
/// </summary>
public static class Module07IfElsePart1Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // 1. Introduction to Conditional Statements
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 1,
            Title = "Introduction to Conditional Statements",
            Slug = "csharp-conditional-statements-introduction",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Decision-making in C#: Boolean expressions se program flow control karna seekhein.",
            LearningObjectivesJson = Json(new[]
            {
                "Samajhna ki conditional statements kya hote hain aur programs mein decisions kyun zaroori hain.",
                "Boolean expressions (`true` / `false`) ko control flow ke saath jodna.",
                "C# ke main branching constructs (`if`, `if-else`, `else-if`, nested `if`, ternary `?:`) ka overview lena."
            }),
            WhatIsConcept = "**Conditional statements** program ko situation ke hisaab se alag-alag code paths execute karne ki ability dete hain. Yeh ek **boolean condition** (`true` ya `false`) evaluate karke decide karte hain ki kaunsa block chalega.",
            WhyWeNeedIt = "Real-world software kabhi straight line mein nahi chalta. Login allow karna, discount apply karna, pass/fail check karna, aur insufficient balance reject karna — sab conditional logic par dependent hai.",
            HinglishExplanation = "Roz ki zindagi sochiye: *\"Agar baarish ho rahi hai, to umbrella le jao; warna mat le jao.\"* Programming mein bilkul yehi decision-making **conditional statements** se hoti hai!\n\nC# ke main conditional tools:\n- **`if`** → sirf condition `true` hone par block chalao.\n- **`if-else`** → do paths mein se ek choose karo.\n- **`else if` ladder** → multiple sequential rules check karo (grades, tax slabs).\n- **Nested `if`** → ek decision ke andar doosra decision (auth → role check).\n- **Ternary (`?:`)** → simple two-way choice ek clean line mein.\n\nHar `if (...)` condition ka result **strictly `bool`** (`true` ya `false`) hona zaroori hai — C# mein `if (1)` ya `if (name)` jaisa syntax **compile error** deta hai!",
            EnglishTechnicalDefinition = "Conditional statements are control-flow constructs that evaluate boolean expressions at runtime to selectively execute one of multiple possible execution branches.",
            SyntaxCode = """
bool condition = amount > 1000;

if (condition)
{
    // Yeh block sirf tab chalega jab condition true ho
}
else
{
    // Yeh block tab chalega jab condition false ho
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        // Basic decision flag based on user login status
        bool isLoggedIn = true;

        if (isLoggedIn)
        {
            Console.WriteLine("Welcome to Dashboard!");
        }
        else
        {
            Console.WriteLine("Please login first.");
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("bool isLoggedIn = true;", "Boolean variable jo decision drive karega."),
                Line("if (isLoggedIn)", "Condition evaluate hoti hai; result `true` hai."),
                Line("Console.WriteLine(\"Welcome to Dashboard!\");", "Condition `true` hone par sirf `if` block execute hota hai."),
                Line("else { ... }", "`else` block skip ho jata hai.")
            }),
            ExpectedOutput = "Welcome to Dashboard!",
            HowItWorksInternally = "Compiler `if` condition ko IL branch instructions (`brfalse` / `brtrue`) mein compile karta hai. False hone par CPU seedha block ke end ya `else` label par jump kar deta hai.",
            AspNetCoreUsage = "Har ASP.NET Core controller action aur business service mein authorization checks, stock validation, aur HTTP status selection (`Ok()` vs `BadRequest()` vs `NotFound()`) conditional statements se hoti hai.",
            AspNetCoreCodeExample = """
if (!user.IsActive)
{
    return Forbid();
}
return Ok(profile);
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Non-boolean value ko if condition mein dalna", "int flag = 1;\nif (flag) { Console.WriteLine(\"Yes\"); }", "int flag = 1;\nif (flag == 1) { Console.WriteLine(\"Yes\"); }", "C# strongly-typed hai; `if (...)` sirf `bool` accept karta hai (CS0029).")
            }),
            BestPracticesJson = Json(new[]
            {
                "Boolean expressions ko clear positive variable names dein (jaise `isEligible`, `hasStock`).",
                "Decision paths likhne se pehle edge cases (zero, negative, null) sochein."
            }),
            QuickNotesJson = Json(new[]
            {
                "C# `if` strictly requires a `bool` expression.",
                "Use `if-else` for two paths, `else-if` for multiple ranges/rules."
            }),
            Summary = "Conditional statements boolean expressions evaluate karke software ko intelligent branching aur business rules execute karne ki power dete hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int age = 21;
        if (age >= 18)
        {
            Console.WriteLine("Eligible");
        }
        else
        {
            Console.WriteLine("Not Eligible");
        }
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Authentication Login Gate", "Authentication", "Active account flag ke basis par dashboard access ya block message print karna.", """
using System;

class Program
{
    static void Main()
    {
        // Account active status check
        bool isAccountActive = false;

        if (isAccountActive)
        {
            Console.WriteLine("Access Granted");
        }
        else
        {
            Console.WriteLine("Account Suspended");
        }
    }
}
""", "Account Suspended", 1, true),
                Example("E-Commerce Stock Check", "E-commerce", "Stock quantity zero se badi hone par order allow karna.", """
using System;

class Program
{
    static void Main()
    {
        int stock = 12;

        // Check availability before placing order
        if (stock > 0)
        {
            Console.WriteLine("In Stock - Order Allowed");
        }
        else
        {
            Console.WriteLine("Out of Stock");
        }
    }
}
""", "In Stock - Order Allowed", 2),
                Example("Student Pass Decision", "Student Results", "Passing threshold `40` ke against student marks evaluate karna.", """
using System;

class Program
{
    static void Main()
    {
        int marks = 67;
        bool passed = marks >= 40;

        if (passed)
        {
            Console.WriteLine("Result: PASS");
        }
        else
        {
            Console.WriteLine("Result: FAIL");
        }
    }
}
""", "Result: PASS", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Voting Eligibility Check",
                    "`age = 19` diya hai. Conditional statement use karke agar `age >= 18` ho to `Eligible to Vote` print karein, warna `Not Eligible`.",
                    """
using System;

class Program
{
    static void Main()
    {
        int age = 19;
        // if-else se eligibility print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int age = 19;

        if (age >= 18)
        {
            Console.WriteLine("Eligible to Vote");
        }
        else
        {
            Console.WriteLine("Not Eligible");
        }
    }
}
""",
                    "Eligible to Vote",
                    "`if (age >= 18)` condition likhein aur exact text `Eligible to Vote` print karein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 1
                Question("C# mein `if (...)` parenthesis ke andar kis type ka expression hona chahiye?",
                    "C# strongly typed language hai; `if` condition hamesha `bool` (`true` ya `false`) honi chahiye.",
                    1,
                    ("bool", true),
                    ("int (0 or 1)", false),
                    ("string", false),
                    ("object", false)),
                // Pos 2
                QuestionWithCode("Is code ka kya result hoga?",
                    "int active = 1;\nif (active) { Console.WriteLine(\"OK\"); }",
                    "`int` automatically `bool` mein convert nahi hota — C# compiler error (CS0029) deta hai.",
                    2,
                    ("Prints OK", false),
                    ("Compilation error (cannot convert int to bool)", true),
                    ("Prints nothing", false),
                    ("Runtime NullReferenceException", false)),
                // Pos 3
                Question("Conditional statements ka main purpose kya hota hai?",
                    "Conditions runtime par boolean result ke basis par execution branch choose karti hain.",
                    3,
                    ("Database table create karna", false),
                    ("Variables ko loop mein repeat karna", false),
                    ("Boolean condition ke basis par alag code path execute karna", true),
                    ("Memory garbage collect karna", false))
            }
        },

        // ============================================================
        // 2. C# if Statement
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 2,
            Title = "C# if Statement",
            Slug = "csharp-if-statement",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Single-branch `if` statement, guard checks, early warnings aur dangling semicolon/brace traps.",
            LearningObjectivesJson = Json(new[]
            {
                "Single-branch `if` statement ka clean syntax aur flow samajhna.",
                "Real-world warnings aur guard checks (`lowStock`, `highAmount`) likhna.",
                "`if (cond);` semicolon bug aur missing curly braces trap se bachna."
            }),
            WhatIsConcept = "`if` statement sabse simple conditional construct hai. Yeh ek condition check karta hai — agar **`true`** ho to block execute hota hai, warna silently skip hokar next statement chalta hai.",
            WhyWeNeedIt = "Kayi baar humein sirf exception/alert case handle karna hota hai — jaise low inventory alert bhejna, high-value transaction log karna, ya optional free-shipping message add karna.",
            HinglishExplanation = "Sochiye ATM par message: *\"Agar balance 1000 se kam ho, tabhi Low Balance Alert dikhao — warna kuch extra mat bolo.\"*\n\n```csharp\nif (balance < 1000m)\n{\n    Console.WriteLine(\"Low Balance Alert!\");\n}\n```\n\n**Do common syntax traps:**\n1. **`if (x > 5);`** ← semicolon lagane se `if` wahin khatam ho jata hai aur neeche wala block **hamesha** chalta hai!\n2. **Bina `{ }` braces ke multi-line code** ← sirf pehli line `if` ke andar hoti hai, doosri line hamesha chalegi. Hamesha curly braces `{ }` use karein!",
            EnglishTechnicalDefinition = "The C# if statement executes its controlled statement block only when the specified boolean condition evaluates to true; otherwise execution continues immediately after the block.",
            SyntaxCode = """
if (condition)
{
    // Executes only when condition is true
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        decimal cartTotal = 1500m;

        // Free shipping banner only when cart qualifies
        if (cartTotal >= 1000m)
        {
            Console.WriteLine("Free Shipping Unlocked!");
        }

        Console.WriteLine("Checkout Ready");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("decimal cartTotal = 1500m;", "Customer ka shopping cart subtotal."),
                Line("if (cartTotal >= 1000m)", "`1500 >= 1000` is `true`, so block enters."),
                Line("Console.WriteLine(\"Free Shipping Unlocked!\");", "Sirf qualifying orders ke liye print hota hai."),
                Line("Console.WriteLine(\"Checkout Ready\");", "`if` ke bahar hai, isliye hamesha print hota hai.")
            }),
            ExpectedOutput = "Free Shipping Unlocked!\nCheckout Ready",
            HowItWorksInternally = "IL mein condition evaluate hokar stack par boolean value (`0` ya `1`) aati hai; `brfalse` instruction false case mein seedha closing brace ke baad jump kar deti hai.",
            AspNetCoreUsage = "ASP.NET Core guard clauses mein early return (`if (dto is null) return BadRequest();`) code ko flat aur readable rakhta hai.",
            AspNetCoreCodeExample = """
if (order.TotalAmount <= 0)
{
    return BadRequest("Order amount must be positive.");
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("if condition ke baad semicolon lagana", "if (balance < 500);\n{\n    Console.WriteLine(\"Low Balance\");\n}", "if (balance < 500)\n{\n    Console.WriteLine(\"Low Balance\");\n}", "Semicolon empty statement bana deta hai, jis wajah se block hamesha execute hota hai."),
                Mistake("Multi-line if mein curly braces bhoolna", "if (isAdmin)\n    Console.WriteLine(\"Panel\");\n    Console.WriteLine(\"Delete Allowed\");", "if (isAdmin)\n{\n    Console.WriteLine(\"Panel\");\n    Console.WriteLine(\"Delete Allowed\");\n}", "Bina braces ke sirf pehli statement conditional hoti hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Single-line `if` mein bhi hamesha `{ }` braces lagayein — future edits safe rehte hain.",
                "Guard clauses (early `return`) se deep nesting avoid karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Never put `;` right after `if (condition)`.",
                "Code after the `if` block always executes."
            }),
            Summary = "Single-branch `if` optional actions, alerts aur guard clauses ke liye sabse clean conditional block hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int stock = 3;
        if (stock < 5)
        {
            Console.WriteLine("Reorder Needed");
        }
        Console.WriteLine($"Stock: {stock}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Banking High-Value Alert", "Banking", "Badi withdrawal amount (`>= 50000`) hone par fraud monitoring alert print karna.", """
using System;

class Program
{
    static void Main()
    {
        decimal withdrawal = 60000m;

        // Trigger alert only for high-value withdrawals
        if (withdrawal >= 50000m)
        {
            Console.WriteLine("Alert: High-value transaction flagged");
        }

        Console.WriteLine("Audit logged");
    }
}
""", "Alert: High-value transaction flagged\nAudit logged", 1, true),
                Example("Employee Attendance Late Notice", "Employee Management", "Late check-in minutes threshold cross hone par warning dikhana.", """
using System;

class Program
{
    static void Main()
    {
        int lateMinutes = 20;

        if (lateMinutes > 15)
        {
            Console.WriteLine("Notice: Marked Late");
        }

        Console.WriteLine("Attendance Recorded");
    }
}
""", "Notice: Marked Late\nAttendance Recorded", 2),
                Example("False Condition Skips Block", "E-commerce", "Jab condition `false` ho, `if` block skip hota hai par aage ka code chalta hai.", """
using System;

class Program
{
    static void Main()
    {
        decimal orderTotal = 450m;

        if (orderTotal >= 1000m)
        {
            Console.WriteLine("Coupon Applied");
        }

        Console.WriteLine("Proceeding to Payment");
    }
}
""", "Proceeding to Payment", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Low Stock Alert Guard",
                    "`stock = 4` diya hai. Agar `stock < 5` ho to `Low Stock Alert` print karein, aur uske baad hamesha `Inventory Checked` print karein.",
                    """
using System;

class Program
{
    static void Main()
    {
        int stock = 4;
        // Single if guard + always-run message likhein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int stock = 4;

        if (stock < 5)
        {
            Console.WriteLine("Low Stock Alert");
        }

        Console.WriteLine("Inventory Checked");
    }
}
""",
                    "Low Stock Alert\nInventory Checked",
                    "`if (stock < 5)` ke andar `Low Stock Alert` aur bahar `Inventory Checked` print karein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 4
                QuestionWithCode("Is code ka exact output kya hoga?",
                    "int x = 2;\nif (x > 10);\n{\n    Console.WriteLine(\"Big\");\n}",
                    "Semicolon `;` ki wajah se `if` body empty ho jati hai aur `{ Console.WriteLine(\"Big\"); }` hamesha run hota hai!",
                    1,
                    ("Nothing printed", false),
                    ("Compilation error", false),
                    ("x is 2", false),
                    ("Big", true)),
                // Pos 1
                QuestionWithCode("Bina braces ke is code ka output kya hoga?",
                    "bool isVip = false;\nif (isVip)\n    Console.WriteLine(\"Gift\");\n    Console.WriteLine(\"Done\");",
                    "Sirf pehli line `if` se जुड़ी hai; `Done` `if` ke bahar hai isliye print hota hai.",
                    2,
                    ("Done", true),
                    ("Gift\nDone", false),
                    ("Nothing printed", false),
                    ("Compilation error", false)),
                // Pos 2
                Question("Single `if` statement mein agar condition `false` ho to kya hota hai?",
                    "`if` block skip ho jata hai aur execution seedha next statement par chala jata hai.",
                    3,
                    ("Program crash ho jata hai", false),
                    ("`if` block skip hota hai aur neeche ka code chalta hai", true),
                    ("Loop start ho jata hai", false),
                    ("Compiler error aata hai", false))
            }
        },

        // ============================================================
        // 3. C# if-else Statement
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 3,
            Title = "C# if-else Statement",
            Slug = "csharp-if-else-statement",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 20,
            ShortSummary = "Mutually exclusive two-way branching: balance check, order confirmation, aur student pass/fail.",
            LearningObjectivesJson = Json(new[]
            {
                "`if-else` se mutually exclusive do paths guarantee karna.",
                "Real boundary conditions (`>=` vs `>`) carefully handle karna.",
                "Redundant double `if` checks ki jagah clean `if-else` likhna."
            }),
            WhatIsConcept = "`if-else` statement exactly **do mutually exclusive branches** define karta hai: condition `true` ho to `if` block, `false` ho to `else` block — dono mein se hamesha **sirf ek** execute hota hai.",
            WhyWeNeedIt = "Business rules aksar binary hote hain: payment succeeded ya failed, withdrawal approved ya insufficient funds, student passed ya failed, even ya odd.",
            HinglishExplanation = "Jab aapke paas **exact 2 outcomes** hon, tab `if-else` perfect choice hai:\n- Withdrawal amount `<= balance` → **Approved**, warna → **Insufficient Balance**.\n- Marks `>= 40` → **PASS**, warna → **FAIL**.\n\n**`if-else` kyun better hai double `if` se?**\nDouble `if` mein condition do baar evaluate hoti hai aur boundary bug (`marks > 40` and `marks < 40` — `40` miss ho gaya!) ka risk hota hai. `if-else` guarantee karta hai ki ek path zaroor chalega!",
            EnglishTechnicalDefinition = "The if-else construct selects between exactly two mutually exclusive execution paths based on a single boolean evaluation, guaranteeing that precisely one branch executes.",
            SyntaxCode = """
if (condition)
{
    // True branch
}
else
{
    // False branch
}
""",
            BasicExampleCode = """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal balance = 2500.00m;
        decimal withdraw = 1800.00m;

        // Approve only if balance covers withdrawal
        if (withdraw <= balance)
        {
            balance -= withdraw;
            Console.WriteLine($"Approved | Remaining: {balance.ToString("F2", CultureInfo.InvariantCulture)}");
        }
        else
        {
            Console.WriteLine("Declined: Insufficient Funds");
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("if (withdraw <= balance)", "`<=` boundary inclusive hai: exact full balance withdrawal allowed hai."),
                Line("balance -= withdraw;", "Approved case mein hi balance deduct hota hai."),
                Line("else { ... }", "Insufficient balance case mein deduction nahi hota.")
            }),
            ExpectedOutput = "Approved | Remaining: 700.00",
            HowItWorksInternally = "True branch ke end par compiler unconditional `br` jump add karta hai taaki true block chalne ke baad `else` block skip ho jaye.",
            AspNetCoreUsage = "ASP.NET Core login/lookup endpoints mein resource milne par `Ok(entity)` aur na milne par `NotFound()` return karne ke liye `if-else` everyday pattern hai.",
            AspNetCoreCodeExample = """
if (employee is not null)
{
    return Ok(employee);
}
else
{
    return NotFound("Employee not found.");
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("else ke saath condition likhna", "if (age >= 18) { }\nelse (age < 18) { }", "if (age >= 18) { }\nelse { }", "`else` ke saath condition nahi lagti — doosri condition ke liye `else if` use karein."),
                Mistake("Exact boundary miss karna (`>` instead of `>=`)", "if (balance > withdraw) { /* fails when balance == withdraw */ }", "if (balance >= withdraw) { /* allows full withdrawal */ }", "Equal boundary case business rule ke hisaab se verify karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Exact binary choices ke liye do alag `if` ki jagah `if-else` use karein.",
                "Boundary values (`==` threshold) ko hamesha test karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Exactly ONE of `if` or `else` executes.",
                "`else` never takes a condition — use `else if`."
            }),
            Summary = "`if-else` clean binary branching deta hai jo missing boundary cases aur duplicate condition evaluations dono eliminate karta hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int marks = 40;
        if (marks >= 40)
        {
            Console.WriteLine("PASS");
        }
        else
        {
            Console.WriteLine("FAIL");
        }
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Banking Exact-Balance Boundary", "Banking", "Withdrawal jab exact balance ke barabar ho to `>=` approved allow karta hai.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal balance = 1000.00m;
        decimal withdraw = 1000.00m;

        // Exact balance withdrawal should succeed
        if (balance >= withdraw)
        {
            balance -= withdraw;
            Console.WriteLine($"Withdrawn | Balance: {balance.ToString("F2", CultureInfo.InvariantCulture)}");
        }
        else
        {
            Console.WriteLine("Insufficient Balance");
        }
    }
}
""", "Withdrawn | Balance: 0.00", 1, true),
                Example("E-Commerce Payment Confirmation", "E-commerce", "Payment success flag se order confirm ya retry message dikhana.", """
using System;

class Program
{
    static void Main()
    {
        bool paymentCaptured = false;

        if (paymentCaptured)
        {
            Console.WriteLine("Order Confirmed");
        }
        else
        {
            Console.WriteLine("Payment Failed - Retry Checkout");
        }
    }
}
""", "Payment Failed - Retry Checkout", 2),
                Example("Student Even/Odd Roll Batch", "Student Results", "Roll number parity (`% 2 == 0`) se Lab A ya Lab B assign karna.", """
using System;

class Program
{
    static void Main()
    {
        int rollNo = 17;

        if (rollNo % 2 == 0)
        {
            Console.WriteLine("Assigned: Lab A");
        }
        else
        {
            Console.WriteLine("Assigned: Lab B");
        }
    }
}
""", "Assigned: Lab B", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Bank Withdrawal Approval",
                    "`balance = 1200.00m` aur `withdraw = 1500.00m` diye hain. Agar `balance >= withdraw` ho to `Approved` print karein, warna `Declined: Insufficient Funds`.",
                    """
using System;

class Program
{
    static void Main()
    {
        decimal balance = 1200.00m;
        decimal withdraw = 1500.00m;

        // if-else approval logic likhein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        decimal balance = 1200.00m;
        decimal withdraw = 1500.00m;

        if (balance >= withdraw)
        {
            Console.WriteLine("Approved");
        }
        else
        {
            Console.WriteLine("Declined: Insufficient Funds");
        }
    }
}
""",
                    "Declined: Insufficient Funds",
                    "`if (balance >= withdraw)` aur `else` block use karein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 3
                Question("`if-else` statement mein kya guarantee hoti hai?",
                    "`if-else` mein dono blocks mutually exclusive hote hain — exact 1 block execute hota hai.",
                    1,
                    ("Dono blocks execute hote hain", false),
                    ("Koi block execute nahi hota", false),
                    ("Dono mein se exact ek block execute hota hai", true),
                    ("Sirf integer comparisons allowed hain", false)),
                // Pos 4
                Question("Inmein se kaunsa syntax invalid hai?",
                    "`else` keyword condition accept nahi karta; doosri condition ke liye `else if` likhna padta hai.",
                    2,
                    ("if (a > b) { }", false),
                    ("if (a > b) { } else { }", false),
                    ("if (a > b) { } else if (a == b) { }", false),
                    ("if (a > b) { } else (a < b) { }", true)),
                // Pos 1
                QuestionWithCode("Is code ka exact output kya hoga?",
                    "int marks = 40;\nif (marks > 40) Console.WriteLine(\"PASS\");\nelse Console.WriteLine(\"FAIL\");",
                    "`>` strict greater-than hai, isliye `40 > 40` is `false` → `FAIL` print hota hai (boundary bug example!).",
                    3,
                    ("FAIL", true),
                    ("PASS", false),
                    ("Nothing", false),
                    ("Compilation error", false))
            }
        },

        // ============================================================
        // 4. C# else-if Ladder
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 4,
            Title = "C# else-if Ladder",
            Slug = "csharp-else-if-ladder",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 20,
            ShortSummary = "Sequential multi-condition evaluation: student grades, tax slabs, aur shipping tiers.",
            LearningObjectivesJson = Json(new[]
            {
                "Multiple mutually exclusive rules ko `if / else if / else` ladder mein likhna.",
                "Condition ordering (highest-to-lowest ya lowest-to-highest) kyun critical hai samajhna.",
                "Final `else` fallback se unexpected values safely catch karna."
            }),
            WhatIsConcept = "`else-if` ladder kayi conditions ko **top-to-bottom** sequence mein check karta hai. Jaise hi **pehli condition `true`** milti hai, sirf uska block execute hota hai aur baaki poori ladder skip ho jaati hai!",
            WhyWeNeedIt = "Real systems mein aksar 3+ tiers hote hain — student grade bands (`A`, `B`, `C`, `F`), income tax slabs, delivery speed charges, aur employee bonus tiers.",
            HinglishExplanation = "Grading rules dekhiye — **order sabse important hai**:\n- Galat order ❌: `if (marks >= 40)` pehle rakh diya, to `95` marks par bhi **`D` (Pass)** mil jayega kyunki `95 >= 40` pehle `true` ho gaya!\n- Sahi order ✅: **Highest threshold se start karein**: `>= 90` → `A`, `>= 75` → `B`, `>= 60` → `C`, `>= 40` → `D`, `else` → `F`!\n\nHar `else if` pichhle checks fail hone ke baad hi run hota hai — isse code short, fast aur bug-free banta hai.",
            EnglishTechnicalDefinition = "An else-if ladder chains multiple boolean predicates evaluated strictly top-to-bottom; the first matching branch executes and short-circuits evaluation of all remaining branches.",
            SyntaxCode = """
if (marks >= 90)      { grade = "A"; }
else if (marks >= 75) { grade = "B"; }
else if (marks >= 60) { grade = "C"; }
else if (marks >= 40) { grade = "D"; }
else                  { grade = "F"; }
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int marks = 82;
        string grade;

        // Evaluate strictly from highest band downward
        if (marks < 0 || marks > 100)
        {
            grade = "Invalid";
        }
        else if (marks >= 90)
        {
            grade = "A";
        }
        else if (marks >= 75)
        {
            grade = "B";
        }
        else if (marks >= 60)
        {
            grade = "C";
        }
        else if (marks >= 40)
        {
            grade = "D";
        }
        else
        {
            grade = "F";
        }

        Console.WriteLine($"Marks: {marks} -> Grade: {grade}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("if (marks < 0 || marks > 100)", "Invalid out-of-range marks sabse pehle reject hote hain."),
                Line("else if (marks >= 90)", "`82 >= 90` false hai, next rung check hoga."),
                Line("else if (marks >= 75)", "`82 >= 75` true! `grade = \"B\"` aur baaki ladder skip.")
            }),
            ExpectedOutput = "Marks: 82 -> Grade: B",
            HowItWorksInternally = "Sequential conditional branches first-match-wins semantics follow karte hain. Once a branch matches, execution jumps straight past the final `else` closing brace.",
            AspNetCoreUsage = "ASP.NET Core shipping fee estimators, loyalty tier calculators, aur rate-plan pricing services ordered `else-if` ladders use karti hain (ya C# switch expressions jab sirf single value match ho).",
            AspNetCoreCodeExample = """
decimal fee = subtotal >= 1000m ? 0m : subtotal >= 500m ? 49m : 99m;
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Broad condition ko specific se pehle rakhna", "if (marks >= 40) grade = \"D\";\nelse if (marks >= 90) grade = \"A\";", "if (marks >= 90) grade = \"A\";\nelse if (marks >= 40) grade = \"D\";", "`95 >= 40` pehle true hokar `A` grade ko unreachable bana deta hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Out-of-range/invalid input guard ladder ke top par rakhein.",
                "Ranges ko consistently descending (`>= 90`, `>= 75`, ...) ya ascending order mein likhein.",
                "Hamesha ek clear fallback `else` rakhein."
            }),
            QuickNotesJson = Json(new[]
            {
                "First matching branch wins; remaining branches are skipped.",
                "Order matters: narrow/high thresholds come before broad ones."
            }),
            Summary = "`else-if` ladders ordered multi-tier rules ko readable aur accurate tareeke se express karti hain jab invalid inputs top par guard kiye jayein.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int score = 78;
        if (score >= 90) Console.WriteLine("A");
        else if (score >= 75) Console.WriteLine("B");
        else Console.WriteLine("C");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("E-Commerce Shipping Fee Tiers", "E-commerce", "Order value ke basis par shipping charge decide karna.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal orderTotal = 650m;
        decimal shipping;

        if (orderTotal >= 1000m)
        {
            shipping = 0m;
        }
        else if (orderTotal >= 500m)
        {
            shipping = 49m;
        }
        else
        {
            shipping = 99m;
        }

        Console.WriteLine($"Shipping: {shipping.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""", "Shipping: 49.00", 1, true),
                Example("Banking Credit Score Band", "Banking", "Credit score range ko Risk Tier mein map karna.", """
using System;

class Program
{
    static void Main()
    {
        int creditScore = 740;
        string tier;

        if (creditScore >= 750)
        {
            tier = "Excellent";
        }
        else if (creditScore >= 700)
        {
            tier = "Good";
        }
        else if (creditScore >= 650)
        {
            tier = "Fair";
        }
        else
        {
            tier = "High Risk";
        }

        Console.WriteLine($"Credit Tier: {tier}");
    }
}
""", "Credit Tier: Good", 2),
                Example("Employee Bonus Tier", "Salary & Bonus", "Annual performance score se bonus percentage slab pick karna.", """
using System;

class Program
{
    static void Main()
    {
        int rating = 5;
        int bonusPercent;

        if (rating == 5)
        {
            bonusPercent = 20;
        }
        else if (rating == 4)
        {
            bonusPercent = 12;
        }
        else if (rating == 3)
        {
            bonusPercent = 5;
        }
        else
        {
            bonusPercent = 0;
        }

        Console.WriteLine($"Bonus: {bonusPercent}%");
    }
}
""", "Bonus: 20%", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Shipping Tier Calculator",
                    "`orderAmount = 1200m` diya hai. Ladder rules: `>= 1000` → `Shipping: Free`, `>= 500` → `Shipping: 49`, else `Shipping: 99`.",
                    """
using System;

class Program
{
    static void Main()
    {
        decimal orderAmount = 1200m;
        // else-if ladder se exact shipping message print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        decimal orderAmount = 1200m;

        if (orderAmount >= 1000m)
        {
            Console.WriteLine("Shipping: Free");
        }
        else if (orderAmount >= 500m)
        {
            Console.WriteLine("Shipping: 49");
        }
        else
        {
            Console.WriteLine("Shipping: 99");
        }
    }
}
""",
                    "Shipping: Free",
                    "Highest threshold (`>= 1000m`) sabse upar rakhein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 2
                QuestionWithCode("Is ladder ka galat order kya output dega?",
                    "int m = 95;\nif (m >= 40) Console.WriteLine(\"D\");\nelse if (m >= 90) Console.WriteLine(\"A\");",
                    "`95 >= 40` pehle hi `true` ho gaya, isliye `D` print hota hai aur `>= 90` kabhi check nahi hota!",
                    1,
                    ("A", false),
                    ("D", true),
                    ("D\nA", false),
                    ("Compilation error", false)),
                // Pos 3
                Question("`else-if` ladder mein pehli condition `true` milne ke baad kya hota hai?",
                    "First-match-wins: baaki `else if` aur `else` branches skip ho jaati hain.",
                    2,
                    ("Saari conditions phir bhi check hoti hain", false),
                    ("Last `else` hamesha run hota hai", false),
                    ("Baaki saari branches skip ho jaati hain", true),
                    ("Program restart hota hai", false)),
                // Pos 4
                Question("Invalid values (e.g. marks `< 0` ya `> 100`) kahan check karni chahiye?",
                    "Validation guard ladder ke sabse top par hona chahiye taaki invalid data grade rules mein na jaye.",
                    3,
                    ("Ladder ke end mein `else` ke baad", false),
                    ("Check karne ki zaroorat nahi", false),
                    ("Sirf `marks == 0` par", false),
                    ("Ladder ke sabse top par pehle `if` mein", true))
            }
        },

        // ============================================================
        // 5. Nested if Statements
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 5,
            Title = "Nested if Statements",
            Slug = "csharp-nested-if",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 25,
            ShortSummary = "Ek condition ke andar doosri condition: Authentication → Role check, aur Loan eligibility pipelines.",
            LearningObjectivesJson = Json(new[]
            {
                "Nested `if` statements ko cleanly indent aur structure karna.",
                "Multi-step decision trees (Login → Active → Admin; Age → Income → Credit Score) model karna.",
                "Deep nesting (arrow code) ko guard clauses ya `&&` se kab simplify karna chahiye samajhna."
            }),
            WhatIsConcept = "Jab ek `if` ya `else` block ke andar doosra `if` statement likha jaye, to usse **nested `if`** kehte hain. Inner condition sirf tab evaluate hoti hai jab outer condition `true` ho.",
            WhyWeNeedIt = "Step-by-step checks mein aapko alag-alag failure messages chahiye hote hain: *\"Login failed\"* vs *\"Account inactive\"* vs *\"Admin permission required\"* — single combined `&&` yeh distinction kho deta hai.",
            HinglishExplanation = "ATM flow bilkul nested `if` hai:\n1. **Outer `if`:** PIN sahi hai? → Agar nahi, seedha `Invalid PIN`.\n2. **Inner `if`:** Balance sufficient hai? → Agar nahi, `Insufficient Balance`.\n3. **Deep rule:** Daily limit cross nahi hui? → `Dispense Cash`!\n\n**Readability Rule:** 2 levels tak nested `if` clear hota hai. Agar 4–5 levels deep ho jaye (*arrow code* `>>>>`), to **early return guard clauses** se flat karein!",
            EnglishTechnicalDefinition = "A nested if statement places one conditional statement inside another branch, enabling hierarchical validation where inner checks execute only if outer preconditions hold.",
            SyntaxCode = """
if (isAuthenticated)
{
    if (role == "Admin")
    {
        Console.WriteLine("Admin Panel");
    }
    else
    {
        Console.WriteLine("Standard Dashboard");
    }
}
else
{
    Console.WriteLine("Please Login");
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        bool isLoggedIn = true;
        bool isAdmin = false;

        // First verify login, then check authorization role
        if (isLoggedIn)
        {
            if (isAdmin)
            {
                Console.WriteLine("Access: Admin Console");
            }
            else
            {
                Console.WriteLine("Access: User Dashboard");
            }
        }
        else
        {
            Console.WriteLine("Access Denied: Please Login");
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("if (isLoggedIn)", "Authentication check pehle run hota hai."),
                Line("if (isAdmin)", "Role check sirf authenticated users ke liye run hota hai."),
                Line("else { Console.WriteLine(\"Access: User Dashboard\"); }", "Logged-in non-admin user ka exact message.")
            }),
            ExpectedOutput = "Access: User Dashboard",
            HowItWorksInternally = "Outer branch false hone par CPU inner condition ko evaluate hi nahi karta — expensive inner checks (DB lookups, policy checks) naturally skipped rehte hain.",
            AspNetCoreUsage = "ASP.NET Core middleware aur services mein nested validation alag HTTP responses (`401 Unauthorized` vs `403 Forbidden` vs `200 OK`) cleanly map karti hai.",
            AspNetCoreCodeExample = """
if (!isAuthenticated) return Unauthorized();
if (!isAdmin) return Forbid();
return Ok("Admin data");
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Dangling else confusion (missing braces)", "if (a)\n    if (b) Console.WriteLine(\"AB\");\nelse Console.WriteLine(\"Not A\");", "if (a)\n{\n    if (b) Console.WriteLine(\"AB\");\n}\nelse\n{\n    Console.WriteLine(\"Not A\");\n}", "Bina braces ke `else` hamesha nearest inner `if (b)` se judta hai, outer `if (a)` se nahi!")
            }),
            BestPracticesJson = Json(new[]
            {
                "Nested `if` mein hamesha explicit curly braces lagayein.",
                "3+ levels deep nesting ko early-return guard clauses se flatten karein.",
                "Har failure branch par specific actionable error message dein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Inner `if` runs only when outer `if` is `true`.",
                "Without braces, `else` binds to the closest `if`."
            }),
            Summary = "Nested `if` multi-stage workflows aur exact step-by-step error messages ke liye ideal hai jab proper braces aur clean depth maintain ki jaye.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int age = 25;
        decimal salary = 40000m;
        if (age >= 21)
        {
            if (salary >= 30000m)
                Console.WriteLine("Loan Approved");
            else
                Console.WriteLine("Low Salary");
        }
        else
        {
            Console.WriteLine("Underage");
        }
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Banking Loan Eligibility Tree", "Banking", "Age aur monthly income ke two-step nested validation se exact rejection reason batana.", """
using System;

class Program
{
    static void Main()
    {
        int age = 26;
        decimal monthlyIncome = 22000m;

        if (age >= 21)
        {
            if (monthlyIncome >= 25000m)
            {
                Console.WriteLine("Loan Approved");
            }
            else
            {
                Console.WriteLine("Rejected: Minimum income 25000 required");
            }
        }
        else
        {
            Console.WriteLine("Rejected: Minimum age 21 required");
        }
    }
}
""", "Rejected: Minimum income 25000 required", 1, true),
                Example("E-Commerce Express Delivery Check", "E-commerce", "Order stock aur prime membership nested check.", """
using System;

class Program
{
    static void Main()
    {
        bool inStock = true;
        bool isPrime = true;

        if (inStock)
        {
            if (isPrime)
            {
                Console.WriteLine("Same-Day Delivery");
            }
            else
            {
                Console.WriteLine("Standard 3-Day Delivery");
            }
        }
        else
        {
            Console.WriteLine("Item Out of Stock");
        }
    }
}
""", "Same-Day Delivery", 2),
                Example("Student Scholarship Qualification", "Student Results", "Passed student ke liye high marks hone par scholarship award karna.", """
using System;

class Program
{
    static void Main()
    {
        int marks = 91;
        bool feePaid = true;

        if (marks >= 85)
        {
            if (feePaid)
            {
                Console.WriteLine("Scholarship Granted");
            }
            else
            {
                Console.WriteLine("Pending Fee Clearance");
            }
        }
        else
        {
            Console.WriteLine("Not Eligible for Scholarship");
        }
    }
}
""", "Scholarship Granted", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Two-Step Admin Access Gate",
                    "`isLoggedIn = true`, `role = \"Admin\"` diye hain. Outer `if` check kare `isLoggedIn` (else `Please Login`). Inner `if` check kare `role == \"Admin\"` (`Admin Access`, else `User Access`).",
                    """
using System;

class Program
{
    static void Main()
    {
        bool isLoggedIn = true;
        string role = "Admin";

        // Nested if-else likhein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        bool isLoggedIn = true;
        string role = "Admin";

        if (isLoggedIn)
        {
            if (string.Equals(role, "Admin", StringComparison.Ordinal))
            {
                Console.WriteLine("Admin Access");
            }
            else
            {
                Console.WriteLine("User Access");
            }
        }
        else
        {
            Console.WriteLine("Please Login");
        }
    }
}
""",
                    "Admin Access",
                    "Outer `if (isLoggedIn)` ke andar inner `if (role == \"Admin\")` likhein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 1
                Question("Bina curly braces ke nested `if` mein `else` kis `if` ke saath bind hota hai?",
                    "Dangling-else rule: `else` hamesha nearest unmatched inner `if` se judta hai.",
                    1,
                    ("Nearest inner `if` se", true),
                    ("Sabse outer `if` se", false),
                    ("Pichhle `else if` se", false),
                    ("Kisi se nahi — syntax error", false)),
                // Pos 2
                Question("Single `&&` condition ke muqable nested `if` kab zyada useful hota hai?",
                    "Alag step-by-step error/rejection reasons dene ke liye nested `if` best hota hai.",
                    2,
                    ("Jab sirf ek boolean check ho", false),
                    ("Jab har failed step par alag specific message/action chahiye", true),
                    ("Jab program ko slow karna ho", false),
                    ("Jab loops skip karne hon", false)),
                // Pos 3
                Question("4–5 levels deep nested `if` (*arrow code*) ko clean banane ka best refactor kya hai?",
                    "Early-return guard clauses code ko flat, shallow aur easy-to-read bana dete hain.",
                    3,
                    ("Zyada global variables add karna", false),
                    ("Saari lines ek line mein likhna", false),
                    ("Early-return guard clauses se flatten karna", true),
                    ("Braces remove karna", false))
            }
        }
    };
}
