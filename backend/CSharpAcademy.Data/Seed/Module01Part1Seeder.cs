using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

public static class Module01Part1Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // LESSON 1: Introduction to C# Syntax
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 1,
            Title = "Introduction to C# Syntax",
            Slug = "introduction-to-csharp-syntax",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Samjhein ki C# kya hai, .NET ke saath kaise kaam karta hai, aur C# syntax rules kyun zaroori hain.",
            LearningObjectivesJson = Json(new[]
            {
                "Samajhna ki C# aur .NET platform ek saath kaise kaam karte hain.",
                "Syntax ka matlab aur compiler ke grammar rules jaanna.",
                "Apna pehla valid C# program likhna aur output dekhna.",
                "Real-world enterprise apps mein C# kahan use hota hai ye jaanna."
            }),
            WhatIsConcept = "C# (pronounced 'C-Sharp') Microsoft ki modern, strongly-typed, object-oriented programming language hai. **Syntax** ka matlab hai woh rules aur grammar jinke through hum compiler ko samjhate hain ki hamara code kya karega — bilkul jaise English ya Hindi ke grammar rules hote hain.",
            WhyWeNeedIt = "Computer directly English ya Hindi nahi samajhta. Agar aap galat grammar (syntax) likhenge, to C# compiler turant red error dekar rok dega taaki bug runtime par user tak na pahunche. Clean syntax ki wajah se bade teams mein hazaron developers ek hi codebase ko safely maintain kar sakte hain.",
            HinglishExplanation = "Sochiye aap kisi restaurant mein order de rahe hain. Agar aap clear order dein — '1 Paneer Tikka, medium spicy' — to chef turant sahi dish bana deta hai. Bilkul waise hi **C# syntax** woh clear language hai jisse aap .NET compiler ko exact instructions dete hain.\n\n**What?** C# ek versatile language hai jo Web APIs (ASP.NET Core), Desktop apps, Cloud microservices, aur Unity games banane mein use hoti hai.\n**Why?** Kyunki ye strongly-typed hai, fast hai, aur garbage collection memory automatically manage karta hai.\n**How?** Aap `.cs` file mein code likhte hain → C# compiler (Roslyn) usse IL (Intermediate Language) mein compile karta hai → .NET Runtime (CLR) usse machine code mein chala deta hai.\n**When to use?** Jab bhi scalable backend API, enterprise ERP, ya secure microservice banana ho.",
            EnglishTechnicalDefinition = "C# is a modern, type-safe, object-oriented programming language developed by Microsoft that runs on the .NET runtime (CLR). C# syntax defines the formal grammar governing statements, declarations, expressions, and blocks validated at compile time by the Roslyn compiler.",
            SyntaxCode = """
using System;

namespace MyFirstApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to C# Learning Academy!");
        }
    }
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        // Ye line console par greeting print karti hai
        Console.WriteLine("Namaste! Main C# seekh raha hoon.");
        Console.WriteLine("C# + .NET = Powerful Backend!");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("using System;", "System namespace ko import karta hai taaki hum Console class directly use kar sakein."),
                Line("class Program", "Ek container/blueprint define karta hai jiske andar hamara code rehta hai."),
                Line("static void Main()", "Program ka entry point — execution hamesha yahan se start hota hai."),
                Line("Console.WriteLine(...);", "Screen/console par message print karke new line par jaata hai. End mein semicolon (;) mandatory hai.")
            }),
            ExpectedOutput = "Namaste! Main C# seekh raha hoon.\nC# + .NET = Powerful Backend!",
            HowItWorksInternally = "Jab aap Run dabate hain: (1) Roslyn compiler aapke C# syntax ko check karta hai. (2) Agar koi error na ho to code ek `.dll` (IL bytecode) file mein compile hota hai. (3) CLR (Common Language Runtime) Just-In-Time (JIT) compiler se usse CPU ke machine instructions mein convert karke execute karta hai.",
            AspNetCoreUsage = "Har ASP.NET Core Web API project C# syntax rules par hi chalta hai. Controllers, Services, Middleware, DTOs aur EF Core DbContext sab `.cs` files mein isi strict syntax ke saath likhe jaate hain.",
            AspNetCoreCodeExample = """
