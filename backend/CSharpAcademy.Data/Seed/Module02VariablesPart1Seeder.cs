using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

public static class Module02VariablesPart1Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // LESSON 1: Variables
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 1,
            Title = "Variables",
            Slug = "csharp-variables",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Samjhein C# variables kya hote hain, declaration, initialization, overwriting aur var keyword kaise kaam karte hain.",
            LearningObjectivesJson = Json(new[]
            {
                "Samajhna ki variable memory mein data store karne wala labeled container hai.",
                "Variables ko declare, initialize aur update (reassign) karna.",
                "Basic types (int, double, decimal, string, char, bool) aur `var` ka sahi use jaanna.",
                "Employee, E-commerce aur Banking examples mein variables apply karna."
            }),
            WhatIsConcept = "**Variable** computer memory (RAM) mein ek **named container (dabba)** hota hai jisme hum program chalate waqt data store, read aur update kar sakte hain.",
            WhyWeNeedIt = "Real applications mein data hardcode nahi hota — customer ka naam, bank balance, cart total, ya student marks continuously badalte rehte hain. Variables in dynamic values ko safely hold karte hain.",
            HinglishExplanation = "Sochiye aapke kitchen mein labeled jars hain: **'Sugar'**, **'Tea'**, **'Salt'**.\n- Jar ka label = **Variable Name** (e.g., `balance`)\n- Jar ka type (sirf liquid/dry) = **Data Type** (e.g., `decimal`, `int`, `string`)\n- Jar ke andar rakhi cheez = **Value** (e.g., `5000.50m`)\n\n**What?** Named storage slot with a fixed type.\n**Why?** Program ko dynamic values yaad rakhne aur calculate karne ke liye.\n**When to use?** Jab bhi value execution ke dauran change ya reuse honi ho (jaise order quantity, login attempt count, user email).\n\n**Bonus (`var`):** Jab right-hand side se type obvious ho (jaise `var city = \"Pune\";`), to C# compiler automatically type detect kar leta hai — ise *type inference* kehte hain!",
            EnglishTechnicalDefinition = "A variable in C# is a strongly-typed named storage location in memory associated with a data type that determines the size and valid operations for the stored value. Values of non-constant variables can be reassigned during execution.",
            SyntaxCode = """
// Pattern: dataType variableName = value;
string employeeName = "Rahul";
int age = 27;
decimal salary = 55000.75m;
bool isActive = true;

// Implicitly typed (compiler infers string)
var department = "Engineering";

// Declare first, assign later
int loginAttempts;
loginAttempts = 1;
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        string customerName = "Ananya";
        int cartItems = 2;
        decimal cartTotal = 1499.00m;

        // Value update (overwrite)
        cartItems = 3;
        cartTotal = 2299.50m;

        Console.WriteLine($"Customer: {customerName}");
        Console.WriteLine($"Items: {cartItems}");
        Console.WriteLine($"Total: Rs. {cartTotal:N2}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("string customerName = \"Ananya\";", "Text value store karne ke liye `string` variable declare aur initialize hua."),
                Line("int cartItems = 2;", "Whole number count ke liye `int` variable."),
                Line("decimal cartTotal = 1499.00m;", "Money calculations ke liye `decimal` (suffix `m` mandatory hai) best hota hai."),
                Line("cartItems = 3;", "Existing variable ki value overwrite hui — type dobara nahi likhte."),
                Line("Console.WriteLine($\"...\");", "Updated values formatted output mein print ki gayi.")
            }),
            ExpectedOutput = "Customer: Ananya\nItems: 3\nTotal: Rs. 2,299.50",
            HowItWorksInternally = "C# **strongly-typed** language hai. Value types (`int`, `decimal`, `bool`) normally thread **Stack** par (ya containing object ke andar) store hote hain, jabki Reference types (`string`) **Managed Heap** par rehte hain aur variable unka reference pakadta hai. `var` runtime dynamic nahi hota — compile-time par hi exact strong type fix ho jaata hai.",
            AspNetCoreUsage = "ASP.NET Core Services aur Controllers mein local variables incoming DTO values, DB entities, calculations aur response objects hold karte hain.",
            AspNetCoreCodeExample = """
