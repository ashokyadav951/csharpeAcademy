using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

/// <summary>
/// Module 15: C# Classes — Part 2 (Lessons 6–10).
/// Part 2 answer distribution: Pos1=4, Pos2=4, Pos3=3, Pos4=4 (total 15).
/// Combined M15 distribution: Pos1=8, Pos2=8, Pos3=7, Pos4=7 (total 30).
/// </summary>
public static class Module15ClassesPart2Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // 6. Constructor Overloading and this Keyword
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 6,
            Title = "Constructor Overloading and this Keyword",
            Slug = "csharp-constructor-overloading-this",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 20,
            ShortSummary = "Multiple constructors, `this.field` disambiguation, aur `: this(...)` constructor chaining.",
            LearningObjectivesJson = Json(new[]
            {
                "Same class mein multiple overloaded constructors banana.",
                "`this` keyword se current object members ko parameter shadow se distinguish karna.",
                "`: this(...)` chaining se duplicate initialization logic khatam karna."
            }),
            WhatIsConcept = "**Constructor overloading** alag-alag ways se object banane deti hai. **`this`** current object ko point karta hai — aur **`: this(...)`** ek constructor se doosre constructor ko reuse/chain karne deta hai!",
            WhyWeNeedIt = "Agar 3 constructors mein same 5 lines copy-paste hon, to validation rule update karte waqt bug aa sakta hai. Constructor chaining sab initialization ek main constructor mein centralize karti hai.",
            HinglishExplanation = "**2 Uses of `this`:**\n1. `this.name = name;` → parameter aur field ka naam same hone par conflict solve karta hai.\n2. `public Product(string name) : this(name, 0m) { }` → main constructor ko forward karta hai!",
            EnglishTechnicalDefinition = "Constructor overloading provides multiple initialization signatures. The this keyword references the current instance and enables constructor chaining via : this(...).",
            SyntaxCode = """
public Product(string name) : this(name, 0m) { }
public Product(string name, decimal price)
{
    this.Name = name;
    this.Price = price;
}
""",
            BasicExampleCode = """
using System;
using System.Globalization;

class Product
{
    public string Name { get; }
    public decimal Price { get; }

    public Product() : this("Unnamed", 0m) { }
    public Product(string name) : this(name, 100m) { }
    public Product(string name, decimal price)
    {
        this.Name = name;
        this.Price = price;
    }
}

class Program
{
    static void Main()
    {
        var p1 = new Product();
        var p2 = new Product("Pen");
        var p3 = new Product("Bag", 799.50m);
        Console.WriteLine($"{p1.Name}: {p1.Price.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"{p2.Name}: {p2.Price.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"{p3.Name}: {p3.Price.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line(": this(\"Unnamed\", 0m)", "Main 2-arg constructor ko call karta hai before running empty body."),
                Line("this.Name = name;", "Current instance property ko explicitly target karta hai.")
            }),
            ExpectedOutput = "Unnamed: 0.00\nPen: 100.00\nBag: 799.50",
            HowItWorksInternally = "Chained `: this(...)` target runs FIRST, then the outer constructor body runs.",
            AspNetCoreUsage = "Options classes aur custom exception constructors `: this(...)` / `: base(...)` chaining extensively use karte hain.",
            AspNetCoreCodeExample = """
public ApiError(string msg) : this(msg, 400) { }
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Constructor chaining mein circular loop banana", "public A() : this(1) {}\npublic A(int x) : this() {} // CS0516!", "public A() : this(1) {}\npublic A(int x) { }", "Ek single canonical constructor hona chahiye jo aage chain na kare.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Chhote constructors ko sabse complete canonical constructor par chain karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "The chained `: this(...)` constructor executes BEFORE the calling constructor's body.",
                "Never create circular `: this(...)` chains."
            }),
            Summary = "Constructor overloading + `: this(...)` chaining flexible yet DRY initialization logic deti hai.",
            StarterPlaygroundCode = """
using System;

class Point
{
    public int X { get; }
    public int Y { get; }
    public Point() : this(0, 0) { }
    public Point(int x, int y) { X = x; Y = y; }
}

class Program
{
    static void Main() { var p = new Point(); Console.WriteLine($"{p.X},{p.Y}"); }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Execution Order of Chaining", "Trace", "Pehle chained ctor body run hota hai, phir caller ctor.", """
using System;

class Demo
{
    public Demo() : this(10) => Console.WriteLine("Default ctor");
    public Demo(int x) => Console.WriteLine($"Main ctor: {x}");
}

