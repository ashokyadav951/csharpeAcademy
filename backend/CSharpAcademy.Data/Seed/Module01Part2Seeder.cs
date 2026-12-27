using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

public static class Module01Part2Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // LESSON 6: Main Method
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 6,
            Title = "Main Method",
            Slug = "main-method",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Jaaniye program execution kahan se shuru hota hai, `static void Main(string[] args)` ka har keyword aur valid variants.",
            LearningObjectivesJson = Json(new[]
            {
                "`Main` method ka har word (`static`, `void`, `Main`, `string[] args`) samajhna.",
                "Valid `Main` signatures (`int Main`, `async Task Main`) jaanna.",
                "Command-line arguments aur exit codes ka real use samajhna."
            }),
            WhatIsConcept = "`Main()` method har traditional C# executable program ka **entry point** (darwaza) hai. Jab OS ya .NET runtime app launch karta hai, to execution sabse pehle `Main()` se start hota hai.",
            WhyWeNeedIt = "Ek project mein 500 classes aur 2,000 methods ho sakte hain. Runtime ko ek exact starting line chahiye hoti hai — woh starting point `Main` method hota hai.",
            HinglishExplanation = "`static void Main(string[] args)` ko ek-ek word mein todo:\n- **`static`** → CLR bina `new Program()` banaye seedha ise call kar sake.\n- **`void`** → Ye koi value return nahi karta (agar `int` likhein to exit code return kar sakte hain: `0` = success).\n- **`Main`** → Exact capital `M` ke saath! (`main` likhoge to CS5001 error aayega).\n- **`string[] args`** → Terminal se pass kiye gaye extra words/parameters.\n\nAajkal async DB calls aur HTTP requests ke liye `static async Task Main(string[] args)` bhi bahut popular hai!",
            EnglishTechnicalDefinition = "The `Main` method is the entry point of a C# executable application. It must be static, named `Main` (case-sensitive), and may return `void`, `int`, `Task`, or `Task<int>`, optionally accepting a `string[]` parameter for command-line arguments.",
            SyntaxCode = """
static void Main() { }
static void Main(string[] args) { }
static int Main(string[] args) { return 0; }
static async Task Main(string[] args) { }
""",
            BasicExampleCode = """
using System;

class Program
{
    static int Main(string[] args)
    {
        Console.WriteLine("Program started in Main()!");
        Console.WriteLine("Arguments count: " + args.Length);
        return 0; // 0 means success
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("static int Main(string[] args)", "Entry point jo integer exit code return karta hai."),
                Line("args.Length", "Terminal se pass hue total arguments batata hai."),
                Line("return 0;", "OS ko signal deta hai ki program bina error ke khatam hua.")
            }),
            ExpectedOutput = "Program started in Main()!\nArguments count: 0",
            HowItWorksInternally = "Compiler IL assembly ke metadata header mein `.entrypoint` directive `Main` method par laga deta hai. `dotnet` host us `.entrypoint` ko dhoondh kar sabse pehle invoke karta hai.",
            AspNetCoreUsage = "Docker containers aur CLI workers mein `int Main` exit codes CI/CD pipelines ko batate hain ki migration ya background job pass hua ya fail.",
            AspNetCoreCodeExample = """