[HttpPost("orders")]
public IActionResult CreateOrder(CreateOrderDto dto)
{
    var subtotal = dto.UnitPrice * dto.Quantity;
    var tax = subtotal * 0.18m;
    var grandTotal = subtotal + tax;
    return Ok(new { subtotal, tax, grandTotal });
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Uninitialized variable use karna", "int count;\nConsole.WriteLine(count);", "int count = 0;\nConsole.WriteLine(count);", "Local variable ko use karne se pehle value dena zaroori hai, warna CS0165 error aata hai."),
                Mistake("Decimal mein `m` suffix bhoolna", "decimal price = 99.50;", "decimal price = 99.50m;", "`99.50` default mein `double` hota hai — `decimal` ke liye `m` lagana mandatory hai (CS0664)."),
                Mistake("`var` ko value diye bina declare karna", "var total;", "var total = 0;", "Compiler ko type infer karne ke liye initializer value chahiye (CS0818).")
            }),
            BestPracticesJson = Json(new[]
            {
                "Money/currency ke liye hamesha `decimal` use karein (`double`/`float` rounding bugs de sakte hain).",
                "Variables ko declare karte waqt meaningful default/initial value dein.",
                "Short aur clear camelCase names rakhein (`employeeSalary`, not `x1`)."
            }),
            QuickNotesJson = Json(new[]
            {
                "Syntax: `type name = value;`",
                "Variables can be overwritten; type stays fixed.",
                "`decimal` literals require `m` suffix.",
                "`var` is resolved at compile time (strongly typed)."
            }),
            Summary = "Variables C# mein dynamic application state store karne ke building blocks hain. Strong typing + proper defaults code ko safe aur bug-free rakhte hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        string studentName = "Rohan";
        int marks = 82;
        marks = 91; // Re-exam improvement!
        Console.WriteLine($"{studentName} updated marks: {marks}");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Banking Account Balance Update", "Banking", "Deposit aur withdrawal ke baad account balance variable update karna.", """
using System;

class Program
{
    static void Main()
    {
        string accountHolder = "Sneha Patel";
        decimal balance = 10000.00m;
        decimal deposit = 2500.50m;
        balance = balance + deposit;

        Console.WriteLine($"Account: {accountHolder}");
        Console.WriteLine($"Updated Balance: Rs. {balance:N2}");
    }
}
""", "Account: Sneha Patel\nUpdated Balance: Rs. 12,500.50", 1),
                Example("Employee Profile Variables", "Employee Management", "Employee ka status aur role variables se track karna.", """
using System;

class Program
{
    static void Main()
    {
        var employeeId = 1042;
        string fullName = "Vikas Sharma";
        bool isRemote = true;
        Console.WriteLine($"ID: {employeeId} | {fullName} | Remote: {isRemote}");
    }
}
""", "ID: 1042 | Vikas Sharma | Remote: True", 2),
                Example("Inventory Stock Deduction (Production Style)", "Inventory", "Order place hone ke baad stock variable update aur low-stock check.", """
using System;

class Program
{
    static void Main()
    {
        string sku = "KEY-MECH-01";
        int stockQty = 12;
        int orderedQty = 5;
        stockQty -= orderedQty;
        bool reorderNeeded = stockQty < 10;

        Console.WriteLine($"{sku} Remaining: {stockQty} | Reorder Needed: {reorderNeeded}");
    }
}
""", "KEY-MECH-01 Remaining: 7 | Reorder Needed: True", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Update E-Commerce Cart Variable", "Ek `decimal price = 500m;` aur `int qty = 2;` declare karein. Phir `qty` ko `3` par update karein aur exact print karein:\n`Cart Total: 1500`", """
using System;

