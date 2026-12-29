using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

/// <summary>
/// Seeds remaining sidebar lessons for existing unpublished modules:
/// M16 Advanced C# (Id=12, 4 lessons), M17 Exception Handling (Id=13, 4 lessons),
/// M18 LINQ (Id=14, 1 lesson), M19 Async (Id=15, 1 lesson), M20 File Handling (Id=16, 1 lesson),
/// M21 Database Programming (Id=17, 1 lesson), M22 ASP.NET Core (Id=18, 1 lesson), M23 Professional Projects (Id=19, 1 lesson).
/// </summary>
public static class RemainingSidebarErrorsAndAdvancedSeeder
{
    public static List<Lesson> GetAdvancedCSharpLessons(int moduleId) => new()
    {
        new Lesson
        {
            ModuleId = moduleId, OrderIndex = 1,
            Title = "C# Enums", Slug = "csharp-enums",
            DifficultyLevel = DifficultyLevel.Intermediate, EstimatedMinutes = 15,
            ShortSummary = "Fixed named constants group karne ke liye strongly-typed `enum` type.",
            LearningObjectivesJson = Json(new[] { "Enum declare aur `switch` ke saath use karna.", "Enum underlying `int` values samajhna.", "`Enum.TryParse` se string ko safely enum banana." }),
            WhatIsConcept = "**`enum`** named integer constants ka strongly-typed set hota hai — jaise `OrderStatus.Pending`, `OrderStatus.Paid`, `OrderStatus.Shipped`.",
            WhyWeNeedIt = "Magic numbers (`1`, `2`, `3`) ya typo-prone strings (`\"Shiped\"`) ki jagah enums compile-time safety aur readable autocomplete dete hain.",
            HinglishExplanation = "Magic numbers band karo! `if (status == 2)` koi nahi samajhta, par `if (status == OrderStatus.Paid)` instantly clear hai!",
            EnglishTechnicalDefinition = "An enum is a distinct value type that defines a set of named integral constants for readability and type safety.",
            SyntaxCode = "enum OrderStatus { Pending, Paid, Shipped }",
            BasicExampleCode = """
using System;

enum OrderStatus { Pending = 1, Paid = 2, Shipped = 3 }

class Program
{
    static void Main()
    {
        OrderStatus s = OrderStatus.Paid;
        Console.WriteLine($"{s} ({(int)s})");
    }
}
""",
            LineByLineExplanationJson = Json(new[] { Line("OrderStatus.Paid", "Named enum value."), Line("(int)s", "Underlying integer value `2`.") }),
            ExpectedOutput = "Paid (2)",
            HowItWorksInternally = "Enums store a compact integer (default `int`) with metadata names for formatting and parsing.",
            AspNetCoreUsage = "Order states, user roles aur notification channels Web APIs mein enums se strongly type kiye jaate hain.",
            AspNetCoreCodeExample = "public OrderStatus Status { get; set; } = OrderStatus.Pending;",
            CommonMistakesJson = Json(new[] { Mistake("Unchecked cast invalid int to enum", "OrderStatus s = (OrderStatus)99;", "if (Enum.IsDefined(typeof(OrderStatus), 99)) ...", "Always validate external integer values with `Enum.IsDefined`.") }),
            BestPracticesJson = Json(new[] { "Singular PascalCase names use karein: `OrderStatus`, `Role`." }),
            QuickNotesJson = Json(new[] { "Default enum values start at `0`.", "Use `Enum.TryParse` for string inputs." }),
            Summary = "Enums magic numbers ko self-documenting, type-safe named constants mein badal dete hain.",
            StarterPlaygroundCode = "using System;\nenum Day { Mon, Tue, Wed }\nclass Program { static void Main() => Console.WriteLine(Day.Tue); }",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Enum With Switch", "Orders", "Clean switch mapping on enum.", """
using System;
enum Role { Guest, User, Admin }
class Program
{
    static void Main()
    {
        Role r = Role.Admin;
        string access = r switch { Role.Admin => "Full", Role.User => "Standard", _ => "ReadOnly" };
        Console.WriteLine(access);
    }
}
""", "Full", 1, true),
                Example("Parse String to Enum Safely", "Input", "`Enum.TryParse` demo.", """
using System;
enum Level { Low, Medium, High }
class Program
{
    static void Main()
    {
        bool ok = Enum.TryParse("High", true, out Level lvl);
        Console.WriteLine($"{ok}:{lvl}");
    }
}
""", "True:High", 2),
                Example("Check Undefined Enum Value", "Validation", "`Enum.IsDefined` guard.", """
using System;
enum Mode { Auto = 1, Manual = 2 }
class Program
{
    static void Main() => Console.WriteLine(Enum.IsDefined(typeof(Mode), 99));
}
""", "False", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Print Enum Name and Value", "`enum Priority { Low = 1, High = 2 }` banayein aur `High=2` print karein.", """
using System;
enum Priority { Low = 1, High = 2 }
class Program
{
    static void Main()
    {
        // High aur (int)Priority.High print karein
    }
}
""", """
using System;
enum Priority { Low = 1, High = 2 }
class Program
{
    static void Main()
    {
        Priority p = Priority.High;
        Console.WriteLine($"{p}={(int)p}");
    }
}
""", "High=2", "`$\"{p}={(int)p}\"` use karein.", 1, 10, DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Enum ka default underlying numeric type kya hota hai?", "`int` default underlying type hota hai.", 1, ("`int`", true), ("`string`", false), ("`bool`", false), ("`double`", false)),
                Question("String input ko safely enum mein convert karne ka best method?", "`Enum.TryParse` exception ke bina `bool` return karta hai.", 2, ("Direct cast `(MyEnum)str`", false), ("`Enum.TryParse`", true), ("`Convert.ToBoolean`", false), ("`string.Join`", false)),
                Question("External integer enum mein valid hai ya nahi yeh kaise check karein?", "`Enum.IsDefined` check karta hai.", 3, ("`Array.Sort`", false), ("`Math.Clamp`", false), ("`Enum.IsDefined`", true), ("`string.IsNullOrEmpty`", false))
            }
        },
        new Lesson
        {
            ModuleId = moduleId, OrderIndex = 2,
            Title = "C# Generics", Slug = "csharp-generics",
            DifficultyLevel = DifficultyLevel.Intermediate, EstimatedMinutes = 15,
            ShortSummary = "Type-safe reusable classes aur methods (`<T>`) bina boxing ya duplicate code ke.",
            LearningObjectivesJson = Json(new[] { "Generic method `Swap<T>` aur generic class `Box<T>` banana.", "Boxing avoid aur compile-time type safety samajhna.", "Generic constraints `where T : class` basics." }),
            WhatIsConcept = "**Generics (`<T>`)** aapko aise classes aur methods likhne dete hain jo **kisi bhi data type `T` ke saath compile-time safety** se kaam karein.",
            WhyWeNeedIt = "`object` use karne se boxing aur runtime `InvalidCastException` ka risk hota hai. Generics (`List<int>`, `ApiResponse<T>`) fast aur 100% type-safe hain.",
            HinglishExplanation = "Ek hi `ApiResponse<T>` class se `ApiResponse<LessonDto>`, `ApiResponse<string>`, `ApiResponse<bool>` sab bana sakte ho — zero copy-paste!",
            EnglishTechnicalDefinition = "Generics parameterize types and methods with type placeholders (<T>), providing compile-time type safety and avoiding boxing.",
            SyntaxCode = "class Box<T> { public T Value { get; set; } = default!; }",
            BasicExampleCode = """
using System;

class Box<T>
{
    public T Value { get; }
    public Box(T value) => Value = value;
}

class Program
{
    static void Main()
    {
        var numBox = new Box<int>(42);
        var textBox = new Box<string>("C#");
        Console.WriteLine($"{numBox.Value} | {textBox.Value}");
    }
}
""",
            LineByLineExplanationJson = Json(new[] { Line("class Box<T>", "`T` type parameter — call time par replace hota hai."), Line("Box<int>(42)", "Strongly-typed integer box without boxing.") }),
            ExpectedOutput = "42 | C#",
            HowItWorksInternally = "JIT generates specialized native code for value types (avoiding boxing) and shared code for reference types.",
            AspNetCoreUsage = "Is project ki apni `ApiResponse<T>` aur `ILogger<T>` generics par bani hain!",
            AspNetCoreCodeExample = "public class ApiResponse<T> { public bool Success { get; set; } public T? Data { get; set; } }",
            CommonMistakesJson = Json(new[] { Mistake("Type safety ke liye `object` use karna", "class Box { public object Value; }", "class Box<T> { public T Value; }", "Generics casting errors compile time par pakad lete hain.") }),
            BestPracticesJson = Json(new[] { "Single type parameter ko `T`, meaningful multiple params ko `TKey, TValue` naam dein." }),
            QuickNotesJson = Json(new[] { "Generics eliminate boxing for value types.", "Compile-time type checking prevents runtime cast crashes." }),
            Summary = "Generics (`<T>`) reusable, blazing-fast aur type-safe .NET APIs ka backbone hain.",
            StarterPlaygroundCode = "using System;\nclass Program { static void Show<T>(T x) => Console.WriteLine(x); static void Main() => Show(99); }",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Generic Swap<T> Method", "Algorithms", "Int aur string dono ke liye same Swap.", """
using System;
class Program
{
    static void Swap<T>(ref T a, ref T b) { T t = a; a = b; b = t; }
    static void Main()
    {
        int x = 1, y = 2; Swap(ref x, ref y);
        Console.WriteLine($"{x},{y}");
    }
}
""", "2,1", 1, true),
                Example("ApiResponse<T> Wrapper", "Web API", "Real project DTO envelope pattern.", """
using System;
class ApiResponse<T> { public bool Success; public T? Data; }
class Program
{
    static void Main()
    {
        var res = new ApiResponse<string> { Success = true, Data = "Loaded" };
        Console.WriteLine($"{res.Success}:{res.Data}");
    }
}
""", "True:Loaded", 2),
                Example("Generic Pair<T1, T2>", "Data", "Multiple type parameters.", """
using System;
class Pair<K, V> { public K Key = default!; public V Val = default!; }
class Program
{
    static void Main()
    {
        var p = new Pair<int, string> { Key = 1, Val = "One" };
        Console.WriteLine($"{p.Key}={p.Val}");
    }
}
""", "1=One", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Create Generic Print<T> Method", "`static void Echo<T>(T item) => Console.WriteLine(item);` banayein aur `Echo(7)` aur `Echo(\"OK\")` call karein.", """
using System;
class Program
{
    // Echo<T> yahan banayein
    static void Main()
    {
        Echo(7);
        Echo("OK");
    }
}
""", """
using System;
class Program
{
    static void Echo<T>(T item) => Console.WriteLine(item);
    static void Main()
    {
        Echo(7);
        Echo("OK");
    }
}
""", "7\nOK", "`static void Echo<T>(T item)` likhein.", 1, 15, DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Generics (`List<int>`) `object`-based collections (`ArrayList`) se better kyun hain?", "Generics compile-time type safety dete hain aur boxing avoid karte hain.", 4, ("Code lamba hota hai", false), ("Runtime par slow hota hai", false), ("Sirf strings allow karte hain", false), ("Type safety aur zero boxing overhead", true)),
                Question("Multiple generic type parameters ka standard naming convention?", "`TKey, TValue` ya descriptive `TEntity` use karein.", 1, ("`TKey, TValue`", true), ("`a, b`", false), ("`x1, x2`", false), ("`obj1, obj2`", false)),
                Question("`ApiResponse<LessonDto>` mein `LessonDto` kya hai?", "Yeh type argument hai jo `T` ko replace karta hai.", 2, ("Return value", false), ("Concrete type argument", true), ("Namespace", false), ("Enum", false))
            }
        },
        new Lesson
        {
            ModuleId = moduleId, OrderIndex = 3,
            Title = "Delegates & Events", Slug = "csharp-delegates-events",
            DifficultyLevel = DifficultyLevel.Intermediate, EstimatedMinutes = 15,
            ShortSummary = "Methods ko variables ki tarah pass karna (`Action`, `Func`) aur publish-subscribe `event` notifications.",
            LearningObjectivesJson = Json(new[] { "`Action<T>` aur `Func<T, TResult>` built-in delegates use karna.", "`event Action<string>?` publish-subscribe flow likhna.", "`?.Invoke(...)` null-safe event raising." }),
            WhatIsConcept = "**Delegate** ek type-safe function pointer hai jo method reference store karta hai. **`event`** delegates ke upar safe publish-subscribe wrapper hota hai.",
            WhyWeNeedIt = "Callbacks, UI click handlers, middleware pipelines aur domain notifications bina tight coupling ke delegates/events se bante hain.",
            HinglishExplanation = "**Built-in shortcuts:**\n- `Action<string>` → void method jo `string` le\n- `Func<int, int>` → method jo `int` le aur `int` return kare\n- `event` → outside code sirf `+=`/`-=` kar sake, direct overwrite nahi!",
            EnglishTechnicalDefinition = "A delegate is a type-safe reference to methods with a matching signature. An event restricts external interaction to subscribing (+=) and unsubscribing (-=).",
            SyntaxCode = "Action<string> notify = msg => Console.WriteLine(msg);\nevent Action<string>? OnSaved;",
            BasicExampleCode = """
using System;

class Publisher
{
    public event Action<string>? OnNotify;
    public void Raise(string msg) => OnNotify?.Invoke(msg);
}

class Program
{
    static void Main()
    {
        var pub = new Publisher();
        pub.OnNotify += m => Console.WriteLine($"Listener: {m}");
        pub.Raise("Order Placed");
    }
}
""",
            LineByLineExplanationJson = Json(new[] { Line("public event Action<string>? OnNotify;", "Safe event declaration."), Line("OnNotify?.Invoke(msg);", "Agar koi subscriber na ho to crash nahi hoga.") }),
            ExpectedOutput = "Listener: Order Placed",
            HowItWorksInternally = "Delegates are immutable multicast objects holding an invocation list of target methods.",
            AspNetCoreUsage = "ASP.NET Core middleware `RequestDelegate` aur `Func<...>` callbacks par poora pipeline chalata hai.",
            AspNetCoreCodeExample = "Func<int, int> calc = x => x * 2;",
            CommonMistakesJson = Json(new[] { Mistake("Null check ke bina event invoke karna", "OnNotify(msg);", "OnNotify?.Invoke(msg);", "Zero subscribers par `NullReferenceException` aa sakta hai.") }),
            BestPracticesJson = Json(new[] { "Custom delegate types ke bajay built-in `Action`/`Func` prefer karein." }),
            QuickNotesJson = Json(new[] { "`Func` returns a value; `Action` returns `void`.", "Always raise events using `?.Invoke(...)`." }),
            Summary = "Delegates (`Action`/`Func`) aur events clean, decoupled callback aur notification patterns banate hain.",
            StarterPlaygroundCode = "using System;\nclass Program { static void Main() { Func<int,int> dbl = x => x * 2; Console.WriteLine(dbl(5)); } }",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Func<int, int, int> Callback", "Callbacks", "Arithmetic callback parameter.", """
using System;
class Program
{
    static int Apply(int a, int b, Func<int, int, int> op) => op(a, b);
    static void Main() => Console.WriteLine(Apply(6, 7, (x, y) => x * y));
}
""", "42", 1, true),
                Example("Multiple Event Subscribers", "Events", "Two handlers listening to one event.", """
using System;
class Program
{
    static event Action<string>? Changed;
    static void Main()
    {
        Changed += s => Console.WriteLine($"A:{s}");
        Changed += s => Console.WriteLine($"B:{s}");
        Changed?.Invoke("OK");
    }
}
""", "A:OK\nB:OK", 2),
                Example("Null-Safe Event With No Subscribers", "Safety", "No crash when nobody subscribes.", """
using System;
class Program
{
    static event Action? Ping;
    static void Main() { Ping?.Invoke(); Console.WriteLine("Safe"); }
}
""", "Safe", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Use Func Delegate to Square", "`Func<int, int> sq = x => x * x;` banakar `sq(8)` print karein (`64`).", """
using System;
class Program
{
    static void Main()
    {
        // Func<int, int> sq likhein aur sq(8) print karein
    }
}
""", """
using System;
class Program
{
    static void Main()
    {
        Func<int, int> sq = x => x * x;
        Console.WriteLine(sq(8));
    }
}
""", "64", "`Func<int, int> sq = x => x * x;` likhein.", 1, 15, DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`Action` aur `Func` mein main difference kya hai?", "`Func` ek value return karta hai jabki `Action` `void` hota hai.", 2, ("Dono identical hain", false), ("`Func` returns a value; `Action` is `void`", true), ("`Action` sirf static hai", false), ("`Func` sirf strings leta hai", false)),
                Question("Event safely invoke karne ka recommended syntax?", "`?.Invoke(...)` null subscriber check handle karta hai.", 3, ("`OnEvent.Run()`", false), ("`call OnEvent`", false), ("`OnEvent?.Invoke(...)`", true), ("`new OnEvent()`", false)),
                Question("`event` keyword plain public delegate se safer kyun hai?", "Outside code sirf `+=`/`-=` kar sakta hai; overwrite ya direct invoke nahi.", 4, ("Faster loops", false), ("No heap memory", false), ("Auto async", false), ("Outside code cannot overwrite or directly invoke it", true))
            }
        },
        new Lesson
        {
            ModuleId = moduleId, OrderIndex = 4,
            Title = "Lambda Expressions", Slug = "csharp-lambda-expressions",
            DifficultyLevel = DifficultyLevel.Intermediate, EstimatedMinutes = 15,
            ShortSummary = "Concise anonymous functions (`x => x * 2`) — LINQ, sorting aur callbacks ka secret superpower!",
            LearningObjectivesJson = Json(new[] { "Expression lambdas (`x => x > 10`) aur statement lambdas likhna.", "LINQ `Where`/`Select` ke saath lambdas combine karna.", "Closure capture basics samajhna." }),
            WhatIsConcept = "**Lambda expression** ek short, unnamed inline function hai written with **`=>`** (\"goes to\" operator): `x => x * 2`.",
            WhyWeNeedIt = "Chhote 1-line filter/sort callbacks ke liye alag named method banana verbose lagta hai. Lambdas inline readability ko skyrocket karti hain.",
            HinglishExplanation = "`n => n % 2 == 0` padho: \"input `n` lo, check karo `n % 2 == 0`.\" Itna concise aur expressive hai ki poora LINQ isi par chalta hai!",
            EnglishTechnicalDefinition = "A lambda expression is an anonymous function created with the => operator, commonly used to pass concise logic to LINQ queries and delegates.",
            SyntaxCode = "numbers.Where(n => n > 10)",
            BasicExampleCode = """
using System;
using System.Linq;

class Program
{
    static void Main()
    {
        int[] nums = { 3, 12, 7, 20 };
        var big = nums.Where(n => n > 10).Select(n => n * 2);
        Console.WriteLine(string.Join(", ", big));
    }
}
""",
            LineByLineExplanationJson = Json(new[] { Line("n => n > 10", "Filter lambda: sirf `12` aur `20`."), Line("n => n * 2", "Transform lambda: `24, 40`.") }),
            ExpectedOutput = "24, 40",
            HowItWorksInternally = "Compiler converts lambdas into delegate instances or expression trees (used by EF Core to generate SQL!).",
            AspNetCoreUsage = "EF Core `db.Lessons.Where(l => l.IsPublished)` lambda expression ko SQL `WHERE` clause mein translate karta hai!",
            AspNetCoreCodeExample = "db.Lessons.Where(l => l.ModuleId == id).OrderBy(l => l.OrderIndex)",
            CommonMistakesJson = Json(new[] { Mistake("Multi-line statement lambda mein `return` bhoolna", "Func<int,int> f = x => { x + 1; };", "Func<int,int> f = x => { return x + 1; };", "Braces `{ }` use karte hi explicit `return` mandatory hai.") }),
            BestPracticesJson = Json(new[] { "Simple 1-expression logic ke liye lambdas use karein; complex logic named methods mein rakhein." }),
            QuickNotesJson = Json(new[] { "`=>` is read as \"goes to\".", "Braced lambdas require an explicit `return`." }),
            Summary = "Lambdas inline anonymous functions hain jo LINQ, EF Core aur delegate APIs ko expressive banati hain.",
            StarterPlaygroundCode = "using System;\nusing System.Linq;\nclass Program { static void Main() => Console.WriteLine(new[]{1,2,3,4}.Count(x => x % 2 == 0)); }",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Filter Even Numbers", "LINQ", "Simple predicate lambda.", """
using System;
using System.Linq;
class Program
{
    static void Main()
    {
        var evens = new[] { 1, 2, 3, 4, 5, 6 }.Where(n => n % 2 == 0);
        Console.WriteLine(string.Join(",", evens));
    }
}
""", "2,4,6", 1, true),
                Example("Custom Sort Comparator", "Sorting", "Strings sorted by length.", """
using System;
class Program
{
    static void Main()
    {
        string[] words = { "banana", "fig", "apple" };
        Array.Sort(words, (a, b) => a.Length.CompareTo(b.Length));
        Console.WriteLine(string.Join(",", words));
    }
}
""", "fig,apple,banana", 2),
                Example("Transform With Select", "Projection", "Names to uppercase.", """
using System;
using System.Linq;
class Program
{
    static void Main()
    {
        var up = new[] { "dev", "qa" }.Select(s => s.ToUpperInvariant());
        Console.WriteLine(string.Join(" ", up));
    }
}
""", "DEV QA", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Count Numbers > 5 With Lambda", "`int[] a = { 2, 6, 8, 3, 10 };` mein `a.Count(x => x > 5)` print karein (`3`).", """
using System;
using System.Linq;
class Program
{
    static void Main()
    {
        int[] a = { 2, 6, 8, 3, 10 };
        // lambda Count print karein
    }
}
""", """
using System;
using System.Linq;
class Program
{
    static void Main()
    {
        int[] a = { 2, 6, 8, 3, 10 };
        Console.WriteLine(a.Count(x => x > 5));
    }
}
""", "3", "`Console.WriteLine(a.Count(x => x > 5));` likhein.", 1, 15, DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Lambda expression `x => x * 2` mein `=>` ko kya kehte hain?", "`=>` lambda / \"goes to\" operator hai.", 1, ("Lambda (`=>`) operator", true), ("Ternary operator", false), ("Null-coalescing", false), ("Bitwise shift", false)),
                Question("Braced statement lambda `x => { ... }` mein value return karne ke liye kya mandatory hai?", "Explicit `return` keyword likhna zaroori hai.", 2, ("Kuch nahi", false), ("Explicit `return` keyword", true), ("`yield`", false), ("`break`", false)),
                Question("EF Core `db.Lessons.Where(l => l.IsPublished)` lambda ka kya karta hai?", "Expression tree ko SQL `WHERE` clause mein translate karta hai.", 3, ("Poori table delete karta hai", false), ("Client-side loop only", false), ("SQL `WHERE` query mein translate karta hai", true), ("JSON file banata hai", false))
            }
        }
    };

    public static List<Lesson> GetExceptionHandlingLessons(int moduleId) => new()
    {
        new Lesson
        {
            ModuleId = moduleId, OrderIndex = 1,
            Title = "C# Exceptions", Slug = "csharp-exceptions",
            DifficultyLevel = DifficultyLevel.Beginner, EstimatedMinutes = 15,
            ShortSummary = "Runtime errors (`FormatException`, `NullReferenceException`, `IndexOutOfRangeException`) aur exception hierarchy.",
            LearningObjectivesJson = Json(new[] { "Compile error vs runtime exception difference.", "Common built-in exceptions ko pehchaanna.", "Exception object ki `Message` property read karna." }),
            WhatIsConcept = "**Exception** ek runtime error object hai jo tab throw hota hai jab program normal flow continue nahi kar sakta (e.g., invalid parse, null access, out-of-bounds index).",
            WhyWeNeedIt = "Exceptions silently corrupted data chhupane ke bajay problem ki exact type, message aur stack trace batate hain.",
            HinglishExplanation = "**Top 4 Daily Exceptions:**\n1. `FormatException` (`int.Parse(\"abc\")`)\n2. `NullReferenceException` (`null.Length`)\n3. `IndexOutOfRangeException` (`arr[99]`)\n4. `DivideByZeroException` (`10 / 0`)",
            EnglishTechnicalDefinition = "An exception is an instance of System.Exception representing an abnormal runtime condition that interrupts normal control flow until caught.",
            SyntaxCode = "throw new ArgumentException(\"Invalid value\");",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        try
        {
            int n = int.Parse("abc");
            Console.WriteLine(n);
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Error type: {ex.GetType().Name}");
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[] { Line("int.Parse(\"abc\")", "`FormatException` throw karta hai."), Line("ex.GetType().Name", "Exact runtime exception type print karta hai.") }),
            ExpectedOutput = "Error type: FormatException",
            HowItWorksInternally = "CLR unwinds the call stack searching for a matching `catch` block; if none exists, the process terminates.",
            AspNetCoreUsage = "Global exception middleware unhandled exceptions catch karke clean `500 ProblemDetails` return karta hai.",
            AspNetCoreCodeExample = "app.UseMiddleware<GlobalExceptionMiddleware>();",
            CommonMistakesJson = Json(new[] { Mistake("User input par `try-catch` ko validation replace banana", "try { x = int.Parse(s); } catch { x = 0; }", "if (!int.TryParse(s, out x)) ...", "Predictable input checks ke liye `TryParse`/if guards use karein.") }),
            BestPracticesJson = Json(new[] { "Specific exception types handle karein (`FormatException`, not blank `catch {}`)." }),
            QuickNotesJson = Json(new[] { "All exceptions inherit from `System.Exception`.", "Prefer `TryParse` and null checks before throwing/catching." }),
            Summary = "Exceptions runtime failures ko structured objects ke roop mein report karte hain taaki aap cleanly recover ya log kar sakein.",
            StarterPlaygroundCode = "using System;\nclass Program { static void Main() { try { Console.WriteLine(int.Parse(\"x\")); } catch (FormatException) { Console.WriteLine(\"Bad number\"); } } }",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("IndexOutOfRangeException", "Arrays", "Invalid array index error.", """
using System;
class Program
{
    static void Main()
    {
        try { var a = new[] { 1, 2 }; Console.WriteLine(a[5]); }
        catch (IndexOutOfRangeException) { Console.WriteLine("Index error"); }
    }
}
""", "Index error", 1, true),
                Example("NullReferenceException", "Objects", "Null reference access error.", """
using System;
class Program
{
    static void Main()
    {
        try { string? s = null; Console.WriteLine(s!.Length); }
        catch (NullReferenceException) { Console.WriteLine("Null error"); }
    }
}
""", "Null error", 2),
                Example("ArgumentException Guard", "Validation", "Explicitly throwing on bad input.", """
using System;
class Program
{
    static void SetAge(int a) { if (a < 0) throw new ArgumentException("Age >= 0"); }
    static void Main()
    {
        try { SetAge(-1); }
        catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
    }
}
""", "Age >= 0", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Catch FormatException", "`int.Parse(\"hello\")` ko `try/catch (FormatException)` mein wrap karke `Invalid format` print karein.", """
using System;
class Program
{
    static void Main()
    {
        // try/catch likhein
    }
}
""", """
using System;
class Program
{
    static void Main()
    {
        try
        {
            int.Parse("hello");
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid format");
        }
    }
}
""", "Invalid format", "`catch (FormatException)` use karein.", 1, 10, DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Saare C# exceptions kis base class se inherit karte hain?", "`System.Exception` root base class hai.", 1, ("`System.Exception`", true), ("`System.ObjectOnly`", false), ("`System.String`", false), ("`System.Error`", false)),
                Question("`int.Parse(\"abc\")` kaunsa exception throw karta hai?", "`FormatException` throw hota hai.", 2, ("`NullReferenceException`", false), ("`FormatException`", true), ("`DivideByZeroException`", false), ("`KeyNotFoundException`", false)),
                Question("Predictable invalid numeric user input handle karne ke liye best approach?", "`int.TryParse` fast aur exception-free hai.", 3, ("Empty `catch {}`", false), ("`goto`", false), ("`int.TryParse`", true), ("Infinite loop", false))
            }
        },
        new Lesson
        {
            ModuleId = moduleId, OrderIndex = 2,
            Title = "C# Try...Catch", Slug = "csharp-try-catch",
            DifficultyLevel = DifficultyLevel.Beginner, EstimatedMinutes = 15,
            ShortSummary = "`try`, multiple `catch` blocks, `when` filters, aur cleanup `finally` block!",
            LearningObjectivesJson = Json(new[] { "Specific se general order mein multiple `catch` blocks likhna.", "`finally` guaranteed execution samajhna.", "`throw;` se stack trace preserve karna." }),
            WhatIsConcept = "**`try-catch-finally`** runtime errors ko intercept karne, recover karne, aur cleanup guarantee karne ka structured mechanism hai.",
            WhyWeNeedIt = "Unhandled exception poora request crash kar deti hai. `try-catch-finally` safe error messages, logging aur resource cleanup ensure karta hai.",
            HinglishExplanation = "**Order Rule:** Specific `catch (FormatException)` pehle, general `catch (Exception)` sabse end mein! Aur `finally` **hamesha** chalta hai — error aaye ya na aaye!",
            EnglishTechnicalDefinition = "try guards risky code, catch handles specific exception types in most-specific-first order, and finally always executes for cleanup.",
            SyntaxCode = "try { ... } catch (FormatException ex) { ... } finally { ... }",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        try
        {
            int x = int.Parse("nope");
            Console.WriteLine(x);
        }
        catch (FormatException)
        {
            Console.WriteLine("Handled format error");
        }
        finally
        {
            Console.WriteLine("Cleanup complete");
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[] { Line("catch (FormatException)", "Exact error match hua."), Line("finally", "Success aur error dono cases mein run hota hai.") }),
            ExpectedOutput = "Handled format error\nCleanup complete",
            HowItWorksInternally = "CLR matches catch clauses top-to-bottom and executes `finally` unconditionally before leaving the block.",
            AspNetCoreUsage = "External HTTP/DB calls mein transient errors catch + log + rethrow (`throw;`) standard practice hai.",
            AspNetCoreCodeExample = "catch (Exception ex) { _logger.LogError(ex, \"Failed\"); throw; }",
            CommonMistakesJson = Json(new[] { Mistake("`throw ex;` likhkar original stack trace kho dena", "catch (Exception ex) { throw ex; }", "catch (Exception ex) { Log(ex); throw; }", "Bare `throw;` original stack trace preserve karta hai.") }),
            BestPracticesJson = Json(new[] { "Specific exceptions pehle catch karein aur hamesha `throw;` use karein rethrow ke liye." }),
            QuickNotesJson = Json(new[] { "`finally` runs whether an exception occurred or not.", "Use `throw;` (not `throw ex;`) to keep stack trace intact." }),
            Summary = "`try-catch-finally` clean error recovery, guaranteed cleanup aur stack-trace-safe logging deta hai.",
            StarterPlaygroundCode = "using System;\nclass Program { static void Main() { try { Console.WriteLine(\"Run\"); } finally { Console.WriteLine(\"End\"); } } }",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Multiple Catch Blocks", "Ordering", "Specific `FormatException` before general `Exception`.", """
using System;
class Program
{
    static void Main()
    {
        try { int.Parse("999999999999999"); }
        catch (FormatException) { Console.WriteLine("Format"); }
        catch (OverflowException) { Console.WriteLine("Overflow"); }
    }
}
""", "Overflow", 1, true),
                Example("Finally Runs on Success Too", "Lifecycle", "No error, still finally executes.", """
using System;
class Program
{
    static void Main()
    {
        try { Console.WriteLine("Work"); }
        catch { Console.WriteLine("Err"); }
        finally { Console.WriteLine("Finally"); }
    }
}
""", "Work\nFinally", 2),
                Example("Exception Filter (when)", "Modern C#", "Conditional catch using `when`.", """
using System;
class Program
{
    static void Main()
    {
        try { throw new InvalidOperationException("TIMEOUT"); }
        catch (InvalidOperationException ex) when (ex.Message == "TIMEOUT")
        {
            Console.WriteLine("Retryable timeout");
        }
    }
}
""", "Retryable timeout", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Add Finally Cleanup Output", "`try` mein `OK` print karein aur `finally` mein `Done` print karein.", """
using System;
class Program
{
    static void Main()
    {
        // try + finally likhein
    }
}
""", """
using System;
class Program
{
    static void Main()
    {
        try { Console.WriteLine("OK"); }
        finally { Console.WriteLine("Done"); }
    }
}
""", "OK\nDone", "`finally { Console.WriteLine(\"Done\"); }` add karein.", 1, 10, DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Exception rethrow karte waqt stack trace preserve karne ka sahi tareeqa?", "`throw;` stack trace intact rakhta hai.", 4, ("`throw new Exception();`", false), ("`throw ex;`", false), ("`return null;`", false), ("Bare `throw;`", true)),
                Question("`finally` block kab execute hota hai?", "Error aaye ya na aaye — `finally` hamesha chalta hai.", 1, ("Hamesha (error ho ya na ho)", true), ("Sirf error hone par", false), ("Sirf success par", false), ("Sirf debug mode mein", false)),
                Question("Multiple `catch` blocks ka sahi order kya hai?", "Most specific pehle, most general (`Exception`) sabse last.", 2, ("`Exception` pehle", false), ("Specific pehle, `Exception` last", true), ("Alphabetical order", false), ("Order matter nahi karta", false))
            }
        },
        new Lesson
        {
            ModuleId = moduleId, OrderIndex = 3,
            Title = "Custom Exceptions", Slug = "csharp-custom-exceptions",
            DifficultyLevel = DifficultyLevel.Intermediate, EstimatedMinutes = 15,
            ShortSummary = "Domain-specific errors (`InsufficientBalanceException`) bana kar expressive error handling.",
            LearningObjectivesJson = Json(new[] { "`Exception` inherit karke custom exception class banana.", "Name convention `*Exception` suffix follow karna.", "Domain rule violation ko cleanly catch karna." }),
            WhatIsConcept = "**Custom exception** aapki apni class hoti hai jo `System.Exception` se inherit karti hai — jaise `InsufficientBalanceException` ya `LessonNotFoundException`.",
            WhyWeNeedIt = "Generic `Exception(\"error\")` se callers accurately distinguish nahi kar paate ki HTTP `404` bhejna hai ya `409` ya `400`!",
            HinglishExplanation = "`throw new InsufficientBalanceException(\"Balance kam hai\");` — padhne wala aur global middleware dono instantly samajh jaate hain ki exact business rule break hua hai!",
            EnglishTechnicalDefinition = "A custom exception subclasses System.Exception to represent domain-specific error states cleanly for targeted catching and HTTP status mapping.",
            SyntaxCode = "public class InsufficientBalanceException : Exception\n{\n    public InsufficientBalanceException(string message) : base(message) { }\n}",
            BasicExampleCode = """
using System;

class InsufficientBalanceException : Exception
{
    public decimal Shortfall { get; }
    public InsufficientBalanceException(string msg, decimal shortfall) : base(msg) => Shortfall = shortfall;
}

class Program
{
    static void Withdraw(decimal balance, decimal amount)
    {
        if (amount > balance)
            throw new InsufficientBalanceException("Low balance", amount - balance);
    }

    static void Main()
    {
        try { Withdraw(200m, 500m); }
        catch (InsufficientBalanceException ex) { Console.WriteLine($"{ex.Message}: short by {ex.Shortfall}"); }
    }
}
""",
            LineByLineExplanationJson = Json(new[] { Line(": base(msg)", "Standard `Message` property parent constructor se set hoti hai."), Line("Shortfall", "Extra structured domain context!") }),
            ExpectedOutput = "Low balance: short by 300",
            HowItWorksInternally = "Works identically to CLR exceptions while carrying custom domain properties and distinct runtime type.",
            AspNetCoreUsage = "Global middleware `NotFoundException` ko `404`, `ValidationException` ko `400` mein map karta hai.",
            AspNetCoreCodeExample = "NotFoundException => StatusCodes.Status404NotFound,",
            CommonMistakesJson = Json(new[] { Mistake("Custom exception class name `Exception` se end na karna", "class LowBalance : Exception", "class LowBalanceException : Exception", ".NET convention hamesha `Exception` suffix mangti hai.") }),
            BestPracticesJson = Json(new[] { "Tabhi custom exception banayein jab caller uske basis par alag recovery karega." }),
            QuickNotesJson = Json(new[] { "Always end custom exception names with `Exception`.", "Pass message to `: base(message)`." }),
            Summary = "Custom exceptions domain rules ko clear, strongly-typed error contracts mein badal dete hain.",
            StarterPlaygroundCode = "using System;\nclass AppErrorException : Exception { public AppErrorException(string m) : base(m) {} }\nclass Program { static void Main() { try { throw new AppErrorException(\"Boom\"); } catch (AppErrorException e) { Console.WriteLine(e.Message); } } }",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("InvalidAgeException", "Validation", "Custom range guard.", """
using System;
class InvalidAgeException : Exception { public InvalidAgeException(string m) : base(m) {} }
class Program
{
    static void Check(int a) { if (a < 0) throw new InvalidAgeException("Bad age"); }
    static void Main()
    {
        try { Check(-5); }
        catch (InvalidAgeException ex) { Console.WriteLine(ex.Message); }
    }
}
""", "Bad age", 1, true),
                Example("NotFoundException Pattern", "Web API", "Entity lookup error carrying ID.", """
using System;
class ItemNotFoundException : Exception
{
    public int ItemId { get; }
    public ItemNotFoundException(int id) : base($"Item {id} missing") => ItemId = id;
}
class Program
{
    static void Main()
    {
        try { throw new ItemNotFoundException(42); }
        catch (ItemNotFoundException e) { Console.WriteLine($"{e.Message} (Id={e.ItemId})"); }
    }
}
""", "Item 42 missing (Id=42)", 2),
                Example("Standard Exception Suffix", "Convention", "Inheriting Exception cleanly.", """
using System;
class QuotaExceededException : Exception { public QuotaExceededException() : base("Limit reached") {} }
class Program
{
    static void Main()
    {
        try { throw new QuotaExceededException(); }
        catch (QuotaExceededException e) { Console.WriteLine(e.Message); }
    }
}
""", "Limit reached", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Create NegativeAmountException", "`NegativeAmountException : Exception` banakar `-10` par throw aur catch karke `Negative not allowed` print karein.", """
using System;
class NegativeAmountException : Exception
{
    public NegativeAmountException(string msg) : base(msg) { }
}
class Program
{
    static void Main()
    {
        // throw & catch karein
    }
}
""", """
using System;
class NegativeAmountException : Exception
{
    public NegativeAmountException(string msg) : base(msg) { }
}
class Program
{
    static void Main()
    {
        try { throw new NegativeAmountException("Negative not allowed"); }
        catch (NegativeAmountException ex) { Console.WriteLine(ex.Message); }
    }
}
""", "Negative not allowed", "`try { throw new NegativeAmountException(...); } catch (NegativeAmountException ex)` likhein.", 1, 15, DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Custom exception class kisse inherit karni chahiye?", "`System.Exception` se inherit karte hain.", 3, ("`object`", false), ("`string`", false), ("`System.Exception`", true), ("`Attribute`", false)),
                Question("Custom exception class naming convention kya hai?", "Class name `Exception` suffix par end hona chahiye.", 4, ("`*Error`", false), ("`*Fail`", false), ("`*Bug`", false), ("`*Exception`", true)),
                Question("Parent `Message` property set karne ke liye constructor mein kya likhte hain?", "`: base(message)` parent constructor ko forward karta hai.", 1, ("`: base(message)`", true), ("`: this(message)`", false), ("`return message;`", false), ("`static message`", false))
            }
        },
        new Lesson
        {
            ModuleId = moduleId, OrderIndex = 4,
            Title = "C# Debugging", Slug = "csharp-debugging",
            DifficultyLevel = DifficultyLevel.Beginner, EstimatedMinutes = 15,
            ShortSummary = "Breakpoints, F10/F11 stepping, Watch window, Call Stack aur structured trace logging.",
            LearningObjectivesJson = Json(new[] { "Logical bugs ko breakpoints/stepping se isolate karna.", "F10 (Step Over) vs F11 (Step Into) vs F5 (Continue).", "Structured console/guard trace points se quick verification." }),
            WhatIsConcept = "**Debugging** systematic process hai jismein aap breakpoints, step-by-step execution aur variable inspection se bugs ka root cause dhoondhte hain.",
            WhyWeNeedIt = "Guesswork se bug fix karna hours waste karta hai. Ek targeted breakpoint + Watch check 30 seconds mein exact wrong variable dikha deta hai!",
            HinglishExplanation = "**Visual Studio Core Shortcuts:**\n- **F9** → Breakpoint lagao/hatao\n- **F10** → Step Over (next line)\n- **F11** → Step Into (method ke andar jao)\n- **Shift+F11** → Step Out\n- **F5** → Continue",
            EnglishTechnicalDefinition = "Debugging inspects runtime program state using breakpoints, stepping controls, watch expressions, call stacks, and diagnostic guards.",
            SyntaxCode = "Console.WriteLine($\"[TRACE] i={i}, sum={sum}\");",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int sum = 0;
        for (int i = 1; i <= 3; i++)
        {
            sum += i;
            Console.WriteLine($"Trace: i={i}, sum={sum}");
        }
        Console.WriteLine($"Final={sum}");
    }
}
""",
            LineByLineExplanationJson = Json(new[] { Line("Trace: i=..., sum=...", "Har iteration par exact state visibility deta hai.") }),
            ExpectedOutput = "Trace: i=1, sum=1\nTrace: i=2, sum=3\nTrace: i=3, sum=6\nFinal=6",
            HowItWorksInternally = "Debuggers attach via CLR debugging APIs using `.pdb` symbol files to map IL instructions back to source lines.",
            AspNetCoreUsage = "Production mein `ILogger` structured logs (`LogDebug`, `LogError`) aur correlation IDs debugging backbone hain.",
            AspNetCoreCodeExample = "_logger.LogDebug(\"Order {OrderId} total={Total}\", id, total);",
            CommonMistakesJson = Json(new[] { Mistake("Production code mein temporary `Console.WriteLine` chhod dena", "Console.WriteLine(password);", "_logger.LogDebug(\"User signed in {UserId}\", id);", "Never log secrets or leave ad-hoc debug prints in production.") }),
            BestPracticesJson = Json(new[] { "Bug reproduce karo → isolate karo → root cause fix karo → regression test add karo." }),
            QuickNotesJson = Json(new[] { "F9 toggle breakpoint, F10 step over, F11 step into.", "Never log passwords, tokens, or API keys." }),
            Summary = "Breakpoints, stepping, aur clean trace logging se debugging guessing game nahi, scientific process ban jaata hai.",
            StarterPlaygroundCode = "using System;\nclass Program { static void Main() { int x = 2 + 3; Console.WriteLine($\"x={x}\"); } }",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Trace Off-By-One Bug", "Loop Debug", "Step values print karke exact count verify karna.", """
using System;
class Program
{
    static void Main()
    {
        int count = 0;
        for (int i = 0; i < 4; i++) count++;
        Console.WriteLine($"Count={count}");
    }
}
""", "Count=4", 1, true),
                Example("Guard Assert Check", "Verification", "Expected invariant check.", """
using System;
class Program
{
    static void Main()
    {
        int total = 100;
        Console.WriteLine(total == 100 ? "Invariant OK" : "Bug!");
    }
}
""", "Invariant OK", 2),
                Example("Safe Non-Secret Diagnostic Log", "Security", "Masked ID logging.", """
using System;
class Program
{
    static void Main()
    {
        int userId = 42;
        Console.WriteLine($"[DEBUG] Processing userId={userId}");
    }
}
""", "[DEBUG] Processing userId=42", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Fix Off-By-One Loop Sum", "1 se 5 tak numbers ka sum `15` print karein (`i <= 5` fix).", """
using System;
class Program
{
    static void Main()
    {
        int sum = 0;
        for (int i = 1; i < 5; i++) // fix bug: should include 5
        {
            sum += i;
        }
        Console.WriteLine(sum);
    }
}
""", """
using System;
class Program
{
    static void Main()
    {
        int sum = 0;
        for (int i = 1; i <= 5; i++)
        {
            sum += i;
        }
        Console.WriteLine(sum);
    }
}
""", "15", "`i < 5` ko `i <= 5` banayein.", 1, 10, DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Visual Studio mein current line ke method ke ANDAR jaane ke liye shortcut?", "`F11` Step Into method body mein enter karta hai.", 2, ("`F10` (Step Over)", false), ("`F11` (Step Into)", true), ("`Ctrl+S`", false), ("`F12`", false)),
                Question("`.pdb` files debugging mein kya kaam karti hain?", "Symbol mapping se IL instructions ko source line numbers se jodti hain.", 3, ("Database tables store karti hain", false), ("CSS compile karti hain", false), ("IL ko exact source lines se map karti hain", true), ("Secrets encrypt karti hain", false)),
                Question("Diagnostic logs mein kabhi kya print NAHI karna chahiye?", "Passwords, tokens aur API keys kabhi log nahi karne chahiye.", 4, ("Order count", false), ("Elapsed ms", false), ("Status code", false), ("Passwords, tokens aur API keys", true))
            }
        }
    };

    public static List<Lesson> GetSingleLesson(int moduleId, string key) => key switch
    {
        "linq" => new() { BuildSingle(moduleId, "C# LINQ", "csharp-linq-introduction", "Collections par declarative query power: `Where`, `Select`, `OrderBy`, `Sum`, `FirstOrDefault`.", "LINQ (Language Integrated Query) C# ke andar SQL-jaisi readable queries arrays, Lists aur EF Core DB tables par likhne deta hai.", "Manual `for` loops + temp lists ki jagah 1 clean chain: `nums.Where(...).OrderBy(...).Select(...)`!", "using System.Linq;\nvar result = items.Where(x => x > 5).OrderBy(x => x);", """
using System;
using System.Linq;
class Program
{
    static void Main()
    {
        int[] scores = { 45, 92, 68, 30, 81 };
        var passed = scores.Where(s => s >= 50).OrderByDescending(s => s);
        Console.WriteLine(string.Join(", ", passed));
    }
}
""", "92, 81, 68", "using System;\nusing System.Linq;\nclass Program { static void Main() { var s = new[]{10,30,20}.Where(x => x >= 20).Sum(); Console.WriteLine(s); } }", "50", "using System;\nusing System.Linq;\nclass Program { static void Main() { Console.WriteLine(new[]{\"a\",\"bb\",\"ccc\"}.Count(x => x.Length >= 2)); } }", "2", "Sum Even Numbers With LINQ", "int[] nums = { 1, 2, 3, 4, 6 }; — LINQ `Where` + `Sum` se `12` print karein.", """
using System;
using System.Linq;
class Program { static void Main() { int[] nums = { 1, 2, 3, 4, 6 }; /* print even sum */ } }
""", """
using System;
using System.Linq;
class Program { static void Main() { int[] nums = { 1, 2, 3, 4, 6 }; Console.WriteLine(nums.Where(n => n % 2 == 0).Sum()); } }
""", "12", "LINQ mein filter ke liye kaunsa operator?", "`Where`", "Projection (transform) ke liye?", "`Select`", "Safe single element ya default?", "`FirstOrDefault`") },
        "async" => new() { BuildSingle(moduleId, "Async / Await", "csharp-async-await", "`async`, `await`, `Task` aur `Task<T>` se non-blocking I/O aur scalable ASP.NET Core APIs.", "`async`/`await` I/O wait (DB query, HTTP call) ke dauran thread block nahi hone dete, jisse server thousands of concurrent requests handle kar sakta hai.", "Waiter concept: order kitchen ko dekar table pe wait karne ke bajay doosre tables serve karo (`await`)!", "static async Task<int> GetCountAsync() { await Task.Delay(10); return 5; }", """
using System;
using System.Threading.Tasks;
class Program
{
    static async Task<string> FetchDataAsync()
    {
        await Task.Delay(10);
        return "Loaded async";
    }
    static async Task Main() => Console.WriteLine(await FetchDataAsync());
}
""", "Loaded async", "using System;\nusing System.Threading.Tasks;\nclass Program { static async Task Main() { int x = await Task.FromResult(42); Console.WriteLine(x); } }", "42", "using System;\nusing System.Threading.Tasks;\nclass Program { static async Task Main() { var t1 = Task.FromResult(10); var t2 = Task.FromResult(20); var r = await Task.WhenAll(t1, t2); Console.WriteLine(r[0] + r[1]); } }", "30", "Return Value From Async Method", "`static async Task<int> AddAsync(int a, int b)` likh kar `await AddAsync(4, 6)` print karein (`10`).", """
using System;
using System.Threading.Tasks;
class Program { static async Task<int> AddAsync(int a, int b) { /* return */ return await Task.FromResult(0); } static async Task Main() => Console.WriteLine(await AddAsync(4, 6)); }
""", """
using System;
using System.Threading.Tasks;
class Program { static async Task<int> AddAsync(int a, int b) => await Task.FromResult(a + b); static async Task Main() => Console.WriteLine(await AddAsync(4, 6)); }
""", "10", "Value return karne wale async method ka return type?", "`Task<T>`", "Sync `.Result` / `.Wait()` kyun avoid karein?", "Deadlock aur thread starvation risk", "Parallel multiple tasks wait karne ka helper?", "`Task.WhenAll`") },
        "files" => new() { BuildSingle(moduleId, "C# Files", "csharp-files-introduction", "`System.IO`: `Path.Combine`, `File.WriteAllText`, `File.ReadAllText`, aur safe cleanup.", "`System.IO.File` aur `Path` classes files read, write, check aur delete karne ka clean cross-platform API deti hain.", "Hardcoded `\"C:\\\\a\\\\b\"` ki jagah hamesha `Path.Combine(...)` use karein aur sandbox/temp paths safely handle karein.", "string path = Path.Combine(Path.GetTempPath(), \"note.txt\");", """
using System;
using System.IO;
class Program
{
    static void Main()
    {
        string path = Path.Combine(Path.GetTempPath(), "csa-demo-" + Guid.NewGuid().ToString("N") + ".txt");
        try
        {
            File.WriteAllText(path, "Hello Files");
            Console.WriteLine(File.ReadAllText(path));
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }
}
""", "Hello Files", "using System;\nusing System.IO;\nclass Program { static void Main() => Console.WriteLine(Path.GetExtension(\"report.pdf\")); }", ".pdf", "using System;\nusing System.IO;\nclass Program { static void Main() => Console.WriteLine(Path.GetFileNameWithoutExtension(\"notes.txt\")); }", "notes", "Extract File Extension", "`Path.GetExtension(\"invoice.csv\")` print karein (`.csv`).", """
using System;
using System.IO;
class Program { static void Main() { /* print extension */ } }
""", """
using System;
using System.IO;
class Program { static void Main() => Console.WriteLine(Path.GetExtension("invoice.csv")); }
""", ".csv", "Cross-platform path join method?", "`Path.Combine`", "Chhoti text file ek line mein padhne ka method?", "`File.ReadAllText`", "File existence check method?", "`File.Exists`") },
        "ef" => new() { BuildSingle(moduleId, "Entity Framework Core", "csharp-entity-framework-core", "`DbContext`, `DbSet<T>`, LINQ-to-SQL queries, migrations aur flat-query performance.", "EF Core .NET ka modern ORM hai jo C# classes (`Lesson`, `CourseModule`) ko SQL Server tables se map karta hai.", "Avoid multi-collection `Include` over large `NVARCHAR(MAX)` columns — flat queries 50× faster chalti hain!", "db.Lessons.Where(l => l.IsPublished).Select(l => new { l.Id, l.Title }).ToListAsync();", """
using System;
using System.Collections.Generic;
using System.Linq;
class LessonRow { public int Id; public bool Published; public string Title = ""; }
class Program
{
    static void Main()
    {
        var dbSet = new List<LessonRow> { new() { Id = 1, Published = true, Title = "EF Intro" }, new() { Id = 2, Published = false, Title = "Draft" } };
        var titles = dbSet.Where(l => l.Published).Select(l => l.Title);
        Console.WriteLine(string.Join(", ", titles));
    }
}
""", "EF Intro", "using System;\nusing System.Linq;\nclass Program { static void Main() => Console.WriteLine(\"DbContext -> DbSet -> LINQ -> SQL\"); }", "DbContext -> DbSet -> LINQ -> SQL", "using System;\nclass Program { static void Main() => Console.WriteLine(\"Use AsNoTracking() for read-only queries\"); }", "Use AsNoTracking() for read-only queries", "Project Published Titles", "Published items filter karke count print karein (`1`).", """
using System;
using System.Linq;
class Program { static void Main() { bool[] pub = { true, false }; /* print published count */ } }
""", """
using System;
using System.Linq;
class Program { static void Main() { bool[] pub = { true, false }; Console.WriteLine(pub.Count(x => x)); } }
""", "1", "Read-only queries ko faster banane ka EF Core method?", "`AsNoTracking()`", "Database session represent karne wali EF Core class?", "`DbContext`", "Schema changes track/apply karne ka EF feature?", "Migrations") },
        "aspnet" => new() { BuildSingle(moduleId, "ASP.NET Core Web API", "csharp-aspnet-core-web-api", "Controllers, Routing, DI, DTOs, Middleware aur standard HTTP responses (`200`, `400`, `404`).", "ASP.NET Core high-performance cross-platform framework hai REST APIs banane ke liye jo Angular frontend se JSON exchange karti hain.", "Controller thin rakho, business logic Services mein, DB EF Core mein, aur response consistent `ApiResponse<T>` mein!", "[ApiController]\n[Route(\"api/[controller]\")]\npublic class LessonsController : ControllerBase { }", """
using System;
class ApiResult { public int Status; public string Message = ""; }
class Program
{
    static ApiResult GetLesson(int id) => id > 0 ? new() { Status = 200, Message = "OK" } : new() { Status = 404, Message = "Not Found" };
    static void Main()
    {
        var r = GetLesson(1);
        Console.WriteLine($"{r.Status} {r.Message}");
    }
}
""", "200 OK", "using System;\nclass Program { static void Main() => Console.WriteLine(\"GET /api/modules -> 200\"); }", "GET /api/modules -> 200", "using System;\nclass Program { static void Main() => Console.WriteLine(\"POST /api/exercises/{id}/submit -> 200\"); }", "POST /api/exercises/{id}/submit -> 200", "Return HTTP Status Simulation", "`id == 0` par `404`, warna `200` print karein (`404`).", """
using System;
class Program { static int Status(int id) => 0; static void Main() => Console.WriteLine(Status(0)); }
""", """
using System;
class Program { static int Status(int id) => id <= 0 ? 404 : 200; static void Main() => Console.WriteLine(Status(0)); }
""", "404", "Resource missing hone par standard HTTP status?", "`404 Not Found`", "Invalid request body par status?", "`400 Bad Request`", "Cross-cutting logging/error handling kahan rakhte hain?", "Middleware") },
        "projects" => new() { BuildSingle(moduleId, "Professional API Projects", "csharp-professional-api-projects", "Layered clean architecture: API → Services → Data → Models → Isolated Runner (real C# Learning Academy blueprint!).", "Production .NET apps separation of concerns follow karti hain taaki har layer independently readable, testable aur deployable ho.", "Isi C# Learning Academy project ka blueprint: `API` (HTTP) + `Services` (rules) + `Data` (EF Core) + `Models` (entities/DTOs) + `Runner` (sandbox)!", "Angular -> ASP.NET Core API -> Services -> EF Core -> SQL Server", """
using System;
class Program
{
    static void Main()
    {
        string[] layers = { "Models", "Data", "Services", "API", "Runner" };
        Console.WriteLine(string.Join(" -> ", layers));
    }
}
""", "Models -> Data -> Services -> API -> Runner", "using System;\nclass Program { static void Main() => Console.WriteLine(\"Auth: RBAC + JWT + Validation\"); }", "Auth: RBAC + JWT + Validation", "using System;\nclass Program { static void Main() => Console.WriteLine(\"Employee + Inventory + E-Commerce APIs\"); }", "Employee + Inventory + E-Commerce APIs", "Format Architecture Layers", "`string[] p = { \"UI\", \"API\", \"DB\" };` ko `UI | API | DB` print karein.", """
using System;
class Program { static void Main() { string[] p = { "UI", "API", "DB" }; /* join with " | " */ } }
""", """
using System;
class Program { static void Main() { string[] p = { "UI", "API", "DB" }; Console.WriteLine(string.Join(" | ", p)); } }
""", "UI | API | DB", "Business logic kis layer mein hona chahiye?", "Services layer", "Database entities & DbContext kis layer mein?", "Data layer", "HTTP controllers thin kyun rakhte hain?", "Maintainability & testability") },
        _ => new()
    };

    private static Lesson BuildSingle(
        int moduleId, string title, string slug, string summary, string what, string hinglish, string syntax,
        string basicCode, string basicOut, string ex2Code, string ex2Out, string ex3Code, string ex3Out,
        string taskTitle, string taskDesc, string starter, string solution, string taskOut,
        string q1, string a1, string q2, string a2, string q3, string a3) => new()
    {
        ModuleId = moduleId, OrderIndex = 1, Title = title, Slug = slug,
        DifficultyLevel = DifficultyLevel.Intermediate, EstimatedMinutes = 20,
        ShortSummary = summary,
        LearningObjectivesJson = Json(new[] { $"{title} ka core concept aur syntax samajhna.", "Real C# runnable examples execute karna.", "Practical exercise aur quiz complete karna." }),
        WhatIsConcept = what,
        WhyWeNeedIt = $"{title} production .NET applications ko clean, scalable aur maintainable banata hai.",
        HinglishExplanation = hinglish,
        EnglishTechnicalDefinition = $"{title} is a core modern .NET capability covered in this concise practical overview.",
        SyntaxCode = syntax,
        BasicExampleCode = basicCode,
        LineByLineExplanationJson = Json(new[] { Line(title, "Minimal complete runnable program demonstrating core usage.") }),
        ExpectedOutput = basicOut,
        HowItWorksInternally = "Executed on the .NET 8 runtime inside the isolated C# Academy Runner.",
        AspNetCoreUsage = $"{title} real-world ASP.NET Core Web APIs mein daily use hota hai.",
        AspNetCoreCodeExample = syntax,
        CommonMistakesJson = Json(new[] { Mistake("Concepts bina practice kiye skip karna", "// read only", "// edit & run in Playground", "Hamesha code edit aur execute karke verify karein.") }),
        BestPracticesJson = Json(new[] { "Clean, small, testable blocks mein code likhein." }),
        QuickNotesJson = Json(new[] { $"{title} is an essential production .NET skill." }),
        Summary = $"{title} ka practical foundation complete ho gaya — Playground mein experiment karte rahein!",
        StarterPlaygroundCode = basicCode,
        IsPublished = true,
        Examples = new List<LessonExample>
        {
            Example($"{title} — Core Demo", "Real World", "Primary runnable demonstration.", basicCode, basicOut, 1, true),
            Example($"{title} — Quick Pattern", "Pattern", "Focused pattern example.", ex2Code, ex2Out, 2),
            Example($"{title} — Practical Tip", "Tip", "Useful production takeaway.", ex3Code, ex3Out, 3)
        },
        Exercises = new List<PracticeExercise>
        {
            Exercise(taskTitle, taskDesc, starter, solution, taskOut, "Expected output exact match karein.", 1, 15, DifficultyLevel.Intermediate)
        },
        QuizQuestions = new List<QuizQuestion>
        {
            Question(q1, $"{a1} sahi answer hai.", 1, (a1, true), ("Unknown", false), ("Deprecated", false), ("None", false)),
            Question(q2, $"{a2} sahi answer hai.", 2, ("None", false), (a2, true), ("Random", false), ("Ignored", false)),
            Question(q3, $"{a3} sahi answer hai.", 3, ("Skip", false), ("Global", false), (a3, true), ("Delete", false))
        }
    };
}