class Program
{
    static void Main() => _ = new Demo();
}
""", "Main ctor: 10\nDefault ctor", 1, true),
                Example("Disambiguating Field With this", "Naming", "Lowercase field aur same-name parameter resolve karna.", """
using System;

class Box
{
    private int size;
    public Box(int size) { this.size = size; }
    public int GetSize() => this.size;
}

class Program
{
    static void Main() => Console.WriteLine(new Box(9).GetSize());
}
""", "9", 2),
                Example("Order With Optional Defaults via Chaining", "E-commerce", "Default currency INR set karna.", """
using System;

class Invoice
{
    public string Code { get; }
    public string Currency { get; }
    public Invoice(string code) : this(code, "INR") { }
    public Invoice(string code, string currency) { Code = code; Currency = currency; }
}

class Program
{
    static void Main()
    {
        var i = new Invoice("INV-1");
        Console.WriteLine($"{i.Code} ({i.Currency})");
    }
}
""", "INV-1 (INR)", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Chain User Constructors",
                    "`User` class mein `User(string name) : this(name, \"Member\")` aur `User(string name, string role)` banayein. Output: `Asha - Member`.",
                    """
using System;

class User
{
    public string Name { get; }
    public string Role { get; }
    // dono constructors likhein
}

class Program
{
    static void Main()
    {
        var u = new User("Asha");
        Console.WriteLine($"{u.Name} - {u.Role}");
    }
}
""",
                    """
using System;

class User
{
    public string Name { get; }
    public string Role { get; }

    public User(string name) : this(name, "Member") { }

    public User(string name, string role)
    {
        Name = name;
        Role = role;
    }
}

class Program
{
    static void Main()
    {
        var u = new User("Asha");
        Console.WriteLine($"{u.Name} - {u.Role}");
    }
}
""",
                    "Asha - Member",
                    "`public User(string name) : this(name, \"Member\") { }` likhein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Constructor chaining mein `: this(...)` constructor aur caller constructor mein pehle kaunsa run hota hai?",
                    "Target `: this(...)` constructor pehle execute hota hai, phir calling constructor body.",
                    4,
                    ("Dono skip hote hain", false),
                    ("Calling constructor pehle run hota hai", false),
                    ("Random order mein", false),
                    ("Chained `: this(...)` constructor pehle run hota hai", true)),
                Question("`this.size = size;` likhne ka kya purpose hota hai?",
                    "Current object ke member `this.size` ko same-name local parameter se distinguish karna.",
                    1,
                    ("Instance field ko parameter se alag pehchaanna", true),
                    ("Variable static banana", false),
                    ("Memory double karna", false),
                    ("Inheritance disable karna", false)),
                Question("Circular constructor chaining (`A() : this(1)` aur `A(int) : this()`) kya result deti hai?",
                    "Compiler `CS0516` circular call error deta hai.",
                    2,
                    ("Cleanly compile hoti hai", false),
                    ("Compile-time error deta hai", true),
                    ("Auto-stop ho jaati hai", false),
                    ("Null return karti hai", false))
            }
        },

        // ============================================================
        // 7. Access Modifiers
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 7,
            Title = "Access Modifiers",
            Slug = "csharp-access-modifiers",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 15,
            ShortSummary = "`public`, `private`, `protected`, aur `internal` — least-privilege visibility aur encapsulation basics.",
            LearningObjectivesJson = Json(new[]
            {
                "4 core access modifiers ka exact visibility scope compare karna.",
                "Default access modifiers (top-level class = `internal`, class members = `private`) yaad rakhna.",
                "Internal secrets/implementation details ko `private` rakhna."
            }),
            WhatIsConcept = "**Access modifiers** control karte hain ki aapke class aur uske members ko **kahan se access** kiya ja sakta hai.",
            WhyWeNeedIt = "Har cheez `public` rakhna dangerous hai — internal counters, password hashes aur helpers hide karke hi safe, clean APIs banti hain.",
            HinglishExplanation = "**Quick Visibility Table:**\n| Modifier | Where Accessible? |\n|---|---|\n| `public` | Everywhere |\n| `private` | Same class only (default for members) |\n| `protected` | Same class + derived (child) classes |\n| `internal` | Same assembly/project only (default for top-level class) |",
            EnglishTechnicalDefinition = "Access modifiers enforce encapsulation by controlling member and type visibility across class boundaries, inheritance hierarchies, and assemblies.",
            SyntaxCode = """
public class Account
{
    private string _pin = "1234";      // same class only
    protected int Tier = 1;            // class + subclasses
    internal string Branch = "DEL";    // same project
    public string Owner { get; set; } = "";
}
""",
            BasicExampleCode = """