public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var app = builder.Build();
        await app.RunAsync();
    }
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("lowercase `main()` likhna", "static void main() { }", "static void Main() { }", "C# case-sensitive hai — lowercase `main` par CS5001 'does not contain a static Main method' error aata hai."),
                Mistake("`static` keyword bhool jaana", "public void Main() { }", "public static void Main() { }", "CLR bina object instance banaye `Main` call karta hai, isliye `static` mandatory hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Ek executable project mein sirf ek `Main()` rakhein (multiple hon to `.csproj` mein `<StartupObject>` specify karna padta hai).",
                "Async startup tasks ke liye `static async Task Main` use karein.",
                "`Main` ko slim rakhein — heavy business logic separate Service classes mein likhein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`Main` hamesha capital `M` aur `static` hota hai.",
                "Exit code `0` = Success, Non-zero = Failure.",
                "Async Main ke liye `Task` ya `Task<int>` return type valid hai."
            }),
            Summary = "`Main()` aapke C# program ka official starting point hai jo runtime ko batata hai ki execution kahan se shuru aur exit code kya hoga.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static int Main()
    {
        Console.WriteLine("Executing Main entry point...");
        return 0;
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("App Startup Sequence", "Employee Management", "Main method se helper method call karke HR app start karna.", """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("1. Loading HR Configuration");
        StartModule();
    }

    static void StartModule() => Console.WriteLine("2. Employee Module Ready");
}
""", "1. Loading HR Configuration\n2. Employee Module Ready", 1),
                Example("Exit Code Reporting", "Inventory", "Job failure/success batane ke liye `int Main()` ka use.", """
using System;

class Program
{
    static int Main()
    {
        int stockCount = 15;
        Console.WriteLine($"Stock verified: {stockCount}");
        return stockCount > 0 ? 0 : 1;
    }
}
""", "Stock verified: 15", 2),
                Example("Async Startup Ready (Production Style)", "Authentication", "Real-world async services ki tarah `Task Main` signature.", """
using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        await Task.Delay(50);
        Console.WriteLine("Auth keys loaded asynchronously!");
    }
}
""", "Auth keys loaded asynchronously!", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Return Exit Code 0 from Main", "Aisa `static int Main()` method likhein jo `Main Ready` print kare aur `0` return kare.", """
using System;

class Program
{
    // static int Main() likhein
}
""", """
using System;

class Program
{
    static int Main()
    {
        Console.WriteLine("Main Ready");
        return 0;
    }
}
""", "Main Ready", "`static int Main()` ke end mein `return 0;` zaroor likhein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`Main` method mein kaunsa keyword mandatory hai?", "`Main` ko CLR bina object banaye call karta hai, isliye `static` mandatory hai.", 1,
                    ("public", false), ("static", true), ("virtual", false), ("sealed", false)),
                Question("Program successfully khatam hone par standard exit code kya return karte hain?", "POSIX aur Windows conventions mein `0` ka matlab success hota hai.", 2,
                    ("0", true), ("1", false), ("200", false), ("-1", false)),
                Question("Inme se kaunsa `Main` return type valid NAHI hai?", "C# mein `void`, `int`, `Task` aur `Task<int>` valid hain — `string` valid nahi hai.", 3,
                    ("void", false), ("int", false), ("Task", false), ("string", true))
            }
        },

        // ============================================================
        // LESSON 7: Console.WriteLine()
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 7,
            Title = "Console.WriteLine()",
            Slug = "console-writeline",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 12,
            ShortSummary = "Screen par output print karna, `WriteLine()` vs `Write()`, string interpolation aur formatting seekhein.",
            LearningObjectivesJson = Json(new[]
            {
                "`Console.WriteLine()` aur `Console.Write()` ka difference samajhna.",
                "String interpolation (`$\"Hello {name}\"`) use karna.",
                "Numbers aur currency ko clean format mein print karna."
            }),
            WhatIsConcept = "`Console.WriteLine()` console/terminal par text ya values print karta hai aur cursor ko **agli line** par le jaata hai. `Console.Write()` same line par rehta hai.",
            WhyWeNeedIt = "Programs ka result dekhne, debugging karne, CLI tools banane, aur Docker logs print karne ke liye output methods sabse zyada use hote hain.",
            HinglishExplanation = "Dono ke beech bas ek line-break (Enter) ka farak hai:\n- `Console.Write(\"A\"); Console.Write(\"B\");` → Output: **`AB`**\n- `Console.WriteLine(\"A\"); Console.WriteLine(\"B\");` → Output:\n  **`A`**\n  **`B`**\n\n**Pro Tip:** String ke aage `$` laga kar variables directly `{ }` mein likh sakte hain — ise **String Interpolation** kehte hain: `Console.WriteLine($\"Salary: {salary:N2}\");`!",
            EnglishTechnicalDefinition = "`Console.WriteLine` writes the specified data followed by the current line terminator to the standard output stream (`stdout`). `Console.Write` writes data without appending a newline character.",
            SyntaxCode = """
Console.WriteLine("Hello");
Console.Write("Same ");
Console.Write("Line!");
Console.WriteLine($"Formatted: {value}");
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        string name = "Anjali";
        int score = 95;

        Console.Write("Learner: ");
        Console.WriteLine(name);
        Console.WriteLine($"Quiz Score: {score}%");
        Console.WriteLine($"Calculation: 10 + 20 = {10 + 20}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("Console.Write(\"Learner: \");", "Print karke usi line par wait karta hai."),
                Line("Console.WriteLine(name);", "Name usi line mein print karke newline daalta hai."),
                Line("$\"Quiz Score: {score}%\"", "String interpolation — variable ko directly string mein embed karta hai.")
            }),
            ExpectedOutput = "Learner: Anjali\nQuiz Score: 95%\nCalculation: 10 + 20 = 30",
            HowItWorksInternally = "`Console.WriteLine()` OS ke **Standard Output (`stdout`)** stream mein bytes likhta hai. Docker/Kubernetes mein `stdout` logs ko automatically cloud log viewers collect kar lete hain!",
            AspNetCoreUsage = "Production ASP.NET Core apps mein `Console.WriteLine()` ki jagah **`ILogger<T>`** (structured logging) use karte hain — taaki log levels (`Info`, `Warning`, `Error`) aur timestamps automatic hon.",
            AspNetCoreCodeExample = """
// Production mein Console.WriteLine ke bajay ILogger use karein:
_logger.LogInformation("Order {OrderId} created for user {UserId}", orderId, userId);
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Interpolation mein `$` bhool jaana", "Console.WriteLine(\"Hi {name}\");", "Console.WriteLine($\"Hi {name}\");", "`$` na lagane par literal `{name}` print ho jaayega."),
                Mistake("`WriteLine` ki spelling lowercase", "Console.writeline(\"Hi\");", "Console.WriteLine(\"Hi\");", "Exact casing `WriteLine` (W aur L capital) hona chahiye.")
            }),
            BestPracticesJson = Json(new[]
            {
                "String concatenation (`+`) ki jagah string interpolation (`$\"...\"`) prefer karein.",
                "Console learning apps mein `Console.WriteLine` perfect hai; Web APIs mein `ILogger` use karein.",
                "Currency/numbers ke liye format specifiers (`:N2`, `:C`) ka use karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`WriteLine()` = print + newline.",
                "`Write()` = print on same line.",
                "`$\"{var}\"` = clean string interpolation."
            }),
            Summary = "`Console.WriteLine()` learning aur CLI apps mein stdout par output dikhane ka sabse essential tool hai — string interpolation ke saath aur bhi powerful ban jaata hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        string product = "Monitor";
        decimal price = 14999.50m;
        Console.WriteLine($"Product: {product} | Price: Rs. {price:N2}");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("E-Commerce Receipt Printing", "E-commerce", "Receipt lines align karke print karna.", """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("---- RECEIPT ----");
        Console.WriteLine($"Item: USB-C Hub   Rs. {1299:N2}");
        Console.WriteLine($"GST (18%):        Rs. {233.82:N2}");
        Console.WriteLine($"Total:            Rs. {1532.82:N2}");
    }
}
""", "---- RECEIPT ----\nItem: USB-C Hub   Rs. 1,299.00\nGST (18%):        Rs. 233.82\nTotal:            Rs. 1,532.82", 1),
                Example("Progress Style Same-Line Output", "Inventory", "`Console.Write()` se ek hi line par status jodna.", """
