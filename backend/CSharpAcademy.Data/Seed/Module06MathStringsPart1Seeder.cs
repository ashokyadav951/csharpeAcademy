using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

/// <summary>
/// Module 06: Strings and Math — Part 1 (Lessons 1–6).
/// Covers C# Math (basics, rounding, practical utilities) and core C# Strings
/// (introduction &amp; immutability, concatenation, interpolation &amp; formatting).
/// Each lesson has 3 runnable examples, 1 graded exercise, and 3 balanced quiz questions.
/// All decimal/floating-point outputs use CultureInfo.InvariantCulture for locale independence.
/// </summary>
public static class Module06MathStringsPart1Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // 1. Introduction to C# Math
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 1,
            Title = "Introduction to C# Math",
            Slug = "csharp-math-basics",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 20,
            ShortSummary = "System.Math ke core helper methods — Max, Min, Abs, Sqrt, Pow aur constants PI/E ka practical use.",
            LearningObjectivesJson = Json(new[]
            {
                "Samajhna ki System.Math ek static class hai aur uske methods kaise call karte hain.",
                "Math.Max(), Math.Min(), Math.Abs(), Math.Sqrt() aur Math.Pow() ke return types aur real-world use cases seekhna.",
                "Math.PI aur Math.E constants ke saath locale-independent calculations likhna."
            }),
            WhatIsConcept = "`System.Math` C# ki built-in **static helper class** hai jo common mathematical operations (maximum, minimum, absolute value, square root, power, rounding, etc.) ke ready-made methods aur constants (`Math.PI`, `Math.E`) provide karti hai.",
            WhyWeNeedIt = "Real applications mein har baar manually `if (a > b)` ya loop likhkar power/square-root calculate karna error-prone aur slow hota hai. `System.Math` tested, readable aur fast methods deta hai.",
            HinglishExplanation = "Sochiye aapke paas ek **scientific calculator** hai jo hamesha ready rehta hai — aap `new Math()` nahi likhte, seedha `Math.Max(a, b)` call karte ho!\n\nC# ke most-used basic Math helpers:\n- **`Math.Max(a, b)`** → dono mein se bada value return karta hai.\n- **`Math.Min(a, b)`** → dono mein se chhota value return karta hai.\n- **`Math.Abs(x)`** → negative sign hata kar positive magnitude deta hai (e.g. `-450` → `450`).\n- **`Math.Sqrt(x)`** → square root return karta hai (hamesha `double`).\n- **`Math.Pow(x, y)`** → `x` ki power `y` return karta hai (hamesha `double`).\n- **`Math.PI`**, **`Math.E`** → ready-made `double` constants.\n\n**Note:** `Math.Max` aur `Math.Min` overloaded hain — `int` doge to `int`, `decimal` doge to `decimal`, `double` doge to `double` milega. Lekin `Math.Sqrt` aur `Math.Pow` hamesha `double` return karte hain!",
            EnglishTechnicalDefinition = "System.Math is a static utility class in the .NET base class library exposing deterministic constants (PI, E) and overloaded methods for common trigonometric, logarithmic, comparison, and algebraic operations.",
            SyntaxCode = """
int highest = Math.Max(100, 250);
int lowest = Math.Min(100, 250);
decimal diff = Math.Abs(-450.75m);
double root = Math.Sqrt(144);
double power = Math.Pow(2, 10);
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int priceA = 1299;
        int priceB = 999;

        int highest = Math.Max(priceA, priceB);
        int lowest = Math.Min(priceA, priceB);
        int gap = Math.Abs(priceB - priceA);

        Console.WriteLine($"Highest: {highest}");
        Console.WriteLine($"Lowest: {lowest}");
        Console.WriteLine($"Gap: {gap}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int priceA = 1299; int priceB = 999;", "Do product prices integer variables mein store kiye gaye."),
                Line("int highest = Math.Max(priceA, priceB);", "`Math.Max` dono values compare karke `1299` return karta hai."),
                Line("int lowest = Math.Min(priceA, priceB);", "`Math.Min` chhoti value `999` return karta hai."),
                Line("int gap = Math.Abs(priceB - priceA);", "`999 - 1299 = -300` ko `Math.Abs` positive `300` mein badal deta hai."),
                Line("Console.WriteLine($\"...\");", "Formatted summary console par print hota hai.")
            }),
            ExpectedOutput = "Highest: 1299\nLowest: 999\nGap: 300",
            HowItWorksInternally = "`Math` class `static` hai isliye iska object nahi banta. `Max`/`Min`/`Abs` type-specific overloads ke saath compile-time par bind hote hain, aur `Sqrt`/`Pow` IEEE-754 `double` precision par hardware/runtime instructions use karke execute hote hain.",
            AspNetCoreUsage = "ASP.NET Core APIs mein dynamic pricing bounds, warehouse metrics, dashboard KPIs, aur transaction discrepancy checks (`Math.Abs(expected - received)`) likhne ke liye `System.Math` directly use hota hai.",
            AspNetCoreCodeExample = """
decimal discrepancy = Math.Abs(order.ExpectedAmount - payment.PaidAmount);
bool isWithinTolerance = discrepancy <= 0.01m;
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Math ka object banane ki koshish karna", "Math m = new Math();\nConsole.WriteLine(m.Max(2, 5));", "Console.WriteLine(Math.Max(2, 5));", "`System.Math` ek static class hai; `new Math()` compiler error (CS0712) deta hai."),
                Mistake("Math.Pow ka result seedha int mein rakhna", "int square = Math.Pow(5, 2);", "int square = (int)Math.Pow(5, 2);", "`Math.Pow` aur `Math.Sqrt` hamesha `double` return karte hain; `int` ke liye explicit cast ya `5 * 5` use karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Simple square/cube (`x * x`) ke liye `Math.Pow(x, 2)` se faster aur exact integer multiplication prefer karein.",
                "Financial variance checks mein `decimal` overload (`Math.Abs(decimal)`) use karein, `double` nahi.",
                "Decimal/double output print karte waqt `CultureInfo.InvariantCulture` ya explicit format specifier use karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Math is static → no `new Math()`.",
                "Sqrt & Pow always return `double`.",
                "Max, Min, Abs support `int`, `long`, `double`, and `decimal` overloads."
            }),
            Summary = "`System.Math` clean, tested mathematical helpers deta hai jo calculations aur comparisons ko readable aur bug-free banate hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int priceA = 1299;
        int priceB = 999;

        Console.WriteLine($"Highest: {Math.Max(priceA, priceB)}");
        Console.WriteLine($"Lowest: {Math.Min(priceA, priceB)}");
        Console.WriteLine($"Gap: {Math.Abs(priceB - priceA)}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("E-commerce Price Comparison", "E-commerce", "Do vendor quotes mein se best (lowest) aur highest price aur unka gap nikalna.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal vendorA = 2499.50m;
        decimal vendorB = 2299.00m;

        decimal bestPrice = Math.Min(vendorA, vendorB);
        decimal maxPrice = Math.Max(vendorA, vendorB);
        decimal saving = Math.Abs(vendorA - vendorB);

        Console.WriteLine(bestPrice.ToString("F2", CultureInfo.InvariantCulture));
        Console.WriteLine(maxPrice.ToString("F2", CultureInfo.InvariantCulture));
        Console.WriteLine(saving.ToString("F2", CultureInfo.InvariantCulture));
    }
}
""", "2299.00\n2499.50\n200.50", 1, true),
                Example("Banking Balance Variance", "Banking", "Expected aur actual ledger balance ka unsigned difference `Math.Abs` se check karna.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal expectedBalance = 15000.00m;
        decimal actualBalance = 14825.50m;

        decimal difference = Math.Abs(actualBalance - expectedBalance);
        Console.WriteLine($"Discrepancy: {difference.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""", "Discrepancy: 174.50", 2, true),
                Example("Warehouse Floor Diagonal (Pow & Sqrt)", "Inventory Management", "Rectangular storage bay ka area aur diagonal distance `Math.Pow` aur `Math.Sqrt` se calculate karna.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        double length = 3.0;
        double width = 4.0;

        double diagonal = Math.Sqrt(Math.Pow(length, 2) + Math.Pow(width, 2));
        Console.WriteLine($"Diagonal: {diagonal.ToString("F1", CultureInfo.InvariantCulture)}m");
    }
}
""", "Diagonal: 5.0m", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Price & Variance Calculator",
                    "Do supplier prices `850` aur `920` diye hain. `Math.Max`, `Math.Min`, aur `Math.Abs(supplierA - supplierB)` use karke exact 3 lines print karein:\n`Max: 920`\n`Min: 850`\n`Variance: 70`",
                    """
