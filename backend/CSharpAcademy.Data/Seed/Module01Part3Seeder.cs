using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

public static class Module01Part3Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // LESSON 11: Comments
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 11,
            Title = "Comments (//, /* */, ///)",
            Slug = "comments",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 12,
            ShortSummary = "Single-line, multi-line aur XML documentation comments likhna aur 'Why' comment karne ki best practice.",
            LearningObjectivesJson = Json(new[]
            {
                "Single-line (`//`), multi-line (`/* */`) aur XML (`///`) comments use karna.",
                "Code debugging ke dauran statements temporarily disable karna.",
                "Professional code mein achhe comments vs noisy comments ka difference samajhna."
            }),
            WhatIsConcept = "**Comments** code ke andar likhe gaye notes hote hain jinhe C# compiler **poori tarah ignore** kar deta hai. Ye sirf developers ke samajhne ke liye hote hain.",
            WhyWeNeedIt = "6 mahine baad khud ka likha complex business rule bhi confusing lag sakta hai! Achhe comments batate hain ki code *kyun* (why) aisa likha gaya hai.",
            HinglishExplanation = "C# mein 3 types ke comments hote hain:\n1. **`//` Single-line comment** — Ek line ke note ke liye.\n2. **`/* ... */` Multi-line comment** — Paragraph ya multiple lines ko comment karne ke liye.\n3. **`///` XML Documentation comment** — Public classes/methods/APIs par lagate hain taaki **IntelliSense** aur **Swagger** mein automatically description dikh sake!",
            EnglishTechnicalDefinition = "Comments are non-executable annotations ignored by the C# compiler. C# supports single-line (`//`), delimited multi-line (`/* */`), and XML documentation comments (`///`) that feed tooling such as IntelliSense and OpenAPI/Swagger.",
            SyntaxCode = """
// Single-line comment

/*
   Multi-line comment
   spanning multiple lines
*/

/// <summary>
/// Calculates employee annual bonus.
/// </summary>
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        // Tax rate fixed as per FY 2026 policy
        decimal gstRate = 0.18m;
        decimal price = 1000m;

        /* Temporary log disabled:
        Console.WriteLine("Debug mode");
        */

        Console.WriteLine($"Final Price: Rs. {price + (price * gstRate):N2}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("// Tax rate fixed...", "Business reason batata hai (WHY), code repeat nahi karta."),
                Line("/* ... */", "Multi-line block compiler skip kar deta hai."),
                Line("Console.WriteLine(...);", "Sirf ye line execute hoti hai.")
            }),
            ExpectedOutput = "Final Price: Rs. 1,180.00",
            HowItWorksInternally = "Lexical analysis phase mein Roslyn comments ko token stream se hata deta hai — compiled `.dll` mein comments ka **zero size/speed impact** hota hai!",
            AspNetCoreUsage = "ASP.NET Core Web APIs mein `/// <summary>` XML comments directly **Swagger UI** mein endpoint documentation ban kar show hote hain.",
            AspNetCoreCodeExample = """
