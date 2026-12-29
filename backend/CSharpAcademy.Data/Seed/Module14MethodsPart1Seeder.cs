using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

/// <summary>
/// Module 14: C# Methods — Part 1 (Lessons 1–5).
/// Part 1 answer distribution: Pos1=4, Pos2=4, Pos3=4, Pos4=3 (total 15).
/// </summary>
public static class Module14MethodsPart1Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // 1. Introduction to Methods in C#
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 1,
            Title = "Introduction to Methods in C#",
            Slug = "csharp-methods-introduction",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Code ko clean, reusable aur testable building blocks mein todna — C# methods ka core idea.",
            LearningObjectivesJson = Json(new[]
            {
                "Samajhna ki method kya hota hai aur duplicate code kaise khatam karta hai.",
                "Single-responsibility aur readability benefits pehchaanna.",
                "Ek simple reusable method declare aur multiple times call karna."
            }),
            WhatIsConcept = "**Method** code ka ek named, reusable block hai jo koi **specific task** perform karta hai aur jab zaroorat ho tab call kiya ja sakta hai.",
            WhyWeNeedIt = "Agar GST calculation ya greeting formatting 10 jagah copy-paste ho, to formula badalne par 10 jagah edit karna padega! Method likhne se **ek hi jagah change** karna hota hai (DRY — Don't Repeat Yourself).",
            HinglishExplanation = "**Real-Life Analogy:**\nMethod bilkul **coffee machine ke button** jaisa hai:\n- Button dabao (`MakeCoffee()`), andar ka complex process automatically chalta hai.\n- Har baar poori recipe dobara nahi likhni padti!",
            EnglishTechnicalDefinition = "A method is a named block of executable statements encapsulating a single logical task for reuse, modularity, and easier maintenance.",
            SyntaxCode = """
static void ShowBanner()
{
    Console.WriteLine("Welcome to C# Academy");
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void ShowGreeting()
    {
        Console.WriteLine("Hello Learner!");
    }

    static void Main()
    {
        ShowGreeting();
        ShowGreeting();
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("static void ShowGreeting()", "Ek reusable method jo koi value return nahi karta (`void`)."),
                Line("ShowGreeting();", "Main ke andar se method ko do baar call kiya — logic sirf ek baar likha!")
            }),
            ExpectedOutput = "Hello Learner!\nHello Learner!",
            HowItWorksInternally = "Har method call CLR call stack par ek stack frame push karta hai aur khatam hone par caller line par wapas return karta hai.",
            AspNetCoreUsage = "Controllers ko clean rakhne ke liye business logic reusable service methods mein rakha jaata hai.",
            AspNetCoreCodeExample = """