using System;

class Program
{
    static void Main()
    {
        int supplierA = 850;
        int supplierB = 920;

        // Max, Min aur Variance calculate karke print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int supplierA = 850;
        int supplierB = 920;

        Console.WriteLine($"Max: {Math.Max(supplierA, supplierB)}");
        Console.WriteLine($"Min: {Math.Min(supplierA, supplierB)}");
        Console.WriteLine($"Variance: {Math.Abs(supplierA - supplierB)}");
    }
}
""",
                    "Max: 920\nMin: 850\nVariance: 70",
                    "`Math.Max(supplierA, supplierB)`, `Math.Min(...)` aur `Math.Abs(supplierA - supplierB)` ko string interpolation ke saath print karein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 1
                Question("`Math.Pow(2, 3)` aur `Math.Sqrt(16)` ka return type C# mein kya hota hai?",
                    "Dono methods hamesha IEEE-754 `double` return karte hain, chahe arguments `int` kyun na hon.",
                    1,
                    ("double", true),
                    ("int", false),
                    ("decimal", false),
                    ("float", false)),
                // Pos 2
                QuestionWithCode("Is code ka output kya hoga?",
                    "Console.WriteLine(Math.Abs(-42.5m));",
                    "`Math.Abs` negative sign hata kar positive magnitude `42.5` return karta hai.",
                    2,
                    ("-42.5", false),
                    ("42.5", true),
                    ("43", false),
                    ("Compilation error", false)),
                // Pos 3
                Question("`System.Math` ke baare mein kaunsa statement sahi hai?",
                    "`Math` ek static class hai, isliye iska object (`new Math()`) nahi banaya ja sakta.",
                    3,
                    ("Ise use karne se pehle `new Math()` likhna zaroori hai", false),
                    ("Yeh sirf integers par kaam karta hai", false),
                    ("Yeh static class hai aur iske methods seedha class name se call hote hain", true),
                    ("Isme sirf `Max` aur `Min` methods hain", false))
            }
        },

        // ============================================================
        // 2. Rounding Methods
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 2,
            Title = "Rounding Methods",
            Slug = "csharp-math-rounding",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 25,
            ShortSummary = "Math.Round (Banker's vs AwayFromZero), Ceiling, Floor aur Truncate ke saath financial aur inventory rounding.",
            LearningObjectivesJson = Json(new[]
            {
                "Math.Round() mein default `MidpointRounding.ToEven` (Banker's rounding) aur `AwayFromZero` ka difference samajhna.",
                "Math.Ceiling(), Math.Floor() aur Math.Truncate() ko positive aur negative numbers par accurately apply karna.",
                "Banking, E-commerce aur Payroll scenarios mein sahi rounding strategy choose karna."
            }),
            WhatIsConcept = "Rounding methods decimal/floating-point values ko integer ya fixed decimal places tak adjust karte hain. C# mein 4 core methods hain: `Math.Round`, `Math.Ceiling`, `Math.Floor`, aur `Math.Truncate`.",
            WhyWeNeedIt = "Real billing mein paisa 2 decimal places mein dikhta hai, shipping boxes hamesha whole number (upward) mein hote hain, aur completed work hours downward count hote hain. Galat rounding mode se financial mismatch aa sakta hai.",
            HinglishExplanation = "Rounding mein beginners sabse bada surprise `Math.Round(2.5)` par dekhte hain!\n\nDefault rule C# mein **Banker's Rounding (`MidpointRounding.ToEven`)** hai:\n- `Math.Round(2.5)` → **`2`** (closest even)\n- `Math.Round(3.5)` → **`4`** (closest even)\n- Agar school/billing style rounding chahiye (`.5` hamesha upar), to explicitly **`MidpointRounding.AwayFromZero`** pass karein!\n\nBaaki 3 methods:\n- **`Math.Ceiling(x)`** → hamesha **upar** (towards `+∞`), e.g. `4.1` → `5`, `-4.1` → `-4`.\n- **`Math.Floor(x)`** → hamesha **neeche** (towards `-∞`), e.g. `4.9` → `4`, `-4.1` → `-5`.\n- **`Math.Truncate(x)`** → fractional part **seedha kaat deta hai** (towards `0`), e.g. `4.9` → `4`, `-4.9` → `-4`.",
            EnglishTechnicalDefinition = "C# rounding operations follow IEEE-754 rules via Math.Round (defaulting to MidpointRounding.ToEven), Math.Ceiling (least integer ≥ x), Math.Floor (greatest integer ≤ x), and Math.Truncate (integral part toward zero).",
            SyntaxCode = """