/// <summary>
/// Returns all published C# course modules.
/// </summary>
[HttpGet]
public async Task<IActionResult> GetModules() => Ok();
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Closing `*/` bhool jaana", "/* note\nConsole.WriteLine(\"Hi\");", "/* note */\nConsole.WriteLine(\"Hi\");", "Unclosed multi-line comment baaki poori file ko comment kar deta hai (CS1035)."),
                Mistake("Obvious code ko comment karna", "// Add 1 to count\ncount++;", "count++; // Retry attempt counted", "Code khud batata hai *kya* ho raha hai; comments mein *kyun* likhein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "'What' ki jagah 'Why' explain karein.",
                "Public API methods/DTOs par XML `/// <summary>` comments likhein.",
                "Purane dead commented-out code ko commit na karein — Git history uske liye hai!"
            }),
            QuickNotesJson = Json(new[]
            {
                "`//` = 1 line, `/* */` = multi-line, `///` = XML docs.",
                "Zero runtime performance impact.",
                "Comment WHY, not WHAT."
            }),
            Summary = "Comments aapke code ko team-friendly aur self-documenting banate hain — especially XML `///` docs ASP.NET Core Swagger ke liye goldmine hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    /// <summary>Entry point of the demo app.</summary>
    static void Main()
    {
        // Uncomment next line to see output:
        // Console.WriteLine("I was commented!");
        Console.WriteLine("Active line executed!");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Explaining Business Rule (Employee Bonus)", "Employee Management", "Policy rule ko clearly comment karna.", """
using System;

class Program
{
    static void Main()
    {
        decimal salary = 50000m;
        // Festival bonus capped at 10% for probation-cleared staff
        decimal bonus = salary * 0.10m;
        Console.WriteLine($"Bonus: Rs. {bonus:N2}");
    }
}
""", "Bonus: Rs. 5,000.00", 1),
                Example("Commenting Out Debug Statements", "Authentication", "Multi-line comment se noisy debug logs band rakhna.", """
using System;

class Program
{
    static void Main()
    {
        /*
        Console.WriteLine("Raw payload...");
        Console.WriteLine("Never log passwords!");
        */
        Console.WriteLine("Auth completed safely.");
    }
}
""", "Auth completed safely.", 2),
                Example("XML Doc Comment (Production Style)", "Inventory", "Public method par clean XML summary documentation.", """
using System;

class Program
{
    /// <summary>Checks whether requested quantity can be fulfilled.</summary>
    static bool CanFulfill(int available, int requested) => available >= requested;

    static void Main() => Console.WriteLine($"Fulfill? {CanFulfill(10, 4)}");
}
""", "Fulfill? True", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Uncomment Only the Right Output", "Neeche sirf `Hello Clean Code` line ko uncomment karein aur galat line ko commented hi rehne dein.", """
using System;

class Program
{
    static void Main()
    {
        // Console.WriteLine("Wrong Line");
        // Console.WriteLine("Hello Clean Code");
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        // Console.WriteLine("Wrong Line");
        Console.WriteLine("Hello Clean Code");
    }
}
""", "Hello Clean Code", "Doosri line ke start se `// ` hata dein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Swagger aur IntelliSense docs generate karne ke liye kaunsa comment syntax use hota hai?", "Triple slash `///` XML documentation comments tooling ke saath integrate hote hain.", 1,
                    ("//", false), ("/* */", false), ("///", true), ("<!-- -->", false)),
                Question("Kya zyada comments likhne se C# program slow chalta hai?", "Nahi! Compiler comments ko IL generation se pehle hi ignore kar deta hai.", 2,
                    ("Haan, memory badhti hai", false), ("Nahi, zero runtime impact", true), ("Sirf Debug mein", false), ("Haan, loops mein", false)),
                Question("Sabse achha comment kya explain karta hai?", "Good comments 'why' (business intent) explain karte hain.", 3,
                    ("Obvious syntax", false), ("Why a decision was made", true), ("Every single variable", false), ("Deleted code from 2 years ago", false))
            }
        },

        // ============================================================
        // LESSON 12: Whitespace
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 12,
            Title = "Whitespace & Formatting",
            Slug = "whitespace",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 10,
            ShortSummary = "Spaces, tabs, aur blank lines C# mein execution affect nahi karte — par readability 10x badha dete hain.",
            LearningObjectivesJson = Json(new[]
            {
                "Samajhna ki C# whitespace-insensitive hai (Python se alag!).",
                "String literals ke andar whitespace kaise preserved rehta hai.",
                "Consistent 4-space indentation aur blank line formatting apnana."
            }),
            WhatIsConcept = "**Whitespace** ka matlab hai spaces, tabs, aur blank lines. C# compiler tokens ke beech ke extra whitespace ko ignore karta hai (sirf strings ke andar spaces important hote hain!).",
            WhyWeNeedIt = "Compiler ugly one-line code bhi chala dega — par insaan (aapke teammates) clean indentation aur blank lines se 10x faster bugs dhoondhte hain.",
            HinglishExplanation = "Python mein galat indentation se program **crash** ho jaata hai. C# mein aisa **nahi** hai — kyunki C# braces `{ }` aur semicolons `;` se structure samajhta hai!\n\nMatlab:\n```csharp\nint a=5+3;\n```\naur\n```csharp\nint a = 5 + 3;\n```\nbilkul identical compile hote hain! Par clean formatting har professional team ka sign hai.",
            EnglishTechnicalDefinition = "C# is generally whitespace-insensitive outside of string/character literals and preprocessor directives. Horizontal and vertical whitespace serve to separate tokens and improve human readability without altering compiled IL.",
            SyntaxCode = """
// Ugly (valid, NOT recommended)
int x=10;if(x>5){Console.WriteLine("Yes");}

// Clean (recommended!)
int x = 10;
if (x > 5)
{
    Console.WriteLine("Yes");
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int price = 500;
        int qty   = 3;

        // Strings ke ANDAR whitespace preserve hota hai!
        Console.WriteLine("Qty: " + qty + " | Total: " + (price * qty));
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int qty   = 3;", "Extra spaces compile-time par ignore ho jaate hain."),
                Line("\"Qty: \" + qty + \" | Total: \"", "Quotes ke andar ke spaces exact waise hi print hote hain.")
            }),
            ExpectedOutput = "Qty: 3 | Total: 1500",
            HowItWorksInternally = "Lexer extra whitespace ko skip karta hai, par string literal tokens ke characters byte-for-byte preserve karta hai.",
            AspNetCoreUsage = "Real .NET teams repo root mein **`.editorconfig`** aur `dotnet format` CI checks rakhti hain taaki sab developers ki whitespace & indentation 100% consistent rahe.",
            AspNetCoreCodeExample = """
// .editorconfig rule example
// indent_style = space
// indent_size = 4
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Keyword ke beech space todna", "Cons ole.WriteLine(\"Hi\");", "Console.WriteLine(\"Hi\");", "Tokens ke beech space valid hai, ek token/word ke andar nahi."),
                Mistake("Keywords ko chipka dena", "intcount = 5;", "int count = 5;", "Do adjacent identifiers/keywords ke beech kam se kam 1 space chahiye.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Hamesha **4 spaces** indentation use karein.",
                "Operators ke aas-paas space rakhein (`a + b`, `x = 10`).",
                "Logical sections ko ek blank line se separate karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Outside strings: C# ignores extra whitespace.",
                "Inside `\"...\"`: whitespace is preserved!",
                "Use `.editorconfig` + `Shift+Alt+F` to auto-format."
            }),
            Summary = "C# whitespace ko mostly ignore karta hai — isliye clean formatting aur 4-space indentation hamari responsibility hai taaki code professional dikhe.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int a = 10;
        int b = 20;
        Console.WriteLine($"Sum = {a + b}");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Clean vs Compressed Code", "Employee Management", "Readable formatting se onboarding info clear dikhti hai.", """