using System;

class Program
{
    static void Main()
    {
        Console.Write("Syncing inventory... ");
        Console.Write("120 items... ");
        Console.WriteLine("DONE!");
    }
}
""", "Syncing inventory... 120 items... DONE!", 2),
                Example("Structured Log Line Format (Production Style)", "Authentication", "Real apps jaisa timestamped structured console output.", """
using System;

class Program
{
    static void Main()
    {
        string level = "INFO";
        string msg = "JWT token validated";
        Console.WriteLine($"[{level}] {msg}");
    }
}
""", "[INFO] JWT token validated", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Print Using Write & WriteLine", "`Console.Write` aur `Console.WriteLine` use karke ek hi line par exact print karein:\n`Total: 150`", """
using System;

class Program
{
    static void Main()
    {
        int a = 100;
        int b = 50;
        // Write aur WriteLine se exact "Total: 150" print karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        int a = 100;
        int b = 50;
        Console.Write("Total: ");
        Console.WriteLine(a + b);
    }
}
""", "Total: 150", "`Console.Write(\"Total: \");` ke baad `Console.WriteLine(a + b);` call karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`Console.Write(\"Hi\"); Console.Write(\"C#\");` ka output kya hoga?", "`Write()` newline add nahi karta, isliye dono ek hi line mein chipak jaate hain.", 1,
                    ("Hi\nC#", false), ("HiC#", true), ("Hi C#", false), ("Error", false)),
                Question("String ke andar `{variable}` embed karne ke liye opening quote se pehle kaunsa symbol lagta hai?", "`$` symbol interpolated string batata hai.", 2,
                    ("@", false), ("#", false), ("$", true), ("&", false)),
                Question("Production ASP.NET Core APIs mein `Console.WriteLine` ki jagah kya use karte hain?", "Real APIs structured logging ke liye `ILogger<T>` use karti hain.", 3,
                    ("Console.Read()", false), ("ILogger<T>", true), ("MessageBox", false), ("alert()", false))
            }
        },

        // ============================================================
        // LESSON 8: Console.ReadLine()
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 8,
            Title = "Console.ReadLine()",
            Slug = "console-readline",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "User se input lena, nullable `string?` handle karna aur `int.TryParse()` se safe conversion seekhein.",
            LearningObjectivesJson = Json(new[]
            {
                "`Console.ReadLine()` se keyboard/stdin input read karna.",
                "Samajhna ki `ReadLine()` hamesha `string?` (nullable string) return karta hai.",
                "Numbers read karte waqt `int.TryParse()` se crash se bachna."
            }),
            WhatIsConcept = "`Console.ReadLine()` user ke type kiye hue text ko Enter dabane tak read karta hai aur **`string?`** ke roop mein return karta hai.",
            WhyWeNeedIt = "Interactive programs sirf output nahi dete, user se input bhi lete hain — jaise naam, age, menu choice ya search query.",
            HinglishExplanation = "Jab `Console.ReadLine()` chalta hai, program ruk jaata hai aur user ke **Enter** dabane ka wait karta hai.\n\n**Do Golden Rules:**\n1. `ReadLine()` hamesha **string** return karta hai (even agar user `25` type kare!).\n2. Agar stream end ho jaaye to ye **`null`** bhi return kar sakta hai — isliye modern C# mein `string? input = Console.ReadLine();` likhna best practice hai.\n3. Number chahiye ho to `int.Parse` ki jagah **`int.TryParse`** use karo taaki `\"abc\"` type karne par app crash na ho!",
            EnglishTechnicalDefinition = "`Console.ReadLine()` reads the next line of characters from the standard input stream (`stdin`) and returns it as a nullable string (`string?`), or `null` if no more lines are available.",
            SyntaxCode = """