// Production ASP.NET Core Controller example
[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult CheckStatus()
    {
        return Ok(new { Service = "C# Academy API", Status = "Healthy" });
    }
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Semicolon (;) bhool jaana", "Console.WriteLine(\"Hello\")", "Console.WriteLine(\"Hello\");", "C# mein har statement `;` par khatam hota hai, warna CS1002 error aata hai."),
                Mistake("Double quotes ki jagah single quotes", "Console.WriteLine('Hello');", "Console.WriteLine(\"Hello\");", "Text (string) hamesha double quotes `\" \"` mein hota hai; single quotes sirf ek character (`char`) ke liye hain."),
                Mistake("Galat capitalization", "console.writeline(\"Hi\");", "Console.WriteLine(\"Hi\");", "C# case-sensitive hai — `Console` aur `WriteLine` mein capital letters zaroori hain.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Hamesha meaningful names aur clean indentation (4 spaces) use karein.",
                "Compiler errors ko dhyan se padhein — error number (jaise CS1002) aur line number exact problem batate hain.",
                "Har naye concept ko khud code run karke experiment karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "C# Roslyn compiler se IL mein compile hota hai.",
                "Execution hamesha CLR (Common Language Runtime) karta hai.",
                "Syntax errors runtime se pehle hi pakde jaate hain."
            }),
            Summary = "C# syntax woh grammar hai jisse hum secure aur fast .NET applications banate hain. Har valid program clear structure, case-sensitive names aur semicolons follow karta hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Hello, C# Learning Academy!");
        Console.WriteLine("Aaj mera pehla C# program chala!");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Employee Onboarding Welcome", "Employee Management", "Ek naye employee ko onboard karte waqt system console log print karta hai.", """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Employee Onboarding System ===");
        Console.WriteLine("Employee: Rohit Sharma");
        Console.WriteLine("Department: Backend Engineering");
        Console.WriteLine("Status: Onboarding Complete");
    }
}
""", "=== Employee Onboarding System ===\nEmployee: Rohit Sharma\nDepartment: Backend Engineering\nStatus: Onboarding Complete", 1),
                Example("E-Commerce Order Confirmation", "E-commerce", "Order place hone ke baad customer summary message display karne ka beginner example.", """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Order Confirmed!");
        Console.WriteLine("Order ID: ORD-2026-101");
        Console.WriteLine("Product: Wireless Mechanical Keyboard");
        Console.WriteLine("Amount Paid: Rs. 3,499");
    }
}
""", "Order Confirmed!\nOrder ID: ORD-2026-101\nProduct: Wireless Mechanical Keyboard\nAmount Paid: Rs. 3,499", 2),
                Example("Inventory Startup Banner (Production Style)", "Inventory", "Structured static helper method ke saath startup status print karna — real microservices ki tarah.", """
using System;

namespace InventoryService
{
    class Program
    {
        static void Main()
        {
            PrintServiceBanner("Inventory API", "v1.0.0", "READY");
        }

        static void PrintServiceBanner(string name, string version, string status)
        {
            Console.WriteLine($"[SERVICE] {name} ({version}) -> Status: {status}");
        }
    }
}
""", "[SERVICE] Inventory API (v1.0.0) -> Status: READY", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Print Your Academy Greeting", "Aisa C# program likhein jo exact do lines print kare:\nLine 1: `Hello C# Developer`\nLine 2: `Ready to build Web APIs!`", """
using System;

class Program
{
    static void Main()
    {
        // Yahan apna code likhein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Hello C# Developer");
        Console.WriteLine("Ready to build Web APIs!");
    }
}
""", "Hello C# Developer\nReady to build Web APIs!", "`Console.WriteLine(\"...\");` ko do baar call karein aur exact spelling/capitalization match karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("C# code ko IL (Intermediate Language) mein kaun compile karta hai?", "Microsoft ka modern C# compiler Roslyn source code ko IL (.dll) mein convert karta hai.", 1,
                    ("Roslyn Compiler", true), ("SQL Server Engine", false), ("Browser JS Engine", false), ("Bootstrap CLI", false)),
                Question("C# mein har statement kis character par khatam hona chahiye?", "Statement terminator semicolon `;` compiler ko batata hai ki ek instruction yahan khatam hui.", 2,
                    ("Colon (:)", false), ("Semicolon (;)", true), ("Comma (,)", false), ("Dot (.)", false)),
                Question("String literal likhne ke liye kaunse quotes use hote hain?", "C# mein string hamesha double quotes `\" \"` mein likha jaata hai.", 3,
                    ("Single quotes ' '", false), ("Double quotes \" \"", true), ("Backticks ` `", false), ("Angle brackets < >", false))
            }
        },

        // ============================================================
        // LESSON 2: Basic C# Program Structure
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 2,
            Title = "Basic C# Program Structure",
            Slug = "basic-csharp-program-structure",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Ek complete C# file ka anatomy — using, namespace, class, Main method aur statements ka flow.",
            LearningObjectivesJson = Json(new[]
            {
                "Ek classic C# program ke 5 main parts pehchanna.",
                "Har block ke nesting order (namespace → class → method → statement) ko samajhna.",
                "Apne console app ko logically organize karna."
            }),
            WhatIsConcept = "Basic C# program structure ek tree/box-inside-box architecture hota hai: sabse upar `using` directives, phir `namespace`, uske andar `class`, class ke andar `Main()` method, aur method ke andar executable statements.",
            WhyWeNeedIt = "Bade real-world projects mein hundreds of files hoti hain. Predictable structure ki wajah se koi bhi developer naya code dekhkar turant samajh jaata hai ki dependencies kahan hain, logic kahan hai, aur program start kahan se hoga.",
            HinglishExplanation = "Ise ek **company building** ki tarah sochiye:\n- `using System;` = Reception se zaroori tools/contacts mangwana\n- `namespace` = Company ka department floor (e.g. `HRSystem`)\n- `class` = Us floor ka ek specific room/blueprint (e.g. `EmployeeApp`)\n- `Main()` = Main entrance gate jahan se kaam shuru hota hai\n- `Statements` = Room ke andar hone wale actual tasks!\n\nIs structure ko ek baar samajh liya to ASP.NET Core, Worker Services, aur Class Libraries sab easily samajh aa jaayenge.",
            EnglishTechnicalDefinition = "A traditional C# source file consists of using directives, an optional namespace declaration, one or more type declarations (such as classes), a static entry-point method named Main, and executable statements enclosed in curly braces.",
            SyntaxCode = """