using System;

class Program
{
    static void Main()
    {
        string emp = "Meera";
        string dept = "Finance";

        Console.WriteLine($"Name: {emp}");
        Console.WriteLine($"Dept: {dept}");
    }
}
""", "Name: Meera\nDept: Finance", 1),
                Example("Spaces Inside String Literals", "Inventory", "Formatted table row print karne ke liye inner spaces.", """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("ITEM        | QTY");
        Console.WriteLine("Mouse       | 40");
    }
}
""", "ITEM        | QTY\nMouse       | 40", 2),
                Example("Vertical Alignment for Readability (Production Style)", "E-commerce", "Complex calculations readable line-breaks ke saath.", """
using System;

class Program
{
    static void Main()
    {
        decimal subtotal = 2000m;
        decimal tax      = subtotal * 0.18m;
        decimal grand    = subtotal + tax;

        Console.WriteLine($"Grand Total: Rs. {grand:N2}");
    }
}
""", "Grand Total: Rs. 2,360.00", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Fix Broken Token Whitespace", "Broken spacing fix karein taaki print ho:\n`Clean Code Wins!`", """
using System;

class Program
{
    static void Main()
    {
        stringmsg = "Clean Code Wins!";
        Cons ole.WriteLine(msg);
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        string msg = "Clean Code Wins!";
        Console.WriteLine(msg);
    }
}
""", "Clean Code Wins!", "`string msg` mein space add karein aur `Console` ka beech wala space hatayein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Kya C# Python ki tarah indentation errors deta hai?", "Nahi! C# block structure `{ }` se samajhta hai, indentation se nahi.", 1,
                    ("Haan, har line par", false), ("Nahi, C# whitespace-insensitive hai", true), ("Sirf loops mein", false), ("Sirf Windows par", false)),
                Question("Whitespace kahan EXACTLY preserve aur matter karta hai?", "String literals (`\" \"`) ke andar har space print hota hai.", 2,
                    ("Namespaces ke beech", false), ("String literals ke andar", true), ("Comments mein", false), ("Blank lines mein", false)),
                Question(".NET projects mein team formatting rules kis file mein store hote hain?", "`.editorconfig` standard file hai jisse VS/Rider/CLI format consistent rehta hai.", 3,
                    (".editorconfig", true), ("format.sql", false), ("style.css", false), ("readme.txt", false))
            }
        },

        // ============================================================
        // LESSON 13: Case Sensitivity
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 13,
            Title = "Case Sensitivity",
            Slug = "case-sensitivity",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 10,
            ShortSummary = "`name`, `Name`, aur `NAME` C# mein teen alag identifiers hain — naming conventions se confusion zero karein.",
            LearningObjectivesJson = Json(new[]
            {
                "Case sensitivity ka exact matlab aur common CS0103 errors samajhna.",
                "PascalCase vs camelCase C# naming conventions follow karna.",
                "String comparison (`OrdinalIgnoreCase`) safely karna."
            }),
            WhatIsConcept = "C# ek **case-sensitive** language hai. Iska matlab `employee`, `Employee`, aur `EMPLOYEE` compiler ke liye **teen bilkul alag naam** hain.",
            WhyWeNeedIt = "Strict case sensitivity se C# keywords (`int`, `class`, `using`) aur user types unambiguous rehte hain. Standard casing (`PascalCase` / `camelCase`) se code dekhkar hi pata chal jaata hai ki kya class hai aur kya variable.",
            HinglishExplanation = "Sochiye SQL mein normally `SELECT` aur `select` dono chal jaate hain. Par **C# mein aisa bilkul nahi hai**!\n\nOfficial C# Naming Map:\n- **Classes / Methods / Properties / Namespaces** → **`PascalCase`** (`EmployeeService`, `WriteLine`)\n- **Local Variables / Parameters** → **`camelCase`** (`totalAmount`, `userName`)\n- **Keywords** → **`lowercase`** (`string`, `int`, `public`, `static`)\n\nEmail login check karte waqt hamesha case-insensitive comparison (`StringComparison.OrdinalIgnoreCase`) use karna mat bhoolna!",
            EnglishTechnicalDefinition = "C# is strictly case-sensitive for all identifiers and keywords. Two identifiers differing only in letter casing denote distinct symbols. Conventional casing uses PascalCase for types/members and camelCase for local variables and parameters.",
            SyntaxCode = """