string? name = Console.ReadLine();
int age;
bool valid = int.TryParse(Console.ReadLine(), out age);
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter your name:");
        // Interactive Playground mein 'Standard Input (stdin)' box se input milta hai
        string? name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name))
            name = "Guest Learner";

        Console.WriteLine($"Welcome, {name}!");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("string? name = Console.ReadLine();", "Nullable string variable stdin se ek line read karta hai."),
                Line("string.IsNullOrWhiteSpace(name)", "Check karta hai ki user ne blank/null to nahi chhoda."),
                Line("Console.WriteLine($\"Welcome, {name}!\");", "Safe default ya user input ke saath greeting print karta hai.")
            }),
            ExpectedOutput = "Enter your name:\nWelcome, Guest Learner!",
            HowItWorksInternally = "`Console.ReadLine()` OS ke **Standard Input (`stdin`)** buffer se newline (`\\n` / `\\r\\n`) tak characters read karta hai. Hamare Docker playground mein jo text aap `stdin` input field mein dete hain woh exactly isi stream par bheja jaata hai.",
            AspNetCoreUsage = "Web APIs mein `Console.ReadLine()` use nahi hota — wahan user input **HTTP JSON body, Query string, ya Route parameters** (`[FromBody]`, `[FromQuery]`) ke through aata hai aur automatic validation hoti hai.",
            AspNetCoreCodeExample = """
[HttpPost("register")]
public IActionResult Register([FromBody] RegisterDto dto)
{
    if (!ModelState.IsValid) return BadRequest(ModelState);
    return Ok(new { Message = $"Welcome {dto.FullName}" });
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Direct int mein assign karna", "int age = Console.ReadLine();", "int.TryParse(Console.ReadLine(), out int age);", "`ReadLine()` string return karta hai — integer mein directly assign nahi ho sakta (CS0029)."),
                Mistake("Bina validation `int.Parse()`", "int x = int.Parse(Console.ReadLine()!);", "if (int.TryParse(Console.ReadLine(), out int x)) { ... }", "Agar user `hello` type kare to `int.Parse` `FormatException` dekar crash ho jaata hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Hamesha `string?` aur `string.IsNullOrWhiteSpace()` check karein.",
                "Numbers parse karne ke liye `int.TryParse` / `decimal.TryParse` prefer karein.",
                "User ko clear prompt dein ki kya input expected hai."
            }),
            QuickNotesJson = Json(new[]
            {
                "`ReadLine()` always returns `string?`.",
                "Safe number parsing = `int.TryParse(...)`.",
                "Null/empty input ko gracefully handle karein."
            }),
            Summary = "`Console.ReadLine()` console apps ko interactive banata hai — hamesha nullable check aur `TryParse()` ke saath safe input handling karein.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        string? city = Console.ReadLine();
        Console.WriteLine($"City: {(string.IsNullOrWhiteSpace(city) ? "Pune" : city)}");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Employee Name Lookup", "Employee Management", "Input blank ho to default employee message handle karna.", """