decimal tax = CalculateGst(order.Subtotal);
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Ek hi method mein 5 alag kaam bhar dena", "static void DoEverything() { /* validate + save + email */ }", "ValidateOrder(); SaveOrder(); SendEmail();", "Har method ko ek focused responsibility dein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Action verbs ke saath PascalCase names rakhein: `CalculateTax`, `PrintInvoice`."
            }),
            QuickNotesJson = Json(new[]
            {
                "Methods eliminate copy-paste code (DRY principle).",
                "Use clear PascalCase verb-noun names."
            }),
            Summary = "Methods code ko modular, reusable aur maintain karne mein aasaan banate hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void PrintLine() => Console.WriteLine("---");

    static void Main()
    {
        PrintLine();
        Console.WriteLine("Ready");
        PrintLine();
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Reusable Invoice Header", "Billing", "Header separator bar baar-baar print karna bina code repeat kiye.", """
using System;

class Program
{
    static void PrintDivider()
    {
        Console.WriteLine("====================");
    }

    static void Main()
    {
        PrintDivider();
        Console.WriteLine("INVOICE #101");
        PrintDivider();
    }
}
""", "====================\nINVOICE #101\n====================", 1, true),
                Example("Method Calling Another Method", "Modularity", "Higher-level workflow method ko chhote helper methods se banana.", """
using System;

class Program
{
    static void StepOne() => Console.WriteLine("1. Validate");
    static void StepTwo() => Console.WriteLine("2. Save");

    static void ProcessOrder()
    {
        StepOne();
        StepTwo();
    }

    static void Main() => ProcessOrder();
}
""", "1. Validate\n2. Save", 2),
                Example("Reusable Status Print", "Logging", "Consistent log prefix ek helper method mein centralize karna.", """
using System;

class Program
{
    static void LogReady() => Console.WriteLine("[OK] Service online");

    static void Main()
    {
        LogReady();
        LogReady();
    }
}
""", "[OK] Service online\n[OK] Service online", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Create and Call SayHello Method",
                    "`static void SayHello()` method banayein jo `Welcome!` print kare, aur `Main()` se use 2 baar call karein.",
                    """
using System;

class Program
{
    // SayHello method yahan banayein

    static void Main()
    {
        // 2 baar call karein
    }
}
""",
                    """
using System;

class Program
{
    static void SayHello()
    {
        Console.WriteLine("Welcome!");
    }

    static void Main()
    {
        SayHello();
        SayHello();
    }
}
""",
                    "Welcome!\nWelcome!",
                    "`static void SayHello()` declare karke `Main()` mein `SayHello();` do baar likhein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Methods use karne ka sabse bada fayda kya hai?",
                    "Methods DRY principle follow karke reusable aur readable code banate hain.",
                    1,
                    ("Code reusability aur easy maintenance", true),
                    ("Code ko lamba banana", false),
                    ("Compiler speed slow karna", false),
                    ("Variables delete karna", false)),
                Question("C# mein method naming convention kya hoti hai?",
                    "Methods hamesha PascalCase aur verb-based naam se likhe jaate hain.",
                    2,
                    ("camelCase (`calculateTax`)", false),
                    ("PascalCase (`CalculateTax`)", true),
                    ("ALL_CAPS (`CALCULATE_TAX`)", false),
                    ("snake_case (`calculate_tax`)", false)),
                Question("Method define karne ke baad kya woh apne aap run hota hai?",
                    "Sirf `Main()` entry point automatically run hota hai; baaki methods ko call karna padta hai.",
                    3,
                    ("Haan, file ke top par hone par", false),
                    ("Haan, compile time par", false),
                    ("Nahi, usse explicitly call karna padta hai", true),
                    ("Sirf debug mode mein", false))
            }
        },

        // ============================================================
        // 2. Creating and Calling Methods
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 2,
            Title = "Creating and Calling Methods",
            Slug = "csharp-creating-calling-methods",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Method anatomy: access modifier, `static`, return type, name, parentheses, body, aur `Main()` relationship.",
            LearningObjectivesJson = Json(new[]
            {
                "Method signature ke har part ko read aur write karna.",
                "`Main()` se class ke `static` helper methods call karna.",
                "Expression-bodied method shorthand (`=>`) samajhna."
            }),
            WhatIsConcept = "Har C# method do hisson mein banta hai: **header/signature** (`static void Name()`) aur **body** (`{ ... }` ya single-line `=>`). Program execution hamesha **`Main()`** se shuru hoti hai.",
            WhyWeNeedIt = "Method declare karna aur call karna alag cheezein hain — syntax clear hone se `CS0120` (static context) aur missing parentheses jaise common bugs khatam ho jaate hain.",
            HinglishExplanation = "**Method Anatomy:**\n`static void Greet()`\n- `static` → bina object banaye `Main()` se directly call ho sake\n- `void` → kuch return nahi karta\n- `Greet` → method name\n- `()` → parameter list (empty ho to bhi mandatory!)",
            EnglishTechnicalDefinition = "A method declaration specifies modifiers, return type, identifier, and parameter list, followed by a statement block or expression body. Execution begins in Main and branches to invoked methods.",
            SyntaxCode = """
static void MethodName()
{
    // Method body
}
// Calling:
MethodName();
""",
            BasicExampleCode = """
using System;

class Program
{
    static void PrintStart()
    {
        Console.WriteLine("Program started");
    }

    static void PrintEnd() => Console.WriteLine("Program finished");

    static void Main()
    {
        PrintStart();
        Console.WriteLine("Doing work...");
        PrintEnd();
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("PrintStart();", "Call karte waqt `()` zaroori hain."),
                Line("static void PrintEnd() => ...", "One-line method ke liye clean expression-bodied syntax.")
            }),
            ExpectedOutput = "Program started\nDoing work...\nProgram finished",
            HowItWorksInternally = "Method call par current return address stack par save hota hai; closing brace par control wapas `Main()` ki next line par laut aata hai.",
            AspNetCoreUsage = "Minimal APIs aur helper classes single-line expression-bodied methods heavily use karti hain.",
            AspNetCoreCodeExample = """
static string FormatCode(int id) => $"EMP-{id:D4}";
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Method call karte waqt parentheses `()` bhoolna", "PrintStart; // CS0201!", "PrintStart();", "C# mein method invoke karne ke liye `()` mandatory hain.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Single-statement helpers ke liye `=>` expression body use karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Parentheses `()` are mandatory on both declaration and call.",
                "`Main()` can directly call `static` methods in the same class."
            }),
            Summary = "Method signature aur `Main()` call flow samajhne ke baad aap structured multi-method programs likh sakte hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Greet() => Console.WriteLine("Hi!");
    static void Main() => Greet();
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Execution Order Trace", "Control Flow", "Method ke andar jaane aur `Main()` par wapas aane ka order.", """
using System;

class Program
{
    static void Helper()
    {
        Console.WriteLine("Inside Helper");
    }

    static void Main()
    {
        Console.WriteLine("Before");
        Helper();
        Console.WriteLine("After");
    }
}
""", "Before\nInside Helper\nAfter", 1, true),
                Example("Call Method Inside a Loop", "Reuse", "Ek hi method ko `for` loop se 3 baar run karna.", """
using System;

class Program
{
    static void Beep() => Console.WriteLine("Tick");

    static void Main()
    {
        for (int i = 0; i < 3; i++) Beep();
    }
}
""", "Tick\nTick\nTick", 2),
                Example("Nested Method Call Chain", "Call Stack", "A calls B, B calls C — clean layered flow.", """
using System;

class Program
{
    static void C() => Console.WriteLine("Step C");
    static void B() { Console.WriteLine("Step B"); C(); }
    static void A() { Console.WriteLine("Step A"); B(); }

    static void Main() => A();
}
""", "Step A\nStep B\nStep C", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Print Header and Footer Methods",
                    "`Header()` (`START`) aur `Footer()` (`END`) methods banayein aur `Main()` mein `Header(); Console.WriteLine(\"BODY\"); Footer();` call karein.",
                    """
using System;

class Program
{
    // Header aur Footer methods banayein

    static void Main()
    {
        // call sequence likhein
    }
}
""",
                    """
using System;

class Program
{
    static void Header() => Console.WriteLine("START");
    static void Footer() => Console.WriteLine("END");

    static void Main()
    {
        Header();
        Console.WriteLine("BODY");
        Footer();
    }
}
""",
                    "START\nBODY\nEND",
                    "Dono methods `static void` banayein aur exact order mein call karein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`Main()` se directly same class ka koi non-object method call karne ke liye kaunsa keyword lagta hai?",
                    "`Main()` khud `static` hai, isliye direct call ke liye helper method bhi `static` hona chahiye.",
                    4,
                    ("`virtual`", false),
                    ("`abstract`", false),
                    ("`override`", false),
                    ("`static`", true)),
                Question("C# console program ka default entry point method kaunsa hai?",
                    "Execution `Main()` method se start hoti hai.",
                    1,
                    ("`Main()`", true),
                    ("`Start()`", false),
                    ("`Init()`", false),
                    ("`Run()`", false)),
                Question("One-line method body ke liye C# mein kaunsa operator shorthand use hota hai?",
                    "Expression-bodied members `=>` operator use karte hain.",
                    2,
                    ("`->`", false),
                    ("`=>`", true),
                    ("::", false),
                    ("??", false))
            }
        },

        // ============================================================
        // 3. Methods with Parameters
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 3,
            Title = "Methods with Parameters",
            Slug = "csharp-methods-parameters",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Single aur multiple typed parameters pass karke methods ko dynamic aur flexible banana.",
            LearningObjectivesJson = Json(new[]
            {
                "Parameter (declaration) aur argument (call value) ka difference samajhna.",
                "Multiple parameters alag types ke saath exact order mein pass karna.",
                "Reusable dynamic console formatting methods likhna."
            }),
            WhatIsConcept = "**Parameters** method ko inputs dene ka tareeqa hain taaki ek hi method alag-alag data par kaam kar sake.",
            WhyWeNeedIt = "`GreetRahul()`, `GreetPriya()`, `GreetAmit()` alag likhna absurd hai. Ek hi `Greet(string name)` sabke liye kaam karta hai!",
            HinglishExplanation = "**Terminology:**\n- **Parameter** = declaration mein variable (`void Greet(string name)`)\n- **Argument** = call karte waqt actual value (`Greet(\"Aarav\")`)\n\nMultiple parameters comma-separated hote hain aur **exact order + matching types** mein pass hone chahiye!",
            EnglishTechnicalDefinition = "Parameters define typed input variables in a method signature, while arguments supply the concrete values passed at invocation time in matching order and type.",
            SyntaxCode = """
static void PrintEmployee(string name, int age)
{
    Console.WriteLine($"{name} ({age})");
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void PrintUser(string name, int age)
    {
        Console.WriteLine($"Name: {name}, Age: {age}");
    }

    static void Main()
    {
        PrintUser("Aarav", 26);
        PrintUser("Meera", 31);
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("string name, int age", "Do parameters: pehla `string`, doosra `int`."),
                Line("PrintUser(\"Aarav\", 26);", "Matching order mein arguments pass kiye.")
            }),
            ExpectedOutput = "Name: Aarav, Age: 26\nName: Meera, Age: 31",
            HowItWorksInternally = "Arguments call ke waqt stack frame ke local parameter slots mein copy/bind hote hain.",
            AspNetCoreUsage = "Har controller endpoint route, query aur body values method parameters ke roop mein receive karta hai.",
            AspNetCoreCodeExample = """
public IActionResult GetById(int id, bool includeDetails)
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Arguments ka order ulta kar dena", "PrintUser(26, \"Aarav\"); // CS1503!", "PrintUser(\"Aarav\", 26);", "Positional arguments parameter order aur type match karne chahiye.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Parameter names camelCase aur descriptive rakhein (`employeeName`, `taxRate`)."
            }),
            QuickNotesJson = Json(new[]
            {
                "Parameter = placeholder in signature; Argument = actual value passed in call.",
                "Positional arguments must match parameter order and type."
            }),
            Summary = "Typed parameters ek hi method ko dynamic aur infinitely reusable banate hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Show(string item, int qty) => Console.WriteLine($"{item}: {qty}");
    static void Main() => Show("Book", 3);
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Display Order Summary", "E-commerce", "Item, quantity aur price teen alag types pass karna.", """
using System;
using System.Globalization;

class Program
{
    static void PrintOrder(string item, int qty, decimal price)
    {
        decimal total = qty * price;
        Console.WriteLine($"{item} x{qty} = {total.ToString("F2", CultureInfo.InvariantCulture)}");
    }

    static void Main()
    {
        PrintOrder("Mouse", 2, 499.50m);
        PrintOrder("Cable", 3, 150.00m);
    }
}
""", "Mouse x2 = 999.00\nCable x3 = 450.00", 1, true),
                Example("Repeat Message N Times", "Loops + Methods", "String aur count parameters combine karna.", """
using System;

class Program
{
    static void Repeat(string msg, int count)
    {
        for (int i = 0; i < count; i++) Console.WriteLine(msg);
    }

    static void Main() => Repeat("Ping", 2);
}
""", "Ping\nPing", 2),
                Example("Check Voting Eligibility", "Validation", "Age aur citizen bool parameters pass karna.", """
using System;

class Program
{
    static void CheckVoter(int age, bool isCitizen)
    {
        Console.WriteLine(age >= 18 && isCitizen ? "Eligible" : "Not Eligible");
    }

    static void Main()
    {
        CheckVoter(22, true);
        CheckVoter(16, true);
    }
}
""", "Eligible\nNot Eligible", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Print Student Score Card",
                    "`static void ShowResult(string name, int marks)` method banayein jo `Aarav: 88` format mein print kare, aur `\"Aarav\", 88` ke saath call karein.",
                    """
using System;

class Program
{
    // ShowResult method banayein

    static void Main()
    {
        // call karein
    }
}
""",
                    """
using System;

class Program
{
    static void ShowResult(string name, int marks)
    {
        Console.WriteLine($"{name}: {marks}");
    }

    static void Main()
    {
        ShowResult("Aarav", 88);
    }
}
""",
                    "Aarav: 88",
                    "`Console.WriteLine($\"{name}: {marks}\");` likhein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Method call mein pass ki gayi actual value ko kya kehte hain?",
                    "Declaration mein parameter hota hai; call mein pass value ko argument kehte hain.",
                    3,
                    ("Return type", false),
                    ("Modifier", false),
                    ("Argument", true),
                    ("Namespace", false)),
                Question("`static void Print(string name, int id)` ko galat order `Print(10, \"Amit\")` se call karne par kya hoga?",
                    "Type mismatch par C# compile-time error (`CS1503`) deta hai.",
                    4,
                    ("Auto swap ho jaayega", false),
                    ("Null print hoga", false),
                    ("Runtime par ignore hoga", false),
                    ("Compile-time type error aayega", true)),
                Question("Parameters ke naming ke liye standard C# convention kaunsi hai?",
                    "Parameters camelCase mein likhe jaate hain.",
                    1,
                    ("camelCase", true),
                    ("PascalCase", false),
                    ("ALL_CAPS", false),
                    ("kebab-case", false))
            }
        },

        // ============================================================
        // 4. Methods with Return Values
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 4,
            Title = "Methods with Return Values",
            Slug = "csharp-methods-return-values",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "`void` vs typed return values, `return` keyword, early return guards, aur result chaining.",
            LearningObjectivesJson = Json(new[]
            {
                "`void` aur non-void (`int`, `decimal`, `bool`, `string`) methods mein difference samajhna.",
                "Har code path se matching type value `return` karna.",
                "Early `return` guard clause se clean readable logic likhna."
            }),
            WhatIsConcept = "Jab method koi result **caller ko wapas dena** chahe (print karne ke bajay), to `void` ki jagah return type (`int`, `decimal`, `bool`, etc.) likhte hain aur **`return value;`** use karte hain.",
            WhyWeNeedIt = "Agar `Add(2, 3)` sirf `Console.WriteLine` kare to aap us result ko GST formula, DB save, ya unit test mein reuse nahi kar sakte! Return value method ko composable aur testable banati hai.",
            HinglishExplanation = "**Golden Rule:**\n- `void` → sirf action kare, kuch wapas na de.\n- `int Add(int a, int b)` → caller ko `int` result wapas de (`int sum = Add(2, 3);`).\n- Non-void method ke **har possible execution path** par `return` hona zaroori hai (`CS0161`)!",
            EnglishTechnicalDefinition = "A non-void method declares a return type and must return a compatible value along every reachable execution path using the return statement.",
            SyntaxCode = """
static int Add(int a, int b)
{
    return a + b;
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static int Add(int a, int b) => a + b;

    static void Main()
    {
        int sum = Add(15, 25);
        Console.WriteLine($"Sum: {sum}");
        Console.WriteLine($"Double: {Add(sum, sum)}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("static int Add(int a, int b)", "Declared return type `int`."),
                Line("int sum = Add(15, 25);", "Returned value ko variable mein capture karke reuse kiya.")
            }),
            ExpectedOutput = "Sum: 40\nDouble: 80",
            HowItWorksInternally = "Returned value register/stack ke through caller ko pass hoti hai jab method stack frame pop hota hai.",
            AspNetCoreUsage = "Calculation services hamesha DTO/decimal/bool return karti hain — `Console.WriteLine` nahi!",
            AspNetCoreCodeExample = """
public bool IsEligibleForDiscount(decimal total) => total >= 1000m;
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("`if` ke andar return likh kar `else` path bhoolna", "static string Grade(int m) { if (m >= 40) return \"Pass\"; } // CS0161!", "return m >= 40 ? \"Pass\" : \"Fail\";", "Har reachable path se value return karna mandatory hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Calculations ko pure return-value methods mein rakhein aur printing caller par chhod dein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Every path in a non-void method must return a value.",
                "`return;` (without value) can exit a `void` method early."
            }),
            Summary = "Return values methods ko composable, testable aur real-world APIs ke liye ready banati hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static int Square(int x) => x * x;
    static void Main() => Console.WriteLine(Square(6));
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Calculate Final Price With GST", "Finance", "Decimal return value aur invariant formatting.", """
using System;
using System.Globalization;

class Program
{
    static decimal AddGst(decimal price, decimal rate) => price + (price * rate / 100m);

    static void Main()
    {
        decimal total = AddGst(1000m, 18m);
        Console.WriteLine($"Total: {total.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""", "Total: 1180.00", 1, true),
                Example("Boolean Guard Return Method", "Validation", "Pass/Fail rule ko clean `bool` method mein rakhna.", """
using System;

class Program
{
    static bool IsAdult(int age) => age >= 18;

    static void Main()
    {
        Console.WriteLine(IsAdult(21));
        Console.WriteLine(IsAdult(14));
    }
}
""", "True\nFalse", 2),
                Example("Early Return In String Helper", "Clean Code", "Null/empty check pehle handle karke clean grade return.", """
using System;

class Program
{
    static string GetGrade(int marks)
    {
        if (marks >= 80) return "A";
        if (marks >= 50) return "B";
        return "C";
    }

    static void Main()
    {
        Console.WriteLine(GetGrade(85));
        Console.WriteLine(GetGrade(40));
    }
}
""", "A\nC", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Return Maximum of Two Numbers",
                    "`static int Max(int a, int b)` method banayein jo bada number return kare, aur `Max(14, 29)` print karein.",
                    """
using System;

class Program
{
    // Max method banayein

    static void Main()
    {
        Console.WriteLine(Max(14, 29));
    }
}
""",
                    """
using System;

class Program
{
    static int Max(int a, int b)
    {
        return a >= b ? a : b;
    }

    static void Main()
    {
        Console.WriteLine(Max(14, 29));
    }
}
""",
                    "29",
                    "`return a >= b ? a : b;` use karein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Agar method koi value return nahi karta, to return type kya likhte hain?",
                    "`void` keyword ka matlab hai no return value.",
                    2,
                    ("`null`", false),
                    ("`void`", true),
                    ("`empty`", false),
                    ("`none`", false)),
                Question("Non-void method mein agar ek `if` branch value return na kare to kya hota hai?",
                    "Compiler `CS0161: not all code paths return a value` error deta hai.",
                    3,
                    ("Default 0 return hota hai", false),
                    ("Runtime exception aata hai", false),
                    ("Compile-time error (`CS0161`) aata hai", true),
                    ("Warning ignore hoti hai", false)),
                Question("Pure calculation methods mein `Console.WriteLine` ki jagah `return` kyun better hai?",
                    "Return values caller ko result store, reuse, test aur format karne ki freedom deti hain.",
                    4,
                    ("Sirf syntax chhota hota hai", false),
                    ("Console slow hota hai", false),
                    ("Void methods deprecated hain", false),
                    ("Result reuse, chaining aur unit testing aasaan hoti hai", true))
            }
        },

        // ============================================================
        // 5. Method Overloading
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 5,
            Title = "Method Overloading",
            Slug = "csharp-method-overloading",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 15,
            ShortSummary = "Same method name, alag parameter lists — compile-time polymorphism aur overload resolution.",
            LearningObjectivesJson = Json(new[]
            {
                "Parameter count ya types badal kar valid overloaded methods likhna.",
                "Samajhna ki sirf return type change karne se overloading valid NAHI hoti.",
                "Built-in `Console.WriteLine` overloads ka real-world example dekhna."
            }),
            WhatIsConcept = "**Method Overloading** aapko ek hi class mein **same name ke multiple methods** banane deti hai, bas unki **parameter list** (count, types, ya order) alag honi chahiye.",
            WhyWeNeedIt = "`AddTwoInts`, `AddThreeInts`, `AddTwoDoubles` jaise clumsy names ki jagah ek hi intuitive **`Add(...)`** name clean API banata hai!",
            HinglishExplanation = "**Overload Rule:**\n- Valid: different **parameter count** (`Add(a, b)` vs `Add(a, b, c)`)\n- Valid: different **parameter types** (`Add(int, int)` vs `Add(double, double)`)\n- **INVALID:** sirf **return type** alag (`int Calc()` vs `double Calc()` → compile error `CS0111`!)",
            EnglishTechnicalDefinition = "Method overloading defines multiple methods with the same identifier but distinct parameter signatures; the compiler selects the matching overload at compile time.",
            SyntaxCode = """
static int Add(int a, int b) => a + b;
static int Add(int a, int b, int c) => a + b + c;
static double Add(double a, double b) => a + b;
""",
            BasicExampleCode = """
using System;
using System.Globalization;

class Program
{
    static int Add(int a, int b) => a + b;
    static int Add(int a, int b, int c) => a + b + c;
    static double Add(double a, double b) => a + b;

    static void Main()
    {
        Console.WriteLine(Add(2, 3));
        Console.WriteLine(Add(1, 2, 3));
        Console.WriteLine(Add(1.5, 2.25).ToString("F2", CultureInfo.InvariantCulture));
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("Add(2, 3)", "Matches `Add(int, int)` → `5`."),
                Line("Add(1, 2, 3)", "Matches `Add(int, int, int)` → `6`."),
                Line("Add(1.5, 2.25)", "Matches `Add(double, double)` → `3.75`.")
            }),
            ExpectedOutput = "5\n6\n3.75",
            HowItWorksInternally = "Overload resolution happens 100% at compile time (compile-time / static polymorphism) based on argument types.",
            AspNetCoreUsage = "`Console.WriteLine`, `String.Format`, aur EF Core `Find`/`Where` extensions overloading heavily use karte hain.",
            AspNetCoreCodeExample = """
Log("Started");
Log("Started", "INFO");
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Sirf return type badal kar overload banana", "static int Get() => 1;\nstatic string Get() => \"1\"; // CS0111!", "static int GetNumber() => 1;\nstatic string GetText() => \"1\";", "Return type method signature ka part nahi hota overloading ke liye.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Chhote overloads ko main full overload par delegate kar dein taaki logic duplicate na ho."
            }),
            QuickNotesJson = Json(new[]
            {
                "Overloads must differ by parameter count, types, or order.",
                "Return type alone does NOT create a valid overload."
            }),
            Summary = "Method overloading same logical action ke liye ek hi clean, intuitive method name provide karti hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Log(string msg) => Console.WriteLine(msg);
    static void Log(string msg, int code) => Console.WriteLine($"[{code}] {msg}");
    static void Main() { Log("OK"); Log("Created", 201); }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Overloaded Log Helpers", "Logging", "Simple message vs tagged severity log.", """
