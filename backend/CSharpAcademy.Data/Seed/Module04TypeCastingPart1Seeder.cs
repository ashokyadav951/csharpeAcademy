using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

public static class Module04TypeCastingPart1Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // LESSON 1: Introduction to Type Casting
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 1,
            Title = "Introduction to Type Casting",
            Slug = "csharp-type-casting",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 14,
            ShortSummary = "Samjhein Type Casting kya hai, kyun zaroori hai, aur implicit vs explicit conversion mein basic difference.",
            LearningObjectivesJson = Json(new[]
            {
                "Samajhna ki Type Casting ek data type ki value ko dusre type mein convert karta hai.",
                "Implicit vs Explicit conversion ka high-level difference jaanna.",
                "Incompatible types ke compile errors (CS0029 / CS0266) pehchanna.",
                "Interview questions: What is type casting? What are the 2 main kinds?"
            }),
            WhatIsConcept = "**Type Casting** (ya Type Conversion) ka matlab hai kisi value ko **ek data type se dusre data type mein badalna** — jaise `int` ko `double` mein, ya user form se aayi `string \"25\"` ko `int 25` mein.",
            WhyWeNeedIt = "Real apps mein data alag-alag formats mein aata hai — keyboard input, query strings, CSV files, aur JSON text hamesha `string` hote hain, par salary/tax/age calculate karne ke liye humein `int` ya `decimal` chahiye hota hai!",
            HinglishExplanation = "Sochiye aapke paas Indian Rupees hain aur aapko USD mein payment karna hai — aapko **currency conversion** karna padega. C# mein exact wahi kaam **Type Casting** karta hai!\n\nC# mein conversion ke **3 main tareeke** hain:\n1. **Implicit Casting** (automatic): Chhote compatible type ko bade type mein (`int` → `double`).\n2. **Explicit Casting** (manual `(type)`): Jab data loss ya narrowing ho sakta ho (`double` → `(int)`).\n3. **Helper Methods** (`Convert`, `Parse()`, `TryParse()`): Jab incompatible types convert karne hon (jaise `string \"25\"` → `int 25`).\n\n**What?** Changing a value's type safely.\n**Why?** Calculations, storage aur validation ke liye.\n**When to use?** Har baar jab source type aur target type match na karein.",
            EnglishTechnicalDefinition = "Type casting (conversion) transforms a value from one C# data type to another via compiler-performed implicit conversions, explicit cast syntax `(T)`, or conversion/parsing APIs such as `Convert`, `Parse`, and `TryParse`.",
            SyntaxCode = """
// 1. Implicit (automatic)
int number = 100;
double result = number;

// 2. Explicit (manual cast)
double price = 99.99;
int wholePrice = (int)price;

// 3. Parsing (string -> number)
int qty = int.Parse("10");
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int number = 100;
        double result = number;

        Console.WriteLine(result);
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int number = 100;", "Whole number `100` `int` variable mein store hai."),
                Line("double result = number;", "Compiler automatically `int` ko `double` mein convert kar deta hai."),
                Line("Console.WriteLine(result);", "Converted `double` value (`100`) print hoti hai.")
            }),
            ExpectedOutput = "100",
            HowItWorksInternally = "Compiler source aur target types ke beech valid conversion rules check karta hai. Agar koi built-in rule na ho (jaise `string` → `int` direct cast `(int)\"25\"`), to CS0030/CS0029 compile error aata hai.",
            AspNetCoreUsage = "Web APIs mein URL query parameters (`?page=2&minAge=25`), CSV imports, aur DTO-to-Entity mappings continuously type conversion use karte hain.",
            AspNetCoreCodeExample = """