using System;

class Program
{
    static void Main()
    {
        string? empName = Console.ReadLine();
        string display = string.IsNullOrWhiteSpace(empName) ? "Unknown Employee" : empName;
        Console.WriteLine($"Searching HR record for: {display}");
    }
}
""", "Searching HR record for: Unknown Employee", 1),
                Example("Safe Quantity Parsing (Inventory)", "Inventory", "`int.TryParse` se safe numeric input validation.", """
using System;

class Program
{
    static void Main()
    {
        string rawInput = "25"; // Simulated ReadLine() value
        if (int.TryParse(rawInput, out int qty) && qty > 0)
            Console.WriteLine($"Valid stock quantity: {qty}");
        else
            Console.WriteLine("Invalid quantity entered!");
    }
}
""", "Valid stock quantity: 25", 2),
                Example("Fallback Default Input Pattern (Production Style)", "E-commerce", "Null-coalescing operator ke saath defensive input reading.", """
using System;

class Program
{
    static void Main()
    {
        string raw = Console.ReadLine() ?? "";
        string coupon = string.IsNullOrWhiteSpace(raw) ? "NONE" : raw.Trim().ToUpperInvariant();
        Console.WriteLine($"Applied Coupon: {coupon}");
    }
}
""", "Applied Coupon: NONE", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Greet User Safely", "Ek line `Console.ReadLine()` se read karein. Agar input empty/null ho to `\"Learner\"` maan lein. Print karein:\n`Hello, Learner!`", """
using System;

class Program
{
    static void Main()
    {
        string? name = Console.ReadLine();
        // Safe check lagakar Hello, {name}! print karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        string? name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name))
            name = "Learner";
        Console.WriteLine($"Hello, {name}!");
    }
}
""", "Hello, Learner!", "`string.IsNullOrWhiteSpace(name)` check karke default `\"Learner\"` set karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`Console.ReadLine()` ka return type modern C# mein kya hota hai?", "Stream end hone par `null` aa sakta hai, isliye return type `string?` hai.", 1,
                    ("int", false), ("string?", true), ("char", false), ("void", false)),
                Question("User input se integer safely nikalne ka best method kaunsa hai?", "`int.TryParse` invalid input par exception throw nahi karta, `false` return karta hai.", 2,
                    ("int.Parse()", false), ("int.TryParse()", true), ("Convert.ToInt32()", false), ("Direct cast (int)", false)),
                Question("Web APIs (ASP.NET Core) mein `Console.ReadLine()` kyun use nahi hota?", "Web APIs HTTP requests (JSON body, query, route) receive karti hain, terminal stdin nahi.", 3,
                    ("C# mein allowed nahi hai", false), ("Web APIs HTTP requests leti hain, console stdin nahi", true), ("Slow hota hai", false), ("Sirf .NET 6 mein tha", false))
            }
        },

        // ============================================================
        // LESSON 9: Semicolon
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 9,
            Title = "Semicolon (;)",
            Slug = "semicolon",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 10,
            ShortSummary = "Jaaniye semicolon `;` kahan mandatory hai aur kahan kabhi nahi lagana chahiye (CS1002 & empty statement bug!).",
            LearningObjectivesJson = Json(new[]
            {
                "Statements aur blocks mein semicolon rule samajhna.",
                "Multi-line statements ko cleanly likhna.",
                "`if (x > 0);` jaise dangerous hidden bug se bachna."
            }),
            WhatIsConcept = "C# mein **semicolon (`;`)** ek full-stop (`.`) ki tarah hai — ye compiler ko batata hai ki ek statement yahan khatam hua.",
            WhyWeNeedIt = "C# whitespace-independent hai, isliye aap ek statement ko 3 lines mein likh sakte hain ya 2 chhote statements ek line par. Semicolon bina confusion ke statement ki exact boundary batata hai.",
            HinglishExplanation = "Simple golden rule yaad rakhein:\n- **Action statements** ke end mein `;` **lagta hai**: variables, method calls, `return`, `using`, `break`.\n- **Block headers** (`class`, `namespace`, `if`, `for`, `while`, method signature) ke end mein `;` **NAHI lagta** — unke baad `{ }` aate hain!\n\n**Danger Bug Alert:** Agar aapne galti se `if (isAdmin);` likh diya, to compiler ko lagta hai `if` khatam ho gaya aur neeche ka code **hamesha chal jaayega** — chahe user admin ho ya nahi! Ye security vulnerability ban sakta hai!",
            EnglishTechnicalDefinition = "The semicolon (`;`) is the statement terminator in C#. Declarations, expressions, and jump statements end with `;`, whereas compound blocks (`class`, `if`, `for`, methods) are delimited by braces `{}`.",
            SyntaxCode = """