// 1. Using directives (Dependencies)
using System;

// 2. Namespace (Logical group)
namespace MyCompany.Application
{
    // 3. Class (Blueprint)
    class Program
    {
        // 4. Entry Point Method
        static void Main(string[] args)
        {
            // 5. Executable Statements
            Console.WriteLine("Structured C# Program");
        }
    }
}
""",
            BasicExampleCode = """
using System;

namespace AcademyDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            string appName = "C# Learning Academy";
            Console.WriteLine("Starting " + appName);
            Console.WriteLine("All 5 sections are in proper order!");
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("using System;", "Built-in .NET types like Console aur String ko accessible banata hai."),
                Line("namespace AcademyDemo", "Is file ke classes ko unique naam/scope deta hai."),
                Line("class Program", "Methods aur data ko hold karne wala container."),
                Line("static void Main(string[] args)", "CLR sabse pehle is method ko run karta hai; `args` command-line arguments leta hai."),
                Line("string appName = \"...\";", "Ek local variable declare aur initialize karta hai.")
            }),
            ExpectedOutput = "Starting C# Learning Academy\nAll 5 sections are in proper order!",
            HowItWorksInternally = "Compilation ke waqt compiler saare `using` directives se namespaces resolve karta hai, phir project mein ek valid entry point (`Main`) dhoondhta hai. Metadata table mein namespace + class full name (`AcademyDemo.Program`) store hota hai.",
            AspNetCoreUsage = "ASP.NET Core APIs mein bhi exact yahi hierarchy follow hoti hai — bas `Main()` ke andar `WebApplication.CreateBuilder(args)` aur middleware pipeline configure hoti hai.",
            AspNetCoreCodeExample = """
using Microsoft.AspNetCore.Builder;

namespace CSharpAcademy.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();
            app.MapGet("/", () => "API Running");
            app.Run();
        }
    }
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Statement ko seedha class ke andar likhna", "class Program { Console.WriteLine(\"Hi\"); }", "class Program { static void Main() { Console.WriteLine(\"Hi\"); } }", "Executable code hamesha kisi method (jaise `Main`) ke andar hona chahiye."),
                Mistake("`using` ko namespace ke baad galat jagah", "class Program { using System; }", "using System;\nclass Program { }", "`using` directives file ke top par (ya namespace ke top par) likhe jaate hain.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Ek file mein normally ek primary class rakhein.",
                "File-scoped namespace (`namespace MyApp;`) C# 10+ mein clean aur modern style hai.",
                "Unused `using` statements ko remove rakhein taaki code readable rahe."
            }),
            QuickNotesJson = Json(new[]
            {
                "Order: using -> namespace -> class -> Main -> statements",
                "Executable line class body mein directly nahi aa sakti.",
                "Ek project mein normally sirf ek Main entry point hota hai."
            }),
            Summary = "Har traditional C# program 5 clear layers mein organize hota hai — using, namespace, class, Main method, aur statements.",
            StarterPlaygroundCode = """
using System;

namespace MyFirstStructure
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Step 1: Using System loaded");
            Console.WriteLine("Step 2: Inside Main method");
        }
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Authentication Login Logger", "Authentication", "Login workflow ka clean structured console representation.", """
using System;

namespace AuthApp
{
    class Program
    {
        static void Main()
        {
            string userEmail = "ashok@company.com";
            Console.WriteLine("Auth Service Initialized");
            Console.WriteLine($"Checking credentials for: {userEmail}");
            Console.WriteLine("Result: Token Issued");
        }
    }
}
""", "Auth Service Initialized\nChecking credentials for: ashok@company.com\nResult: Token Issued", 1),
                Example("Inventory Stock Check", "Inventory", "Structured class aur helper method call karke warehouse item check karna.", """
using System;

namespace InventoryTracker
{
    class Program
    {
        static void Main()
        {
            CheckStock("Laptop Stand", 25);
        }

        static void CheckStock(string item, int qty)
        {
            Console.WriteLine($"Item: {item} | Qty: {qty} | Status: In Stock");
        }
    }
}
""", "Item: Laptop Stand | Qty: 25 | Status: In Stock", 2),
                Example("Employee Salary Slip (Production Style)", "Employee Management", "Data aur display logic alag method mein rakhkar clean separation dikhana.", """
using System;

namespace HR.Payroll
{
    class PayrollApp
    {
        static void Main()
        {
            PrintSlip("Priya Verma", 65000m);
        }