using System;

class Program
{
    static void Log(string message) => Log("INFO", message);
    static void Log(string level, string message) => Console.WriteLine($"[{level}] {message}");

    static void Main()
    {
        Log("App ready");
        Log("WARN", "Low disk");
    }
}
""", "[INFO] App ready\n[WARN] Low disk", 1, true),
                Example("Area Calculator Overloads", "Geometry", "Square (1 arg) vs Rectangle (2 args).", """
using System;

class Program
{
    static int Area(int side) => side * side;
    static int Area(int width, int height) => width * height;

    static void Main()
    {
        Console.WriteLine($"Square: {Area(5)}");
        Console.WriteLine($"Rect: {Area(4, 6)}");
    }
}
""", "Square: 25\nRect: 24", 2),
                Example("Greet Single or Full Name", "UI", "1-string vs 2-string greeting overload.", """
using System;

class Program
{
    static string Greet(string first) => $"Hi {first}";
    static string Greet(string first, string last) => $"Hi {first} {last}";

    static void Main()
    {
        Console.WriteLine(Greet("Diya"));
        Console.WriteLine(Greet("Diya", "Verma"));
    }
}
""", "Hi Diya\nHi Diya Verma", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Overload Multiply Method",
                    "Do `Multiply` overloads likhein: `Multiply(int a, int b)` aur `Multiply(int a, int b, int c)`. `Multiply(2, 3)` aur `Multiply(2, 3, 4)` alag lines par print karein.",
                    """