int count = 1;
int Count = 2;
int COUNT = 3; // Teen alag variables! (Par aisa real code mein mat karo!)
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        string user = "Rohan";
        string User = "Meera";

        Console.WriteLine($"user = {user}");
        Console.WriteLine($"User = {User}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("string user = \"Rohan\";", "Lowercase variable `user`."),
                Line("string User = \"Meera\";", "Capital `U` ki wajah se bilkul alag variable.")
            }),
            ExpectedOutput = "user = Rohan\nUser = Meera",
            HowItWorksInternally = "Compiler symbol table keys Unicode exact-character matching se hash karta hai — `'u'` (ASCII 117) aur `'U'` (ASCII 85) alag entries hain.",
            AspNetCoreUsage = "Authentication login endpoints mein emails case-insensitive match karne ke liye `string.Equals(email, savedEmail, StringComparison.OrdinalIgnoreCase)` use hota hai.",
            AspNetCoreCodeExample = """
bool isMatch = string.Equals(
    inputEmail.Trim(),
    user.Email,
    StringComparison.OrdinalIgnoreCase);
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("`console.writeline` likhna", "console.writeline(\"Hi\");", "Console.WriteLine(\"Hi\");", "Class aur method names hamesha PascalCase hote hain."),
                Mistake("String == se email compare karna", "if (\"User@Test.com\" == \"user@test.com\")", "if (string.Equals(a, b, StringComparison.OrdinalIgnoreCase))", "Default `==` case-sensitive hai — valid user login fail ho sakta hai!")
            }),
            BestPracticesJson = Json(new[]
            {
                "Kabhi bhi do variables ka naam sirf uppercase/lowercase se alag mat rakhein.",
                "PascalCase (types/methods) aur camelCase (variables/parameters) strictly follow karein.",
                "Emails, usernames aur codes compare karne ke liye `OrdinalIgnoreCase` use karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "C# keywords = lowercase (`class`, `if`, `using`).",
                "Types & Methods = PascalCase (`Console.WriteLine`).",
                "Locals & Params = camelCase (`employeeName`)."
            }),
            Summary = "C# strictly case-sensitive hai — sahi PascalCase aur camelCase conventions se errors zero aur code crystal clear rehta hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        string input = "Admin@Academy.com";
        string stored = "admin@academy.com";
        bool same = string.Equals(input, stored, StringComparison.OrdinalIgnoreCase);
        Console.WriteLine($"Email Match: {same}");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Auth Email Match (Case-Insensitive)", "Authentication", "Login par uppercase/lowercase email mismatch bug rokna.", """
using System;