decimal r1 = Math.Round(2.5m);                                  // 2 (ToEven)
decimal r2 = Math.Round(2.5m, MidpointRounding.AwayFromZero);   // 3
decimal r3 = Math.Round(12.345m, 2, MidpointRounding.AwayFromZero); // 12.35
double up = Math.Ceiling(4.1);                                  // 5
double down = Math.Floor(4.9);                                  // 4
double cut = Math.Truncate(-4.9);                               // -4
""",
            BasicExampleCode = """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal gst = Math.Round(125.555m, 2, MidpointRounding.AwayFromZero);
        double boxes = Math.Ceiling(23.0 / 6.0);
        double floorNeg = Math.Floor(-3.7);
        double truncNeg = Math.Truncate(-3.7);

        Console.WriteLine($"GST: {gst.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Boxes: {boxes.ToString("F0", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Floor(-3.7): {floorNeg.ToString("F0", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Truncate(-3.7): {truncNeg.ToString("F0", CultureInfo.InvariantCulture)}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("Math.Round(125.555m, 2, MidpointRounding.AwayFromZero);", "2 decimal places tak commercial rounding: `125.56`."),
                Line("Math.Ceiling(23.0 / 6.0);", "`3.833...` items ke liye `4` full boxes chahiye (upar round)."),
                Line("Math.Floor(-3.7);", "Negative number ko aur neeche (`-4`) le jata hai."),
                Line("Math.Truncate(-3.7);", "Sirf `.7` drop karta hai, result `-3` milta hai.")
            }),
            ExpectedOutput = "GST: 125.56\nBoxes: 4\nFloor(-3.7): -4\nTruncate(-3.7): -3",
            HowItWorksInternally = "Banker's rounding (`ToEven`) long series of transactions mein statistical bias kam karta hai (halves half-time up aur half-time down). Commercial invoices mein business rules aksar `AwayFromZero` define karte hain. `decimal` overloads exact base-10 rounding perform karte hain.",
            AspNetCoreUsage = "ASP.NET Core invoice services aur EMI calculators mein business-approved `MidpointRounding` mode explicitly pass karna zaroori hota hai taaki GST/subtotal totals audit ke saath match karein.",
            AspNetCoreCodeExample = """
decimal tax = Math.Round(subtotal * taxRate, 2, MidpointRounding.AwayFromZero);
decimal grandTotal = subtotal + tax;
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Integer division karke Ceiling call karna", "double boxes = Math.Ceiling(23 / 6);", "double boxes = Math.Ceiling(23.0 / 6);", "`23 / 6` pehle integer `3` ban jata hai, phir `Ceiling(3)` = `3` milta hai jo galat hai!"),
                Mistake("Negative numbers par Floor aur Truncate ko same samajhna", "double a = Math.Floor(-2.3); // Expecting -2", "double a = Math.Truncate(-2.3); // -2\ndouble b = Math.Floor(-2.3); // -3", "`Floor` negative infinity ki taraf jata hai (`-3`), jabki `Truncate` zero ki taraf (`-2`).")
            }),
            BestPracticesJson = Json(new[]
            {
                "Financial rounding mein hamesha `decimal` + explicit `MidpointRounding` pass karein.",
                "Ceiling se pehle integer operands mein se kam se kam ek ko `double` ya `decimal` banayein.",
                "Business rule document karein: kab tax line-by-line round hoga aur kab invoice total par."
            }),
            QuickNotesJson = Json(new[]
            {
                "Default `Math.Round(x)` uses `MidpointRounding.ToEven`.",
                "Use `AwayFromZero` for school/invoice half-up rounding.",
                "`Floor(-3.7) == -4`, `Truncate(-3.7) == -3`."
            }),
            Summary = "Sahi rounding method aur midpoint rule choose karna billing accuracy, packaging calculations aur payroll bugs prevent karta hai.",
            StarterPlaygroundCode = """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        Console.WriteLine(Math.Round(2.5m));
        Console.WriteLine(Math.Round(2.5m, MidpointRounding.AwayFromZero));
        Console.WriteLine(Math.Ceiling(10.0 / 4.0).ToString("F0", CultureInfo.InvariantCulture));
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Banking EMI & Interest Rounding", "Banking", "Default Banker's rounding (`ToEven`) aur commercial rounding (`AwayFromZero`) ka side-by-side comparison.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal interestA = 100.125m;
        decimal interestB = 100.135m;

        decimal toEvenA = Math.Round(interestA, 2, MidpointRounding.ToEven);
        decimal toEvenB = Math.Round(interestB, 2, MidpointRounding.ToEven);
        decimal awayA = Math.Round(interestA, 2, MidpointRounding.AwayFromZero);

        Console.WriteLine($"ToEven 125: {toEvenA.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"ToEven 135: {toEvenB.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"AwayFromZero 125: {awayA.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""", "ToEven 125: 100.12\nToEven 135: 100.14\nAwayFromZero 125: 100.13", 1, true),
                Example("E-commerce Shipping Boxes (Ceiling)", "E-commerce", "Order items ko fixed box capacity mein pack karne ke liye required boxes calculate karna.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        int totalItems = 19;
        int boxCapacity = 5;

        int requiredBoxes = (int)Math.Ceiling((double)totalItems / boxCapacity);
        Console.WriteLine($"Required Boxes: {requiredBoxes}");
    }
}
""", "Required Boxes: 4", 2, true),
                Example("Payroll Completed Hours (Floor & Truncate)", "Employee Management", "Worked hours aur negative adjustment value par `Floor` vs `Truncate` difference.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        double workedHours = 7.85;
        double adjustment = -1.75;

        Console.WriteLine($"Payable Hours: {Math.Floor(workedHours).ToString("F0", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Floor Adj: {Math.Floor(adjustment).ToString("F0", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Trunc Adj: {Math.Truncate(adjustment).ToString("F0", CultureInfo.InvariantCulture)}");
    }
}
""", "Payable Hours: 7\nFloor Adj: -2\nTrunc Adj: -1", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Invoice Tax & Packaging Boxes",
                    "Subtotal `999.75m` par `18%` GST calculate karke `Math.Round(..., 2, MidpointRounding.AwayFromZero)` se round karein (InvariantCulture F2). Saath hi `25` items ko `8` items per box ke hisaab se pack karne ke liye `Math.Ceiling` se required boxes print karein.\nExpected output:\n`GST: 179.96`\n`Boxes: 4`",
                    """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal subtotal = 999.75m;
        decimal gstRate = 0.18m;
        int items = 25;
        int perBox = 8;

        // GST aur Boxes calculate karke print karein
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
        decimal subtotal = 999.75m;
        decimal gstRate = 0.18m;
        int items = 25;
        int perBox = 8;

        decimal gst = Math.Round(subtotal * gstRate, 2, MidpointRounding.AwayFromZero);
        int boxes = (int)Math.Ceiling((double)items / perBox);

        Console.WriteLine($"GST: {gst.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Boxes: {boxes}");
    }
}
""",
                    "GST: 179.96\nBoxes: 4",
                    "Division se pehle `(double)items / perBox` cast karein aur `MidpointRounding.AwayFromZero` pass karein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 4
                QuestionWithCode("Default C# `Math.Round` ke saath iska output kya hoga?",
                    "Console.WriteLine($\"{Math.Round(2.5)}, {Math.Round(3.5)}\");",
                    "Default mode `MidpointRounding.ToEven` (Banker's rounding) hai, isliye `2.5` → `2` aur `3.5` → `4`.",
                    1,
                    ("3, 4", false),
                    ("2, 3", false),
                    ("3, 3", false),
                    ("2, 4", true)),
                // Pos 1
                Question("`Math.Floor(-3.7)` aur `Math.Truncate(-3.7)` ke exact values kya honge?",
                    "`Floor` neeche `-∞` ki taraf (`-4`) round karta hai, aur `Truncate` fractional part drop karke zero ki taraf (`-3`).",
                    2,
                    ("Floor = -4, Truncate = -3", true),
                    ("Floor = -3, Truncate = -4", false),
                    ("Dono -3", false),
                    ("Dono -4", false)),
                // Pos 2
                Question("`23` products ko `6` per box pack karne ke liye `Math.Ceiling(23 / 6)` `3` kyun dega?",
                    "`23 / 6` pehle integer division se `3` ban jata hai; `Ceiling` call hone se pehle decimal lose ho chuka hota hai.",
                    3,
                    ("Math.Ceiling sirf negative numbers ke liye hai", false),
                    ("Kyunki `23 / 6` integer division karke `3` bana deta hai", true),
                    ("Kyunki `Ceiling` niche round karta hai", false),
                    ("Box capacity 6 se kam honi chahiye", false))
            }
        },

        // ============================================================
        // 3. Practical Math Utilities
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 3,
            Title = "Practical Math Utilities",
            Slug = "csharp-math-practical-utilities",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 25,
            ShortSummary = "Math.Clamp, Math.Sign, Math.DivRem aur Random.Shared ke safe practical patterns aur security notes.",
            LearningObjectivesJson = Json(new[]
            {
                "Math.Clamp() se user input ya percentages ko safe min–max range mein bound karna.",
                "Math.DivRem() se ek hi call mein quotient aur remainder nikalna aur Math.Sign() se trend check karna.",
                "Random.Shared ka safe demo usage aur cryptographic OTP/password ke liye RandomNumberGenerator ka difference samajhna."
            }),
            WhatIsConcept = "Basic arithmetic ke alawa modern .NET mein `Math.Clamp`, `Math.Sign`, `Math.DivRem`, aur `Random.Shared` everyday engineering problems ko 1 clean line mein solve karte hain.",
            WhyWeNeedIt = "Marks ko `0–100` mein restrict karna, carton packing mein full boxes + leftover items nikalna, discount ko `50%` cap karna, ya demo test data generate karna — ye sab production code mein roz aate hain.",
            HinglishExplanation = "Modern C# utilities aapke verbose `if/else` blocks ko super clean bana deti hain:\n- **`Math.Clamp(value, min, max)`** → value ko range mein bandhta hai. Agar `125` pass karo aur range `0–100` ho, to **`100`** milega.\n- **`Math.Sign(x)`** → `-1` (negative), `0` (zero), ya `1` (positive) batata hai — profit/loss trend checks ke liye handy.\n- **`Math.DivRem(a, b)`** → ek hi step mein `(Quotient, Remainder)` tuple return karta hai!\n- **`Random.Shared`** → thread-safe non-cryptographic random values (games, test data, sample codes).\n\n**Security Warning:** Real banking **OTP, password reset token, ya session key** ke liye `Random.Shared` **kabhi use mat karein** — uske liye `System.Security.Cryptography.RandomNumberGenerator` use hota hai!",
            EnglishTechnicalDefinition = "Math.Clamp enforces inclusive bounds, Math.Sign returns {-1, 0, 1} indicating value polarity, Math.DivRem computes integer quotient and remainder in one operation, and Random.Shared offers a thread-safe PRNG suitable only for non-security scenarios.",
            SyntaxCode = """
int validMarks = Math.Clamp(115, 0, 100);       // 100
int trend = Math.Sign(-250);                    // -1
var (cartons, leftover) = Math.DivRem(53, 12);  // (4, 5)
int dice = Random.Shared.Next(1, 7);            // 1..6
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int rawScore = 112;
        int finalScore = Math.Clamp(rawScore, 0, 100);

        int profitDelta = -4500;
        int direction = Math.Sign(profitDelta);

        var (fullCartons, remainingUnits) = Math.DivRem(50, 12);

        Console.WriteLine($"Final Score: {finalScore}");
        Console.WriteLine($"Trend Sign: {direction}");
        Console.WriteLine($"Cartons: {fullCartons}, Remaining: {remainingUnits}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int finalScore = Math.Clamp(rawScore, 0, 100);", "`112` max limit `100` se upar hai, isliye `100` return hota hai."),
                Line("int direction = Math.Sign(profitDelta);", "Negative value `-4500` ke liye `-1` return hota hai."),
                Line("var (fullCartons, remainingUnits) = Math.DivRem(50, 12);", "`50 / 12` = `4` cartons aur `2` leftover units ek hi call mein.")
            }),
            ExpectedOutput = "Final Score: 100\nTrend Sign: -1\nCartons: 4, Remaining: 2",
            HowItWorksInternally = "`Math.Clamp` internally min/max comparison karke bounds enforce karta hai (agar `min > max` ho to `ArgumentException` throw karta hai). `Math.DivRem` modern CPU instruction use karke single division mein quotient aur remainder dono nikalta hai.",
            AspNetCoreUsage = "ASP.NET Core pagination endpoints mein `pageSize` ko safe limits mein rakhne ke liye `Math.Clamp(pageSize, 1, 100)` aur secure tokens ke liye `RandomNumberGenerator.GetInt32` use kiya jata hai.",
            AspNetCoreCodeExample = """