int count = 10;          // Semicolon required
Console.WriteLine(count); // Semicolon required

if (count > 5)           // NO semicolon here!
{
    Console.WriteLine("Big");
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        // Multi-line statement — single semicolon at the end
        string message = "Hello " +
                         "from " +
                         "C# Academy!";

        Console.WriteLine(message);
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("string message = \"Hello \" + ... ;", "Teen lines mein spread statement, par end mein ek hi `;` hai."),
                Line("Console.WriteLine(message);", "Output print karne wala statement `;` par khatam hua.")
            }),
            ExpectedOutput = "Hello from C# Academy!",
            HowItWorksInternally = "Roslyn lexer `;` token ko dekh kar syntax tree (AST) mein ek statement node close karta hai. Sirf akela `;` ek valid *Empty Statement* banata hai — jo `if (...) ;` bug create karta hai.",
            AspNetCoreUsage = "LINQ query chains aur Fluent API configurations multiple lines par likhte waqt sirf poori chain ke end mein ek semicolon lagta hai.",
            AspNetCoreCodeExample = """
var activeUsers = db.Users
    .AsNoTracking()
    .Where(u => u.IsActive)
    .OrderBy(u => u.FullName)
    .ToList(); // Sirf end mein ek semicolon!
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("`if` ke baad galti se semicolon", "if (false); { Console.WriteLine(\"Hacked!\"); }", "if (false) { Console.WriteLine(\"Safe\"); }", "Semicolon ek empty body bana deta hai, isliye block hamesha execute ho jaata hai!"),
                Mistake("`class` header par semicolon", "class Demo; { }", "class Demo { }", "Class declaration ke baad `{ }` aata hai, `;` nahi.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Ek line par ek hi statement likhein (readability best practice).",
                "Code analyzer warnings (jaise CS0642 'Possible mistaken empty statement') ko kabhi ignore na karein.",
                "Multi-line method chains mein indentation consistent rakhein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`;` = full stop for C# statements.",
                "NEVER put `;` after `if (...)`, `for (...)`, or `class X`.",
                "Multi-line fluent chain = 1 semicolon at the end."
            }),
            Summary = "Semicolon C# ka statement terminator hai — iski sahi placement CS1002 errors aur dangerous `if (...);` logic bugs dono se bachati hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int x = 10;
        if (x > 5)
        {
            Console.WriteLine("x is greater than 5");
        }
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Auth Condition Bug Avoidance", "Authentication", "Sahi `if` block bina extra semicolon ke security check karta hai.", """
using System;

class Program
{
    static void Main()
    {
        bool isAuthenticated = false;
        if (isAuthenticated)
        {
            Console.WriteLine("Access Granted");
        }
        else
        {
            Console.WriteLine("Access Denied");
        }
    }
}
""", "Access Denied", 1),
                Example("Multi-line E-Commerce Total", "E-commerce", "Badi calculation readable multi-line format mein ek semicolon ke saath.", """
using System;

class Program
{
    static void Main()
    {
        decimal total = 1000m
                      + 250m
                      - 100m;
        Console.WriteLine($"Final Bill: Rs. {total}");
    }
}
""", "Final Bill: Rs. 1150", 2),
                Example("Fluent String Chaining (Production Style)", "Inventory", "Real-world method chaining jisme semicolon sirf end mein aata hai.", """
using System;

class Program
{
    static void Main()
    {
        string sku = "  ab-123  "
            .Trim()
            .ToUpperInvariant();
        Console.WriteLine($"Normalized SKU: {sku}");
    }
}
""", "Normalized SKU: AB-123", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Fix the Semicolon Errors", "Neeche diye code mein missing semicolon aur extra `if` semicolon fix karein taaki sirf `Approved` print ho jab `score >= 50`.", """
using System;

