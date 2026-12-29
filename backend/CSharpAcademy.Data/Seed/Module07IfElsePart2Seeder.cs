using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

/// <summary>
/// Module 07: C# If...Else (Conditional Statements) — Part 2 (Lessons 6–10).
/// Covers Comparison Operators in Conditions, Logical Operators in Conditions,
/// Ternary Operator (using unique slug csharp-ternary-operator-conditions to preserve M05 LessonId 50),
/// Real-Life Conditional Logic, and the Employee Salary &amp; Bonus Calculator capstone challenge.
/// Balanced quiz positions combine with Part 1 for exact 8/8/7/7 distribution across 30 questions.
/// </summary>
public static class Module07IfElsePart2Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // 6. Comparison Operators in Conditions
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 6,
            Title = "Comparison Operators in Conditions",
            Slug = "csharp-comparison-conditions",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 20,
            ShortSummary = "==, !=, >, <, >=, <= ko conditional boundaries, string equality aur decimal checks mein accurately use karna.",
            LearningObjectivesJson = Json(new[]
            {
                "Sabhi 6 comparison operators (`==`, `!=`, `>`, `<`, `>=`, `<=`) ko `if` conditions mein accurately apply karna.",
                "Inclusive (`>=`, `<=`) vs exclusive (`>`, `<`) boundary bugs identify aur fix karna.",
                "Floating-point (`double`) equality trap aur case-safe `string.Equals` comparison samajhna."
            }),
            WhatIsConcept = "Comparison (relational) operators do values compare karke **`bool`** (`true`/`false`) return karte hain — jo directly `if`, `else if`, aur `?:` conditions drive karta hai.",
            WhyWeNeedIt = "Business thresholds (`age >= 18`, `balance >= amount`, `attempts != maxAttempts`, `status == \"Paid\"`) bina exact relational checks ke off-by-one bugs create karte hain.",
            HinglishExplanation = "6 comparison operators yaad rakhein:\n- **`==`** equal hai? (`=` assign karta hai, **compare nahi!**)\n- **`!=`** equal nahi hai?\n- **`>` / `<`** strictly bada / chhota\n- **`>=` / `<=`** bada ya barabar / chhota ya barabar\n\n**Do classic bugs:**\n1. **`double` exact equality:** `0.1 + 0.2 == 0.3` **`False`** deta hai! Money ke liye `decimal` (`0.1m + 0.2m == 0.3m` → `True`) use karein.\n2. **Off-by-one:** Minimum passing marks `40` ke liye `marks >= 40` likhein, `marks > 40` nahi!",
            EnglishTechnicalDefinition = "Comparison operators evaluate equality or ordering between operands and yield a System.Boolean result suitable for conditional branching; exact monetary comparisons should use decimal rather than binary floating-point types.",
            SyntaxCode = """
bool equal = a == b;
bool notEqual = status != "Cancelled";
bool withinRange = qty >= 1 && qty <= 10;
bool exactMoney = (0.1m + 0.2m) == 0.3m; // true
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int orderQty = 5;
        decimal priceA = 0.1m + 0.2m;
        decimal expected = 0.3m;

        if (orderQty >= 1 && orderQty <= 10)
        {
            Console.WriteLine("Valid Order Quantity");
        }

        if (priceA == expected)
        {
            Console.WriteLine("Decimal Match: Exact");
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("orderQty >= 1 && orderQty <= 10", "Inclusive boundaries allow `1` through `10`."),
                Line("decimal priceA = 0.1m + 0.2m;", "Exact base-10 arithmetic avoids binary float rounding noise."),
                Line("if (priceA == expected)", "Evaluates `True` cleanly for `decimal`.")
            }),
            ExpectedOutput = "Valid Order Quantity\nDecimal Match: Exact",
            HowItWorksInternally = "Primitive numeric comparisons map to single CPU compare instructions (`ceq`, `cgt`, `clt` in IL). `decimal` uses exact 128-bit base-10 operator overloads.",
            AspNetCoreUsage = "API filters (`minPrice <= price`), optimistic status guards (`order.Status != OrderStatus.Shipped`), aur pagination checks relational operators se hi likhe jaate hain.",
            AspNetCoreCodeExample = """