        static void PrintSlip(string employeeName, decimal salary)
        {
            Console.WriteLine($"Employee: {employeeName}");
            Console.WriteLine($"Monthly Salary: Rs. {salary:N2}");
        }
    }
}
""", "Employee: Priya Verma\nMonthly Salary: Rs. 65,000.00", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Create a Structured Inventory App", "`WarehouseApp` namespace aur `Program` class ke andar `Main()` likhein jo exact print kare:\n`Warehouse Ready`\n`Total Items: 50`", """
using System;

// Namespace aur class structure complete karein
""", """
using System;

namespace WarehouseApp
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Warehouse Ready");
            Console.WriteLine("Total Items: 50");
        }
    }
}
""", "Warehouse Ready\nTotal Items: 50", "`namespace WarehouseApp { class Program { static void Main() { ... } } }` structure follow karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Traditional C# program mein sahi nesting order kaunsa hai?", "Sabse bahar namespace, uske andar class, phir Main method aur uske andar statements hote hain.", 1,
                    ("class -> namespace -> Main", false), ("namespace -> class -> Main -> statements", true), ("Main -> class -> namespace", false), ("statement -> using -> class", false)),
                Question("Kya hum `Console.WriteLine()` directly class body ke andar (bina method ke) likh sakte hain?", "Nahi! Executable statements sirf method/constructor jaise member ke andar likhi ja sakti hain.", 2,
                    ("Haan, hamesha", false), ("Nahi, compile error aata hai", true), ("Sirf Debug mode mein", false), ("Sirf Linux par", false)),
                Question("`Main(string[] args)` mein `args` kya hota hai?", "`args` command-line se pass kiye gaye text arguments ka array hai.", 3,
                    ("Database connection", false), ("Command-line arguments array", true), ("CSS styles", false), ("Return code", false))
            }
        },

        // ============================================================
        // LESSON 3: using System
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 3,
            Title = "using System Directive",
            Slug = "using-system",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 12,
            ShortSummary = "Samjhein `using System;` kya karta hai, fully qualified names kya hain, aur global usings kaise kaam karte hain.",
            LearningObjectivesJson = Json(new[]
            {
                "`using` directive aur `System` namespace ka role samajhna.",
                "`Console.WriteLine()` vs `System.Console.WriteLine()` ka difference jaanna.",
                "Modern C# `ImplicitUsings` / `global using` concept samajhna."
            }),
            WhatIsConcept = "`using System;` ek directive hai jo compiler ko batata hai ki hum `System` namespace ki built-in classes (`Console`, `String`, `DateTime`, `Math`, `Convert`) bina unka poora address likhe directly use karna chahte hain.",
            WhyWeNeedIt = "Agar `using System;` na ho, to har line par aapko `System.Console.WriteLine(...)` aur `System.DateTime.Now` likhna padega — jo code ko lamba aur padhne mein boring bana deta hai.",
            HinglishExplanation = "Maan lijiye aapke phone mein `System` naam ka ek folder hai jisme bahut useful apps (`Console`, `Math`, `DateTime`) hain.\n- Agar aap upar `using System;` likhte hain, to compiler samajh jaata hai: *'Is folder ke apps shortcut se open kar lena.'*\n- Agar aap nahi likhte, to har baar poora path likhna padta hai: `System.Console.WriteLine(...)`.\n\n**Bonus (Modern C# 10+):** Aajkal ASP.NET Core aur `.NET 8` templates mein `.csproj` file ke andar `<ImplicitUsings>enable</ImplicitUsings>` hota hai, isliye `System` automatically include ho jaata hai — phir bhi ise seekhna interview aur fundamentals ke liye bahut zaroori hai!",
            EnglishTechnicalDefinition = "A `using` directive imports types defined in a specified namespace into the current compilation unit, allowing developers to reference those types by short name rather than fully qualified name. `System` is the root namespace of the .NET Base Class Library (BCL).",
            SyntaxCode = """