int safePageSize = Math.Clamp(query.PageSize, 1, 100);
int safePage = Math.Max(query.Page, 1);
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Security OTP ke liye Random.Shared use karna", "int otp = Random.Shared.Next(100000, 999999);", "int otp = System.Security.Cryptography.RandomNumberGenerator.GetInt32(100000, 1000000);", "`Random` predictable PRNG hai; real OTPs/tokens ke liye `RandomNumberGenerator` zaroori hai."),
                Mistake("Math.Clamp mein min aur max ulta pass karna", "int x = Math.Clamp(50, 100, 0);", "int x = Math.Clamp(50, 0, 100);", "`min > max` hone par runtime par `ArgumentException` throw hota hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "API query parameters (`pageSize`, `discountPercent`) ko business range mein rakhne ke liye `Math.Clamp` lagayein.",
                "Loop mein `new Random()` baar-baar create mat karein; non-crypto cases mein `Random.Shared` use karein.",
                "Production OTP/keys ke liye hamesha `RandomNumberGenerator` use karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`Math.Clamp(value, min, max)` requires `min <= max`.",
                "`Math.DivRem(50, 12)` returns tuple `(4, 2)`.",
                "Never use `Random.Shared` for passwords or real OTPs."
            }),
            Summary = "`Clamp`, `Sign`, aur `DivRem` defensive validation aur inventory math ko concise banate hain, jabki security-sensitive randomness ke liye `RandomNumberGenerator` mandatory hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        var (boxes, leftover) = Math.DivRem(29, 6);
        Console.WriteLine($"Boxes: {boxes}, Leftover: {leftover}");
        Console.WriteLine($"Clamped: {Math.Clamp(150, 0, 100)}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Student Marks Clamping", "Student Management", "Bonus marks add karne ke baad score ko `0` se `100` ke beech clamp karna.", """
using System;

class Program
{
    static void Main()
    {
        int marks = 94;
        int bonus = 10;
        int cappedMarks = Math.Clamp(marks + bonus, 0, 100);
        int floorMarks = Math.Clamp(-5, 0, 100);

        Console.WriteLine($"Capped: {cappedMarks}");
        Console.WriteLine($"Negative Fixed: {floorMarks}");
    }
}
""", "Capped: 100\nNegative Fixed: 0", 1, true),
                Example("Inventory Carton Packer (DivRem)", "Inventory Management", "Warehouse stock ko full cartons aur remaining loose units mein baantna.", """
using System;

class Program
{
    static void Main()
    {
        int totalUnits = 137;
        int unitsPerCarton = 20;

        var (cartons, looseUnits) = Math.DivRem(totalUnits, unitsPerCarton);
        Console.WriteLine($"Full Cartons: {cartons}");
        Console.WriteLine($"Loose Units: {looseUnits}");
    }
}
""", "Full Cartons: 6\nLoose Units: 17", 2, true),
                Example("Discount Cap & Deterministic Check", "E-commerce", "Promo discount percentage ko `0–50%` cap karna aur net revenue trend sign check karna.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal requestedDiscount = 65m;
        decimal appliedDiscount = Math.Clamp(requestedDiscount, 0m, 50m);
        decimal profitChange = -120.50m;

        Console.WriteLine($"Applied Discount: {appliedDiscount.ToString("F0", CultureInfo.InvariantCulture)}%");
        Console.WriteLine($"Profit Direction: {Math.Sign(profitChange)}");
    }
}
""", "Applied Discount: 50%\nProfit Direction: -1", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Warehouse Carton Packer",
                    "`totalItems = 75`, `perCarton = 12` aur `requestedDiscount = 80` diye hain. `Math.DivRem` se full cartons aur leftover nikalo, aur `Math.Clamp` se discount ko `0` aur `40` ke beech bound karo.\nExpected output:\n`Cartons: 6`\n`Leftover: 3`\n`Discount: 40%`",
                    """