using System;

class SecretBox
{
    private string _code = "XYZ-99";
    public bool Unlock(string attempt) => attempt == _code;
}

class Program
{
    static void Main()
    {
        var box = new SecretBox();
        Console.WriteLine($"Wrong: {box.Unlock("000")}");
        Console.WriteLine($"Right: {box.Unlock("XYZ-99")}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("private string _code", "`Program.Main` directly `box._code` nahi padh sakta (`CS0122`)."),
                Line("public bool Unlock(...)", "Sirf controlled public method ke through verification allowed hai.")
            }),
            ExpectedOutput = "Wrong: False\nRight: True",
            HowItWorksInternally = "Compiler access boundaries ko compile time par strictly enforce karta hai.",
            AspNetCoreUsage = "Service implementation classes aksar `internal` ya DI interface ke peeche rakhi jaati hain, aur fields `private readonly`.",
            AspNetCoreCodeExample = """
private readonly ILogger<OrderService> _logger;
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Sab internal fields ko convenience ke liye `public` banana", "public string _passwordHash = \"\";", "private string _passwordHash = \"\";", "Least privilege principle: minimum required visibility use karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Default start `private` se karein aur sirf zaroorat hone par `internal`/`public` kholein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Default for class members is `private`; default for top-level classes is `internal`.",
                "`protected` opens access to subclasses."
            }),
            Summary = "Access modifiers clean API boundaries banate hain aur sensitive internal state ko accident/misuse se bachate hain.",
            StarterPlaygroundCode = """
using System;

class Badge
{
    private int _pin = 7;
    public bool Check(int p) => p == _pin;
}

class Program
{
    static void Main() => Console.WriteLine(new Badge().Check(7));
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Protected Member in Subclass", "Inheritance", "Child class parent ka `protected` field access kar sakti hai.", """
using System;

class Animal
{
    protected string Kind = "Mammal";
}

class Cat : Animal
{
    public string Describe() => $"Cat ({Kind})";
}

class Program
{
    static void Main() => Console.WriteLine(new Cat().Describe());
}
""", "Cat (Mammal)", 1, true),
                Example("Internal Helper Within Project", "Assembly", "`internal` same project mein accessible hota hai.", """
using System;

internal class BuildInfo
{
    internal static string Version() => "1.0.0";
}

class Program
{
    static void Main() => Console.WriteLine(BuildInfo.Version());
}
""", "1.0.0", 2),
                Example("Private Helper Method", "Clean API", "Public method andar private helper call karta hai.", """
using System;

class Formatter
{
    private string TrimClean(string s) => s.Trim().ToUpperInvariant();
    public string FormatCode(string raw) => $"CODE-{TrimClean(raw)}";
}

class Program
{
    static void Main() => Console.WriteLine(new Formatter().FormatCode(" ab12 "));
}
""", "CODE-AB12", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Hide Secret Behind Verify Method",
                    "`Vault` class mein `private string _token = \"OK99\";` aur `public bool Verify(string input) => input == _token;` likhein.",
                    """
using System;

class Vault
{
    // private _token aur public Verify add karein
}

class Program
{
    static void Main()
    {
        var v = new Vault();
        Console.WriteLine(v.Verify("BAD"));
        Console.WriteLine(v.Verify("OK99"));
    }
}
""",
                    """
using System;

class Vault
{
    private string _token = "OK99";
    public bool Verify(string input) => input == _token;
}

class Program
{
    static void Main()
    {
        var v = new Vault();
        Console.WriteLine(v.Verify("BAD"));
        Console.WriteLine(v.Verify("OK99"));
    }
}
""",
                    "False\nTrue",
                    "`private` field use karein aur `Verify` ko `public` rakhein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Agar class member par koi access modifier na likhein, to C# default kya maanta hai?",
                    "Class ke members (fields, methods, properties) default `private` hote hain.",
                    3,
                    ("`public`", false),
                    ("`internal`", false),
                    ("`private`", true),
                    ("`protected`", false)),
                Question("Kaunsa modifier same class ke saath derived (child) classes ko bhi access deta hai?",
                    "`protected` inheritance hierarchy ke andar accessible hota hai.",
                    4,
                    ("`private`", false),
                    ("`readonly`", false),
                    ("`const`", false),
                    ("`protected`", true)),
                Question("`internal` modifier ka visibility scope kya hota hai?",
                    "`internal` sirf same assembly/project ke andar accessible hota hai.",
                    1,
                    ("Same assembly/project ke andar", true),
                    ("Poore internet par", false),
                    ("Sirf ek method ke andar", false),
                    ("Sirf derived classes mein", false))
            }
        },

        // ============================================================
        // 8. Static Members in Classes
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 8,
            Title = "Static Members in Classes",
            Slug = "csharp-static-members-classes",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 15,
            ShortSummary = "Shared class-wide `static` fields, properties, methods — aur instance counters!",
            LearningObjectivesJson = Json(new[]
            {
                "Static field/property se sab objects ke beech shared value maintain karna.",
                "Static vs instance member access rules samajhna.",
                "Unique auto-incrementing ID generator (`_nextId++`) banana."
            }),
            WhatIsConcept = "**`static` member** kisi ek object ka nahi balki **poori class ka shared member** hota hai — memory mein sirf **ek hi copy** hoti hai!",
            WhyWeNeedIt = "Sab banaye gaye orders ya employees ka shared counter (`TotalCreated`), ya global app config/helper functions, static members ke bina har object mein duplicate ho jaate hain.",
            HinglishExplanation = "**Shared Copy Concept:**\n- Har `new Order()` apna alag `OrderId` (instance) rakhta hai.\n- Poori `Order` class sirf ek shared `TotalOrders` (`static`) rakhti hai jo har constructor call par `++` hoti hai!",
            EnglishTechnicalDefinition = "Static fields, properties, and methods belong to the type itself with a single shared storage slot across all instances.",
            SyntaxCode = """
class Order
{
    public static int TotalCount { get; private set; }
    public Order() => TotalCount++;
}
""",
            BasicExampleCode = """
using System;

class Ticket
{
    private static int _nextId = 100;
    public int Id { get; }
    public static int CreatedCount { get; private set; }