int pageNumber = 1;
if (int.TryParse(Request.Query["page"], out int parsed) && parsed > 0)
    pageNumber = parsed;
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Direct cast from string to int", "int x = (int)\"25\";", "int x = int.Parse(\"25\");", "C# `(int)\"25\"` allow nahi karta (CS0030) — `Parse`/`TryParse`/`Convert` use karein."),
                Mistake("Incompatible assignment", "int x = 12.5;", "int x = (int)12.5;", "Narrowing conversion explicit cast ke bina compile nahi hota (CS0266).")
            }),
            BestPracticesJson = Json(new[]
            {
                "Untrusted user string input par hamesha `TryParse()` prefer karein.",
                "Explicit cast sirf tab lagayein jab truncation/overflow implications clear hon.",
                "Interview Tip: Clearly distinguish implicit, explicit, `Convert`, `Parse`, and `TryParse`."
            }),
            QuickNotesJson = Json(new[]
            {
                "Implicit = automatic by compiler.",
                "Explicit = manual `(targetType)` cast.",
                "`string` ↔ `int` requires `Convert`/`Parse`/`TryParse`."
            }),
            Summary = "Type casting C# apps mein mismatched data types ko cleanly aur safely bridge karta hai — compiler safety ko kabhi bypass na karein.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int number = 100;
        double result = number;
        Console.WriteLine($"int: {number} -> double: {result} ({result.GetType().Name})");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("E-Commerce Price Type Bridge", "E-commerce", "Integer unit price ko decimal calculation mein promote karna.", """
using System;

class Program
{
    static void Main()
    {
        int basePrice = 500;
        decimal taxRate = 0.18m;
        decimal tax = basePrice * taxRate;
        Console.WriteLine($"Base: {basePrice} | Tax: Rs. {tax:F2}");
    }
}
""", "Base: 500 | Tax: Rs. 90.00", 1),
                Example("Student Average Computation", "Student Management", "Integer total marks ko `double` cast karke accurate average nikalna.", """
using System;

class Program
{
    static void Main()
    {
        int totalMarks = 265;
        int subjects = 3;
        double average = (double)totalMarks / subjects;
        Console.WriteLine($"Average: {average:F2}");
    }
}
""", "Average: 88.33", 2),
                Example("Employee Form Input Preview (Production Style)", "Employee Management", "String text input ko safe `TryParse` se integer mein badalna.", """
using System;

class Program
{
    static void Main()
    {
        string rawExperience = "5";
        if (int.TryParse(rawExperience, out int years))
            Console.WriteLine($"Parsed Experience: {years} years");
        else
            Console.WriteLine("Invalid experience input");
    }
}
""", "Parsed Experience: 5 years", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Convert int to double", "`int count = 42;` ko implicitly `double result = count;` mein convert karke exact print karein:\n`Result: 42 (Double)`", """
using System;

class Program
{
    static void Main()
    {
        // int ko double mein convert karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        int count = 42;
        double result = count;
        Console.WriteLine($"Result: {result} ({result.GetType().Name})");
    }
}
""", "Result: 42 (Double)", "`result.GetType().Name` se runtime type `Double` verify karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`int x = (int)\"50\";` likhne par kya hota hai?", "String ko direct `(int)` cast se convert nahi kiya ja sakta (CS0030 error).", 1,
                    ("x mein 50 store hota hai", false), ("Compile-time error (CS0030)", true), ("FormatException aata hai", false), ("0 store hota hai", false)),
                Question("Kaunsa conversion compiler automatically bina extra syntax ke karta hai?", "Implicit conversion compiler automatically compatible widening conversions par karta hai.", 2,
                    ("Implicit casting", true), ("Explicit casting", false), ("Unboxing", false), ("Parse()", false)),
                Question("User form se aane wale numeric text (`string`) ke liye best approach kya hai?", "`TryParse()` safe boolean validation ke saath invalid input handle karta hai.", 3,
                    ("Direct (int) cast", false), ("TryParse()", true), ("Boxing", false), ("Ignore type", false))
            }
        },

        // ============================================================
        // LESSON 2: Implicit Type Casting
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 2,
            Title = "Implicit Type Casting",
            Slug = "csharp-implicit-casting",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 13,
            ShortSummary = "Automatic compiler widening conversions (`int → long`, `int → double`, `float → double`) aur precision nuance!",
            LearningObjectivesJson = Json(new[]
            {
                "Common implicit numeric conversion paths yaad rakhna.",
                "Samajhna ki kyun har implicit conversion 100% lossless nahi hota (`int → float`, `long → double`).",
                "Real-world expressions mein implicit promotion samajhna."
            }),
            WhatIsConcept = "**Implicit Type Casting** woh automatic conversion hai jo C# compiler **bina kisi `(type)` cast syntax ke** kar deta hai jab target type range ke hisaab se compatible aur wider ho.",
            WhyWeNeedIt = "Har `int` value `long` ya `double` variable mein bina cluttered casts likhe cleanly assign aur calculate ho sakti hai.",
            HinglishExplanation = "Chhote glass ka paani bade jug mein daalo — paani girega nahi! C# mein common implicit paths:\n`byte → short → int → long → float → double`\n`char → int → long → float → double`\n`int → decimal`\n\n**Important Precision Nuance (Interview Gold!):**\nAksar log bolte hain *'every implicit conversion is always lossless'* — **ye 100% sach nahi hai!**\n- `int → long` aur `int → double` aur `float → double` → **Lossless** (saare digits preserve).\n- **`int → float`** aur **`long → double`** → Range cover hoti hai par bahut bade numbers mein **least-significant digits (precision) lose ho sakti hai** kyunki `float` sirf ~6–7 digits aur `double` sirf ~15–17 digits precision hold karte hain!",
            EnglishTechnicalDefinition = "Implicit numeric conversions are performed automatically by the C# compiler when the destination type can represent the source range without throwing overflow. While widening integer conversions (e.g., `int` to `long`) are lossless, conversions from `int` to `float` or `long` to `double` can lose precision.",
            SyntaxCode = """
int i = 100;
long l = i;       // int -> long (lossless)
double d = i;     // int -> double (lossless)
float f = 12.5f;
double d2 = f;    // float -> double (lossless)
decimal m = i;    // int -> decimal (lossless)
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int number = 100;
        long bigNumber = number;
        double result = number;

        float sensor = 36.5f;
        double preciseSensor = sensor;

        Console.WriteLine($"int -> long: {bigNumber}");
        Console.WriteLine($"int -> double: {result}");
        Console.WriteLine($"float -> double: {preciseSensor}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("long bigNumber = number;", "32-bit `int` automatically 64-bit `long` mein widen hua."),
                Line("double result = number;", "`int` automatically `double` mein promote hua."),
                Line("double preciseSensor = sensor;", "`float` automatically `double` mein convert hua.")
            }),
            ExpectedOutput = "int -> long: 100\nint -> double: 100\nfloat -> double: 36.5",
            HowItWorksInternally = "IL level par Roslyn appropriate conversion opcode emit karta hai — jaise `conv.i8` (`int → long`) ya `conv.r8` (`int → double`).",
            AspNetCoreUsage = "Mixed numeric calculations (jaise `int quantity * decimal unitPrice`) automatically `quantity` ko `decimal` mein promote karke safe exact arithmetic perform karte hain.",
            AspNetCoreCodeExample = """
int quantity = 4;
decimal unitPrice = 249.50m;
decimal total = quantity * unitPrice; // quantity implicitly promoted to decimal!
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Assuming `long → double` is lossless", "long big = 1234567890123456789L;\ndouble d = big; // loses last digits!", "decimal m = big; // keeps precision!", "Huge `long` values `double` ki ~15–17 digit precision exceed kar deti hain."),
                Mistake("Expecting `double → decimal` implicit conversion", "double x = 10.5;\ndecimal y = x;", "decimal y = (decimal)x;", "`float`/`double` aur `decimal` ke beech implicit conversion nahi hota.")
            }),
            BestPracticesJson = Json(new[]
            {
                "`int` se `long`/`double`/`decimal` cleanly implicit rakhein — unnecessary casts mat daalein.",
                "Large `long` precision preserve karni ho to `double` ke bajay `decimal` ya `long` rakhein.",
                "Binary float/double se `decimal` par jaate waqt rounding impacts review karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Automatic widening: `int → long`, `int → double`, `float → double`.",
                "`int → float` and `long → double` CAN lose precision!",
                "`double` ↔ `decimal` is NEVER implicit."
            }),
            Summary = "Implicit casting code ko clean rakhta hai, par precision-sensitive conversions (`int → float`, `long → double`) mein accuracy nuance zaroor yaad rakhein.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int bigInt = 123_456_789;
        float asFloat = bigInt; // Watch precision loss!
        double asDouble = bigInt;
        Console.WriteLine($"Original int : {bigInt}");
        Console.WriteLine($"As float     : {asFloat:F0} (precision lost!)");
        Console.WriteLine($"As double    : {asDouble:F0} (exact!)");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Precision Loss in Implicit int → float", "Banking", "Why not every implicit conversion is lossless.", """