using System;

class Program
{
    static void Main()
    {
        int totalItems = 75;
        int perCarton = 12;
        int requestedDiscount = 80;

        // DivRem aur Clamp use karke exact 3 lines print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int totalItems = 75;
        int perCarton = 12;
        int requestedDiscount = 80;

        var (cartons, leftover) = Math.DivRem(totalItems, perCarton);
        int safeDiscount = Math.Clamp(requestedDiscount, 0, 40);

        Console.WriteLine($"Cartons: {cartons}");
        Console.WriteLine($"Leftover: {leftover}");
        Console.WriteLine($"Discount: {safeDiscount}%");
    }
}
""",
                    "Cartons: 6\nLeftover: 3\nDiscount: 40%",
                    "`var (cartons, leftover) = Math.DivRem(totalItems, perCarton);` aur `Math.Clamp(requestedDiscount, 0, 40)` use karein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 3
                QuestionWithCode("Is expression ka output kya hoga?",
                    "Console.WriteLine(Math.Clamp(-12, 0, 100));",
                    "`-12` minimum bound `0` se chhota hai, isliye `Math.Clamp` `0` return karta hai.",
                    1,
                    ("-12", false),
                    ("100", false),
                    ("0", true),
                    ("ArgumentException", false)),
                // Pos 4
                Question("`Math.DivRem(25, 4)` kya return karta hai?",
                    "`25 = 4 * 6 + 1`, isliye tuple `(Quotient: 6, Remainder: 1)` return hota hai.",
                    2,
                    ("(6, 0)", false),
                    ("(4, 1)", false),
                    ("(1, 6)", false),
                    ("(6, 1)", true)),
                // Pos 1
                Question("Production banking OTP ya password reset token generate karne ke liye kaunsi class use karni chahiye?",
                    "`Random.Shared` cryptographically secure nahi hota; security tokens ke liye `RandomNumberGenerator` use karein.",
                    3,
                    ("RandomNumberGenerator (System.Security.Cryptography)", true),
                    ("Random.Shared", false),
                    ("new Random(DateTime.Now.Millisecond)", false),
                    ("Math.Abs(Guid.GetHashCode())", false))
            }
        },

        // ============================================================
        // 4. Introduction to C# Strings & Immutability
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 4,
            Title = "Introduction to C# Strings & Immutability",
            Slug = "csharp-strings-introduction",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 20,
            ShortSummary = "String fundamentals, Length, null/empty/whitespace checks aur immutability ka crystal-clear concept.",
            LearningObjectivesJson = Json(new[]
            {
                "String declaration, `.Length`, `\"\"`, `string.Empty` aur `null` mein difference samajhna.",
                "`string.IsNullOrEmpty()` aur `string.IsNullOrWhiteSpace()` ko real form validation mein use karna.",
                "Samajhna ki C# strings immutable kyun hain aur modify operations naya string kyun banate hain."
            }),
            WhatIsConcept = "C# mein `string` UTF-16 characters ki **immutable reference-type sequence** hai jo names, emails, addresses, JSON payloads aur UI text store karne ke liye use hoti hai.",
            WhyWeNeedIt = "Har application input (login email, employee name, SKU code) string ke roop mein aata hai. Agar null/whitespace checks aur immutability nahi samjhoge to `NullReferenceException` aur silent bugs (jaise `.ToUpper()` ka result assign na karna) aayenge.",
            HinglishExplanation = "String ko ek **printed card** samjho — us par jo likh diya, woh change nahi hota! Agar aap edit karte ho (`name.ToUpper()`), to C# ek **naya card** banata hai; purana card waisa hi rehta hai.\n\nImportant checks:\n- **`\"\"` / `string.Empty`** → khaali string, `Length == 0`.\n- **`\"   \"`** → sirf spaces, `Length == 3`.\n- **`null`** → koi string object hai hi nahi (ispar `.Length` call karoge to `NullReferenceException`!).\n- **`string.IsNullOrEmpty(s)`** → `null` ya `\"\"` ke liye `true`.\n- **`string.IsNullOrWhiteSpace(s)`** → `null`, `\"\"`, ya sirf spaces (`\"   \"`) sab ke liye `true` — user form validation ke liye **best choice**!",
            EnglishTechnicalDefinition = "System.String is an immutable reference type representing a sequential collection of System.Char (UTF-16 code units). Any transformation method returns a new string instance without mutating the original.",
            SyntaxCode = """
string name = "Aarav";
int len = name.Length;                      // 5
bool isBlank = string.IsNullOrWhiteSpace("   "); // true
string upper = name.ToUpperInvariant();     // naya string banega
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        string employeeName = "Priya";
        employeeName.ToUpperInvariant(); // return value ignore hua!

        Console.WriteLine($"Original: {employeeName}");
        Console.WriteLine($"Length: {employeeName.Length}");

        string updated = employeeName.ToUpperInvariant();
        Console.WriteLine($"Updated: {updated}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("employeeName.ToUpperInvariant();", "String immutable hai — yeh naya string return karta hai, `employeeName` ko change nahi karta!"),
                Line("Console.WriteLine($\"Original: {employeeName}\");", "Output abhi bhi `Priya` hi aata hai."),
                Line("string updated = employeeName.ToUpperInvariant();", "Returned naye string ko `updated` mein save karne par hi `PRIYA` milta hai.")
            }),
            ExpectedOutput = "Original: Priya\nLength: 5\nUpdated: PRIYA",
            HowItWorksInternally = "Immutability strings ko thread-safe, hash-table/dictionary key safe, aur string-interning friendly banati hai. Har concatenation ya `.Replace()` heap par naya `string` allocate karta hai.",
            AspNetCoreUsage = "ASP.NET Core controllers aur DTO validators mein `string.IsNullOrWhiteSpace` empty spaces wale invalid names/emails reject karne ke liye use hota hai.",
            AspNetCoreCodeExample = """
if (string.IsNullOrWhiteSpace(request.FullName))
{
    return BadRequest("Employee name cannot be blank.");
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Immutable method ka return value assign na karna", "string sku = \"abc-10\";\nsku.ToUpper();\nConsole.WriteLine(sku);", "string sku = \"abc-10\";\nsku = sku.ToUpperInvariant();\nConsole.WriteLine(sku);", "Return value capture nahi karoge to `sku` lowercase `abc-10` hi rahega."),
                Mistake("Spaces wale input ke liye IsNullOrEmpty use karna", "bool valid = !string.IsNullOrEmpty(\"   \"); // true (BUG!)", "bool valid = !string.IsNullOrWhiteSpace(\"   \"); // false", "Whitespace-only string ko `IsNullOrEmpty` non-empty maanta hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Form inputs validate karte waqt `IsNullOrWhiteSpace` ko prefer karein.",
                "Null string par `.Length` ya methods call karne se pehle null check lagayein.",
                "Case-insensitive normalization ke liye `ToUpperInvariant()` / `ToLowerInvariant()` use karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Strings are **immutable** — transformation methods return a new string.",
                "`\"   \"` → `IsNullOrEmpty` is `false`, `IsNullOrWhiteSpace` is `true`.",
                "`string.Empty` is preferred over magic empty literals when expressing intent."
            }),
            Summary = "String immutability aur null/whitespace guards har reliable C# aur ASP.NET Core input validation flow ka base hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        string input = "   ";
        Console.WriteLine($"IsNullOrEmpty: {string.IsNullOrEmpty(input)}");
        Console.WriteLine($"IsNullOrWhiteSpace: {string.IsNullOrWhiteSpace(input)}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Employee Name Guard", "Employee Management", "`null`, empty aur spaces-only employee names ko `IsNullOrWhiteSpace` se validate karna.", """