class Program
{
    static void Main()
    {
        bool match = string.Equals("Ashok@Mail.COM", "ashok@mail.com", StringComparison.OrdinalIgnoreCase);
        Console.WriteLine($"Login Email Valid: {match}");
    }
}
""", "Login Email Valid: True", 1),
                Example("Inventory SKU Comparison", "Inventory", "Scanner input `sku-01` aur DB value `SKU-01` match karna.", """
using System;

class Program
{
    static void Main()
    {
        string scanned = "sku-01";
        string catalog = "SKU-01";
        Console.WriteLine($"Exact == : {scanned == catalog}");
        Console.WriteLine($"IgnoreCase: {string.Equals(scanned, catalog, StringComparison.OrdinalIgnoreCase)}");
    }
}
""", "Exact == : False\nIgnoreCase: True", 2),
                Example("Clean Naming Convention Demo (Production Style)", "Employee Management", "PascalCase properties & methods aur camelCase parameters.", """
using System;

class EmployeeHelper
{
    public static string FormatBadge(string employeeName) => employeeName.ToUpperInvariant();
}

class Program
{
    static void Main() => Console.WriteLine(EmployeeHelper.FormatBadge("vikas patel"));
}
""", "VIKAS PATEL", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Fix All Casing Errors", "Capitalization errors fix karein taaki exact print ho:\n`Case Sensitivity Mastered!`", """
using System;

Class Program
{
    Static Void main()
    {
        String msg = "Case Sensitivity Mastered!";
        console.writeline(Msg);
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        string msg = "Case Sensitivity Mastered!";
        Console.WriteLine(msg);
    }
}
""", "Case Sensitivity Mastered!", "`class`, `static`, `void`, `string` lowercase honge; `Main`, `Console.WriteLine` PascalCase; aur variable `msg` exact match karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Kya `total` aur `Total` C# mein ek hi variable hain?", "Nahi! C# case-sensitive hai isliye dono alag identifiers hain.", 1,
                    ("Haan", false), ("Nahi, alag variables hain", true), ("Sirf Linux par alag", false), ("Sirf static mein", false)),
                Question("C# mein local variable ka recommended naming style kya hai?", "Local variables aur parameters hamesha camelCase (e.g. `firstName`) hote hain.", 2,
                    ("PascalCase", false), ("camelCase", true), ("ALL_CAPS", false), ("kebab-case", false)),
                Question("Do email strings ko case-insensitive compare karne ka best tareeka kya hai?", "`StringComparison.OrdinalIgnoreCase` fast, culture-safe aur accurate comparison karta hai.", 3,
                    ("a == b", false), ("string.Equals(a, b, StringComparison.OrdinalIgnoreCase)", true), ("a.Length == b.Length", false), ("a != b", false))
            }
        },

        // ============================================================
        // LESSON 14: File Naming
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 14,
            Title = "File Naming Conventions",
            Slug = "file-naming",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 10,
            ShortSummary = "`.cs` files, `.csproj`, `.sln`, aur enterprise folder/file naming standards seekhein.",
            LearningObjectivesJson = Json(new[]
            {
                "C# file extensions (`.cs`, `.csproj`, `.sln`) ka role samajhna.",
                "One-class-per-file aur PascalCase file naming rule follow karna.",
                "Real ASP.NET Core project layout ko confidently navigate karna."
            }),
            WhatIsConcept = "C# source files ka extension **`.cs`** hota hai. Technical rule ke hisaab se file name class name se alag bhi ho sakta hai, par **professional convention** kehti hai: file ka naam uske andar ki primary class ke exact barabar (`Employee.cs`) hona chahiye!",
            WhyWeNeedIt = "Sochiye kisi codebase mein `file1.cs`, `test2.cs`, `code.cs` likha ho — koi bug dhoondhne mein ghante lag jaayenge! Clean file naming se search (`Ctrl+P`) second mein exact file open kar deta hai.",
            HinglishExplanation = ".NET project ke 3 main file extensions yaad rakhein:\n- **`.cs`** → Actual C# source code (`EmployeeService.cs`, `Program.cs`)\n- **`.csproj`** → Project configuration, Target Framework (`net8.0`), aur NuGet packages\n- **`.sln`** → Solution file jo multiple projects (API, Data, Services, Runner) ko group karti hai!\n\nJava ke opposite, C# compiler zabardasti nahi karta ki filename class name se match kare — **par har senior .NET team match karwana mandatory rakhti hai.**",
            EnglishTechnicalDefinition = "C# source files use the `.cs` extension, project manifests use `.csproj`, and solution containers use `.sln`. By convention, each file contains one primary type whose PascalCase name matches the filename exactly.",
            SyntaxCode = """