using System;

class Program
{
    static void Main()
    {
        int original = 16_777_217; // 2^24 + 1
        float f = original;
        Console.WriteLine($"int: {original} | float: {f:F0}");
    }
}
""", "int: 16777217 | float: 16777216", 1),
                Example("E-Commerce Mixed int × decimal", "E-commerce", "Quantity (`int`) implicitly promotes to `decimal` during billing.", """
using System;

class Program
{
    static void Main()
    {
        int qty = 5;
        decimal unitPrice = 199.50m;
        decimal lineTotal = qty * unitPrice;
        Console.WriteLine($"Line Total: Rs. {lineTotal:F2}");
    }
}
""", "Line Total: Rs. 997.50", 2),
                Example("char → int ASCII/Unicode Code (Production Style)", "Student Management", "`char` implicitly converts to its integer Unicode value.", """
using System;

class Program
{
    static void Main()
    {
        char grade = 'A';
        int unicodeValue = grade;
        Console.WriteLine($"Char '{grade}' -> Unicode Code: {unicodeValue}");
    }
}
""", "Char 'A' -> Unicode Code: 65", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Demonstrate 3 Implicit Conversions", "`int n = 50;`, `long l = n;`, `double d = n;`, aur `decimal m = n;` declare karke exact print karein:\n`long=50 | double=50 | decimal=50`", """
using System;