using System;

class Program
{
    static void Main()
    {
        string? name1 = null;
        string name2 = "   ";
        string name3 = "Rohan";

        Console.WriteLine(string.IsNullOrWhiteSpace(name1));
        Console.WriteLine(string.IsNullOrWhiteSpace(name2));
        Console.WriteLine(string.IsNullOrWhiteSpace(name3));
    }
}
""", "True\nTrue\nFalse", 1, true),
                Example("SKU Length Check", "E-commerce", "Product SKU empty na ho aur exact 8 characters ka ho, yeh check karna.", """
using System;

class Program
{
    static void Main()
    {
        string sku = "ELEC-101";
        bool isValid = !string.IsNullOrWhiteSpace(sku) && sku.Length == 8;

        Console.WriteLine($"SKU: {sku}");
        Console.WriteLine($"Length: {sku.Length}");
        Console.WriteLine($"Valid: {isValid}");
    }
}
""", "SKU: ELEC-101\nLength: 8\nValid: True", 2, true),
                Example("Student Input Immutability Demo", "Student Management", "Calling `ToUpperInvariant()` bina reassign kiye original string ko change nahi karta.", """
using System;

class Program
{
    static void Main()
    {
        string student = "ananya";
        string upperCopy = student.ToUpperInvariant();

        Console.WriteLine($"Original: {student}");
        Console.WriteLine($"Copy: {upperCopy}");
    }
}
""", "Original: ananya\nCopy: ANANYA", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Validate Employee Name & Length",
                    "`rawName = \"   \"` aur `validName = \"Neha\"` diye hain. Print karein:\n`Blank Check: True`\n`Valid Name: NEHA`\n`Length: 4`",
                    """
using System;

class Program
{
    static void Main()
    {
        string rawName = "   ";
        string validName = "Neha";

        // Print exact 3 lines using IsNullOrWhiteSpace, ToUpperInvariant, and Length
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        string rawName = "   ";
        string validName = "Neha";

        Console.WriteLine($"Blank Check: {string.IsNullOrWhiteSpace(rawName)}");
        Console.WriteLine($"Valid Name: {validName.ToUpperInvariant()}");
        Console.WriteLine($"Length: {validName.Length}");
    }
}
""",
                    "Blank Check: True\nValid Name: NEHA\nLength: 4",
                    "`string.IsNullOrWhiteSpace(rawName)`, `validName.ToUpperInvariant()` aur `validName.Length` use karein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 2
                QuestionWithCode("Is code ka output kya hoga?",
                    "string s = \"hello\";\ns.ToUpper();\nConsole.WriteLine(s);",
                    "Strings immutable hain. `s.ToUpper()` ka result assign nahi kiya gaya, isliye `s` abhi bhi `\"hello\"` hai.",
                    1,
                    ("HELLO", false),
                    ("hello", true),
                    ("Hello", false),
                    ("Compilation error", false)),
                // Pos 3
                Question("`string input = \"   \";` ke liye kaunsa check `true` return karega?",
                    "`IsNullOrWhiteSpace` null, empty aur whitespace-only teeno cases mein `true` return karta hai.",
                    2,
                    ("string.IsNullOrEmpty(input)", false),
                    ("input.Length == 0", false),
                    ("string.IsNullOrWhiteSpace(input)", true),
                    ("input == null", false)),
                // Pos 4
                Question("C# mein `string` kaisa type hai?",
                    "`string` ek immutable reference type hai.",
                    3,
                    ("Mutable value type", false),
                    ("Immutable value type", false),
                    ("Mutable reference type", false),
                    ("Immutable reference type", true))
            }
        },

        // ============================================================
        // 5. String Concatenation
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 5,
            Title = "String Concatenation",
            Slug = "csharp-string-concatenation",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 20,
            ShortSummary = "`+` operator, string.Concat(), string.Join() aur classic numeric-vs-string addition trap.",
            LearningObjectivesJson = Json(new[]
            {
                "`+` operator aur `string.Concat()` se strings jodna.",
                "Left-to-right evaluation rule (`5 + 5 + \"5\"` vs `\"5\" + 5 + 5`) samajhna.",
                "`string.Join()` se arrays/lists ko CSV ya delimiter-separated string mein convert karna."
            }),
            WhatIsConcept = "String concatenation ka matlab hai do ya zyada strings ko ek single string mein combine karna — using `+`, `string.Concat()`, ya `string.Join()`.",
            WhyWeNeedIt = "First aur last name se full name banana, product tags ko comma-separated display karna, ya log messages banana har application ka daily kaam hai.",
            HinglishExplanation = "Strings jodna aasan hai, par ek famous trap dhyaan rakho — **left-to-right evaluation**!\n- `10 + 20 + \" items\"` → pehle `10 + 20 = 30`, phir `\"30 items\"`.\n- `\"Total: \" + 10 + 20` → pehle `\"Total: 10\"`, phir **`\"Total: 1020\"`** (bug!) — fix: `\"Total: \" + (10 + 20)`.\n\n**3 ways to combine:**\n1. **`+` operator** → 2–3 short strings ke liye simple.\n2. **`string.Concat(a, b, c)`** → bina separator seedha jodta hai (null ko safely `\"\"` treat karta hai).\n3. **`string.Join(\", \", items)`** → delimiter ke saath collection/array jodta hai (last element ke baad extra comma nahi aata!).",
            EnglishTechnicalDefinition = "String concatenation combines string representations sequentially from left to right. string.Concat merges values without a delimiter, whereas string.Join inserts a specified separator only between elements.",
            SyntaxCode = """