// File: EmployeeController.cs
public class EmployeeController { }

// File: IEmployeeService.cs
public interface IEmployeeService { }

// File: EmployeeDto.cs
public class EmployeeDto { }
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("File -> Primary Type Mapping:");
        Console.WriteLine("Program.cs          -> class Program");
        Console.WriteLine("EmployeeService.cs  -> class EmployeeService");
        Console.WriteLine("IEmployeeService.cs -> interface IEmployeeService");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("Program.cs -> class Program", "Entry point file ka naam standard `Program.cs` hota hai."),
                Line("IEmployeeService.cs -> interface ...", "Interfaces hamesha capital `I` prefix se start hote hain.")
            }),
            ExpectedOutput = "File -> Primary Type Mapping:\nProgram.cs          -> class Program\nEmployeeService.cs  -> class EmployeeService\nIEmployeeService.cs -> interface IEmployeeService",
            HowItWorksInternally = "MSBuild `.csproj` ke andar ke saare `**/*.cs` files automatically compile kar leta hai — filename runtime behavior change nahi karta, par tooling aur code reviews isi par rely karte hain.",
            AspNetCoreUsage = "Hamare khud ke **C# Learning Academy** solution mein dekhiye: `ModulesController.cs`, `AppDbContext.cs`, `EntityConfigurations.cs`, `Dtos.cs` — sab crystal clear conventions follow karte hain!",
            AspNetCoreCodeExample = """
// Typical ASP.NET Core file suffixes:
// - Controllers/ModulesController.cs
// - Services/ModuleService.cs
// - Services/IModuleService.cs
// - Models/DTOs/CourseModuleDto.cs
// - Middleware/GlobalExceptionMiddleware.cs
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Generic/space wale filenames", "my employee class.cs", "Employee.cs", "Spaces, hyphens ya lowercase avoid karein — PascalCase exact class name use karein."),
                Mistake("10 badi classes ek hi file mein", "AllClasses.cs", "Employee.cs, Department.cs, Order.cs", "Ek file mein ek primary class rakhne se Git diffs aur reviews bahut clean hote hain.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Ek `.cs` file = ek primary type (class/interface/record/enum).",
                "Role suffix consistent rakhein: `Controller`, `Service`, `Repository`, `Dto`, `Middleware`.",
                "Interfaces ka naam hamesha `I` se start karein (`IOrderService.cs`)."
            }),
            QuickNotesJson = Json(new[]
            {
                "`.cs` = Code, `.csproj` = Project, `.sln` = Solution.",
                "Filename should match primary class name (PascalCase).",
                "Interfaces start with capital `I`."
            }),
            Summary = "Clean `.cs`, `.csproj`, aur `.sln` naming enterprise C# codebases ko navigable, searchable aur team-ready rakhti hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        string[] files = { "Program.cs", "AuthController.cs", "IAuthService.cs" };
        foreach (var file in files)
        {
            Console.WriteLine($"Valid C# File: {file}");
        }
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Suffix Mapping Guide", "Employee Management", "Role ke basis par HR module files ki list.", """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Employee.cs           (Entity)");
        Console.WriteLine("EmployeeDto.cs        (DTO)");
        Console.WriteLine("EmployeeService.cs    (Business Logic)");
        Console.WriteLine("EmployeesController.cs(REST API)");
    }
}
""", "Employee.cs           (Entity)\nEmployeeDto.cs        (DTO)\nEmployeeService.cs    (Business Logic)\nEmployeesController.cs(REST API)", 1),
                Example("Interface Naming Check", "Authentication", "`I` prefix convention verify karne ka simple helper.", """
using System;

class Program
{
    static void Main()
    {
        string fileName = "IAuthService.cs";
        Console.WriteLine($"Follows interface convention? {fileName.StartsWith("I") && fileName.EndsWith(".cs")}");
    }
}
""", "Follows interface convention? True", 2),
                Example("Validating .cs Extension (Production Style)", "Inventory", "Simple naming validator helper.", """
using System;

class Program
{
    static bool IsValidCsFile(string name) => !name.Contains(' ') && name.EndsWith(".cs");
    static void Main()
    {
        Console.WriteLine($"InventoryService.cs -> {IsValidCsFile("InventoryService.cs")}");
        Console.WriteLine($"my file.cs          -> {IsValidCsFile("my file.cs")}");
    }
}
""", "InventoryService.cs -> True\nmy file.cs          -> False", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Print Correct Controller Filename", "`Product` resource ke standard ASP.NET Core controller ka filename exact print karein: `ProductsController.cs`", """
using System;