class Program
{
    static void Main()
    {
        // Yahan variables declare aur update karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        decimal price = 500m;
        int qty = 2;
        qty = 3;
        Console.WriteLine($"Cart Total: {price * qty}");
    }
}
""", "Cart Total: 1500", "`qty = 3;` likhkar `Console.WriteLine($\"Cart Total: {price * qty}\");` print karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Money/currency calculations ke liye C# mein sabse sahi data type kaunsa hai?", "`decimal` high-precision base-10 arithmetic karta hai, isliye financial rounding errors nahi hote.", 1,
                    ("float", false), ("double", false), ("decimal", true), ("char", false)),
                Question("C# mein `var count = 10;` ka matlab kya hota hai?", "`var` compile-time type inference hai — compiler `count` ko strictly `int` bana deta hai.", 2,
                    ("Dynamic type, kuch bhi assign kar sakte hain", false), ("Compile-time inferred `int` type", true), ("JavaScript jaisa global variable", false), ("Constant value", false)),
                Question("Uninitialized local variable ko print karne par kya hota hai?", "C# compiler definite assignment enforce karta hai aur CS0165 compile error deta hai.", 3,
                    ("0 print hota hai", false), ("null print hota hai", false), ("Compile error (CS0165) aata hai", true), ("Random number print hota hai", false))
            }
        },

        // ============================================================
        // LESSON 2: Constants
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 2,
            Title = "Constants",
            Slug = "csharp-constants",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 14,
            ShortSummary = "`const` aur `readonly` mein farak samjhein — fixed values ko accidental modification se protect karna.",
            LearningObjectivesJson = Json(new[]
            {
                "`const` keyword se immutable compile-time constants banana.",
                "`const` vs `readonly` ka real-world difference samajhna.",
                "Magic numbers ko meaningful named constants se replace karna."
            }),
            WhatIsConcept = "**Constant** ek aisa variable hai jiski value declare hone ke baad **kabhi change nahi ki ja sakti**. C# mein iske liye **`const`** keyword use hota hai (aur runtime immutable fields ke liye **`readonly`**).",
            WhyWeNeedIt = "Tax rates, max login attempts, currency codes, ya PI (`3.14159`) agar galti se kisi function mein overwrite ho jaayein to poora business logic toot sakta hai. Constants bugs ko compile-time par hi rok dete hain!",
            HinglishExplanation = "Sochiye ATM machine ke rules: **`MaxPinAttempts = 3`**. Ye value koi developer galti se `MaxPinAttempts = 99;` na kar de — isliye hum **`const`** lagate hain!\n\n**What?** Read-only value jo compile time par lock ho jaati hai.\n**Why?** Accidental changes rokne aur code se *magic numbers* hatane ke liye.\n**When to use?**\n- **`const`**: Jab value **hamesha fixed** ho aur compile time par pata ho (e.g., `MonthsInYear = 12`, `GstRate = 0.18m`).\n- **`readonly`**: Jab value runtime par (constructor mein) set hogi par uske baad change nahi hogi (e.g., DB connection timeout, `CreatedAt`).",
            EnglishTechnicalDefinition = "A `const` field or local variable in C# represents an immutable compile-time constant whose value must be known at compilation and cannot be modified afterward. `readonly` fields may be assigned at declaration or within a constructor and remain immutable thereafter.",
            SyntaxCode = """
// Compile-time constant (value mandatory at declaration)
const decimal GstRate = 0.18m;
const int MaxLoginAttempts = 3;

// Class-level runtime constant
class AppConfig
{
    public const string Currency = "INR";
    public readonly DateTime StartedAt = DateTime.UtcNow;
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        const decimal GstRate = 0.18m;
        decimal basePrice = 2000m;