class Program
{
    static void Main()
    {
        int score = 30
        if (score >= 50);
        {
            Console.WriteLine("Approved")
        }
        else
        {
            Console.WriteLine("Retry");
        }
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        int score = 30;
        if (score >= 50)
        {
            Console.WriteLine("Approved");
        }
        else
        {
            Console.WriteLine("Retry");
        }
    }
}
""", "Retry", "`int score = 30;` par `;` add karein, `if (score >= 50);` se `;` hatayein, aur `Approved` line ke end mein `;` lagayein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                QuestionWithCode("Is code ka output kya hoga?", "int x = 1;\nif (x > 10);\n{\n    Console.WriteLine(\"Hi\");\n}", "`if` ke baad laga `;` empty statement banata hai, isliye `{ Console.WriteLine(\"Hi\"); }` hamesha chal jaata hai.", 1,
                    ("Kuch print nahi hoga", false), ("Hi", true), ("Compile error", false), ("1", false)),
                Question("Missing semicolon par C# compiler normally kaunsa error deta hai?", "CS1002 ka matlab hai '; expected'.", 2,
                    ("CS1002", true), ("CS404", false), ("NullReferenceException", false), ("StackOverflowException", false)),
                Question("Inme se kiske end mein semicolon NAHI lagta?", "Class header ke baad curly braces `{ }` aate hain, semicolon nahi.", 3,
                    ("return 0;", false), ("using System;", false), ("class Employee", true), ("int a = 5;", false))
            }
        },

        // ============================================================
        // LESSON 10: Curly Braces
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 10,
            Title = "Curly Braces ({ })",
            Slug = "curly-braces",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 12,
            ShortSummary = "Scope, code blocks aur Allman style formatting ko deeply samjhein.",
            LearningObjectivesJson = Json(new[]
            {
                "Curly braces `{ }` se code blocks aur variable scope banana.",
                "Opening `{` aur closing `}` ko match rakhna.",
                "C# ka official Allman brace style convention jaanna."
            }),
            WhatIsConcept = "**Curly braces (`{ }`)** code ka ek **block** aur **scope** (seemayein) define karte hain — batate hain ki koi namespace, class, method, `if`, ya loop kahan se shuru aur kahan khatam hota hai.",
            WhyWeNeedIt = "Local variables sirf usi `{ }` block ke andar zinda rehte hain jahan woh banaye gaye hain. Isse unintended side-effects aur variable name clashes rukte hain.",
            HinglishExplanation = "Curly braces ko ek **kamre ki deewaron** ki tarah samjhein:\n- `{` = Gate open (room starts)\n- `}` = Gate close (room ends)\n\nJo variable kamre ke andar banega, woh **bahar access nahi hoga**! Aur jitne `{` khologe, utne hi `}` band karne honge — warna compiler CS1513 (`} expected`) error dega.\n\nC# community mein **Allman Style** standard hai (opening `{` nayi line par) — Visual Studio bhi automatically yahi format karta hai!",
            EnglishTechnicalDefinition = "Curly braces `{}` delimit compound statements and lexical scopes in C#, defining the lifetime and visibility of local variables as well as the body of namespaces, types, methods, and control-flow structures.",
            SyntaxCode = """