if (order.Status != "Pending")
{
    return Conflict("Only pending orders can be cancelled.");
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Double floating-point ko == se compare karna", "if (0.1 + 0.2 == 0.3) Console.WriteLine(\"Same\");", "if (0.1m + 0.2m == 0.3m) Console.WriteLine(\"Same\");", "`0.1 + 0.2` binary float mein `0.30000000000000004` hota hai, isliye `==` fail ho jata hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Financial amounts ke liye hamesha `decimal` compare karein.",
                "Strings case-insensitively compare karne ke liye `string.Equals(a, b, StringComparison.OrdinalIgnoreCase)` use karein.",
                "Minimum/maximum inclusive boundaries (`>=`, `<=`) unit tests se verify karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`==` compares; `=` assigns.",
                "`0.1 + 0.2 == 0.3` is `False`; `0.1m + 0.2m == 0.3m` is `True`."
            }),
            Summary = "Sahi comparison operator aur data type (`decimal` for money, `OrdinalIgnoreCase` for keys) boundary aur precision bugs prevent karta hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine($"double: {0.1 + 0.2 == 0.3}");
        Console.WriteLine($"decimal: {0.1m + 0.2m == 0.3m}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("E-Commerce Order Cancellation Guard", "E-commerce", "`!=` check se sirf `Pending` orders cancel hone dena.", """
using System;

class Program
{
    static void Main()
    {
        string orderStatus = "Shipped";

        if (!string.Equals(orderStatus, "Pending", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Cannot cancel shipped order");
        }
        else
        {
            Console.WriteLine("Order Cancelled");
        }
    }
}
""", "Cannot cancel shipped order", 1, true),
                Example("Double vs Decimal Equality Check", "Banking", "Financial comparison mein `double` failure aur `decimal` exact match demonstrate karna.", """
using System;

class Program
{
    static void Main()
    {
        bool doubleEqual = (0.1 + 0.2) == 0.3;
        bool decimalEqual = (0.1m + 0.2m) == 0.3m;

        Console.WriteLine($"Double == : {doubleEqual}");
        Console.WriteLine($"Decimal == : {decimalEqual}");
    }
}
""", "Double == : False\nDecimal == : True", 2, true),
                Example("Student Inclusive Boundary Check", "Student Results", "Distinction threshold `>= 75` exact boundary test.", """
using System;

class Program
{
    static void Main()
    {
        int marks = 75;

        if (marks >= 75)
        {
            Console.WriteLine("Distinction Achieved");
        }
        else
        {
            Console.WriteLine("Regular Pass");
        }
    }
}
""", "Distinction Achieved", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Order Status & Minimum Amount Check",
                    "`status = \"Pending\"` aur `amount = 500m` diye hain. Agar `status` `Pending` (case-insensitive) ho aur `amount >= 500m` ho to `Ready to Dispatch` print karein, warna `On Hold`.",
                    """
using System;

class Program
{
    static void Main()
    {
        string status = "Pending";
        decimal amount = 500m;

        // Comparison check likhein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        string status = "Pending";
        decimal amount = 500m;

        if (string.Equals(status, "Pending", StringComparison.OrdinalIgnoreCase) && amount >= 500m)
        {
            Console.WriteLine("Ready to Dispatch");
        }
        else
        {
            Console.WriteLine("On Hold");
        }
    }
}
""",
                    "Ready to Dispatch",
                    "`string.Equals(status, \"Pending\", StringComparison.OrdinalIgnoreCase)` aur `amount >= 500m` combine karein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 4
                QuestionWithCode("Is expression ka exact output kya hoga?",
                    "Console.WriteLine(0.1 + 0.2 == 0.3);",
                    "Binary `double` representation precision error ki wajah se `0.1 + 0.2` exact `0.3` nahi hota — output `False` hai.",
                    1,
                    ("True", false),
                    ("0.3", false),
                    ("Compilation error", false),
                    ("False", true)),
                // Pos 1
                Question("Minimum passing marks `40` (40 included) check karne ke liye kaunsa operator sahi hai?",
                    "`>=` inclusive operator hai jo `40` aur usse upar sabko pass karta hai.",
                    2,
                    ("marks >= 40", true),
                    ("marks > 40", false),
                    ("marks == 40", false),
                    ("marks != 40", false)),
                // Pos 2
                Question("Do strings `\"Paid\"` aur `\"paid\"` ko culture-safe aur allocation-free compare karne ka best tareeka?",
                    "`string.Equals` with `StringComparison.OrdinalIgnoreCase` safe aur fast hai.",
                    3,
                    ("a = b", false),
                    ("string.Equals(a, b, StringComparison.OrdinalIgnoreCase)", true),
                    ("a.Length == b.Length", false),
                    ("a != b", false))
            }
        },

        // ============================================================
        // 7. Logical Operators in Conditions
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 7,
            Title = "Logical Operators in Conditions",
            Slug = "csharp-logical-conditions",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 25,
            ShortSummary = "&&, ||, !, short-circuit evaluation (null/zero guards), aur parentheses precedence rules.",
            LearningObjectivesJson = Json(new[]
            {
                "Multiple conditions ko `&&` (AND), `||` (OR), aur `!` (NOT) se safely combine karna.",
                "**Short-circuit evaluation** se `NullReferenceException` aur `DivideByZeroException` prevent karna.",
                "`&&` vs `||` precedence trap ko explicit parentheses se avoid karna."
            }),
            WhatIsConcept = "Logical operators multiple boolean conditions ko ek decision rule mein jodte hain: **`&&`** (dono true), **`||`** (kam se kam ek true), aur **`!`** (result invert).",
            WhyWeNeedIt = "Real authorization aur pricing rules single check par nahi chalti: *\"User active ho AND (Admin ho OR Manager ho) AND account locked na ho.\"*",
            HinglishExplanation = "Teen super-useful logical operators:\n- **`&&` (AND):** Sab conditions `true` hongi tabhi `true`. **Short-circuit:** pehli `false` mili to doosri **check hi nahi hoti!**\n- **`||` (OR):** Koi ek `true` ho to `true`. **Short-circuit:** pehli `true` mili to doosri **check hi nahi hoti!**\n- **`!` (NOT):** `true` ko `false` aur `false` ko `true` banata hai.\n\n**Golden Null/Zero Guard:**\n```csharp\nif (name != null && name.Length > 3) // Safe! null par Length call nahi hoga\nif (count != 0 && total / count > 50) // Safe! divide-by-zero nahi hoga\n```\n**Precedence trap:** `&&` pehle evaluate hota hai `||` se! Mix karte waqt **hamesha `( )` lagayein**.",
            EnglishTechnicalDefinition = "Conditional logical operators (&&, ||) combine boolean predicates using short-circuit evaluation, skipping right-hand evaluation once the outcome is determined. Precedence binds && tighter than ||.",
            SyntaxCode = """
if (isActive && (isAdmin || isManager) && !isLocked)
{
    // Authorized
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        bool isActive = true;
        bool isAdmin = false;
        bool isManager = true;
        bool isLocked = false;

        // Always group mixed && and || with explicit parentheses
        if (isActive && (isAdmin || isManager) && !isLocked)
        {
            Console.WriteLine("Access Granted");
        }
        else
        {
            Console.WriteLine("Access Denied");
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("(isAdmin || isManager)", "Parentheses ensure role OR evaluates before combining with `isActive`."),
                Line("!isLocked", "Negates `false` → `true`."),
                Line("isActive && ... && !isLocked", "Teeno parts `true` hone par `Access Granted`.")
            }),
            ExpectedOutput = "Access Granted",
            HowItWorksInternally = "Short-circuit operators branch immediately on the left operand (`brfalse` for `&&`, `brtrue` for `||`), preventing unnecessary work and protecting right-hand expressions from invalid dereferences or divisions.",
            AspNetCoreUsage = "ASP.NET Core policy handlers aur DTO validation logic short-circuit guards (`dto.Email != null && dto.Email.Contains('@')`) ke upar rely karti hai.",
            AspNetCoreCodeExample = """
if (user != null && user.IsActive && (user.Role == "Admin" || user.Role == "HR"))
{
    return Ok(payrollReport);
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Mixed && aur || mein parentheses bhoolna", "if (isActive && isAdmin || isManager) // Manager works even if inactive!", "if (isActive && (isAdmin || isManager))", "`&&` binds tighter than `||`, so inactive manager bhi allow ho jayega!"),
                Mistake("Null check ko right side mein rakhna", "if (name.Length > 0 && name != null) { }", "if (name != null && name.Length > 0) { }", "Left-to-right short-circuit sirf tab protect karega jab null check PEHLE ho.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Null aur zero checks hamesha `&&` ke LEFT side par rakhein.",
                "Mixed `&&` / `||` expressions mein hamesha explicit `( )` lagayein.",
                "Bahut lambe boolean expressions ko meaningful named `bool` variables mein split karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`&&` stops on first `false`; `||` stops on first `true`.",
                "`&&` has higher precedence than `||` — use parentheses."
            }),
            Summary = "Short-circuit logical operators (`&&`, `||`, `!`) complex business policies ko safe, crash-free aur concise banate hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        string? name = null;
        if (name != null && name.Length > 3)
            Console.WriteLine("Valid Name");
        else
            Console.WriteLine("Name Missing or Too Short");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Short-Circuit Null Guard", "Authentication", "Null username par crash kiye bina length safely validate karna.", """
using System;

class Program
{
    static void Main()
    {
        string? username = null;

        // Left side fails -> right side never executes (no NullReferenceException)
        if (username != null && username.Length >= 4)
        {
            Console.WriteLine("Valid Username");
        }
        else
        {
            Console.WriteLine("Invalid Username");
        }
    }
}
""", "Invalid Username", 1, true),
                Example("Authorization Precedence Demo", "Employee Management", "Inactive manager ko `(isAdmin || isManager)` grouping se block karna.", """
using System;

class Program
{
    static void Main()
    {
        bool isActive = false;
        bool isAdmin = false;
        bool isManager = true;

        bool allowedWrong = isActive && isAdmin || isManager;
        bool allowedRight = isActive && (isAdmin || isManager);

        Console.WriteLine($"Without (): {allowedWrong}");
        Console.WriteLine($"With (): {allowedRight}");
    }
}
""", "Without (): True\nWith (): False", 2, true),
                Example("Short-Circuit Divide-by-Zero Guard", "Student Results", "Subject count zero hone par average division safely skip karna.", """
using System;

class Program
{
    static void Main()
    {
        int totalMarks = 420;
        int subjects = 0;

        if (subjects > 0 && (totalMarks / subjects) >= 40)
        {
            Console.WriteLine("Passed Average");
        }
        else
        {
            Console.WriteLine("No Subjects Available");
        }
    }
}
""", "No Subjects Available", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Safe Role Authorization Check",
                    "`isActive = false`, `isAdmin = false`, `isManager = true` diye hain. Proper parentheses ke saath check karein ki user active ho AND (Admin ya Manager ho). Print `Authorized` ya `Denied`.",
                    """
using System;

class Program
{
    static void Main()
    {
        bool isActive = false;
        bool isAdmin = false;
        bool isManager = true;

        // Proper grouped logical condition likhein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        bool isActive = false;
        bool isAdmin = false;
        bool isManager = true;

        if (isActive && (isAdmin || isManager))
        {
            Console.WriteLine("Authorized");
        }
        else
        {
            Console.WriteLine("Denied");
        }
    }
}
""",
                    "Denied",
                    "`if (isActive && (isAdmin || isManager))` parentheses ke saath likhein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 3
                QuestionWithCode("Is code ka exact output kya hoga?",
                    "bool active = false;\nbool isAdmin = false;\nbool isManager = true;\nConsole.WriteLine(active && isAdmin || isManager);",
                    "`&&` precedence higher hai: `(false && false) || true` = `false || true` = **`True`**!",
                    1,
                    ("False", false),
                    ("Compilation error", false),
                    ("True", true),
                    ("Null", false)),
                // Pos 4
                Question("Null string par crash rokne ke liye sahi short-circuit order kaunsa hai?",
                    "Left side `s != null` false hone par `&&` right side (`s.Length > 0`) ko skip kar deta hai.",
                    2,
                    ("if (s.Length > 0 && s != null)", false),
                    ("if (s.Length > 0 || s != null)", false),
                    ("if (s != null || s.Length > 0)", false),
                    ("if (s != null && s.Length > 0)", true)),
                // Pos 1
                Question("`||` (OR) operator mein agar left operand `true` ho, to right operand ka kya hota hai?",
                    "Short-circuit rule: `||` ko pehla `true` milte hi final answer `true` confirm ho jata hai; right operand skip hota hai.",
                    3,
                    ("Skip ho jata hai (evaluate nahi hota)", true),
                    ("Hamesha evaluate hota hai", false),
                    ("Invert ho jata hai", false),
                    ("Exception throw karta hai", false))
            }
        },

        // ============================================================
        // 8. C# Ternary Operator (unique slug — preserves M05 LessonId 50!)
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 8,
            Title = "C# Ternary Operator",
            Slug = "csharp-ternary-operator-conditions",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 20,
            ShortSummary = "Short-hand if-else (`condition ? trueExpr : falseExpr`), compatible types aur nesting readability limits.",
            LearningObjectivesJson = Json(new[]
            {
                "Simple two-way value selection ko ternary operator `?:` se concise likhna.",
                "Dono branches ke return types compatible hone ka compile-time rule samajhna.",
                "Kab ternary use karein aur kab readable `if-else` / `else-if` better hai decide karna."
            }),
            WhatIsConcept = "**Ternary conditional operator (`?:`)** ek shorthand expression hai jo condition ke basis par do values mein se ek **return** karta hai: `condition ? valueIfTrue : valueIfFalse`.",
            WhyWeNeedIt = "Status labels (`\"Active\"` vs `\"Inactive\"`), pass/fail strings, aur simple shipping fee assignments ke liye 8-line `if-else` ki jagah 1 clean line super readable hoti hai.",
            HinglishExplanation = "Normal `if-else` **statement** hai (block chalata hai); **ternary `?:` ek expression** hai (value return karta hai)!\n\n```csharp\nstring label = isActive ? \"Active\" : \"Inactive\";\nstring result = marks >= 40 ? \"PASS\" : \"FAIL\";\n```\n\n**Rules:**\n1. Dono branches (`true` aur `false`) ke types **compatible** hone chahiye (`int` and `string` mix karoge to compile error!).\n2. **Deep nested ternary avoid karein** — 3+ tiers ho to `else-if` ya `switch` expression zyada readable hota hai.",
            EnglishTechnicalDefinition = "The conditional operator (?:) evaluates a boolean predicate and returns one of two type-compatible expressions; unlike if-else statements, it yields a value directly for assignment, arguments, or return expressions.",
            SyntaxCode = """
string status = isActive ? "Active" : "Inactive";
decimal shipping = total >= 1000m ? 0m : 50m;
""",
            BasicExampleCode = """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        int marks = 68;
        decimal cartTotal = 1250m;

        // Concise value assignments using ternary operator
        string result = marks >= 40 ? "PASS" : "FAIL";
        decimal shipping = cartTotal >= 1000m ? 0m : 49m;

        Console.WriteLine($"Result: {result}");
        Console.WriteLine($"Shipping: {shipping.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("marks >= 40 ? \"PASS\" : \"FAIL\"", "Condition `true` hai, isliye `\"PASS\"` return hota hai."),
                Line("cartTotal >= 1000m ? 0m : 49m", "Dono branch `decimal` type ki hain — exact match!")
            }),
            ExpectedOutput = "Result: PASS\nShipping: 0.00",
            HowItWorksInternally = "IL level par ternary bhi `brfalse` branch instruction mein compile hota hai, sirf evaluation stack par selected value chhod deta hai.",
            AspNetCoreUsage = "DTO projections, UI badge labels, aur API response formatting mein ternary operator clean one-line mappings deta hai.",
            AspNetCoreCodeExample = """
var dto = new EmployeeDto
{
    Name = emp.Name,
    StatusLabel = emp.IsActive ? "Active" : "Inactive"
};
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Incompatible branch types mix karna", "var value = isValid ? \"OK\" : 0;", "var value = isValid ? \"OK\" : \"Error\";", "CS0173: `string` aur `int` mein implicit common type nahi hota."),
                Mistake("Over-nested ternary likhna", "string g = m >= 90 ? \"A\" : m >= 75 ? \"B\" : m >= 60 ? \"C\" : \"F\";", "/* Use clean else-if ladder for 3+ tiers */", "Nested ternary read aur debug karna mushkil hota hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Sirf simple 2-way value selections ke liye ternary use karein.",
                "Multi-branch logic ya side-effect statements ke liye `if-else` use karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Syntax: `condition ? trueValue : falseValue`.",
                "Avoid nesting ternaries for 3+ conditions."
            }),
            Summary = "Ternary `?:` simple binary value selections ko concise aur expressive banata hai jab dono branch types compatible hon.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        bool isMember = true;
        int discount = isMember ? 15 : 5;
        Console.WriteLine($"Discount: {discount}%");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Employee Active Status Badge", "Employee Management", "Boolean flag ko readable UI status label mein map karna.", """