class Program
{
    static void Main()
    {
        // Implicit conversions likhein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        int n = 50;
        long l = n;
        double d = n;
        decimal m = n;
        Console.WriteLine($"long={l} | double={d} | decimal={m}");
    }
}
""", "long=50 | double=50 | decimal=50", "Bina `(long)`, `(double)`, `(decimal)` cast likhe direct assign karein!", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Inme se kaunsi implicit conversion precision lose kar sakti hai?", "`int` (9–10 digits) se `float` (~6–7 digits) ya `long` se `double` mein precision loss ho sakti hai.", 1,
                    ("int to long", false), ("int to float", true), ("short to int", false), ("float to double", false)),
                Question("`char c = 'A'; int code = c;` mein `code` ki value kya hogi?", "`'A'` ka Unicode/ASCII code `65` hai.", 2,
                    ("65", true), ("97", false), ("1", false), ("Compile error", false)),
                Question("Kya `double d = 10.5; decimal m = d;` implicit conversion valid hai?", "Nahi! `double` aur `decimal` ke beech explicit cast zaroori hai.", 3,
                    ("Haan", false), ("Nahi, explicit cast zaroori hai", true), ("Sirf .NET 8 mein", false), ("Sirf negative numbers par", false))
            }
        },

        // ============================================================
        // LESSON 3: Explicit Type Casting
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 3,
            Title = "Explicit Type Casting",
            Slug = "csharp-explicit-casting",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 14,
            ShortSummary = "Manual `(type)` casting, fractional truncation (data loss), overflow risk, aur Implicit vs Explicit comparison.",
            LearningObjectivesJson = Json(new[]
            {
                "Manual `(targetType)` syntax likhna aur samajhna.",
                "Why `(int)99.99` becomes **`99`** (truncation, NOT rounding!).",
                "Narrowing range overflow (`(byte)300` -> `44`) aur `checked` safeguard samajhna."
            }),
            WhatIsConcept = "**Explicit Type Casting** tab use hota hai jab hum manually `(targetType)` likhkar compiler ko bolte hain: *'Mujhe pata hai data loss ya overflow ho sakta hai — phir bhi convert karo!'*",
            WhyWeNeedIt = "Kayi baar bade/fractional value se whole number ya chhota range chahiye hota hai (jaise integer division fix `(double)a / b`, ya API numeric downcasting).",
            HinglishExplanation = "Bade jug ka paani chhote glass mein daalo — kuch paani bahar gir jaayega! Wahi **truncation / data loss** hai.\n\n```csharp\ndouble price = 99.99;\nint wholePrice = (int)price; // Result: 99 (NOT 100!)\n```\n**Note:** Explicit cast **round nahi karta**, fractional part (`.99`) **seedha kaat (truncate) deta hai!** Rounding chahiye ho to `Math.Round(price)` ya `Convert.ToInt32(price)` use karo.\n\n| Feature | Implicit | Explicit |\n|---|---|---|\n| Syntax | Automatic | `(type)value` |\n| Direction | Smaller → Larger | Larger → Smaller / Narrowing |\n| Data Loss | Mostly safe (watch int→float) | Truncation / Overflow possible |",
            EnglishTechnicalDefinition = "Explicit type casting uses the `(T)expr` operator to perform narrowing or cross-representation conversions where precision loss, fractional truncation toward zero, or arithmetic overflow may occur.",
            SyntaxCode = """
double price = 99.99;
int truncated = (int)price;   // 99 (drops .99!)

decimal salary = 55000.85m;
int wholeSalary = (int)salary; // 55000

long bigId = 500L;
int smallId = (int)bigId;
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        double price = 99.99;
        int roundedPrice = (int)price;

        Console.WriteLine(roundedPrice);
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("double price = 99.99;", "Fractional value `99.99` store hui."),
                Line("int roundedPrice = (int)price;", "Explicit cast `.99` ko discard (truncate toward zero) karke `99` store karta hai."),
                Line("Console.WriteLine(roundedPrice);", "`99` print hota hai — NOT `100`!")
            }),
            ExpectedOutput = "99",
            HowItWorksInternally = "IL instruction `conv.i4` floating-point value ko truncate toward zero karta hai. Overflow situation mein (`(byte)300`) default `unchecked` mode low 8 bits rakh deta hai (`300 % 256 = 44`)!",
            AspNetCoreUsage = "Pagination formulas, integer division averages, aur `object` unboxing / interface casting mein explicit casts commonly dikhte hain.",
            AspNetCoreCodeExample = """
int totalItems = 25;
int pageSize = 10;
int totalPages = (int)Math.Ceiling((double)totalItems / pageSize); // 3 pages
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("`(int)99.99` ko rounding samajhna", "int x = (int)99.99; // 99!", "int x = (int)Math.Round(99.99); // 100", "Explicit cast truncate karta hai, round nahi."),
                Mistake("Silent overflow narrowing", "byte b = (byte)300; // silently becomes 44!", "byte b = checked((byte)300); // throws OverflowException", "Untrusted range par `checked` cast lagayein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Rounding chahiye to `Math.Round()` explicitly call karein.",
                "Range uncertainty ho to `checked((int)value)` ya `if (val <= int.MaxValue)` check karein.",
                "Explicit casts ko meaningful comment se justify karein agar loss intentional ho."
            }),
            QuickNotesJson = Json(new[]
            {
                "`(int)99.99` = `99` (truncation, NOT rounding).",
                "`(byte)300` = `44` in unchecked mode!",
                "Use `Math.Round()` when rounding is required."
            }),
            Summary = "Explicit casting narrowing conversions enable karta hai — hamesha truncation aur overflow risk ko mind mein rakhkar use karein.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        double price = 99.99;
        Console.WriteLine($"Cast (int)   : {(int)price}");
        Console.WriteLine($"Math.Round() : {Math.Round(price)}");
        Console.WriteLine($"(byte)300    : {(byte)300} (overflow wrap!)");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Truncation vs Rounding (E-Commerce)", "E-commerce", "Cash discount truncate vs round comparison.", """
using System;

class Program
{
    static void Main()
    {
        decimal bill = 149.75m;
        int truncated = (int)bill;
        int rounded = (int)Math.Round(bill, MidpointRounding.AwayFromZero);
        Console.WriteLine($"Original: {bill} | Truncated: {truncated} | Rounded: {rounded}");
    }
}
""", "Original: 149.75 | Truncated: 149 | Rounded: 150", 1),
                Example("Avoiding Integer Division Loss", "Student Management", "Explicit `(double)` cast se exact percentage.", """