        // GstRate = 0.25m; // ERROR CS0131: const cannot be modified!
        decimal tax = basePrice * GstRate;
        Console.WriteLine($"GST Rate: {GstRate * 100}%");
        Console.WriteLine($"Tax Amount: Rs. {tax:N2}");
        Console.WriteLine($"Final Price: Rs. {basePrice + tax:N2}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("const decimal GstRate = 0.18m;", "Fixed GST rate declare hui — change karna compile error dega."),
                Line("decimal basePrice = 2000m;", "Regular variable jo har product ke liye alag ho sakti hai."),
                Line("decimal tax = basePrice * GstRate;", "Magic number `0.18` ki jagah self-documenting constant use hua.")
            }),
            ExpectedOutput = "GST Rate: 18%\nTax Amount: Rs. 360.00\nFinal Price: Rs. 2,360.00",
            HowItWorksInternally = "Compiler `const` values ko directly calling assembly ke IL code mein **bake/inline** kar deta hai (zero memory slot overhead). Isliye public `const` value dusre library mein update karne par consumer projects ko recompile karna padta hai — jabki `readonly` runtime par field se padha jaata hai.",
            AspNetCoreUsage = "ASP.NET Core APIs mein route names, policy names, cache keys, max upload size limits (`65536`), aur JWT claim names `const` ke roop mein define hote hain; DI services (`private readonly ILogger _logger;`) **`readonly`** hoti hain!",
            AspNetCoreCodeExample = """
public static class AuthConstants
{
    public const int MaxFailedAttempts = 5;
    public const string AdminRole = "Admin";
}

public class OrdersController : ControllerBase
{
    private readonly IOrderService _service; // Constructor mein set, baad mein immutable!
    public OrdersController(IOrderService service) => _service = service;
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("`const` ko bina value ke declare karna", "const int MaxQty;", "const int MaxQty = 100;", "`const` ko declaration ke time hi value dena mandatory hai (CS0145)."),
                Mistake("`const` variable ko reassign karna", "const double Pi = 3.14;\nPi = 3.14159;", "const double Pi = 3.14159;", "Constant ke left-hand assignment par CS0131 error aata hai."),
                Mistake("Runtime value (`DateTime.Now`) ko `const` banana", "const DateTime Today = DateTime.Now;", "readonly DateTime Today = DateTime.Now;", "`DateTime.Now` runtime par calculate hota hai — iske liye `readonly` use karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Code mein scattered *magic numbers* (`0.18`, `3`, `86400`) ko named constants se replace karein.",
                "Class libraries ke cross-project values ke liye `static readonly` consider karein.",
                "C# convention ke mutabik constants **PascalCase** (`MaxRetryCount`) mein likhein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`const` = Compile-time fixed (cannot be changed).",
                "`readonly` = Runtime fixed (set once in declaration/constructor).",
                "DI fields in ASP.NET Core use `private readonly`."
            }),
            Summary = "Constants critical business rules ko accidental edits se bachate hain aur code ko crystal-clear banate hain. Compile-time values ke liye `const` aur runtime immutable values ke liye `readonly` use karein.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        const decimal MinBalance = 1000m;
        decimal currentBalance = 2500m;
        Console.WriteLine($"Min Required: Rs. {MinBalance}");
        Console.WriteLine($"Current: Rs. {currentBalance} | Valid: {currentBalance >= MinBalance}");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Banking Daily Withdrawal Limit", "Banking", "Fixed withdrawal limit constant se transaction validate karna.", """
using System;

class Program
{
    static void Main()
    {
        const decimal DailyLimit = 25000m;
        decimal requestedAmount = 15000m;
        bool allowed = requestedAmount <= DailyLimit;

        Console.WriteLine($"Requested: Rs. {requestedAmount} | Limit: Rs. {DailyLimit} | Allowed: {allowed}");
    }
}
""", "Requested: Rs. 15000 | Limit: Rs. 25000 | Allowed: True", 1),
                Example("Student Passing Marks Rule", "Student Management", "Fixed passing marks rule constant se result evaluate karna.", """
using System;

class Program
{
    static void Main()
    {
        const int PassingMarks = 40;
        int studentMarks = 68;
        string status = studentMarks >= PassingMarks ? "PASS" : "FAIL";
        Console.WriteLine($"Marks: {studentMarks}/{100} (Pass: {PassingMarks}) -> {status}");
    }
}
""", "Marks: 68/100 (Pass: 40) -> PASS", 2),
                Example("readonly Runtime Config (Production Style)", "Employee Management", "Class mein `const` aur `readonly` dono ka clean production pattern.", """
using System;

class PayrollConfig
{
    public const string CompanyCode = "CS-ACADEMY";
    public readonly string EnvironmentName;

    public PayrollConfig(string env) => EnvironmentName = env;
}

class Program
{
    static void Main()
    {
        var cfg = new PayrollConfig("Production");
        Console.WriteLine($"{PayrollConfig.CompanyCode} running in {cfg.EnvironmentName}");
    }
}
""", "CS-ACADEMY running in Production", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Calculate Circle Area Using const", "`const double Pi = 3.14;` aur `double radius = 5;` declare karein. Area (`Pi * radius * radius`) print karein exact format mein:\n`Area: 78.5`", """
using System;