using System;
using System.Collections.Generic;
using System.Linq;
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        // Short name (using System; ki wajah se)
        Console.WriteLine("Short name works!");

        // Fully qualified name (hamesha kaam karta hai)
        System.Console.WriteLine("Full name also works!");
        Console.WriteLine("Current Year: " + DateTime.Now.Year);
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("using System;", "`System` namespace ke types (Console, DateTime, Math) import karta hai."),
                Line("Console.WriteLine(...);", "`System.` likhne ki zaroorat nahi padi."),
                Line("System.Console.WriteLine(...);", "Fully qualified name — bina `using` ke bhi compile hota hai.")
            }),
            ExpectedOutput = "Short name works!\nFull name also works!\nCurrent Year: 2026",
            HowItWorksInternally = "`using` koi runtime performance cost nahi daalta! Ye sirf **compile-time shortcut** hai. Compiled `.dll` file mein `Console` aur `System.Console` dono exact same full metadata name rakhte hain.",
            AspNetCoreUsage = "ASP.NET Core controllers mein hum `using Microsoft.AspNetCore.Mvc;`, `using System.Threading.Tasks;` aur apne DTOs/Services ke namespaces import karte hain.",
            AspNetCoreCodeExample = """
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace CSharpAcademy.API.Controllers
{
    [ApiController]
    [Route("api/items")]
    public class ItemsController : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<string>> Get() => Ok(new List<string> { "Pen", "Notebook" });
    }
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Capital `Using` likhna", "Using System;", "using System;", "`using` ek lowercase keyword hai."),
                Mistake("Namespace name spelling galat", "using Systems;", "using System;", "Root namespace singular `System` hota hai, `Systems` nahi."),
                Mistake("Do namespaces mein same class name conflict", "using LibA; using LibB; var u = new User();", "var u = new LibA.User();", "Name ambiguity aaye to alias (`using AUser = LibA.User;`) ya full name use karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Unused `using` directives ko delete rakhein.",
                "Ambiguous types ke liye alias use karein: `using HttpStatus = System.Net.HttpStatusCode;`.",
                "Yaad rakhein: `using` directive runtime speed slow nahi karta."
            }),
            QuickNotesJson = Json(new[]
            {
                "`using` sirf compile-time shortcut hai (0 runtime overhead).",
                "`System` .NET BCL ka root namespace hai.",
                "Confuse na hon: `using (...) { }` resource disposal statement alag hota hai."
            }),
            Summary = "`using System;` hamara code short aur readable banata hai taaki hum `Console`, `Math`, `DateTime` jaise core .NET types bina full path likhe use kar sakein.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Math.Max(10, 25) = " + Math.Max(10, 25));
        Console.WriteLine("Today Day: " + DateTime.UtcNow.DayOfWeek);
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("E-Commerce Discount Calculation using Math", "E-commerce", "`System.Math` se price round off karke final bill dikhana.", """
using System;

class Program
{
    static void Main()
    {
        double price = 1499.75;
        Console.WriteLine("Original: " + price);
        Console.WriteLine("Rounded Payable: Rs. " + Math.Round(price));
    }
}
""", "Original: 1499.75\nRounded Payable: Rs. 1500", 1),
                Example("Auth Audit Timestamp using DateTime", "Authentication", "`System.DateTime` se login event timestamp generate karna.", """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Login Event Recorded");
        Console.WriteLine("UTC Year: " + DateTime.UtcNow.Year);
    }
}
""", "Login Event Recorded\nUTC Year: 2026", 2),
                Example("Alias Usage to Avoid Name Clash (Production Style)", "Employee Management", "Jab do namespaces mein same class name ho to `using` alias use karne ka clean tareeka.", """
using System;
using Out = System.Console;

class Program
{
    static void Main()
    {
        Out.WriteLine("Alias makes resolving name conflicts effortless!");
    }
}
""", "Alias makes resolving name conflicts effortless!", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Use Math.Sqrt from System", "`using System;` ka use karke `Math.Sqrt(81)` print karein exact format mein:\n`Square root of 81 is 9`", """
using System;

class Program
{
    static void Main()
    {
        // Math.Sqrt(81) ka use karke print karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Square root of 81 is " + Math.Sqrt(81));
    }
}
""", "Square root of 81 is 9", "`Console.WriteLine(\"Square root of 81 is \" + Math.Sqrt(81));` likhein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Kya `using System;` program ki runtime speed slow karta hai?", "Nahi! `using` sirf compile-time shortcut hai; runtime IL code exact same hota hai.", 1,
                    ("Haan, memory double hoti hai", false), ("Nahi, zero runtime overhead", true), ("Sirf Windows par", false), ("Haan, agar 5 se zyada hon", false)),
                Question("Bina `using System;` likhe Console use karne ka sahi tareeka kya hai?", "Fully qualified name `System.Console.WriteLine()` hamesha kaam karta hai.", 2,
                    ("Console.WriteLine()", false), ("System.Console.WriteLine()", true), ("DotNet.Console.Print()", false), ("Import.Console()", false)),
                Question("`using System;` mein `System` kya hai?", "`System` .NET ka root namespace hai jisme fundamental types rehte hain.", 3,
                    ("Ek variable", false), ("Ek namespace", true), ("Ek database table", false), ("Ek loop", false))
            }
        },

        // ============================================================
        // LESSON 4: Namespace
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 4,
            Title = "Namespace",
            Slug = "namespace",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Classes ko logically organize karna aur naming conflicts se bachne ke liye namespaces use karna.",
            LearningObjectivesJson = Json(new[]
            {
                "Namespace kya hota hai aur naming conflicts kaise rokta hai.",
                "Block-scoped aur file-scoped namespaces (`namespace X;`) ka difference.",
                "Ek namespace ki class ko dusre namespace mein use karna."
            }),
            WhatIsConcept = "**Namespace** C# mein classes, interfaces, structs aur enums ko logically group karne ka container hai — bilkul jaise computer mein folders hote hain.",
            WhyWeNeedIt = "Sochiye ek E-commerce project mein `Order` class customer orders ke liye bhi chahiye aur supplier purchase orders ke liye bhi. Bina namespace ke compiler bol dega *'Duplicate class name!'*. Namespaces `Sales.Order` aur `Purchasing.Order` ko peacefully coexist karne dete hain.",
            HinglishExplanation = "Apne laptop ke **Documents** aur **Pictures** folder ko sochiye. Dono mein `report.png` naam ki file ho sakti hai bina clash ke kyunki unka folder path alag hai!\n\nC# mein exact wahi kaam **namespace** karta hai:\n- `Company.HR.Employee` alag hai\n- `Company.Payroll.Employee` alag hai\n\nModern C# (10+) mein **file-scoped namespace** (`namespace Company.HR;`) popular hai kyunki ye poori file ko ek extra tab indent karne se bacha deta hai!",
            EnglishTechnicalDefinition = "A namespace is a declarative region that provides a scope to the identifiers (types) inside it. Namespaces are used to organize large codebases and prevent naming collisions across libraries and application layers.",
            SyntaxCode = """