using System;

class Program
{
    static void Main()
    {
        bool isActive = false;
        string badge = isActive ? "Active" : "Inactive";
        Console.WriteLine($"Employee Status: {badge}");
    }
}
""", "Employee Status: Inactive", 1, true),
                Example("E-Commerce Member Discount", "E-commerce", "Member vs Guest discount percent inline calculate karna.", """
using System;

class Program
{
    static void Main()
    {
        bool isMember = true;
        int discountPercent = isMember ? 10 : 0;
        Console.WriteLine($"Discount: {discountPercent}%");
    }
}
""", "Discount: 10%", 2),
                Example("Banking Credit/Debit Label", "Banking", "Transaction amount sign se label aur formatted display banana.", """
using System;

class Program
{
    static void Main()
    {
        decimal delta = -450m;
        string txType = delta >= 0m ? "Credit" : "Debit";
        Console.WriteLine($"Type: {txType}");
    }
}
""", "Type: Debit", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Ternary Shipping Label",
                    "`orderTotal = 850m` diya hai. Single ternary operator se `shippingLabel` set karein: `>= 1000m` → `Free Shipping`, warna `Standard Shipping`. Print karein.",
                    """
using System;

class Program
{
    static void Main()
    {
        decimal orderTotal = 850m;
        // Ternary operator se shippingLabel assign aur print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        decimal orderTotal = 850m;
        string shippingLabel = orderTotal >= 1000m ? "Free Shipping" : "Standard Shipping";
        Console.WriteLine(shippingLabel);
    }
}
""",
                    "Standard Shipping",
                    "`orderTotal >= 1000m ? \"Free Shipping\" : \"Standard Shipping\"` likhein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 2
                QuestionWithCode("Is line ka compile-time result kya hoga?",
                    "var x = true ? \"Yes\" : 0;",
                    "`\"Yes\"` (`string`) aur `0` (`int`) ka common type nahi hai — compiler error (CS0173) aata hai.",
                    1,
                    ("x becomes \"Yes\"", false),
                    ("Compilation error (incompatible types)", true),
                    ("x becomes 0", false),
                    ("x becomes object", false)),
                // Pos 3
                Question("Ternary operator (`?:`) kab BEST choice hai?",
                    "Simple 2-way value assignment/expression ke liye ternary crisp aur readable hota hai.",
                    2,
                    ("5+ nested grading rules ke liye", false),
                    ("Multiple side-effect Console/DB calls ke liye", false),
                    ("Simple 2-way value selection ek clean line mein karne ke liye", true),
                    ("Loops control karne ke liye", false)),
                // Pos 4
                Question("Ternary expression `int r = (a > b) ? a : b;` jab `a = 10`, `b = 20` ho to `r` kya hoga?",
                    "`10 > 20` is `false`, isliye colon ke baad wali value `b` (`20`) return hoti hai.",
                    3,
                    ("10", false),
                    ("0", false),
                    ("True", false),
                    ("20", true))
            }
        },

        // ============================================================
        // 9. Real-Life Conditional Logic
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 9,
            Title = "Real-Life Conditional Logic",
            Slug = "csharp-real-life-conditional-logic",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 25,
            ShortSummary = "End-to-end business scenarios: E-commerce checkout, Banking fraud/limit checks, aur Student scholarship rules.",
            LearningObjectivesJson = Json(new[]
            {
                "`if`, `else if`, nested `if`, comparison, logical, aur ternary ko ek real business flow mein combine karna.",
                "Invalid inputs ko early guards se reject karke clean happy-path likhna.",
                "Business rule edge cases ko deterministic C# output ke saath verify karna."
            }),
            WhatIsConcept = "Production applications mein conditional constructs kabhi isolated nahi chalte — validation guards, pricing ladders, role checks, aur status labels milkar real business workflow banate hain.",
            WhyWeNeedIt = "Individual syntax seekhne ke baad real multi-rule business specs ko clean, bug-free C# code mein translate karna hi industry-ready skill hai.",
            HinglishExplanation = "Real apps mein ek clean **3-step pattern** follow karein:\n1. **Validate First (Guard Clauses):** Negative amount, empty name, invalid rating pehle reject karo.\n2. **Apply Core Rules:** `else-if` ladder ya nested `if` se exact business calculation karo.\n3. **Format Clear Output:** Ternary labels + `InvariantCulture` se clear receipt/result return karo!\n\nNeeche 3 complete enterprise examples (E-commerce, Banking, Student Mgmt) diye hain — teeno real Runner par execute karke dekhein!",
            EnglishTechnicalDefinition = "Real-world conditional design structures domain rules into sequential input guards, mutually exclusive business branches, and deterministic result formatting to minimize defect rates and improve maintainability.",
            SyntaxCode = """