class Program
{
    static void Main()
    {
        // Standard plural Controller filename print karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("ProductsController.cs");
    }
}
""", "ProductsController.cs", "ASP.NET Core convention: plural resource name + `Controller.cs`.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question(".NET mein multiple projects (API, Data, Services) ko kaunsi file group karti hai?", "`.sln` (Solution) file ek se zyada `.csproj` projects ko organize karti hai.", 1,
                    (".cs", false), (".sln", true), (".json", false), (".dll", false)),
                Question("`IOrderService` interface ke liye best filename kya hoga?", "Convention ke mutabik interface name aur filename exact match karte hain.", 2,
                    ("OrderService.cs", false), ("IOrderService.cs", true), ("interface_order.cs", false), ("orders.txt", false)),
                Question("Kya C# compiler Java ki tarah strictly error deta hai agar filename aur class name alag hon?", "Nahi, compiler error nahi deta — par readability ke liye match rakhna strong best practice hai.", 3,
                    ("Haan, hamesha error", false), ("Nahi, par match rakhna best practice hai", true), ("Sirf Linux par error", false), ("Sirf abstract class par", false))
            }
        },

        // ============================================================
        // LESSON 15: Traditional Main Method vs Top-Level Statements
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 15,
            Title = "Traditional Main vs Top-Level Statements",
            Slug = "traditional-main-vs-top-level-statements",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Classic `class Program { static void Main() }` aur modern C# 9+ **Top-Level Statements** ke beech comparison aur kab kaunsa use karein.",
            LearningObjectivesJson = Json(new[]
            {
                "Top-level statements ka clean minimal syntax likhna.",
                "Samajhna ki compiler behind-the-scenes `Program.Main` khud generate karta hai.",
                "Beginners, microservices aur enterprise apps mein kab kaunsa style best hai."
            }),
            WhatIsConcept = "C# 9 se Microsoft ne **Top-Level Statements** introduce kiye — jisse aap bina boilerplate `namespace`, `class Program` aur `static void Main()` likhe seedha executable code likh sakte hain!",
            WhyWeNeedIt = "Chhote scripts, quick prototypes, Minimal APIs aur beginners ke liye 10 lines ka boilerplate distracting lagta tha. Top-level statements code ko crisp aur Python-jaisa clean bana dete hain.",
            HinglishExplanation = "**Donon ek hi cheez karte hain!**\n\n**Traditional Style (C# 1–8+):**\n```csharp\nusing System;\nclass Program {\n    static void Main() => Console.WriteLine(\"Hi\");\n}\n```\n\n**Modern Top-Level Style (C# 9+ / .NET 6–8):**\n```csharp\nConsole.WriteLine(\"Hi\");\n```\n\n**Behind the scenes magic:** Compiler chup-chaap aapke top-level code ko ek hidden `Program.<Main>$` method mein wrap kar deta hai! Performance bilkul **100% same** hai!\n\n**Kab kaunsa use karein?**\n- Quick demos, CLI utilities, Minimal APIs → **Top-Level Statements**\n- Interviews, learning fundamentals, strict enterprise style guides → **Traditional `Main` (aur dono samajhna zaroori hai!)**",
            EnglishTechnicalDefinition = "Top-level statements (introduced in C# 9) eliminate boilerplate `class Program` and `Main` method declarations by allowing executable code directly at file scope. The compiler synthesizes an entry-point `Program` class and `<Main>$` method automatically.",
            SyntaxCode = """
// Modern Top-Level Statements (C# 9+)
using System;

Console.WriteLine("Hello from Top-Level Statements!");
""",
            BasicExampleCode = """
using System;