    public Ticket()
    {
        Id = ++_nextId;
        CreatedCount++;
    }
}

class Program
{
    static void Main()
    {
        var t1 = new Ticket();
        var t2 = new Ticket();
        Console.WriteLine($"T1={t1.Id}, T2={t2.Id}, Total={Ticket.CreatedCount}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("private static int _nextId = 100;", "Sab `Ticket` objects ek hi `_nextId` counter share karte hain."),
                Line("Ticket.CreatedCount", "Object ke nahi, class name ke through access hota hai.")
            }),
            ExpectedOutput = "T1=101, T2=102, Total=2",
            HowItWorksInternally = "Static storage lives in the type's high-frequency heap slot and lasts for the lifetime of the AppDomain.",
            AspNetCoreUsage = "Stateless utility classes `static` hote hain; mutable `static` state in web apps thread-safety race conditions la sakta hai — caution!",
            AspNetCoreCodeExample = """
public static class TaxRules { public const decimal GstRate = 18m; }
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Static member ko object variable se access karna", "Console.WriteLine(t1.CreatedCount); // CS0176!", "Console.WriteLine(Ticket.CreatedCount);", "C# mein static members class name ke through access karne mandatory hain.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Web APIs mein shared mutable static fields avoid karein (thread-safety!)."
            }),
            QuickNotesJson = Json(new[]
            {
                "Static members have ONE shared copy per class.",
                "Access static members via `ClassName.Member`, not `instance.Member`."
            }),
            Summary = "Static members shared counters, constants, aur pure helpers ke liye perfect hain — mutable web state mein caution rakhein.",
            StarterPlaygroundCode = """
using System;

class AppConfig
{
    public static string Env { get; } = "Dev";
}

class Program
{
    static void Main() => Console.WriteLine(AppConfig.Env);
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Static Utility Class", "Helpers", "`static class` instantiate nahi hoti, sirf helpers rakhti hai.", """
using System;

static class MathKit
{
    public static int Cube(int n) => n * n * n;
}

class Program
{
    static void Main() => Console.WriteLine(MathKit.Cube(3));
}
""", "27", 1, true),
                Example("Shared Instance Counter", "Tracking", "3 users create karke total count check karna.", """
using System;

class Visitor
{
    public static int Total { get; private set; }
    public Visitor() => Total++;
}

class Program
{
    static void Main()
    {
        _ = new Visitor();
        _ = new Visitor();
        _ = new Visitor();
        Console.WriteLine($"Visitors: {Visitor.Total}");
    }
}
""", "Visitors: 3", 2),
                Example("Static Property Reset Demo", "State", "Shared property update sab callers ko dikhti hai.", """
using System;

class Theme
{
    public static string Mode { get; set; } = "Light";
}

class Program
{
    static void Main()
    {
        Console.WriteLine(Theme.Mode);
        Theme.Mode = "Dark";
        Console.WriteLine(Theme.Mode);
    }
}
""", "Light\nDark", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Count Created Employees",
                    "`Emp` class banayein jismein `public static int Count { get; private set; }` ho aur constructor mein `Count++;` ho. 2 objects create karke `Emp.Count` print karein (`2`).",
                    """
using System;

class Emp
{
    // static Count aur constructor add karein
}

class Program
{
    static void Main()
    {
        _ = new Emp();
        _ = new Emp();
        Console.WriteLine(Emp.Count);
    }
}
""",
                    """
using System;

class Emp
{
    public static int Count { get; private set; }
    public Emp() => Count++;
}

class Program
{
    static void Main()
    {
        _ = new Emp();
        _ = new Emp();
        Console.WriteLine(Emp.Count);
    }
}
""",
                    "2",
                    "`public static int Count { get; private set; }` aur `public Emp() => Count++;` likhein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Static field ki memory mein kitni copies banti hain agar aap class ke 100 objects banayein?",
                    "Static field class-level hoti hai — hamesha sirf **1 shared copy**.",
                    2,
                    ("100 copies", false),
                    ("Sirf 1 shared copy", true),
                    ("0 copies", false),
                    ("2 copies", false)),
                Question("C# mein `static` property ko kis syntax se access karna zaroori hai?",
                    "Class name (`Ticket.CreatedCount`) se access karna mandatory hai.",
                    3,
                    ("`t1.CreatedCount`", false),
                    ("`this.CreatedCount`", false),
                    ("`Ticket.CreatedCount`", true),
                    ("`new Ticket().CreatedCount`", false)),
                Question("ASP.NET Core web API mein mutable `static` fields kyun risky hoti hain?",
                    "Multiple concurrent HTTP requests ek hi variable mutate karke race conditions bana sakti hain.",
                    4,
                    ("Compile error deti hain", false),
                    ("JSON break karti hain", false),
                    ("Sirf GET requests mein chalti hain", false),
                    ("Concurrent requests mein thread-safety bugs / race conditions aa sakti hain", true))
            }
        },

        // ============================================================
        // 9. Encapsulation and Data Hiding
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 9,
            Title = "Encapsulation and Data Hiding",
            Slug = "csharp-encapsulation-data-hiding",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 15,
            ShortSummary = "Private backing fields + validated `set` accessors se object invariants ko 100% protect karna.",
            LearningObjectivesJson = Json(new[]
            {
                "Full property getter/setter with `value` keyword likhna.",
                "Invalid assignments (negative salary, blank name) ko property setter mein reject/guard karna.",
                "OOP pillar Encapsulation ko practical business rules ke saath explain karna."
            }),
            WhatIsConcept = "**Encapsulation** ka matlab hai object ka internal data **`private` chhupana** aur us tak access sirf **validated properties ya methods** ke through dena!",
            WhyWeNeedIt = "Real systems mein garbage data (`Age = -5`, `Salary = -10000`, `Email = \"   \"`) database tak na pahuche — object khud apni validity protect karta hai.",
            HinglishExplanation = "**Full Property Validation Pattern:**\n```csharp\nprivate int _age;\npublic int Age\n{\n    get => _age;\n    set { if (value >= 0 && value <= 120) _age = value; }\n}\n```\n`value` keyword automatic keyword hai jo assigned right-hand value hold karta hai!",
            EnglishTechnicalDefinition = "Encapsulation hides internal fields behind private visibility and exposes validated public properties or methods so an object always preserves valid state invariants.",
            SyntaxCode = """
private decimal _salary;
public decimal Salary
{
    get => _salary;
    set => _salary = value >= 0 ? value : throw new ArgumentException("Salary must be >= 0");
}
""",
            BasicExampleCode = """
using System;
using System.Globalization;

class EmployeeRecord
{
    private decimal _salary;
    public decimal Salary
    {
        get => _salary;
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Rejected negative salary!");
                return;
            }
            _salary = value;
        }
    }
}

class Program
{
    static void Main()
    {
        var e = new EmployeeRecord();
        e.Salary = 50000m;
        e.Salary = -1000m;
        Console.WriteLine($"Final: {e.Salary.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("private decimal _salary;", "Direct invalid access blocked."),
                Line("if (value < 0) return;", "Negative overwrite ignore karke existing valid salary preserve hoti hai.")
            }),
            ExpectedOutput = "Rejected negative salary!\nFinal: 50000.00",
            HowItWorksInternally = "Assigning `e.Salary = x` invokes the compiler-generated `set_Salary(x)` method with `x` bound to `value`.",
            AspNetCoreUsage = "Domain models throw `ArgumentException`/`InvalidOperationException` ya validate state transitions inside setters/methods.",
            AspNetCoreCodeExample = """
public string Name { get => _name; set => _name = string.IsNullOrWhiteSpace(value) ? _name : value.Trim(); }
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Property getter/setter ke andar khud property ka naam likhna (StackOverflow!)", "public int Age { get => Age; set => Age = value; }", "public int Age { get => _age; set => _age = value; }", "Hamesha lowercase private backing field (`_age`) read/write karein!")
            }),
            BestPracticesJson = Json(new[]
            {
                "Backing field convention `_camelCase` rakhein taaki recursion bug kabhi na ho."
            }),
            QuickNotesJson = Json(new[]
            {
                "Use backing fields (`_field`) inside custom getters/setters to avoid infinite recursion (`StackOverflowException`).",
                "`value` holds the right-hand value assigned to a property."
            }),
            Summary = "Encapsulation object integrity guarantee karti hai — private data + validated public boundaries.",
            StarterPlaygroundCode = """
using System;

class Score
{
    private int _val;
    public int Value
    {
        get => _val;
        set => _val = Math.Clamp(value, 0, 100);
    }
}

class Program
{
    static void Main() { var s = new Score { Value = 150 }; Console.WriteLine(s.Value); }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Clamp Percentage Between 0 and 100", "Validation", "`Math.Clamp` se clean bounds protection.", """
using System;

class Progress
{
    private int _percent;
    public int Percent
    {
        get => _percent;
        set => _percent = Math.Clamp(value, 0, 100);
    }
}

class Program
{
    static void Main()
    {
        var p = new Progress();
        p.Percent = 140;
        Console.WriteLine($"Percent: {p.Percent}%");
    }
}
""", "Percent: 100%", 1, true),
                Example("Trim Name in Setter", "Sanitization", "Extra spaces auto-clean ho jaate hain assignment par.", """
using System;

class Customer
{
    private string _name = "";
    public string Name
    {
        get => _name;
        set => _name = string.IsNullOrWhiteSpace(value) ? "Guest" : value.Trim();
    }
}

class Program
{
    static void Main()
    {
        var c = new Customer { Name = "  Riya  " };
        Console.WriteLine($"[{c.Name}]");
    }
}
""", "[Riya]", 2),
                Example("Throw on Invalid Negative Quantity", "Strict Guard", "Illegal state exception se pakadna.", """
using System;

class StockItem
{
    private int _qty;
    public int Qty
    {
        get => _qty;
        set
        {
            if (value < 0) throw new ArgumentException("Qty cannot be negative");
            _qty = value;
        }
    }
}

class Program
{
    static void Main()
    {
        try { _ = new StockItem { Qty = -5 }; }
        catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
    }
}
""", "Qty cannot be negative", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Clamp Temperature Property",
                    "`Heater` class banayein jismein `Temp` property `15..30` ke beech `Math.Clamp` kare. `Temp = 45` set karke `30` print karein.",
                    """
using System;

class Heater
{
    private int _temp;
    // Temp property add karein (15..30 clamp)
}

class Program
{
    static void Main()
    {
        var h = new Heater { Temp = 45 };
        Console.WriteLine(h.Temp);
    }
}
""",
                    """
using System;

class Heater
{
    private int _temp;
    public int Temp
    {
        get => _temp;
        set => _temp = Math.Clamp(value, 15, 30);
    }
}

class Program
{
    static void Main()
    {
        var h = new Heater { Temp = 45 };
        Console.WriteLine(h.Temp);
    }
}
""",
                    "30",
                    "`set => _temp = Math.Clamp(value, 15, 30);` use karein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Property setter ke andar assigned value ko access karne ke liye kaunsa implicit keyword use hota hai?",
                    "`value` keyword right-hand side ki assigned value hold karta hai.",
                    1,
                    ("`value`", true),
                    ("`arg`", false),
                    ("`input`", false),
                    ("`param`", false)),
                Question("`public int Age { get => Age; set => Age = value; }` likhne par runtime par kya hoga?",
                    "Property khud ko call karegi aur infinite recursion se `StackOverflowException` throw hoga!",
                    2,
                    ("Normal run hoga", false),
                    ("`StackOverflowException` throw hoga", true),
                    ("0 return karega", false),
                    ("Default value lega", false)),
                Question("Encapsulation ka main goal kya hai?",
                    "Internal data ko `private` chhupa kar valid rules ke through hi read/write dena.",
                    4,
                    ("Saare methods static banana", false),
                    ("Classes delete karna", false),
                    ("Loops fast karna", false),
                    ("Internal data protect karke controlled access dena", true))
            }
        },

        // ============================================================
        // 10. Practical Challenge – Employee Management Using Classes
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 10,
            Title = "Practical Challenge – Employee Management Using Classes",
            Slug = "csharp-classes-employee-challenge",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 25,
            ShortSummary = "Capstone Challenge: Complete `Employee` class with constructor, properties, validation, `DisplayEmployee()`, and multiple objects!",
            LearningObjectivesJson = Json(new[]
            {
                "`Employee` class mein `EmployeeId`, `Name`, `Salary`, `Department` properties + encapsulation combine karna.",
                "Parameterized constructor se guaranteed valid initialization karna.",
                "Multiple `Employee` objects array mein store karke `DisplayEmployee()` aur total payroll print karna."
            }),
            WhatIsConcept = "Is Module 15 capstone mein aap ek complete **Employee Management** object model banayenge jo real HR software ka core blueprint hai!",
            WhyWeNeedIt = "Saare Module 15 OOP basics (class, objects, properties, encapsulation, constructor, instance methods, array of objects) ek working program mein integrate hote hain.",
            HinglishExplanation = "**Required `Employee` Blueprint:**\n- Properties: `EmployeeId`, `Name`, `Salary` (non-negative validation!), `Department`\n- Constructor: `public Employee(int id, string name, decimal salary, string dept)`\n- Method: `public void DisplayEmployee()`\n- `Main()`: 3 objects create karo, har ek display karo, aur total payroll print karo!",
            EnglishTechnicalDefinition = "A capstone OOP modeling challenge integrating encapsulated properties, constructor initialization, instance display behavior, and object collection aggregation.",
            SyntaxCode = """
class Employee
{
    public int EmployeeId { get; }
    public string Name { get; set; }
    public decimal Salary { get; set; } // validated
    public string Department { get; set; }
    public void DisplayEmployee() { ... }
}
""",
            BasicExampleCode = """
using System;
using System.Globalization;

class Employee
{
    private decimal _salary;