string fullName = firstName + " " + lastName;
string code = string.Concat("EMP-", 101);
string tags = string.Join(", ", new[] { "C#", "SQL", "Angular" });
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        string first = "Aarav";
        string last = "Mehta";

        string fullName = string.Concat(first, " ", last);
        string csvTags = string.Join(", ", new[] { "Laptop", "Electronics", "Sale" });

        Console.WriteLine(fullName);
        Console.WriteLine(csvTags);
        Console.WriteLine("Sum Bug: " + 10 + 20);
        Console.WriteLine("Sum Fixed: " + (10 + 20));
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("string.Concat(first, \" \", last);", "Teeno parts ko ek single string mein combine karta hai."),
                Line("string.Join(\", \", new[] { ... });", "Array elements ke beech `\", \"` lagata hai — end mein trailing comma nahi."),
                Line("\"Sum Bug: \" + 10 + 20", "Left-to-right string concat ki wajah se `\"Sum Bug: 1020\"` banta hai."),
                Line("\"Sum Fixed: \" + (10 + 20)", "Parentheses ki wajah se pehle addition `30` hota hai.")
            }),
            ExpectedOutput = "Aarav Mehta\nLaptop, Electronics, Sale\nSum Bug: 1020\nSum Fixed: 30",
            HowItWorksInternally = "Constant strings compiler compile-time par merge kar deta hai. Runtime `string.Concat(a, b, c)` exact final length calculate karke ek hi allocation karta hai; lekin loop ke andar `+=` O(n²) allocations karta hai (isliye loops mein `StringBuilder` use karein).",
            AspNetCoreUsage = "ASP.NET Core APIs mein filter summaries, CSV exports aur validation error messages combine karne ke liye `string.Join(\"; \", errors)` bahut commonly use hota hai.",
            AspNetCoreCodeExample = """
string errorSummary = string.Join("; ", modelStateErrors);
return BadRequest(new { Message = errorSummary });
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Parentheses bhool kar number + string mix karna", "Console.WriteLine(\"Total: \" + 50 + 25);", "Console.WriteLine(\"Total: \" + (50 + 25));", "Left-to-right evaluation `\"Total: 5025\"` bana deta hai."),
                Mistake("Manual loop se comma-separated string banana", "string csv = \"\";\nforeach (var t in tags) csv += t + \", \";", "string csv = string.Join(\", \", tags);", "`string.Join` clean hai, trailing comma nahi chhodta, aur faster bhi hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Arrays/lists ko separator se jodna ho to hamesha `string.Join` use karein.",
                "Readable output formatting ke liye `+` se zyada string interpolation `$\"...\"` prefer karein.",
                "Loops mein repeated `+=` avoid karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`\"10\" + 5` = `\"105\"` (string concat).",
                "`5 + 5 + \"5\"` = `\"105\"` (left-to-right).",
                "`string.Join` avoids trailing separators automatically."
            }),
            Summary = "Simple jodna ho to `+`/`Concat`, list/CSV banana ho to `string.Join`, aur number addition ko hamesha parentheses se protect karein.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        string[] skills = { "C#", "ASP.NET Core", "SQL" };
        Console.WriteLine(string.Join(" | ", skills));
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Employee Full Name & Code", "Employee Management", "`string.Concat` se full name aur employee badge code banana.", """
using System;

class Program
{
    static void Main()
    {
        string first = "Kiran";
        string last = "Patel";
        int id = 204;

        string fullName = string.Concat(first, " ", last);
        string badge = string.Concat("EMP-", id);

        Console.WriteLine($"{badge}: {fullName}");
    }
}
""", "EMP-204: Kiran Patel", 1, true),
                Example("E-commerce Order Tags CSV", "E-commerce", "Order tags array ko `string.Join` se clean CSV string mein convert karna.", """
using System;

class Program
{
    static void Main()
    {
        string[] tags = { "fragile", "express", "insured" };
        string csv = string.Join(", ", tags);
        Console.WriteLine($"Tags: {csv}");
    }
}
""", "Tags: fragile, express, insured", 2, true),
                Example("Banking Address Line", "Banking", "Address parts ko single readable line mein combine karna (empty part skip karke safe logic).", """
using System;

class Program
{
    static void Main()
    {
        string[] addressParts = { "42 MG Road", "Bengaluru", "560001" };
        Console.WriteLine(string.Join(", ", addressParts));
        Console.WriteLine("Balance check: " + (1000 + 250));
    }
}
""", "42 MG Road, Bengaluru, 560001\nBalance check: 1250", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Build CSV Skill List",
                    "`string[] skills = { \"C#\", \"SQL\", \"Bootstrap\" };` ko `string.Join` se `\" | \"` separator ke saath print karein, aur next line mein `10 + 20` ka exact sum print karein.\nExpected output:\n`Skills: C# | SQL | Bootstrap`\n`Count: 30`",
                    """
using System;

class Program
{
    static void Main()
    {
        string[] skills = { "C#", "SQL", "Bootstrap" };

        // string.Join aur parentheses ke saath 2 lines print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        string[] skills = { "C#", "SQL", "Bootstrap" };

        Console.WriteLine("Skills: " + string.Join(" | ", skills));
        Console.WriteLine("Count: " + (10 + 20));
    }
}
""",
                    "Skills: C# | SQL | Bootstrap\nCount: 30",
                    "`string.Join(\" | \", skills)` aur `\"Count: \" + (10 + 20)` use karein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 1
                QuestionWithCode("Is code ka exact output kya hoga?",
                    "Console.WriteLine(5 + 5 + \"5\");",
                    "Left-to-right evaluation: pehle `5 + 5 = 10` (int add), phir `10 + \"5\" = \"105\"` (string concat).",
                    1,
                    ("105", true),
                    ("555", false),
                    ("15", false),
                    ("Compilation error", false)),
                // Pos 4
                Question("Array `{ \"A\", \"B\", \"C\" }` ko `\"A, B, C\"` banane ka sabse clean method kaunsa hai?",
                    "`string.Join` elements ke beech exact separator lagata hai aur trailing comma avoid karta hai.",
                    2,
                    ("string.Concat(\", \", arr)", false),
                    ("arr.ToString()", false),
                    ("arr + \", \"", false),
                    ("string.Join(\", \", arr)", true)),
                // Pos 2
                QuestionWithCode("Is code ka output kya hoga?",
                    "Console.WriteLine(\"Total: \" + 5 + 5);",
                    "Pehla operand string hai, isliye dono `5` string ki tarah concatenate hokar `\"Total: 55\"` banate hain.",
                    3,
                    ("Total: 10", false),
                    ("Total: 55", true),
                    ("Total: 5 + 5", false),
                    ("Compilation error", false))
            }
        },

        // ============================================================
        // 6. String Interpolation & Formatting
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 6,
            Title = "String Interpolation & Formatting",
            Slug = "csharp-string-interpolation",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 25,
            ShortSummary = "$\"...\" interpolation, format specifiers (:F2, :N2, :P1, :D5), alignment aur CultureInfo.InvariantCulture.",
            LearningObjectivesJson = Json(new[]
            {
                "String interpolation `$\"...\"` aur escaped braces (`{{`, `}}`) use karna.",
                "Numeric format specifiers (`:F2`, `:N2`, `:P1`, `:D5`) aur column alignment (`{val,10}`) samajhna.",
                "Culture-dependent bugs avoid karne ke liye `CultureInfo.InvariantCulture` aur `string.Create` / `ToString` use karna."
            }),
            WhatIsConcept = "String interpolation (`$\"...\"`) string literal ke andar directly variables, expressions, alignment aur format specifiers embed karne ka modern aur readable tareeka hai.",
            WhyWeNeedIt = "Invoices, payslips, student marksheets aur logs mein clean aligned numbers (`00042`, `1,250.50`, `87.5%`) dikhana padta hai. `+` concatenation messy hota hai; interpolation readable aur safe hai.",
            HinglishExplanation = "Bas string ke pehle **`$`** lagao aur `{ }` ke andar apna variable ya expression likho!\n\nUseful **format specifiers**:\n- **`:F2`** → fixed 2 decimals (`45.5` → `45.50`).\n- **`:N2`** → thousands comma + 2 decimals (`12500.5` → `12,500.50`).\n- **`:P1`** → percentage (`0.875` → `87.5 %` ya Invariant mein `87.5 %` — note: locale space vary kar sakta hai! Exact output ke liye `val * 100:F1%` sabse predictable hai).\n- **`:D5`** → integer zero-padding (`42` → `00042`).\n- **Alignment:** `{item,-10}` (left aligned, 10 width) ya `{price,8:F2}` (right aligned, 8 width).\n- **Literal braces:** `{{` aur `}}`.\n\n**Pro Tip:** Server locale alag hone par `.` ki jagah `,` aa sakta hai — isliye API/tests mein **`string.Create(CultureInfo.InvariantCulture, $\"...\")`** ya `.ToString(\"F2\", CultureInfo.InvariantCulture)` best practice hai!",
            EnglishTechnicalDefinition = "Interpolated strings ($\"...\") embed evaluated expressions with optional alignment and composite format strings. Specifying CultureInfo.InvariantCulture ensures deterministic formatting independent of host OS locale.",
            SyntaxCode = """