// Classic block-scoped namespace
namespace Company.HR.Models
{
    public class Employee { }
}

// Modern file-scoped namespace (C# 10+)
namespace Company.HR.Services;
public class EmployeeService { }
""",
            BasicExampleCode = """
using System;

namespace HRDepartment
{
    class Employee
    {
        public string Name = "Rahul";
    }
}

namespace AcademyApp
{
    class Program
    {
        static void Main()
        {
            HRDepartment.Employee emp = new HRDepartment.Employee();
            Console.WriteLine("Employee from HRDepartment: " + emp.Name);
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("namespace HRDepartment", "HR-related classes ko group karta hai."),
                Line("namespace AcademyApp", "Main application ke liye alag logical scope."),
                Line("HRDepartment.Employee emp = ...", "Alag namespace ki class ko uske namespace prefix ke saath access kiya.")
            }),
            ExpectedOutput = "Employee from HRDepartment: Rahul",
            HowItWorksInternally = "CLR ko 'short class name' pata hi nahi hota! Internally metadata mein har type apne full namespace ke saath store hota hai — jaise `HRDepartment.Employee`.",
            AspNetCoreUsage = "Real ASP.NET Core solutions mein folder structure exact namespace follow karta hai: `CSharpAcademy.API.Controllers`, `CSharpAcademy.Services.Implementations`, `CSharpAcademy.Models.DTOs`.",
            AspNetCoreCodeExample = """
namespace CSharpAcademy.Models.DTOs;

public class EmployeeDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Namespace name mein space dena", "namespace My App { }", "namespace MyApp { }", "Identifiers mein spaces allowed nahi hain; PascalCase ya dots (`.`) use karein."),
                Mistake("File-scoped namespace ke baad curly braces", "namespace MyApp; { class A {} }", "namespace MyApp;\nclass A {}", "File-scoped namespace `;` par end hota hai, `{}` nahi lagte.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Namespace naming hamesha PascalCase aur folder structure se match karein (`ProjectName.Folder.SubFolder`).",
                "C# 10+ projects mein clean readability ke liye file-scoped namespace use karein.",
                "Kabhi bhi `System` naam se apna custom namespace na banayein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Folder in OS = Namespace in C#.",
                "Duplicate class names alag namespaces mein allowed hain.",
                "Dot (`.`) nested namespaces banata hai (e.g. `Shop.Orders`)."
            }),
            Summary = "Namespace aapke codebase ko folders ki tarah clean aur conflict-free rakhta hai — enterprise ASP.NET Core projects ka backbone.",
            StarterPlaygroundCode = """
using System;

namespace Inventory
{
    class Product { public string Name = "SSD 1TB"; }
}

namespace StoreApp
{
    class Program
    {
        static void Main()
        {
            var p = new Inventory.Product();
            Console.WriteLine("Product: " + p.Name);
        }
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Two 'Item' Classes Without Conflict", "Inventory", "Sales aur Warehouse dono mein `Item` class hone par namespace clash rokta hai.", """
using System;

namespace Sales { class Item { public string Info = "Sales SKU-100"; } }
namespace Warehouse { class Item { public string Info = "Rack A-12"; } }

class Program
{
    static void Main()
    {
        Console.WriteLine(new Sales.Item().Info);
        Console.WriteLine(new Warehouse.Item().Info);
    }
}
""", "Sales SKU-100\nRack A-12", 1),
                Example("Auth & User Separation", "Authentication", "Security classes ko alag namespace mein group karna.", """
using System;

namespace Auth.Tokens
{
    class TokenInfo { public string Type = "Bearer JWT"; }
}

class Program
{
    static void Main()
    {
        var token = new Auth.Tokens.TokenInfo();
        Console.WriteLine("Token Type: " + token.Type);
    }
}
""", "Token Type: Bearer JWT", 2),
                Example("Layered Architecture Namespace (Production Style)", "E-commerce", "Enterprise projects jaise Domain.Module.Layer naming convention.", """
using System;

namespace Shop.Orders.Services;

class OrderNotifier
{
    public static void Send(string orderId) => Console.WriteLine($"Email sent for {orderId}");
}

class Program
{
    static void Main() => OrderNotifier.Send("ORD-991");
}
""", "Email sent for ORD-991", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Resolve Two Employee Namespaces", "Do namespaces (`Sales` aur `Tech`) banao jin dono mein `Team` class ho jisme `public string Lead` field ho (`\"Amit\"` aur `\"Neha\"`). Main mein print karo:\n`Sales Lead: Amit`\n`Tech Lead: Neha`", """
using System;

namespace Sales
{
    class Team { public string Lead = "Amit"; }
}

namespace Tech
{
    class Team { public string Lead = "Neha"; }
}

class Program
{
    static void Main()
    {
        // Dono namespaces ke Team Lead print karein
    }
}
""", """
using System;

namespace Sales
{
    class Team { public string Lead = "Amit"; }
}

namespace Tech
{
    class Team { public string Lead = "Neha"; }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Sales Lead: " + new Sales.Team().Lead);
        Console.WriteLine("Tech Lead: " + new Tech.Team().Lead);
    }
}
""", "Sales Lead: Amit\nTech Lead: Neha", "`new Sales.Team().Lead` aur `new Tech.Team().Lead` use karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Namespace ka primary purpose kya hai?", "Namespaces types ko organize karte hain aur name collisions prevent karte hain.", 1,
                    ("Loops chalana", false), ("Types organize karna aur naming clash rokna", true), ("SQL run karna", false), ("CSS apply karna", false)),
                Question("C# 10+ mein file-scoped namespace ka sahi syntax kaunsa hai?", "File-scoped namespace ke end mein semicolon `;` hota hai aur braces nahi lagte.", 2,
                    ("namespace MyApp;", true), ("namespace MyApp { };", false), ("ns MyApp;", false), ("package MyApp;", false)),
                Question("Kya ek hi solution mein do alag namespaces mein `User` class ho sakti hai?", "Haan! Unke full names alag honge (jaise `Auth.User` aur `Admin.User`).", 3,
                    ("Haan, bilkul", true), ("Nahi, kabhi nahi", false), ("Sirf interfaces ke liye", false), ("Sirf static class ke liye", false))
            }
        },

        // ============================================================
        // LESSON 5: Class
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 5,
            Title = "Class",
            Slug = "class",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 18,
            ShortSummary = "C# mein har cheez class ke around ghoomti hai — blueprint, data (fields/properties) aur behavior (methods) samjhein.",
            LearningObjectivesJson = Json(new[]
            {
                "Class ko real-world blueprint ke roop mein samajhna.",
                "Class declare karna aur uska object (`new`) banana.",
                "Fields, properties aur methods ka basic role jaanna."
            }),
            WhatIsConcept = "**Class** ek blueprint (naksha) hota hai jisse hum real objects banate hain. Isme do cheezein hoti hain: **Data** (properties/fields jaise Name, Salary) aur **Behavior** (methods jaise CalculateBonus()).",
            WhyWeNeedIt = "Bina class ke code scattered variables aur functions mein toot jaata hai. Class related data aur logic ko ek clean unit mein bundle karti hai — jo Object-Oriented Programming (OOP) ki neev hai.",
            HinglishExplanation = "Maan lijiye aap ghar banwa rahe hain:\n- **Architect ka naksha (Blueprint)** = `class House`\n- **Actual banaye gaye ghar** = `new House()` (Objects)\n\nEk hi naksha (`class Employee`) use karke aap company ke **10,000 employees** ke objects bana sakte hain — sabka apna Name, Email aur Salary hoga!",
            EnglishTechnicalDefinition = "A class is a reference-type blueprint that encapsulates data members (fields and properties) and function members (methods, constructors, events). Objects are concrete instances created from a class definition at runtime.",
            SyntaxCode = """
public class Employee
{
    public string Name { get; set; } = string.Empty;
    public int Id { get; set; }