using System;

class Program
{
    // dono Multiply overloads likhein

    static void Main()
    {
        Console.WriteLine(Multiply(2, 3));
        Console.WriteLine(Multiply(2, 3, 4));
    }
}
""",
                    """
using System;

class Program
{
    static int Multiply(int a, int b) => a * b;
    static int Multiply(int a, int b, int c) => a * b * c;

    static void Main()
    {
        Console.WriteLine(Multiply(2, 3));
        Console.WriteLine(Multiply(2, 3, 4));
    }
}
""",
                    "6\n24",
                    "2-arg aur 3-arg `Multiply` methods define karein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Kya sirf return type change karne se method overloading valid hoti hai?",
                    "Nahi — parameter list (count/types/order) alag honi mandatory hai.",
                    1,
                    ("Nahi, parameter list alag honi chahiye", true),
                    ("Haan, hamesha valid hai", false),
                    ("Sirf static methods mein", false),
                    ("Sirf async methods mein", false)),
                Question("Method overload resolution kab hota hai?",
                    "C# compile time par best matching overload select karta hai.",
                    2,
                    ("Program exit par", false),
                    ("Compile time par", true),
                    ("Garbage collection par", false),
                    ("Database query par", false)),
                Question("`Console.WriteLine` int, string, bool sab accept kar leta hai — yeh kis feature ka example hai?",
                    "`Console.WriteLine` ke 18+ overloaded signatures hain.",
                    3,
                    ("Exception handling", false),
                    ("Recursion", false),
                    ("Method overloading", true),
                    ("Boxing only", false))
            }
        }
    };
}