using System;

class Program
{
    static void Main()
    {
        int scored = 7, total = 8;
        Console.WriteLine($"Wrong: {scored / total * 100}%");
        Console.WriteLine($"Right: {(double)scored / total * 100:F1}%");
    }
}
""", "Wrong: 0%\nRight: 87.5%", 2),
                Example("Safe Narrowing with checked (Inventory)", "Inventory", "OverflowException se invalid narrowing cast ko pakadna.", """
using System;

class Program
{
    static void Main()
    {
        int incoming = 300;
        try
        {
            byte boxCount = checked((byte)incoming);
            Console.WriteLine(boxCount);
        }
        catch (OverflowException)
        {
            Console.WriteLine($"Cannot fit {incoming} into byte (max 255)!");
        }
    }
}
""", "Cannot fit 300 into byte (max 255)!", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Cast double to int and Print Both", "`double price = 149.95;` ko explicitly `int whole = (int)price;` cast karke exact print karein:\n`Original: 149.95 | Cast: 149`", """
using System;

class Program
{
    static void Main()
    {
        // Explicit cast likhein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        double price = 149.95;
        int whole = (int)price;
        Console.WriteLine($"Original: {price} | Cast: {whole}");
    }
}
""", "Original: 149.95 | Cast: 149", "`int whole = (int)price;` fractional `.95` discard kar deta hai.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`(int)99.99` ka result kya hota hai?", "Explicit cast fractional part truncate karta hai (`99`), round nahi karta.", 1,
                    ("100", false), ("99", true), ("99.0", false), ("Compile error", false)),
                Question("Unchecked mode mein `(byte)300` kya value deta hai?", "`300` wraps modulo `256` -> `44`.", 2,
                    ("255", false), ("300", false), ("44", true), ("0", false)),
                Question("`(double)7 / 2` ka result kya hota hai?", "`7` ko `double` cast karne par floating-point division hota hai -> `3.5`.", 3,
                    ("3", false), ("3.5", true), ("4", false), ("Compile error", false))
            }
        },

        // ============================================================
        // LESSON 4: Convert Class
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 4,
            Title = "Convert Class",
            Slug = "csharp-convert-class",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 14,
            ShortSummary = "`System.Convert` methods (`ToInt32`, `ToDouble`, `ToDecimal`, `ToString`, `ToBoolean`), null handling, aur exceptions.",
            LearningObjectivesJson = Json(new[]
            {
                "`Convert.ToInt32()`, `ToDouble()`, `ToDecimal()`, `ToString()`, `ToBoolean()` use karna.",
                "`Convert` vs `(int)` cast (rounding vs truncation!) ka difference samajhna.",
                "`Convert.ToInt32(null)` returns `0` — dangerous silent behavior jaanna!"
            }),
            WhatIsConcept = "**`System.Convert`** ek built-in .NET utility class hai jo common primitive types (including `string` aur `object`) ke beech conversions provide karti hai.",
            WhyWeNeedIt = "Direct `(int)` cast `string` ya `bool` par kaam nahi karta. `Convert` class cleanly `Convert.ToInt32(\"25\")`, `Convert.ToBoolean(\"true\")`, `Convert.ToDecimal(\"99.50\")` perform karti hai.",
            HinglishExplanation = "**5 Most Used `Convert` Methods:**\n- `Convert.ToInt32(val)` — Integer banata hai (**rounding** karta hai, e.g., `Convert.ToInt32(9.6)` → **`10`**!)\n- `Convert.ToDouble(val)` — Double banata hai\n- `Convert.ToDecimal(val)` — Exact decimal banata hai\n- `Convert.ToString(val)` — Safe string banata hai (`null` par `\"\"` return karta hai)\n- `Convert.ToBoolean(val)` — Boolean banata hai (`1` → `true`, `0` → `false`, `\"true\"` → `true`)\n\n**Watch Out — Null Trap!**\n`Convert.ToInt32((string?)null)` **`0`** return karta hai (exception throw nahi karta!). Ye kabhi convenient lagta hai, par agar missing age silently `0` ban jaaye to logic bug aa sakta hai!\nInvalid text (`Convert.ToInt32(\"abc\")`) **`FormatException`** throw karta hai!",
            EnglishTechnicalDefinition = "`System.Convert` converts base data types to other base types, including string/object conversions. Unlike explicit `(int)` truncation, `Convert.ToInt32(double)` uses banker's rounding (`MidpointRounding.ToEven`), returns `0` for `null`, and throws `FormatException`/`OverflowException` on invalid values.",
            SyntaxCode = """