string inv = $"INV-{id:D5}";
string row = $"{item,-12} {price,8:F2}";
string safe = string.Create(CultureInfo.InvariantCulture, $"Total: {total:F2}");
""",
            BasicExampleCode = """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        int orderNo = 42;
        string item = "Keyboard";
        decimal price = 1499.5m;

        string line = string.Create(
            CultureInfo.InvariantCulture,
            $"INV-{orderNo:D5} | {item,-10} | {price,8:F2}");

        Console.WriteLine(line);
        Console.WriteLine($"Braces: {{OK}}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("string.Create(CultureInfo.InvariantCulture, $\"...\")", "Har OS/locale par identical `.` decimal separator guarantee karta hai."),
                Line("{orderNo:D5}", "`42` ko 5-digit zero-padded `00042` format karta hai."),
                Line("{item,-10}", "Text ko 10 chars width mein left-align karta hai."),
                Line("{price,8:F2}", "Number ko 8 chars width mein right-align + 2 decimals (`1499.50`) format karta hai."),
                Line("{{OK}}", "Literal curly braces print karne ke liye double braces use hoti hain.")
            }),
            ExpectedOutput = "INV-00042 | Keyboard   |  1499.50\nBraces: {OK}",
            HowItWorksInternally = ".NET 6+/8 mein compiler interpolated strings ko `DefaultInterpolatedStringHandler` mein lower karta hai — jo temporary boxing aur extra intermediate strings ko dramatically kam karta hai.",
            AspNetCoreUsage = "ASP.NET Core reports, invoice generators, email templates aur structured filenames (`$\"report-{year}-{month:D2}.csv\"`) interpolation se banaye jaate hain.",
            AspNetCoreCodeExample = """
string fileName = string.Create(
    CultureInfo.InvariantCulture,
    $"payroll-{year}-{month:D2}.csv");
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Literal `{}` ke liye single brace likhna", "Console.WriteLine($\"JSON: { \"a\": 1 }\");", "Console.WriteLine($\"JSON: {{ \\\"a\\\": 1 }}\");", "Interpolated string mein literal `{` ya `}` ke liye `{{` aur `}}` zaroori hai."),
                Mistake("`:D5` float/decimal par lagana", "decimal x = 12.5m;\nConsole.WriteLine($\"{x:D5}\"); // FormatException", "int x = 12;\nConsole.WriteLine($\"{x:D5}\"); // 00012", "`:D` specifier sirf integer types ke liye hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Machine-readable output, CSV aur unit-tested formatting mein `CultureInfo.InvariantCulture` use karein.",
                "Logs (`ILogger.LogInformation`) mein interpolation nahi, message templates (`\"User {UserId} logged in\"`) use karein.",
                "Readable column alignment ke liye negative width (left) aur positive width (right) use karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`{id:D5}` → `00042` (integers only).",
                "`{amt:F2}` → `125.50`; `{amt:N2}` → `1,250.50`.",
                "`{{` and `}}` escape braces inside `$\"...\"`."
            }),
            Summary = "String interpolation (`$\"...\"`) formatting aur alignment ko clean, readable aur .NET 8 mein high-performance banata hai.",
            StarterPlaygroundCode = """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        int roll = 7;
        double percent = 88.456;
        Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Roll: {roll:D4} | Score: {percent:F1}%"));
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("E-commerce Invoice Line", "E-commerce", "Quantity, price aur line total ko `CultureInfo.InvariantCulture` ke saath aligned format karna.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        string product = "Mouse";
        int qty = 3;
        decimal unitPrice = 599.90m;
        decimal total = qty * unitPrice;

        Console.WriteLine(string.Create(
            CultureInfo.InvariantCulture,
            $"{product} x{qty} = {total:N2}"));
    }
}
""", "Mouse x3 = 1,799.70", 1, true),
                Example("Aligned Payslip Row", "Employee Management", "Left-aligned label aur right-aligned salary value print karna.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{"Basic",-10}{45000m,10:F2}"));
        Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{"HRA",-10}{12000m,10:F2}"));
    }
}
""", "Basic       45000.00\nHRA         12000.00", 2, true),
                Example("Student Roll Padding & Percentage", "Student Management", "Roll number ko `:D4` se pad aur percentage ko `:F2` se format karna.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        int roll = 9;
        double obtained = 423;
        double percentage = obtained / 500 * 100;

        Console.WriteLine(string.Create(
            CultureInfo.InvariantCulture,
            $"Roll #{roll:D4} -> {percentage:F2}%"));
    }
}
""", "Roll #0009 -> 84.60%", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Formatted Employee Salary Slip Line",
                    "`empId = 15`, `name = \"Meera\"`, `salary = 62500.5m` diye hain. `string.Create(CultureInfo.InvariantCulture, ...)` use karke exact output print karein:\n`EMP-0015 | Meera | 62,500.50`",
                    """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        int empId = 15;
        string name = "Meera";
        decimal salary = 62500.5m;

        // Exact formatted line print karein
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
        int empId = 15;
        string name = "Meera";
        decimal salary = 62500.5m;

        Console.WriteLine(string.Create(
            CultureInfo.InvariantCulture,
            $"EMP-{empId:D4} | {name} | {salary:N2}"));
    }
}
""",
                    "EMP-0015 | Meera | 62,500.50",
                    "`{empId:D4}` aur `{salary:N2}` ko `CultureInfo.InvariantCulture` ke saath format karein.",
                    1,
                    15,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 3
                QuestionWithCode("Is interpolated string ka output kya hoga?",
                    "int id = 7;\nConsole.WriteLine($\"ID-{id:D4}\");",
                    "`:D4` integer ko minimum 4 digits tak leading zeros ke saath pad karta hai.",
                    1,
                    ("ID-7000", false),
                    ("ID-7", false),
                    ("ID-0007", true),
                    ("ID-00007", false)),
                // Pos 2
                Question("Interpolated string `$\"...\"` mein literal curly brace `{` print karne ke liye kya likhte hain?",
                    "Double braces `{{` aur `}}` single literal `{` aur `}` print karte hain.",
                    2,
                    ("\\{", false),
                    ("{{", true),
                    ("${", false),
                    ("@{", false)),
                // Pos 4
                Question("Alag-alag OS locales par decimal separator `.` consistent rakhne ka best tareeka kya hai?",
                    "`CultureInfo.InvariantCulture` pass karne se locale-independent output milta hai.",
                    3,
                    ("string.Concat()", false),
                    ("ToUpper()", false),
                    ("Math.Truncate()", false),
                    ("string.Create(CultureInfo.InvariantCulture, ...)", true))
            }
        }
    };
}