class Program
{
    static void Main()
    {
        // const Pi aur radius declare karke Area print karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        const double Pi = 3.14;
        double radius = 5;
        double area = Pi * radius * radius;
        Console.WriteLine($"Area: {area}");
    }
}
""", "Area: 78.5", "`const double Pi = 3.14; double radius = 5;` aur `Console.WriteLine($\"Area: {Pi * radius * radius}\");` likhein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Inme se kaunsi declaration VALID hai?", "`DateTime.Now` runtime value hai isliye `const` nahi ho sakta; `const` compile-time literal hona chahiye.", 1,
                    ("const DateTime Now = DateTime.Now;", false), ("const int MaxDays;", false), ("const int MaxDays = 30;", true), ("const var X = 5;", false)),
                Question("ASP.NET Core constructor Dependency Injection fields ke liye kaunsa modifier best practice hai?", "Injected services constructor mein set hoti hain aur kabhi reassign nahi honi chahiye — `private readonly` best hai.", 2,
                    ("public const", false), ("private readonly", true), ("var", false), ("dynamic", false)),
                Question("`const` variable ko dubara assign karne par kya hota hai?", "C# compiler CS0131 error throw karta hai.", 3,
                    ("Silent ignore", false), ("Runtime crash", false), ("Compile-time error (CS0131)", true), ("Value double ho jaati hai", false))
            }
        },

        // ============================================================
        // LESSON 3: Display Variables
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 3,
            Title = "Display Variables",
            Slug = "display-variables",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 12,
            ShortSummary = "Variables ko concatenation (`+`), string interpolation (`$\"{}\"`), composite formatting (`{0}`) aur numeric format specifiers se display karein.",
            LearningObjectivesJson = Json(new[]
            {
                "3 tareekon se variables display karna: `+`, `$\"{}\"`, aur `{0}`.",
                "Numbers ka `+` (addition) vs strings ka `+` (concatenation) bug samajhna.",
                "Currency (`:N2`), Percentage (`:P0`) aur Date formatting use karna."
            }),
            WhatIsConcept = "**Display Variables** ka matlab hai stored variable values ko clean, human-readable format mein console ya UI output par show karna.",
            WhyWeNeedIt = "Raw output jaise `Total: 1499.5` user-friendly nahi lagta — proper formatting (`Total: Rs. 1,499.50`) invoices, receipts, dashboards aur logs ko professional banata hai.",
            HinglishExplanation = "C# mein variables print karne ke **3 popular styles** hain:\n1. **Concatenation (`+`)**: `\"Hi \" + name` (purana style — lamba ho jaata hai).\n2. **Composite Formatting (`{0}`)**: `Console.WriteLine(\"Hi {0}\", name);` (legacy logs/printf style).\n3. **String Interpolation (`$\"...\"`)** ✅ **BEST & MODERN**: `Console.WriteLine($\"Hi {name} | Bill: Rs. {bill:N2}\");`.\n\n**Dhyan do!** `+` operator context ke hisaab se badal jaata hai:\n- `10 + 20` → **`30`** (Addition)\n- `\"Total: \" + 10 + 20` → **`\"Total: 1020\"`** (String ban gaya!)\n- `\"Total: \" + (10 + 20)` → **`\"Total: 30\"`** (Parentheses ne pehle math kiya!)",
            EnglishTechnicalDefinition = "C# supports displaying variables via string concatenation (`+`), composite formatting (`{index}`), and interpolated strings (`$\"{expression:format}\"`). Standard numeric format specifiers such as `N2`, `F2`, and `P0` control rendered presentation.",
            SyntaxCode = """
string name = "Amit";
decimal salary = 52000.5m;

// 1. Concatenation
Console.WriteLine("Employee: " + name);

// 2. Composite formatting
Console.WriteLine("Employee: {0}, Salary: {1:N2}", name, salary);