int i = Convert.ToInt32("25");
double d = Convert.ToDouble("12.75");
decimal m = Convert.ToDecimal("1499.99");
string s = Convert.ToString(500);
bool b = Convert.ToBoolean("true");
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        string ageText = "25";
        int age = Convert.ToInt32(ageText);

        Console.WriteLine(age);
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("string ageText = \"25\";", "Text representation of a number."),
                Line("int age = Convert.ToInt32(ageText);", "`System.Convert` string ko 32-bit integer mein convert karta hai."),
                Line("Console.WriteLine(age);", "`25` print hota hai.")
            }),
            ExpectedOutput = "25",
            HowItWorksInternally = "`Convert.ToInt32(double)` banker's rounding (`ToEven`) use karta hai (e.g., `2.5` → `2`, `3.5` → `4`). `Convert.ToInt32(string)` internally `null` check karke `0` return karta hai warna `int.Parse` invoke karta hai.",
            AspNetCoreUsage = "Legacy ADO.NET `SqlDataReader` columns, `IConfiguration` settings, aur `object` dictionaries read karte waqt `Convert` class frequently dikhti hai.",
            AspNetCoreCodeExample = """
int timeoutSeconds = Convert.ToInt32(configuration["CodeRunner:TimeoutSeconds"]);
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Invalid text par crash", "int x = Convert.ToInt32(\"abc\"); // FormatException!", "if (int.TryParse(\"abc\", out int x)) { ... }", "Untrusted text ke liye `TryParse` use karein."),
                Mistake("Silent `null` -> `0`", "int age = Convert.ToInt32((string?)null); // silently 0!", "if (int.TryParse(rawAge, out int age)) { ... }", "Missing value ko `0` banne se bachane ke liye explicit null check ya `TryParse` lagayein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "User input strings ke liye `Convert.ToInt32` ke bajay `TryParse` prefer karein.",
                "`Convert.ToInt32(double)` rounds (banker's rounding) — explicit `(int)` truncates.",
                "`Convert.ToString(obj)` null-safe hai (`\"\"` returns instead of `NullReferenceException`)."
            }),
            QuickNotesJson = Json(new[]
            {
                "`Convert.ToInt32(null)` returns `0`!",
                "`Convert.ToInt32(9.6)` rounds to `10` (vs `(int)9.6` = `9`).",
                "`Convert.ToInt32(\"abc\")` throws `FormatException`."
            }),
            Summary = "`Convert` class versatile multi-type conversions (including `bool`/`null`) handle karti hai, par untrusted text validation mein `TryParse` zyada safe hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine($"ToInt32(9.6)   : {Convert.ToInt32(9.6)}");
        Console.WriteLine($"ToInt32(null)  : {Convert.ToInt32((string?)null)}");
        Console.WriteLine($"ToBoolean(1)   : {Convert.ToBoolean(1)}");
        Console.WriteLine($"ToDecimal(\"99.5\"): {Convert.ToDecimal("99.5"):F2}");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Invalid Input FormatException Handling", "Employee Management", "Invalid text input par `FormatException` safely catch karna.", """
using System;

class Program
{
    static void Main()
    {
        string raw = "twenty-five";
        try
        {
            int age = Convert.ToInt32(raw);
            Console.WriteLine(age);
        }
        catch (FormatException)
        {
            Console.WriteLine($"Invalid number format: '{raw}'");
        }
    }
}
""", "Invalid number format: 'twenty-five'", 1),
                Example("Rounding vs Truncation (E-Commerce)", "E-commerce", "`Convert.ToInt32(9.6)` rounds vs `(int)9.6` truncates.", """
using System;

class Program
{
    static void Main()
    {
        double rating = 4.7;
        Console.WriteLine($"Convert (rounded): {Convert.ToInt32(rating)}");
        Console.WriteLine($"Cast (truncated) : {(int)rating}");
    }
}
""", "Convert (rounded): 5\nCast (truncated) : 4", 2),
                Example("All 5 Convert Methods Together (Production Style)", "Banking", "ToInt32, ToDouble, ToDecimal, ToString, ToBoolean showcase.", """
using System;

class Program
{
    static void Main()
    {
        int txCount = Convert.ToInt32("12");
        double rate = Convert.ToDouble("7.25");
        decimal amount = Convert.ToDecimal("15000.50");
        string label = Convert.ToString(txCount);
        bool active = Convert.ToBoolean("true");
        Console.WriteLine($"{label} txs | {rate}% | Rs. {amount:F2} | Active: {active}");
    }
}
""", "12 txs | 7.25% | Rs. 15000.50 | Active: True", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Convert Three Strings Using Convert Class", "`\"10\"` → `int`, `\"250.50\"` → `decimal`, aur `\"true\"` → `bool` convert karke exact print karein:\n`Qty: 10 | Price: 250.50 | Active: True`", """
using System;