    public void Display()
    {
        Console.WriteLine($"{Id}: {Name}");
    }
}
""",
            BasicExampleCode = """
using System;

class Product
{
    public string Name = "";
    public decimal Price;

    public void ShowInfo()
    {
        Console.WriteLine($"Product: {Name} | Price: Rs. {Price}");
    }
}

class Program
{
    static void Main()
    {
        Product laptop = new Product();
        laptop.Name = "MacBook Air";
        laptop.Price = 89999;
        laptop.ShowInfo();
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("class Product", "`Product` blueprint define karta hai."),
                Line("public string Name = \"\";", "Data member jo har product ka naam store karega."),
                Line("public void ShowInfo()", "Behavior method jo product details print karta hai."),
                Line("Product laptop = new Product();", "`new` keyword se memory mein ek naya object create hua.")
            }),
            ExpectedOutput = "Product: MacBook Air | Price: Rs. 89999",
            HowItWorksInternally = "Class definition sirf metadata hoti hai — koi memory allocate nahi hoti jab tak aap `new` call na karein. `new` call hote hi managed **Heap** par object banta hai aur variable uska reference hold karta hai.",
            AspNetCoreUsage = "ASP.NET Core mein **sab kuch** class hai: Controllers, Entity models (EF Core tables), DTOs, Services, Middleware, aur even `Program`!",
            AspNetCoreCodeExample = """
public class ProductEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Object banaye bina instance member access", "Console.WriteLine(Product.Name);", "var p = new Product(); Console.WriteLine(p.Name);", "Non-static fields ke liye pehle `new` se object banana zaroori hai."),
                Mistake("lowercase class name", "class employee {}", "class Employee {}", "C# convention ke mutabik class names hamesha **PascalCase** mein hote hain.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Class names singular noun aur PascalCase mein rakhein (`Employee`, `Order`, `Invoice`).",
                "Public data ke liye fields ke bajay auto-properties (`{ get; set; }`) prefer karein.",
                "Ek class ko ek clear responsibility dein (Single Responsibility Principle)."
            }),
            QuickNotesJson = Json(new[]
            {
                "Class = Blueprint, Object = Real Instance.",
                "Objects Heap memory par bante hain.",
                "PascalCase naming standard zaroor follow karein."
            }),
            Summary = "Class C# aur OOP ka central building block hai jo data aur behavior ko ek reusable blueprint mein pack karta hai.",
            StarterPlaygroundCode = """
using System;

class Learner
{
    public string Name { get; set; } = "";
    public string Goal { get; set; } = "";