// 3. String interpolation (Recommended!)
Console.WriteLine($"Employee: {name}, Salary: Rs. {salary:N2}");
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int x = 10;
        int y = 20;

        Console.WriteLine("Without braces: " + x + y);
        Console.WriteLine("With braces: " + (x + y));
        Console.WriteLine($"Interpolation: {x + y}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("\"Without braces: \" + x + y", "Left-to-right evaluate hota hai: pehle string ban jaata hai, phir `20` text ki tarah judta hai (`1020`)."),
                Line("\"With braces: \" + (x + y)", "Parentheses pehle `10 + 20 = 30` add karte hain."),
                Line("$\"Interpolation: {x + y}\"", "`{}` ke andar pure C# expression evaluate hota hai — cleanest aur bug-free!")
            }),
            ExpectedOutput = "Without braces: 1020\nWith braces: 30\nInterpolation: 30",
            HowItWorksInternally = "Modern C# compiler string interpolation ko `DefaultInterpolatedStringHandler` ke through compile karta hai — jo purane `string.Concat` aur `string.Format` se **zyada fast aur kam memory allocate** karta hai!",
            AspNetCoreUsage = "Real ASP.NET Core apps mein `ILogger` **composite structured templates** (`\"{OrderId}\"`) use karta hai taaki log indexing engines (Seq/Elastic/AppInsights) fields ko separate search kar sakein.",
            AspNetCoreCodeExample = """
// Structured logging template (NOT string interpolation inside ILogger!)
_logger.LogInformation("Invoice {InvoiceNo} generated for {Customer} ({Amount:N2})",
    invoiceNo, customerName, amount);
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Concatenation math bug", "Console.WriteLine(\"Sum: \" + 5 + 3);", "Console.WriteLine($\"Sum: {5 + 3}\");", "Bina parentheses/interpolation `53` print hota hai, `8` nahi."),
                Mistake("Interpolation mein `$` bhoolna", "Console.WriteLine(\"Name: {name}\");", "Console.WriteLine($\"Name: {name}\");", "`$` miss karne par literal `{name}` print ho jaayega.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Normal UI/Console output ke liye `$\"...\"` string interpolation prefer karein.",
                "`ILogger` calls mein structured placeholders (`{OrderId}`) use karein.",
                "Decimals/prices display karte waqt `:N2` ya `:F2` formatting lagayein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Prefer `$\"{var:N2}\"` over `+` concatenation.",
                "`\"Sum: \" + 10 + 20` prints `Sum: 1020`!",
                "Interpolation uses fast `DefaultInterpolatedStringHandler`."
            }),
            Summary = "Variables ko sahi tareeke se format aur display karne se output clear, accurate aur professional ban jaata hai — string interpolation modern C# ka #1 choice hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        string product = "Headphones";
        decimal price = 2499.5m;
        double rating = 4.6;
        Console.WriteLine($"{product} | Rs. {price:N2} | Rating: {rating}/5");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("E-Commerce Order Summary", "E-commerce", "Price, discount aur formatted net bill display karna.", """
using System;

class Program
{
    static void Main()
    {
        string item = "Gaming Mouse";
        decimal price = 1800m;
        decimal discount = 0.15m;
        decimal net = price - (price * discount);
        Console.WriteLine($"Item: {item} | Discount: {discount:P0} | Net: Rs. {net:N2}");
    }
}
""", "Item: Gaming Mouse | Discount: 15% | Net: Rs. 1,530.00", 1),
                Example("Student Report Card Row", "Student Management", "Composite formatting se aligned marksheet line.", """
using System;

class Program
{
    static void Main()
    {
        string name = "Kavya";
        int math = 88, science = 92;
        Console.WriteLine("Student: {0} | Math: {1} | Science: {2} | Total: {3}",
            name, math, science, math + science);
    }
}
""", "Student: Kavya | Math: 88 | Science: 92 | Total: 180", 2),
                Example("Banking Statement Line (Production Style)", "Banking", "Aligned decimal formatting for neat console statement.", """
using System;

class Program
{
    static void Main()
    {
        string refNo = "TXN-8812";
        decimal debit = 4250.75m;
        decimal balance = 38120.25m;
        Console.WriteLine($"[{refNo}] Debit: Rs. {debit,10:N2} | Bal: Rs. {balance,10:N2}");
    }
}
""", "[TXN-8812] Debit: Rs.   4,250.75 | Bal: Rs.  38,120.25", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Fix the Concatenation Bug", "Neeche diye bug ko fix karein taaki `Sum: 25` print ho (na ki `Sum: 1015`)!", """
using System;