// Sirf ek line executable code — koi class Program ya Main() boilerplate nahi!
string academy = "C# Learning Academy";
Console.WriteLine($"Welcome to {academy}!");
Console.WriteLine("Module 01 Complete — Congratulations!");
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("string academy = \"...\";", "Seedha top-level par executable statement — compiler automatically `<Main>$` ke andar daal dega."),
                Line("Console.WriteLine(...);", "Runtime output exact traditional `Main()` jaisa hi aata hai.")
            }),
            ExpectedOutput = "Welcome to C# Learning Academy!\nModule 01 Complete — Congratulations!",
            HowItWorksInternally = "Jab aap top-level statements likhte hain, Roslyn automatically ek `internal class Program` aur `private static void <Main>$(string[] args)` generate karta hai. **Ek project mein sirf EK file** mein top-level statements allowed hote hain!",
            AspNetCoreUsage = "Aajkal **ASP.NET Core 8 Minimal APIs** aur **Web API templates** default mein Top-Level Statements hi use karte hain (`var builder = WebApplication.CreateBuilder(args);`)!",
            AspNetCoreCodeExample = """
// Real ASP.NET Core 8 Program.cs (Top-Level Statements)
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
var app = builder.Build();
app.MapControllers();
app.Run();
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Do alag files mein top-level statements", "// File1.cs: Console.WriteLine(1);\n// File2.cs: Console.WriteLine(2);", "Sirf Program.cs mein top-level statements rakhein.", "Ek project mein sirf **ek** file entry point ban sakti hai (CS8802)."),
                Mistake("Top-level statements ke BAAD `using` likhna", "Console.WriteLine(\"Hi\");\nusing System;", "using System;\nConsole.WriteLine(\"Hi\");", "`using` directives hamesha file ke sabse upar aate hain.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Top-level statements ke baad helper classes/types declare ki ja sakti hain (bottom of file).",
                "Dono styles confidently read karna seekhein — legacy enterprise repos mein Traditional `Main` milega, modern .NET 8 repos mein Top-Level!",
                "`args` array top-level statements mein automatically available hota hai."
            }),
            QuickNotesJson = Json(new[]
            {
                "Top-level statements introduced in C# 9.",
                "Only ONE file per project can have top-level statements.",
                "Zero performance difference — compiler wraps it in `Program.<Main>$`."
            }),
            Summary = "Top-level statements modern C# ko concise banate hain, jabki Traditional `Main()` fundamentals aur structure ko transparent rakhta hai. Module 01 complete — ab aap C# basics ke master foundation par hain!",
            StarterPlaygroundCode = """
using System;

// Top-level C# 9+ style — Run click karke try karein!
var topic = "Top-Level Statements";
Console.WriteLine($"Running {topic} with zero boilerplate!");
""",
            Examples = new List<LessonExample>
            {
                Example("Minimal Employee Summary (Top-Level)", "Employee Management", "Sirf 3 lines mein working employee script.", """
using System;

string name = "Sneha Kulkarni";
string role = "Full-Stack Developer";
Console.WriteLine($"{name} | {role}");
""", "Sneha Kulkarni | Full-Stack Developer", 1),
                Example("Local Helper Function in Top-Level File", "E-commerce", "Top-level code ke saath crisp local helper method.", """
using System;

Console.WriteLine($"Total with GST: Rs. {AddGst(1000m):N2}");

decimal AddGst(decimal amount) => amount * 1.18m;
""", "Total with GST: Rs. 1,180.00", 2),
                Example("Minimal API Pipeline Preview (Production Style)", "Authentication", "Modern ASP.NET Core 8 `Program.cs` jaisa concise configuration flow.", """
using System;

string env = "Production";
Console.WriteLine($"[HOST] Starting Auth API in {env} mode (Top-Level Style)");
""", "[HOST] Starting Auth API in Production mode (Top-Level Style)", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Write Your First Top-Level Program", "Bina `class Program` aur bina `Main()` likhe, sirf top-level statements use karke exact print karein:\n`Top-Level C# Works!`", """
using System;

// Bina class aur Main likhe seedha output print karein
""", """
using System;

Console.WriteLine("Top-Level C# Works!");
""", "Top-Level C# Works!", "Sirf `Console.WriteLine(\"Top-Level C# Works!\");` likh kar Run karein!", 1, 15)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Ek C# project mein kitni files mein top-level statements allowed hote hain?", "Sirf EK file (normally `Program.cs`) entry point ban sakti hai.", 1,
                    ("Sirf 1 file", true), ("Har file mein", false), ("Maximum 5", false), ("Sirf Models folder mein", false)),
                Question("Top-level statements kis C# version mein introduce hue?", "Top-level statements C# 9 (.NET 5) mein introduce kiye gaye.", 2,
                    ("C# 9", true), ("C# 2", false), ("C# 1", false), ("C# 4", false)),
                Question("Kya top-level statements traditional `Main()` se faster hote hain?", "Nahi — compiler dono ke liye same IL entry point generate karta hai (equal performance).", 3,
                    ("Haan, 10x faster", false), ("Nahi, exact same performance", true), ("Haan, memory half hoti hai", false), ("Nahi, bahut slow hote hain", false))
            }
        }
    };
}