// 1. Guard invalid input first
if (amount <= 0m) { Console.WriteLine("Invalid amount"); return; }

// 2. Apply domain rules
// 3. Emit formatted outcome
""",
            BasicExampleCode = """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal cartTotal = 2500m;
        bool isMember = true;

        if (cartTotal <= 0m)
        {
            Console.WriteLine("Invalid Cart");
            return;
        }

        // Member orders >= 2000 get 15%, regular >= 2000 get 10%, else 0%
        decimal discountRate = 0m;
        if (cartTotal >= 2000m)
        {
            discountRate = isMember ? 0.15m : 0.10m;
        }

        decimal finalTotal = Math.Round(cartTotal * (1m - discountRate), 2, MidpointRounding.AwayFromZero);
        Console.WriteLine($"Final Total: {finalTotal.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("if (cartTotal <= 0m) { ... return; }", "Guard clause invalid negative/zero cart ko turant stop karta hai."),
                Line("discountRate = isMember ? 0.15m : 0.10m;", "Combined `if` + ternary readable rule banata hai."),
                Line("Math.Round(..., 2, MidpointRounding.AwayFromZero)", "Exact commercial money rounding.")
            }),
            ExpectedOutput = "Final Total: 2125.00",
            HowItWorksInternally = "Guard clauses invalid branches ko function ke start par terminate kar dete hain, jisse happy path shallow aur easy to reason about rehta hai.",
            AspNetCoreUsage = "Real ASP.NET Core service classes (`OrderService`, `LoanService`, `PayrollService`) exact isi validate → compute → format architecture par chalti hain.",
            AspNetCoreCodeExample = """
if (request.Amount <= 0) return BadRequest("Invalid amount.");
if (request.Amount > account.DailyLimit) return UnprocessableEntity("Daily limit exceeded.");
return Ok(ProcessTransfer(account, request.Amount));
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Invalid input ko calculation ke baad check karna", "decimal net = total - discount;\nif (total <= 0) return;", "if (total <= 0) return;\ndecimal net = total - discount;", "Negative input calculation/logging mein corrupt data leak kar sakta hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Hamesha invalid input guard top par lagayein.",
                "Named variables (`discountRate`, `isEligible`) se business rule readable rakhein.",
                "Valid, boundary, aur invalid — teeno scenarios test karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Pattern: Guard → Business Rules → Formatted Output.",
                "Always test happy path, boundary, and invalid cases."
            }),
            Summary = "Guard clauses aur clearly ordered conditional rules real E-commerce, Banking aur HR workflows ko reliable aur maintainable banate hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        decimal amount = 5000m;
        decimal balance = 12000m;
        decimal dailyLimit = 10000m;

        if (amount <= 0m) Console.WriteLine("Invalid");
        else if (amount > balance) Console.WriteLine("Insufficient Balance");
        else if (amount > dailyLimit) Console.WriteLine("Limit Exceeded");
        else Console.WriteLine("Transfer Approved");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("E-Commerce Promo & Shipping Workflow", "E-commerce", "Invalid guard + member discount + shipping fee calculation.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal subtotal = 1500m;
        string promo = "SAVE10";

        if (subtotal <= 0m)
        {
            Console.WriteLine("Invalid Order");
            return;
        }

        decimal discount = string.Equals(promo, "SAVE10", StringComparison.OrdinalIgnoreCase)
            ? subtotal * 0.10m
            : 0m;
        decimal payable = subtotal - discount;
        decimal shipping = payable >= 1000m ? 0m : 50m;
        decimal grandTotal = payable + shipping;

        Console.WriteLine($"Payable: {grandTotal.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""", "Payable: 1350.00", 1, true),
                Example("Banking Transfer Validation Chain", "Banking", "Zero check, balance check, daily limit check aur PIN verification.", """
using System;

class Program
{
    static void Main()
    {
        decimal balance = 20000m;
        decimal dailyLimit = 10000m;
        decimal amount = 12000m;
        bool pinVerified = true;

        if (!pinVerified)
        {
            Console.WriteLine("Rejected: Invalid PIN");
        }
        else if (amount <= 0m)
        {
            Console.WriteLine("Rejected: Invalid Amount");
        }
        else if (amount > balance)
        {
            Console.WriteLine("Rejected: Insufficient Funds");
        }
        else if (amount > dailyLimit)
        {
            Console.WriteLine("Rejected: Daily Limit Exceeded");
        }
        else
        {
            Console.WriteLine("Transfer Successful");
        }
    }
}
""", "Rejected: Daily Limit Exceeded", 2, true),
                Example("Student Result & Distinction Classifier", "Student Results", "Range validation, attendance gate (`>= 75%`) aur grade band classification.", """
using System;

class Program
{
    static void Main()
    {
        int marks = 86;
        int attendancePercent = 82;

        if (marks < 0 || marks > 100)
        {
            Console.WriteLine("Invalid Marks");
        }
        else if (attendancePercent < 75)
        {
            Console.WriteLine("Detained: Low Attendance");
        }
        else if (marks >= 75)
        {
            Console.WriteLine("PASS - Distinction");
        }
        else if (marks >= 40)
        {
            Console.WriteLine("PASS");
        }
        else
        {
            Console.WriteLine("FAIL");
        }
    }
}
""", "PASS - Distinction", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Banking Transfer Guard Chain",
                    "`pinOk = true`, `balance = 8000m`, `dailyLimit = 10000m`, `amount = 9500m` diye hain. Guards check karein: `!pinOk` → `Invalid PIN`, `amount <= 0` → `Invalid Amount`, `amount > balance` → `Insufficient Funds`, `amount > dailyLimit` → `Limit Exceeded`, else `Approved`.",
                    """
using System;

class Program
{
    static void Main()
    {
        bool pinOk = true;
        decimal balance = 8000m;
        decimal dailyLimit = 10000m;
        decimal amount = 9500m;

        // Guard chain likhein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        bool pinOk = true;
        decimal balance = 8000m;
        decimal dailyLimit = 10000m;
        decimal amount = 9500m;

        if (!pinOk)
        {
            Console.WriteLine("Invalid PIN");
        }
        else if (amount <= 0m)
        {
            Console.WriteLine("Invalid Amount");
        }
        else if (amount > balance)
        {
            Console.WriteLine("Insufficient Funds");
        }
        else if (amount > dailyLimit)
        {
            Console.WriteLine("Limit Exceeded");
        }
        else
        {
            Console.WriteLine("Approved");
        }
    }
}
""",
                    "Insufficient Funds",
                    "Guard order follow karein: `!pinOk` → `amount <= 0` → `amount > balance` → `amount > dailyLimit` → `Approved`.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 1
                Question("Business logic method mein invalid inputs (negative amount, null name) kab check karne chahiye?",
                    "Early guard clauses invalid data ko calculations aur side effects se pehle hi reject kar dete hain.",
                    1,
                    ("Method/flow ke sabse start mein (guard clauses)", true),
                    ("Calculation khatam hone ke baad", false),
                    ("Sirf database error aane par", false),
                    ("Kabhi nahi", false)),
                // Pos 2
                Question("Attendance `68%` aur marks `92` par agar attendance gate (`< 75`) pehle rakha jaye, to result kya hoga?",
                    "Attendance check pehle match hone par `Detained: Low Attendance` aayega aur marks branch skip hogi.",
                    2,
                    ("PASS - Distinction", false),
                    ("Detained: Low Attendance", true),
                    ("FAIL", false),
                    ("Invalid Marks", false)),
                // Pos 3
                Question("Real-world rules verify karte waqt kaunse 3 test cases zaroor check karne chahiye?",
                    "Happy path, exact boundaries, aur invalid inputs cover karne se 90%+ conditional bugs pakde jaate hain.",
                    3,
                    ("Sirf happy path teen baar", false),
                    ("Sirf zero values", false),
                    ("Happy path, exact boundary, aur invalid input", true),
                    ("Sirf largest integer values", false))
            }
        },

        // ============================================================
        // 10. Practical Code Challenge – Employee Salary & Bonus Calculator
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 10,
            Title = "Practical Code Challenge – Employee Salary & Bonus Calculator",
            Slug = "csharp-conditional-code-challenge",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 35,
            ShortSummary = "Module 07 capstone: Employee Salary & Bonus Calculator with if, else-if, nested if, logical checks & validation.",
            LearningObjectivesJson = Json(new[]
            {
                "`if`, `else if`, nested `if`, comparison aur logical operators ko ek complete HR payroll calculator mein combine karna.",
                "Invalid employee name, negative salary/experience, aur out-of-range rating (`1–5`) safely reject karna.",
                "Multiple test cases (senior high performer, mid-level employee, invalid input) deterministic output ke saath verify karna."
            }),
            WhatIsConcept = "Yeh Module 07 ka **capstone coding challenge** hai jisme aap HR payroll ke real rules implement karke Employee Name, Basic Salary, Experience, aur Performance Rating ke basis par exact **Bonus aur Final Salary** calculate karte hain.",
            WhyWeNeedIt = "Enterprise backend code mein validation, multi-tier slabs, aur eligibility trees hamesha ek saath kaam karte hain. Yeh challenge aapki conditional logic mastery test karta hai.",
            HinglishExplanation = "### Business Rules (Salary & Bonus Calculator)\n1. **Input Validation (Guard):**\n   - `employeeName` blank nahi hona chahiye\n   - `basicSalary > 0`\n   - `experience >= 0`\n   - `rating` `1` se `5` ke beech hona chahiye\n   - Galat hone par print karein: **`Invalid Input: Check employee details`**\n2. **Experience Bonus (`else-if` ladder):**\n   - `>= 5` years → **`10%`**\n   - `>= 2` years → **`5%`**\n   - `< 2` years → **`0%`**\n3. **Performance Bonus (Nested `if` — eligible only when `rating >= 3`):**\n   - `rating == 5` → **`15%`**\n   - `rating == 4` → **`10%`**\n   - `rating == 3` → **`5%`**\n   - `rating < 3` → **`0%`**\n4. **Final Salary:** `basicSalary + expBonus + perfBonus` (`MidpointRounding.AwayFromZero`, `CultureInfo.InvariantCulture`).",
            EnglishTechnicalDefinition = "A capstone conditional rules engine combining input validation predicates, tiered else-if ladders, nested eligibility checks, logical conjunctions, and locale-independent monetary formatting.",
            SyntaxCode = """
if (string.IsNullOrWhiteSpace(name) || basicSalary <= 0m || experience < 0 || rating < 1 || rating > 5)
{
    Console.WriteLine("Invalid Input: Check employee details");
    return;
}
""",
            BasicExampleCode = """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        string name = "Aarav Verma";
        decimal basicSalary = 50000m;
        int experience = 3;
        int rating = 4;

        if (string.IsNullOrWhiteSpace(name) || basicSalary <= 0m || experience < 0 || rating < 1 || rating > 5)
        {
            Console.WriteLine("Invalid Input: Check employee details");
            return;
        }

        // Experience bonus (5% for 2-4 years)
        decimal expRate = experience >= 5 ? 0.10m : experience >= 2 ? 0.05m : 0m;

        // Nested eligibility check for performance bonus
        decimal perfRate = 0m;
        if (rating >= 3)
        {
            if (rating == 5) perfRate = 0.15m;
            else if (rating == 4) perfRate = 0.10m;
            else perfRate = 0.05m;
        }

        decimal expBonus = Math.Round(basicSalary * expRate, 2, MidpointRounding.AwayFromZero);
        decimal perfBonus = Math.Round(basicSalary * perfRate, 2, MidpointRounding.AwayFromZero);
        decimal totalBonus = expBonus + perfBonus;
        decimal finalSalary = basicSalary + totalBonus;

        Console.WriteLine($"Employee: {name}");
        Console.WriteLine($"Total Bonus: {totalBonus.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Final Salary: {finalSalary.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("string.IsNullOrWhiteSpace(name) || basicSalary <= 0m || ...", "Single OR guard sab invalid inputs ko top par reject karta hai."),
                Line("if (rating >= 3) { if (rating == 5) ... }", "Nested `if` ensures sirf eligible employees ko performance bonus mile."),
                Line("decimal finalSalary = basicSalary + totalBonus;", "Clean commercial rounding ke baad final payout compute hota hai.")
            }),
            ExpectedOutput = "Employee: Aarav Verma\nTotal Bonus: 7500.00\nFinal Salary: 57500.00",
            HowItWorksInternally = "Validation short-circuits immediately on first invalid field. Valid records flow sequentially through experience tiering, nested performance eligibility, and rounded monetary output.",
            AspNetCoreUsage = "Real HR Payroll APIs is exact calculator ko `BonusCalculationService` mein encapsulate karti hain aur FluentValidation/DataAnnotations + domain rules se audit-ready payslips generate karti hain.",
            AspNetCoreCodeExample = """