class Program
{
    static void Main()
    {
        int a = 10;
        int b = 15;
        Console.WriteLine("Sum: " + a + b);
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        int a = 10;
        int b = 15;
        Console.WriteLine($"Sum: {a + b}");
    }
}
""", "Sum: 25", "Interpolation `$\"Sum: {a + b}\"` ya parentheses `(a + b)` use karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                QuestionWithCode("Is line ka exact output kya hoga?", "Console.WriteLine(\"Result: \" + 4 + 6);", "Left-to-right string concatenation ki wajah se pehle `\"Result: 4\"` banta hai phir `6` judta hai -> `Result: 46`.", 1,
                    ("Result: 10", false), ("Result: 46", true), ("Compile error", false), ("46", false)),
                Question("Modern C# mein variables display karne ka cleanest tareeka kaunsa hai?", "String interpolation (`$\"...\"`) concise, readable aur fast hai.", 2,
                    ("`$` String Interpolation", true), ("Manual char arrays", false), ("Only `Console.Write`", false), ("XML formatting", false)),
                Question("`{price:N2}` format specifier kya karta hai?", "Thousands separator aur 2 decimal places ke saath number format karta hai.", 3,
                    ("Round to whole number", false), ("Thousands separator + 2 decimal places", true), ("Converts to uppercase", false), ("Multiplies by 2", false))
            }
        },

        // ============================================================
        // LESSON 4: Multiple Variables
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 4,
            Title = "Multiple Variables",
            Slug = "multiple-variables",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 12,
            ShortSummary = "Ek hi line mein same type ke multiple variables declare karna, chained assignment aur tuple deconstruction.",
            LearningObjectivesJson = Json(new[]
            {
                "Comma-separated declaration (`int a = 1, b = 2, c = 3;`).",
                "Multiple variables ko same value assign karna (`x = y = z = 0;`).",
                "Modern C# tuple assignment aur readable declaration best practices."
            }),
            WhatIsConcept = "C# aapko same data type ke **multiple variables ek hi line** mein comma (`,`) se declare karne, ya ek hi value kayi variables ko chain-assign karne deta hai.",
            WhyWeNeedIt = "Chhote related counters/coordinates (e.g., `int x = 0, y = 0;`) compact likhne aur tuple return values unpack karne ke liye helpful hota hai.",
            HinglishExplanation = "Jab ek hi type ke chhote variables hon:\n```csharp\nint math = 85, science = 90, english = 88;\n```\nAur jab sabko same starting value deni ho:\n```csharp\nint pending = 0, shipped = 0, delivered = 0;\n// ya shortcut:\nint a, b, c;\na = b = c = 0;\n```\n\n**Modern C# Bonus (Tuples):** Ek hi line mein alag-alag types assign kar sakte ho!\n```csharp\nvar (name, age, active) = (\"Pooja\", 26, true);\n```\n**Pro Tip:** Real enterprise code mein readability sabse upar hoti hai — complex variables ko alag lines par declare karna zyada clean hota hai!",
            EnglishTechnicalDefinition = "C# allows declaring multiple variables of identical type in a single comma-separated statement, assigning one value to multiple variables via right-associative chained assignment, or initializing mixed types using tuple deconstruction.",
            SyntaxCode = """
// Comma-separated (same type)
int x = 5, y = 10, z = 15;

// Chained assignment (same value)
int a, b, c;
a = b = c = 0;