if (condition)
{
    int temp = 42; // Sirf is block ke andar accessible
    Console.WriteLine(temp);
}
// Console.WriteLine(temp); // ERROR: temp yahan exist nahi karta!
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int outer = 10;
        {
            int inner = 20;
            Console.WriteLine($"Inside block: {outer + inner}");
        }
        Console.WriteLine($"Outside block: {outer}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int outer = 10;", "Main method ke scope mein — inner block mein bhi visible hai."),
                Line("int inner = 20;", "Sirf inner `{ }` ke andar valid hai."),
                Line("}", "Inner block close hote hi `inner` scope se bahar ho jaata hai.")
            }),
            ExpectedOutput = "Inside block: 30\nOutside block: 10",
            HowItWorksInternally = "Compiler lexical scope stack maintain karta hai. Har `{` par naya scope push hota hai aur `}` par pop. Stack variables ka lifetime compiler static analysis se verify karta hai.",
            AspNetCoreUsage = "Middleware, `if/else`, `try/catch/finally`, object initializers (`new User { Name = \"A\" }`), aur DI registrations sab braces se neatly scoped hote hain.",
            AspNetCoreCodeExample = """
var response = new
{
    Success = true,
    Message = "Employee created"
}; // Object initializer bhi curly braces use karta hai!
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Closing brace `}` bhool jaana", "static void Main() { Console.WriteLine(\"Hi\");", "static void Main() { Console.WriteLine(\"Hi\"); }", "Har `{` ka matching `}` zaroori hai, warna CS1513 error aata hai."),
                Mistake("`if` ke andar bane variable ko bahar use karna", "if (true) { int x = 5; }\nConsole.WriteLine(x);", "int x = 0;\nif (true) { x = 5; }\nConsole.WriteLine(x);", "Block scope ke bahar variable exist nahi karta (CS0103).")
            }),
            BestPracticesJson = Json(new[]
            {
                "Hamesha single-line `if` statements mein bhi `{ }` lagane ki aadat daalein — bugs kam hote hain.",
                "Consistent Allman style follow karein (har team member ko padhna aasaan hota hai).",
                "Monaco/VS Code ke bracket matching colors ka faida uthayein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Number of `{` MUST equal number of `}`.",
                "Variable declared inside `{ }` dies at `}`.",
                "C# standard = Allman style (`{` on new line)."
            }),
            Summary = "Curly braces code ko structure aur variable scope dete hain — inhe sahi match aur nest karna clean C# coding ka golden rule hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        bool isMember = true;
        if (isMember)
        {
            string badge = "PRO";
            Console.WriteLine($"Badge: {badge}");
        }
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Object Initializer with Braces", "Employee Management", "Curly braces se ek hi expression mein properties set karna.", """
using System;

class Emp { public string Name { get; set; } = ""; public int DeptId { get; set; } }

class Program
{
    static void Main()
    {
        var e = new Emp { Name = "Karan", DeptId = 3 };
        Console.WriteLine($"{e.Name} (Dept {e.DeptId})");
    }
}
""", "Karan (Dept 3)", 1),
                Example("Safe Nested Authorization Block", "Authentication", "Nested `{ }` blocks se clear permission check.", """
using System;

class Program
{
    static void Main()
    {
        bool loggedIn = true;
        bool isAdmin = false;
        if (loggedIn)
        {
            Console.WriteLine("Logged in!");
            if (isAdmin)
                Console.WriteLine("Admin panel open");
            else
                Console.WriteLine("Standard dashboard open");
        }
    }
}
""", "Logged in!\nStandard dashboard open", 2),
                Example("Scope-Safe Variable Declaration (Production Style)", "E-commerce", "Outer scope mein result initialize karke inner block mein calculate karna.", """
using System;

class Program
{
    static void Main()
    {
        decimal discount = 0m;
        decimal cartTotal = 5000m;
        if (cartTotal >= 3000m)
        {
            discount = cartTotal * 0.10m;
        }
        Console.WriteLine($"Discount: Rs. {discount:N2}");
    }
}
""", "Discount: Rs. 500.00", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Fix the Scope Error", "`discount` ko sahi scope mein declare karein taaki exact print ho:\n`Discount Applied: 200`", """
using System;

class Program
{
    static void Main()
    {
        int total = 2000;
        if (total >= 1000)
        {
            int discount = 200;
        }
        Console.WriteLine($"Discount Applied: {discount}");
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        int total = 2000;
        int discount = 0;
        if (total >= 1000)
        {
            discount = 200;
        }
        Console.WriteLine($"Discount Applied: {discount}");
    }
}
""", "Discount Applied: 200", "`int discount = 0;` ko `if` block se upar declare karein aur andar sirf assign karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`if` block ke andar declare kiye gaye local variable ka scope kahan tak hota hai?", "Variable sirf usi `{ }` block ke andar accessible rehta hai.", 1,
                    ("Poori file mein", false), ("Sirf us `if` block ke `{ }` tak", true), ("Poore project mein", false), ("SQL Server tak", false)),
                Question("C# mein default standard brace style kaunsa hai?", "C# mein opening brace `{` new line par — Allman style — official convention hai.", 2,
                    ("Allman style", true), ("Python indent style", false), ("No braces style", false), ("XML tag style", false)),
                Question("Closing brace `}` missing hone par kaunsa typical error aata hai?", "CS1513 means `} expected`.", 3,
                    ("CS1513", true), ("DivideByZeroException", false), ("404 Not Found", false), ("CS0001", false))
            }
        }
    };
}