if (dto.BasicSalary <= 0 || dto.Rating is < 1 or > 5)
{
    return BadRequest("Invalid salary or rating.");
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Rating 0 ya 6 ko valid maan lena", "if (rating >= 3) perfRate = 0.15m;", "if (rating < 1 || rating > 5) { Console.WriteLine(\"Invalid Input: Check employee details\"); return; }", "Without upper/lower bounds guard, rating `9` silently gets processed.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Calculation se pehle sab input bounds validate karein.",
                "Bonus components (`expBonus`, `perfBonus`, `totalBonus`) alag print karein taaki payroll transparent rahe.",
                "Money rounding aur formatting mein hamesha `CultureInfo.InvariantCulture` use karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Guard: non-blank name, salary > 0, experience >= 0, rating 1..5.",
                "Test Case 1 (Senior, 6y, R5): +10% exp + +15% perf = +25% bonus.",
                "Test Case 2 (Mid, 1y, R3): +0% exp + +5% perf = +5% bonus.",
                "Test Case 3 (Invalid): rejected before math runs."
            }),
            Summary = "Is capstone challenge mein aapne `if`, `else-if`, nested `if`, comparison, logical operators aur validation ko ek production-style payroll calculator mein apply kiya.",
            StarterPlaygroundCode = """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal basicSalary = 60000m;
        int experience = 6;
        int rating = 5;

        decimal expRate = experience >= 5 ? 0.10m : experience >= 2 ? 0.05m : 0m;
        decimal perfRate = rating == 5 ? 0.15m : rating == 4 ? 0.10m : rating == 3 ? 0.05m : 0m;
        decimal finalSalary = basicSalary + (basicSalary * (expRate + perfRate));

        Console.WriteLine($"Final Salary: {finalSalary.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Test Case 1: Senior High Performer (6 yrs, Rating 5)", "Salary & Bonus", "6 years experience (`10%`) + rating 5 (`15%`) = total `25%` bonus.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        string name = "Priya Nair";
        decimal basicSalary = 60000m;
        int experience = 6;
        int rating = 5;

        if (string.IsNullOrWhiteSpace(name) || basicSalary <= 0m || experience < 0 || rating < 1 || rating > 5)
        {
            Console.WriteLine("Invalid Input: Check employee details");
            return;
        }

        decimal expRate = 0m;
        if (experience >= 5) expRate = 0.10m;
        else if (experience >= 2) expRate = 0.05m;

        decimal perfRate = 0m;
        if (rating >= 3)
        {
            if (rating == 5) perfRate = 0.15m;
            else if (rating == 4) perfRate = 0.10m;
            else perfRate = 0.05m;
        }

        decimal expBonus = Math.Round(basicSalary * expRate, 2, MidpointRounding.AwayFromZero);
        decimal perfBonus = Math.Round(basicSalary * perfRate, 2, MidpointRounding.AwayFromZero);
        decimal finalSalary = basicSalary + expBonus + perfBonus;

        Console.WriteLine($"Employee: {name}");
        Console.WriteLine($"Exp Bonus: {expBonus.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Perf Bonus: {perfBonus.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Final Salary: {finalSalary.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""", "Employee: Priya Nair\nExp Bonus: 6000.00\nPerf Bonus: 9000.00\nFinal Salary: 75000.00", 1, true),
                Example("Test Case 2: Junior Employee (1 yr, Rating 3)", "Salary & Bonus", "1 year experience (`0%`) + rating 3 (`5%`) = total `5%` bonus.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        string name = "Rohan Das";
        decimal basicSalary = 30000m;
        int experience = 1;
        int rating = 3;

        if (string.IsNullOrWhiteSpace(name) || basicSalary <= 0m || experience < 0 || rating < 1 || rating > 5)
        {
            Console.WriteLine("Invalid Input: Check employee details");
            return;
        }

        decimal expRate = 0m;
        if (experience >= 5) expRate = 0.10m;
        else if (experience >= 2) expRate = 0.05m;

        decimal perfRate = 0m;
        if (rating >= 3)
        {
            if (rating == 5) perfRate = 0.15m;
            else if (rating == 4) perfRate = 0.10m;
            else perfRate = 0.05m;
        }

        decimal totalBonus = Math.Round(basicSalary * (expRate + perfRate), 2, MidpointRounding.AwayFromZero);
        decimal finalSalary = basicSalary + totalBonus;

        Console.WriteLine($"Employee: {name}");
        Console.WriteLine($"Total Bonus: {totalBonus.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Final Salary: {finalSalary.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""", "Employee: Rohan Das\nTotal Bonus: 1500.00\nFinal Salary: 31500.00", 2),
                Example("Test Case 3: Invalid Input Guard (Rating 6)", "Employee Management", "Out-of-range rating (`6`) ko calculation se pehle reject karna.", """
using System;

class Program
{
    static void Main()
    {
        string name = "Kiran";
        decimal basicSalary = 45000m;
        int experience = 4;
        int rating = 6;

        if (string.IsNullOrWhiteSpace(name) || basicSalary <= 0m || experience < 0 || rating < 1 || rating > 5)
        {
            Console.WriteLine("Invalid Input: Check employee details");
            return;
        }

        Console.WriteLine("Calculation Completed");
    }
}
""", "Invalid Input: Check employee details", 3, true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Employee Salary & Bonus Calculator",
                    "Given: `name = \"Priya Nair\"`, `basicSalary = 60000m`, `experience = 6`, `rating = 5`.\nRules: Validate (`!IsNullOrWhiteSpace`, `salary > 0`, `exp >= 0`, `rating 1..5`), Experience bonus (`>=5`: 10%, `>=2`: 5%, else 0%), Performance bonus (nested `if rating >= 3`: `5`: 15%, `4`: 10%, `3`: 5%). Print exact 5 lines (`InvariantCulture` F2):\n`Employee: Priya Nair`\n`Exp Bonus: 6000.00`\n`Perf Bonus: 9000.00`\n`Total Bonus: 15000.00`\n`Final Salary: 75000.00`",
                    """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        string name = "Priya Nair";
        decimal basicSalary = 60000m;
        int experience = 6;
        int rating = 5;

        // Validation + exp bonus + nested perf bonus + exact 5 lines print karein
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
        string name = "Priya Nair";
        decimal basicSalary = 60000m;
        int experience = 6;
        int rating = 5;

        if (string.IsNullOrWhiteSpace(name) || basicSalary <= 0m || experience < 0 || rating < 1 || rating > 5)
        {
            Console.WriteLine("Invalid Input: Check employee details");
            return;
        }

        decimal expRate = 0m;
        if (experience >= 5)
        {
            expRate = 0.10m;
        }
        else if (experience >= 2)
        {
            expRate = 0.05m;
        }

        decimal perfRate = 0m;
        if (rating >= 3)
        {
            if (rating == 5) perfRate = 0.15m;
            else if (rating == 4) perfRate = 0.10m;
            else perfRate = 0.05m;
        }

        decimal expBonus = Math.Round(basicSalary * expRate, 2, MidpointRounding.AwayFromZero);
        decimal perfBonus = Math.Round(basicSalary * perfRate, 2, MidpointRounding.AwayFromZero);
        decimal totalBonus = expBonus + perfBonus;
        decimal finalSalary = basicSalary + totalBonus;

        Console.WriteLine($"Employee: {name}");
        Console.WriteLine($"Exp Bonus: {expBonus.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Perf Bonus: {perfBonus.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Total Bonus: {totalBonus.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Final Salary: {finalSalary.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""",
                    "Employee: Priya Nair\nExp Bonus: 6000.00\nPerf Bonus: 9000.00\nTotal Bonus: 15000.00\nFinal Salary: 75000.00",
                    "Guard clause + `else-if` experience rate + nested `if (rating >= 3)` performance rate + `ToString(\"F2\", CultureInfo.InvariantCulture)` use karein.",
                    1,
                    30,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 4
                Question("Is challenge mein agar `experience = 6` aur `rating = 2` ho, to total bonus percentage kya hoga?",
                    "`experience >= 5` → `10%`, aur `rating < 3` → `0%` performance bonus → total `10%`.",
                    1,
                    ("0%", false),
                    ("25%", false),
                    ("5%", false),
                    ("10%", true)),
                // Pos 1
                Question("Agar `basicSalary = -5000m` pass kiya jaye, to calculator ko kya karna chahiye?",
                    "Early guard validation negative salary ko calculation se pehle hi reject karta hai.",
                    2,
                    ("Turant `Invalid Input: Check employee details` print karke return karna", true),
                    ("Negative bonus calculate karna", false),
                    ("0% bonus dikha kar positive salary print karna", false),
                    ("Exception bina message ke ignore karna", false)),
                // Pos 2
                Question("Performance bonus eligibility `if (rating >= 3)` ko nested rakhne ka kya faida hai?",
                    "Nested eligibility clearly express karta hai ki rating 3+ employees ko hi performance bonus slabs apply hote hain.",
                    3,
                    ("CPU 10x fast ho jata hai", false),
                    ("Business eligibility rule clearly scoped aur readable rehta hai", true),
                    ("Decimals integers mein convert ho jaate hain", false),
                    ("Validation ki zaroorat khatam ho jati hai", false))
            }
        }
    };
}