// Tuple deconstruction (different types!)
var (empName, empAge) = ("Kiran", 29);
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int math = 80, physics = 85, chemistry = 90;
        int total = math + physics + chemistry;

        int min, max;
        min = max = 100;

        Console.WriteLine($"Total Marks: {total}");
        Console.WriteLine($"Min={min}, Max={max}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int math = 80, physics = 85, chemistry = 90;", "Teen `int` variables ek hi statement mein declare aur initialize hue."),
                Line("min = max = 100;", "Right-to-left assign hota hai: pehle `max = 100`, phir `min = max`.")
            }),
            ExpectedOutput = "Total Marks: 255\nMin=100, Max=100",
            HowItWorksInternally = "Chained assignment (`a = b = c = 0`) right-associative hai. Tuple deconstruction (`var (n, a) = ...`) compiler ke dwara clean individual local variable assignments mein lower ho jaata hai — zero extra heap allocation!",
            AspNetCoreUsage = "Real ASP.NET Core services mein helper methods se multiple values return karne ke liye tuple deconstruction bahut clean hota hai: `var (isValid, errorMsg) = ValidateStock(sku, qty);`.",
            AspNetCoreCodeExample = """
var (success, message) = ValidateCoupon("SAVE10");
if (!success) return BadRequest(new { message });
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Ek hi line mein alag types mix karna", "int a = 5, string b = \"Hi\";", "int a = 5;\nstring b = \"Hi\";", "Comma-separated declaration sirf same type ke liye valid hai."),
                Mistake("`var` ke saath multiple variables", "var x = 1, y = 2;", "var x = 1;\nvar y = 2;", "`var` single variable declaration tak restricted hai (CS0819).")
            }),
            BestPracticesJson = Json(new[]
            {
                "Related short counters (`int min = 0, max = 100;`) ke liye comma declaration theek hai.",
                "Business entities/fields ko readability aur clean Git diffs ke liye separate lines par likhein.",
                "`a = b = new List<int>()` avoid karein reference types ke saath (dono same object share karenge!)."
            }),
            QuickNotesJson = Json(new[]
            {
                "Same type: `int a = 1, b = 2;`",
                "Cannot mix types or use `var` in comma declarations.",
                "Chained `=` evaluates right-to-left."
            }),
            Summary = "Multiple variable declarations aur tuple deconstruction chhote related variables ko crisp banate hain — jabki clarity ke liye complex variables separate lines par rakhein.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        var (product, qty, price) = ("USB Drive", 4, 350m);
        Console.WriteLine($"{product} x{qty} = Rs. {qty * price}");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("E-Commerce Order Status Counters", "E-commerce", "Dashboard summary counters ek saath initialize karna.", """
using System;

class Program
{
    static void Main()
    {
        int pending, shipped, delivered;
        pending = shipped = delivered = 0;
        pending = 5;
        delivered = 12;

        Console.WriteLine($"Pending: {pending}, Shipped: {shipped}, Delivered: {delivered}");
    }
}
""", "Pending: 5, Shipped: 0, Delivered: 12", 1),
                Example("Employee Tuple Deconstruction", "Employee Management", "Alag types ke variables cleanly ek line mein unpack karna.", """
using System;

class Program
{
    static void Main()
    {
        var (name, dept, experience) = ("Neha", "QA", 4);
        Console.WriteLine($"{name} | {dept} | {experience} yrs");
    }
}
""", "Neha | QA | 4 yrs", 2),
                Example("Inventory Warehouse Dimensions (Production Style)", "Inventory", "Related numeric dimensions compact aur clear style mein.", """
using System;

class Program
{
    static void Main()
    {
        int lengthCm = 40, widthCm = 30, heightCm = 20;
        int volume = lengthCm * widthCm * heightCm;
        Console.WriteLine($"Box Volume: {volume} cm3");
    }
}
""", "Box Volume: 24000 cm3", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Sum Three Variables Declared on One Line", "Ek hi line mein `int x = 10, y = 20, z = 30;` declare karein aur exact print karein:\n`Total: 60`", """
using System;

class Program
{
    static void Main()
    {
        // Ek hi line mein x, y, z declare karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        int x = 10, y = 20, z = 30;
        Console.WriteLine($"Total: {x + y + z}");
    }
}
""", "Total: 60", "`int x = 10, y = 20, z = 30;` likhkar `Console.WriteLine($\"Total: {x + y + z}\");` print karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Inme se kaunsi line VALID hai?", "`var` ko comma-separated multiple declaration mein use nahi kar sakte (CS0819).", 1,
                    ("var a = 1, b = 2;", false), ("int a = 1, string b = \"x\";", false), ("int a = 1, b = 2, c = 3;", true), ("int a = b = 5;", false)),
                Question("`a = b = c = 5;` kis order mein evaluate hota hai?", "Assignment operator right-associative hota hai (right-to-left).", 2,
                    ("Left-to-right", false), ("Right-to-left", true), ("Random", false), ("Bottom-up", false)),
                Question("Ek hi line mein alag types (string + int) assign karne ka modern C# tareeka kya hai?", "Tuple deconstruction `var (name, age) = (\"A\", 25);` clean aur type-safe hai.", 3,
                    ("Tuple deconstruction", true), ("Comma declaration", false), ("Only `object`", false), ("Impossible in C#", false))
            }
        }
    };
}