    public int EmployeeId { get; }
    public string Name { get; set; }
    public string Department { get; set; }
    public decimal Salary
    {
        get => _salary;
        set => _salary = value < 0 ? 0 : value;
    }

    public Employee(int employeeId, string name, decimal salary, string department)
    {
        EmployeeId = employeeId;
        Name = name;
        Salary = salary;
        Department = department;
    }

    public void DisplayEmployee()
    {
        Console.WriteLine($"#{EmployeeId} {Name} | {Department} | {Salary.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}

class Program
{
    static void Main()
    {
        Employee[] staff =
        {
            new(101, "Aarav", 55000m, "IT"),
            new(102, "Diya", 62000m, "HR"),
            new(103, "Kabir", 48000m, "Finance")
        };

        decimal totalPayroll = 0m;
        foreach (var emp in staff)
        {
            emp.DisplayEmployee();
            totalPayroll += emp.Salary;
        }
        Console.WriteLine($"Total Payroll: {totalPayroll.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("Salary = salary;", "Constructor property setter ke through validate hokar set hota hai!"),
                Line("Employee[] staff = { new(...), ... };", "Multiple independent `Employee` objects ek clean array mein.")
            }),
            ExpectedOutput = "#101 Aarav | IT | 55000.00\n#102 Diya | HR | 62000.00\n#103 Kabir | Finance | 48000.00\nTotal Payroll: 165000.00",
            HowItWorksInternally = "Each `Employee` instance owns separate validated memory; `foreach` dispatches `DisplayEmployee()` per instance.",
            AspNetCoreUsage = "Real Employee Management Web APIs exact is domain entity pattern ko EF Core + DTOs ke saath extend karti hain.",
            AspNetCoreCodeExample = """
return Ok(staff.Select(e => new EmployeeDto(e.EmployeeId, e.Name, e.Department, e.Salary)));
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Constructor mein validation bypass karke seedha `_salary = salary` likhna", "_salary = salary; // skips setter check!", "Salary = salary;", "Setter property ke through assign karein taaki validation rule reuse ho.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Decimal salaries ko `CultureInfo.InvariantCulture` ke saath format karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Assign through validated properties inside constructors.",
                "Arrays of objects combine M13 Arrays + M15 Classes seamlessly."
            }),
            Summary = "Module 15 complete! Aap ab classes, objects, properties, constructors, access modifiers, static members, aur encapsulation confidently likh sakte hain.",
            StarterPlaygroundCode = """
using System;

class Employee
{
    public int Id { get; }
    public string Name { get; }
    public Employee(int id, string name) { Id = id; Name = name; }
    public void Show() => Console.WriteLine($"{Id}: {Name}");
}

class Program
{
    static void Main() => new Employee(1, "Meera").Show();
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Negative Salary Guarded in Constructor", "Validation", "Property setter reuse catches invalid constructor input.", """
using System;
using System.Globalization;

class Emp
{
    private decimal _sal;
    public decimal Salary { get => _sal; set => _sal = value < 0 ? 0 : value; }
    public Emp(decimal salary) => Salary = salary;
}

class Program
{
    static void Main() => Console.WriteLine(new Emp(-5000m).Salary.ToString("F2", CultureInfo.InvariantCulture));
}
""", "0.00", 1, true),
                Example("Filter Staff by Department", "HR Query", "Specific department ke employees display karna.", """
using System;

class Staff
{
    public string Name { get; }
    public string Dept { get; }
    public Staff(string name, string dept) { Name = name; Dept = dept; }
}

class Program
{
    static void Main()
    {
        Staff[] list = { new("Rohan", "IT"), new("Neha", "HR"), new("Vikram", "IT") };
        foreach (var s in list)
            if (s.Dept == "IT") Console.WriteLine(s.Name);
    }
}
""", "Rohan\nVikram", 2),
                Example("Give Raise Method", "Behavior", "Employee object par percentage hike apply karna.", """
using System;
using System.Globalization;

class Member
{
    public decimal Salary { get; private set; }
    public Member(decimal salary) => Salary = salary;
    public void GiveRaise(decimal percent) { if (percent > 0) Salary += Salary * percent / 100m; }
}

class Program
{
    static void Main()
    {
        var m = new Member(50000m);
        m.GiveRaise(10m);
        Console.WriteLine(m.Salary.ToString("F2", CultureInfo.InvariantCulture));
    }
}
""", "55000.00", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Build Mini Employee Class",
                    "`Employee` class (`EmployeeId`, `Name`, `Salary`, `Department`, constructor, `DisplayEmployee()`) banayein. Output: `#1 Asha | IT | 40000.00`.",
                    """
using System;
using System.Globalization;

class Employee
{
    // Properties, constructor, DisplayEmployee() add karein
}

class Program
{
    static void Main()
    {
        var e = new Employee(1, "Asha", 40000m, "IT");
        e.DisplayEmployee();
    }
}
""",
                    """
using System;
using System.Globalization;

class Employee
{
    public int EmployeeId { get; }
    public string Name { get; set; }
    public decimal Salary { get; set; }
    public string Department { get; set; }

    public Employee(int id, string name, decimal salary, string dept)
    {
        EmployeeId = id;
        Name = name;
        Salary = salary;
        Department = dept;
    }

    public void DisplayEmployee()
    {
        Console.WriteLine($"#{EmployeeId} {Name} | {Department} | {Salary.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}

class Program
{
    static void Main()
    {
        var e = new Employee(1, "Asha", 40000m, "IT");
        e.DisplayEmployee();
    }
}
""",
                    "#1 Asha | IT | 40000.00",
                    "`Salary.ToString(\"F2\", CultureInfo.InvariantCulture)` format use karein.",
                    1,
                    20,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Constructor ke andar `Salary = salary;` (property) likhna `_salary = salary;` (field) se better kyun hai?",
                    "Property ke through assign karne se setter ki validation logic automatically apply hoti hai.",
                    1,
                    ("Setter ki validation automatic reuse hoti hai", true),
                    ("Field slow hota hai", false),
                    ("Property compile error rokti hai", false),
                    ("Memory allocate nahi hoti", false)),
                Question("Multiple `Employee` objects ko store aur loop karne ke liye clean C# structure kya hai?",
                    "`Employee[]` array ya `List<Employee>` mein store karke `foreach` se iterate karein.",
                    2,
                    ("Alag `emp1`, `emp2` ... variables", false),
                    ("`Employee[]` array + `foreach` loop", true),
                    ("Single `string` variable", false),
                    ("Static class", false)),
                Question("`DisplayEmployee()` ko `static` nahi balki instance method kyun banaya jaata hai?",
                    "Kyunki woh specific object ke apne `EmployeeId`, `Name`, `Department` aur `Salary` print karta hai.",
                    3,
                    ("Instance methods zyada fast hain", false),
                    ("`Console.WriteLine` static mein nahi chalta", false),
                    ("Kyunki woh us specific employee object ka data read karta hai", true),
                    ("C# mein static methods allowed nahi", false))
            }
        }
    };
}