class Program
{
    static void Main()
    {
        // Convert methods use karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        int qty = Convert.ToInt32("10");
        decimal price = Convert.ToDecimal("250.50");
        bool active = Convert.ToBoolean("true");
        Console.WriteLine($"Qty: {qty} | Price: {price:F2} | Active: {active}");
    }
}
""", "Qty: 10 | Price: 250.50 | Active: True", "`Convert.ToInt32`, `Convert.ToDecimal`, aur `Convert.ToBoolean` use karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`Convert.ToInt32((string?)null)` kya return karta hai?", "`Convert.ToInt32(null)` silently `0` return karta hai (unlike `int.Parse(null)` jo `ArgumentNullException` throw karta hai).", 1,
                    ("0", true), ("null", false), ("FormatException", false), ("ArgumentNullException", false)),
                Question("`Convert.ToInt32(4.8)` aur `(int)4.8` ke outputs kya hain?", "`Convert` round karta hai (`5`), explicit cast truncate karta hai (`4`).", 2,
                    ("5 aur 4", true), ("4 aur 4", false), ("5 aur 5", false), ("4 aur 5", false)),
                Question("`Convert.ToInt32(\"abc\")` kaunsa exception throw karta hai?", "Non-numeric text `FormatException` throw karta hai.", 3,
                    ("DivideByZeroException", false), ("FormatException", true), ("IndexOutOfRangeException", false), ("NullReferenceException", false))
            }
        },

        // ============================================================
        // LESSON 5: Parse() Method (DETAILED!)
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 5,
            Title = "Parse() Method",
            Slug = "csharp-parse-method",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 18,
            ShortSummary = "`int.Parse`, `double.Parse`, `decimal.Parse`, `bool.Parse`, `DateTime.Parse`, exceptions (`FormatException`, `OverflowException`, `ArgumentNullException`) aur culture basics!",
            LearningObjectivesJson = Json(new[]
            {
                "Saare core `Parse()` methods (`int`, `double`, `decimal`, `bool`, `DateTime`) use karna.",
                "Teeno major exceptions samajhna: `FormatException`, `OverflowException`, `ArgumentNullException`.",
                "Culture-dependent number/date parsing ka risk (`en-US` vs `en-IN` vs `de-DE`).",
                "Registration form example: why untrusted user input par `Parse()` risky hai aur kab `TryParse()` better hai."
            }),
            WhatIsConcept = "**`Parse()`** method har major C# value type (`int`, `double`, `decimal`, `bool`, `DateTime`) par available hota hai — ye ek **`string`** ko exact target type mein convert karta hai (assuming input valid hai!).",
            WhyWeNeedIt = "Jab string format **guaranteed valid** ho (jaise hardcoded config value, validated DB string, ya trusted internal format), `Parse()` clean, direct one-line conversion deta hai.",
            HinglishExplanation = "**Common `Parse()` Family:**\n- `int.Parse(\"25\")` → `25`\n- `double.Parse(\"12.5\")` → `12.5`\n- `decimal.Parse(\"1499.99\")` → `1499.99m`\n- `bool.Parse(\"true\")` → `true`\n- `DateTime.Parse(\"2026-12-27\")` → `DateTime` object\n\n**`Parse()` ke 3 Dangerous Exceptions:**\n1. **`FormatException`** — Jab text number na ho: `int.Parse(\"twenty five\")` ❌\n2. **`OverflowException`** — Jab number range se bada ho: `int.Parse(\"999999999999\")` ❌\n3. **`ArgumentNullException`** — Jab input `null` ho: `int.Parse(null!)` ❌ *(Compare: `Convert.ToInt32(null)` returns `0`!)*\n\n**Culture Alert!**\nUS/India mein `\"1,500.50\"` (comma = thousands, dot = decimal). Europe (`de-DE`) mein `\"1.500,50\"` (dot = thousands, comma = decimal)! Consistent API/file parsing ke liye **`CultureInfo.InvariantCulture`** use karna best practice hai.\n\n**Real Registration Form Warning:**\nSochiye user ne Age box mein `\"twenty five\"` type kiya aur Submit dabaya. Agar backend directly `int.Parse(ageInput)` karega to **HTTP 500 Internal Server Error crash** ho jaayega! Isliye untrusted user input par **`TryParse()`** (Lesson 6!) recommended hai!",
            EnglishTechnicalDefinition = "Type-specific `Parse(string)` methods convert a string representation directly to the target value type (`int`, `double`, `decimal`, `bool`, `DateTime`). They throw `FormatException` for invalid format, `OverflowException` for out-of-range values, and `ArgumentNullException` for `null` input.",
            SyntaxCode = """