    public void Introduce() => Console.WriteLine($"Hi, I am {Name}. Learning: {Goal}");
}

class Program
{
    static void Main()
    {
        var l = new Learner { Name = "Ashok", Goal = "C# & ASP.NET Core" };
        l.Introduce();
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Employee Card", "Employee Management", "Ek `Employee` class se multiple objects banana.", """
using System;

class Employee
{
    public string FullName { get; set; } = "";
    public string Role { get; set; } = "";
    public void Print() => Console.WriteLine($"{FullName} - {Role}");
}

class Program
{
    static void Main()
    {
        var e1 = new Employee { FullName = "Ravi", Role = "Developer" };
        var e2 = new Employee { FullName = "Simran", Role = "Tech Lead" };
        e1.Print();
        e2.Print();
    }
}
""", "Ravi - Developer\nSimran - Tech Lead", 1),
                Example("Auth LoginRequest DTO", "Authentication", "API request payload ko ek clean class se represent karna.", """
using System;

class LoginRequest
{
    public string Email { get; set; } = "";
    public bool RememberMe { get; set; }
}

class Program
{
    static void Main()
    {
        var req = new LoginRequest { Email = "dev@academy.com", RememberMe = true };
        Console.WriteLine($"Login try: {req.Email} (Remember: {req.RememberMe})");
    }
}
""", "Login try: dev@academy.com (Remember: True)", 2),
                Example("Inventory StockItem with Logic (Production Style)", "Inventory", "Class ke andar validation logic encapsule karna.", """
using System;

class StockItem
{
    public string Sku { get; set; } = "";
    public int Quantity { get; set; }
    public bool IsLowStock() => Quantity < 10;
}

class Program
{
    static void Main()
    {
        var item = new StockItem { Sku = "SKU-42", Quantity = 6 };
        Console.WriteLine($"{item.Sku} Low Stock? {item.IsLowStock()}");
    }
}
""", "SKU-42 Low Stock? True", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Build a Course Class", "Ek `Course` class banao jisme `Title` (string) aur `Hours` (int) properties hon. `Main()` mein object banao (`\"C# Basics\"`, `6`) aur exact print karo:\n`Course: C# Basics (6 hrs)`", """
using System;

// Course class yahan likhein

class Program
{
    static void Main()
    {
        // Object banakar print karein
    }
}
""", """
using System;

class Course
{
    public string Title { get; set; } = "";
    public int Hours { get; set; }
}

class Program
{
    static void Main()
    {
        var c = new Course { Title = "C# Basics", Hours = 6 };
        Console.WriteLine($"Course: {c.Title} ({c.Hours} hrs)");
    }
}
""", "Course: C# Basics (6 hrs)", "`Console.WriteLine($\"Course: {c.Title} ({c.Hours} hrs)\");` use karein.", 1, 15)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Class aur Object mein kya difference hai?", "Class sirf blueprint hai; Object uska memory mein bana actual instance hai.", 1,
                    ("Dono exact same hain", false), ("Class blueprint hai, Object uska instance", true), ("Object sirf static hota hai", false), ("Class runtime data store karti hai", false)),
                Question("Class ka naya object banane ke liye kaunsa keyword use hota hai?", "`new` keyword managed heap par object allocate karta hai.", 2,
                    ("create", false), ("new", true), ("make", false), ("object", false)),
                Question("C# naming convention ke hisaab se class name kaisa hona chahiye?", "Class names hamesha PascalCase (e.g. `OrderService`) mein likhe jaate hain.", 3,
                    ("camelCase", false), ("PascalCase", true), ("ALL_CAPS", false), ("snake_case", false))
            }
        }
    };
}