int age = int.Parse("25");
double rate = double.Parse("7.5");
decimal price = decimal.Parse("1499.99", CultureInfo.InvariantCulture);
bool flag = bool.Parse("true");
DateTime dt = DateTime.Parse("2026-12-27", CultureInfo.InvariantCulture);
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        string ageInput = "25";
        int age = int.Parse(ageInput);

        Console.WriteLine(age);
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("string ageInput = \"25\";", "Valid numeric string input."),
                Line("int age = int.Parse(ageInput);", "String ko directly `int` mein parse karta hai."),
                Line("Console.WriteLine(age);", "`25` print hota hai.")
            }),
            ExpectedOutput = "25",
            HowItWorksInternally = "`int.Parse()` current thread ke `CultureInfo.CurrentCulture` ke rules se digits, sign, aur separators validate karta hai. Koi bhi invalid character par exception allocate aur throw karta hai — jo `TryParse()` ke mukable expensive hota hai.",
            AspNetCoreUsage = "Strictly trusted config strings ya invariant ISO dates mein `Parse(..., CultureInfo.InvariantCulture)` use karte hain; **HTTP request / user form input par `TryParse()` ya model binding**!",
            AspNetCoreCodeExample = """
decimal rate = decimal.Parse(config["TaxRate"]!, CultureInfo.InvariantCulture);
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Untrusted user input par direct `int.Parse()`", "int age = int.Parse(userInput); // crashes on \"twenty five\"!", "if (int.TryParse(userInput, out int age)) { ... }", "Form input par `Parse()` `FormatException` dekar crash kar sakta hai."),
                Mistake("`null` input ignore karna", "int.Parse(null!); // ArgumentNullException!", "if (int.TryParse(input, out int n)) { ... }", "`Parse()` `null` ko `0` nahi banata — exception throw karta hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Internal/guaranteed valid format → `Parse(..., CultureInfo.InvariantCulture)` ok hai.",
                "User input / query string / external CSV → **ALWAYS `TryParse()`** (Lesson 6).",
                "Cross-machine numeric/date strings mein `CultureInfo.InvariantCulture` explicitly pass karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`\"twenty five\"` → `FormatException`.",
                "`\"999999999999\"` → `OverflowException`.",
                "`null` → `ArgumentNullException`.",
                "Prefer `CultureInfo.InvariantCulture` for APIs/files."
            }),
            Summary = "`Parse()` valid strings ko cleanly target types mein convert karta hai, par invalid/null/out-of-range input par exceptions throw karta hai — untrusted input ke liye `TryParse()` seekhein next!",
            StarterPlaygroundCode = """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        Console.WriteLine($"int     : {int.Parse("42")}");
        Console.WriteLine($"double  : {double.Parse("12.5", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"decimal : {decimal.Parse("1999.99", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"bool    : {bool.Parse("true")}");
        Console.WriteLine($"Date    : {DateTime.Parse("2026-12-27", CultureInfo.InvariantCulture):yyyy-MM-dd}");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Registration Form Risk (FormatException)", "Employee Management", "User ne `\"twenty five\"` type kiya — `int.Parse()` ne `FormatException` throw kiya!", """
using System;

class Program
{
    static void Main()
    {
        string ageInput = "twenty five";
        try
        {
            int age = int.Parse(ageInput);
            Console.WriteLine($"Registered Age: {age}");
        }
        catch (FormatException)
        {
            Console.WriteLine("FormatException: 'twenty five' is not a valid integer!");
        }
    }
}
""", "FormatException: 'twenty five' is not a valid integer!", 1),
                Example("OverflowException & ArgumentNullException", "Banking", "Range overflow aur null input ke exact exceptions demonstrate karna.", """
using System;

class Program
{
    static void Main()
    {
        try { int x = int.Parse("999999999999"); }
        catch (OverflowException) { Console.WriteLine("Caught OverflowException!"); }

        try { int y = int.Parse((string)null!); }
        catch (ArgumentNullException) { Console.WriteLine("Caught ArgumentNullException!"); }
    }
}
""", "Caught OverflowException!\nCaught ArgumentNullException!", 2),
                Example("Culture-Safe Parsing (Production Style)", "E-commerce", "`CultureInfo.InvariantCulture` se predictable dot-decimal parsing.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        string priceText = "1499.95";
        decimal price = decimal.Parse(priceText, CultureInfo.InvariantCulture);
        DateTime orderDate = DateTime.Parse("2026-12-27", CultureInfo.InvariantCulture);
        Console.WriteLine($"Price: {price:F2} | Date: {orderDate:yyyy-MM-dd}");
    }
}
""", "Price: 1499.95 | Date: 2026-12-27", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Parse Valid Strings Safely", "`int.Parse(\"25\")`, `decimal.Parse(\"999.50\", CultureInfo.InvariantCulture)` aur `bool.Parse(\"true\")` use karke exact print karein:\n`Age: 25 | Price: 999.50 | Active: True`", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        // Parse methods use karein
    }
}
""", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        int age = int.Parse("25");
        decimal price = decimal.Parse("999.50", CultureInfo.InvariantCulture);
        bool active = bool.Parse("true");
        Console.WriteLine($"Age: {age} | Price: {price:F2} | Active: {active}");
    }
}
""", "Age: 25 | Price: 999.50 | Active: True", "`using System.Globalization;` already added hai — `:F2` formatting use karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`int.Parse(\"twenty five\");` kaunsa exception throw karta hai?", "Invalid numeric format par `FormatException` throw hota hai.", 1,
                    ("OverflowException", false), ("FormatException", true), ("ArgumentNullException", false), ("Returns 0", false)),
                Question("`int.Parse(\"999999999999\");` kaunsa exception throw karta hai?", "Value `int.MaxValue` (~2.14B) se badi hone par `OverflowException` throw hota hai.", 2,
                    ("FormatException", false), ("OverflowException", true), ("InvalidCastException", false), ("Returns -1", false)),
                Question("`int.Parse(null)` aur `Convert.ToInt32(null)` mein difference kya hai?", "`int.Parse(null)` `ArgumentNullException` throw karta hai; `Convert.ToInt32(null)` `0` return karta hai.", 3,
                    ("Parse throws ArgumentNullException; Convert returns 0", true), ("Dono 0 return karte hain", false), ("Dono FormatException throw karte hain", false), ("Koi farak nahi", false))
            }
        }
    };
}
