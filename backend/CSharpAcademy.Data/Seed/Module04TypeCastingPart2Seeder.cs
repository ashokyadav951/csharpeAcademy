using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

public static class Module04TypeCastingPart2Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // LESSON 6: TryParse() Method (MOST DETAILED LESSON!)
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 6,
            Title = "TryParse() Method",
            Slug = "csharp-tryparse-method",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 20,
            ShortSummary = "User input validation ka #1 gold standard: `TryParse()`, `out` parameter, `null`/empty/range handling, aur complete Parse vs TryParse comparison table!",
            LearningObjectivesJson = Json(new[]
            {
                "`int.TryParse`, `decimal.TryParse`, `double.TryParse`, aur `DateTime.TryParse` use karna.",
                "`out` parameter aur failure par uski default value (`0`, `0m`, `DateTime.MinValue`) samajhna.",
                "Invalid text, empty string, `null` aur out-of-range numbers bina exception ke gracefully handle karna.",
                "Interview classic: Parse vs TryParse comparison table yaad rakhna."
            }),
            WhatIsConcept = "**`TryParse()`** C# ka safe parsing method hai jo convert karne ki *koshish* karta hai: **success par `true`** + converted value (`out` variable mein) aur **ordinary conversion failure par `false`** return karta hai — **bina `FormatException` throw kiye!**",
            WhyWeNeedIt = "Production apps mein users galat text (`\"abc\"`), blank spaces (`\"   \"`), `null`, ya huge numbers (`\"999999999999\"`) bhejte hain. `Parse()` har baar exception throw karke performance aur UX kharab karta hai — `TryParse()` cleanly validation message dikhane deta hai!",
            HinglishExplanation = "**Syntax ko ek-ek word mein samjho:**\n```csharp\nbool isValid = int.TryParse(ageInput, out int age);\n```\n- `bool isValid` → **`true`** agar conversion pass hua, **`false`** agar fail hua.\n- `ageInput` → Source string (valid, invalid, empty, ya `null`).\n- **`out int age`** → Extra output container! Success par parsed number milta hai; **failure par default value (`0` for int, `0m` for decimal, `DateTime.MinValue` for DateTime)** set ho jaati hai!\n\n**Complete `Parse` vs `TryParse` Comparison:**\n- **Return value:** `Parse` → converted value | **`TryParse` → `bool`**\n- **Invalid input:** `Parse` → throws exception | **`TryParse` → returns `false`**\n- **`out` parameter:** `Parse` → No | **`TryParse` → Yes**\n- **User input validation:** `Parse` → Less suitable | **`TryParse` → Recommended!**\n\n**Honest Precision Note:** `TryParse()` sirf ordinary conversion failures (invalid format, null, empty, out-of-range) safely report karta hai — ye aapke aas-paas ke code ke *har* possible exception (like DB error ya divide-by-zero) ko prevent nahi karta!",
            EnglishTechnicalDefinition = "`TryParse(string?, out T result)` attempts to convert a string to type `T`, returning `true` with the parsed result on success or `false` with `default(T)` on ordinary conversion failure (invalid format, empty, `null`, or overflow) without throwing exceptions.",
            SyntaxCode = """
// Basic inline out declaration (C# 7+)
bool isValid = int.TryParse(input, out int age);

// With decimal, double, DateTime
bool okPrice = decimal.TryParse("1499.99", NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price);
bool okPct   = double.TryParse("88.5", out double pct);
bool okDate  = DateTime.TryParse("2026-12-27", out DateTime date);
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        string ageInput = "25";

        bool isValid = int.TryParse(ageInput, out int age);

        if (isValid)
        {
            Console.WriteLine($"Age: {age}");
        }
        else
        {
            Console.WriteLine("Please enter a valid age.");
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("string ageInput = \"25\";", "Incoming user input text."),
                Line("bool isValid = int.TryParse(ageInput, out int age);", "Conversion try karta hai: success par `isValid=true` aur `age=25`."),
                Line("if (isValid)", "True hone par safe validated value use karte hain."),
                Line("else { Console.WriteLine(\"Please enter a valid age.\"); }", "Failure par clean user-friendly validation message (no crash!).")
            }),
            ExpectedOutput = "Age: 25",
            HowItWorksInternally = "`TryParse()` internal non-throwing parser engine call karta hai (`Number.TryParseInt32`), isliye invalid inputs par stack-unwinding exception cost **zero** hoti hai!",
            AspNetCoreUsage = "Query strings (`?minAge=abc`), optional filters, CSV import validators, aur custom middleware mein `TryParse()` har ASP.NET Core repo ka daily workhorse hai.",
            AspNetCoreCodeExample = """
[HttpGet("employees/filter")]
public IActionResult Filter(string? minAge)
{
    if (!int.TryParse(minAge, out int age) || age < 18)
        return BadRequest("Please enter a valid age (18+).");

    return Ok(new { MinimumAge = age });
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Return `bool` ignore karke `out` variable use karna", "int.TryParse(\"abc\", out int x);\nConsole.WriteLine(x); // silently prints 0!", "if (int.TryParse(\"abc\", out int x)) { ... }", "Failure par `x` silently `0` ban jaata hai — hamesha `bool` check karein!"),
                Mistake("Negative/business range check bhoolna", "if (int.TryParse(\"-5\", out int age)) { Save(age); }", "if (int.TryParse(input, out int age) && age >= 18) { Save(age); }", "`TryParse` sirf syntax/numeric range check karta hai, business rules (`>= 18`) aapko add karne hain!")
            }),
            BestPracticesJson = Json(new[]
            {
                "Untrusted string input (user forms, query params, CSV) par **hamesha `TryParse()`** use karein.",
                "Inline `out int age` syntax clean aur concise hai.",
                "API/file strings ke liye `CultureInfo.InvariantCulture` overload prefer karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Returns `bool` — NO FormatException on invalid text!",
                "On failure, `out` variable is set to `default(T)` (`0`).",
                "Handles invalid text, `\"\"`, `null`, and overflow cleanly.",
                "Always combine with business range rules (`age >= 18`)."
            }),
            Summary = "`TryParse()` safe C# input validation ka #1 tool hai — ordinary conversion failures ko bina exception crash ke clean `bool` aur user-friendly message mein handle karta hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        string[] inputs = { "25", "twenty five", "", "   ", "999999999999" };
        foreach (var raw in inputs)
        {
            if (int.TryParse(raw, out int age))
                Console.WriteLine($"'{raw}' -> VALID: {age}");
            else
                Console.WriteLine($"'{raw}' -> INVALID (default out={age})");
        }
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Invalid Input Without Exception", "Employee Management", "`\"twenty five\"` par zero crash aur `out` variable `0` default verify.", """
using System;

class Program
{
    static void Main()
    {
        string ageInput = "twenty five";

        if (int.TryParse(ageInput, out int age))
            Console.WriteLine(age);
        else
            Console.WriteLine($"Invalid age (default out value = {age})");
    }
}
""", "Invalid age (default out value = 0)", 1),
                Example("Empty, Null & Out-of-Range Handling", "Banking", "Multiple bad inputs cleanly rejected bina exception ke.", """
using System;

class Program
{
    static void Main()
    {
        string?[] cases = { null, "", "999999999999", "5000" };
        foreach (var item in cases)
        {
            bool ok = int.TryParse(item, out int amount);
            Console.WriteLine($"Input='{item ?? "NULL"}' -> Valid: {ok}, Value: {amount}");
        }
    }
}
""", "Input='NULL' -> Valid: False, Value: 0\nInput='' -> Valid: False, Value: 0\nInput='999999999999' -> Valid: False, Value: 0\nInput='5000' -> Valid: True, Value: 5000", 2),
                Example("decimal, double & DateTime TryParse (Production Style)", "E-commerce", "Invariant culture ke saath safe multi-type parsing.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        bool okPrice = decimal.TryParse("1499.99", NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price);
        bool okDiscount = double.TryParse("12.5", NumberStyles.Float, CultureInfo.InvariantCulture, out double pct);
        bool okDate = DateTime.TryParse("2026-12-27", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt);

        Console.WriteLine($"Price: {okPrice} ({price:F2}) | Discount: {okDiscount} ({pct}%) | Date: {okDate} ({dt:yyyy-MM-dd})");
    }
}
""", "Price: True (1499.99) | Discount: True (12.5%) | Date: True (2026-12-27)", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Validate Invalid Input With TryParse", "`string input = \"abc\";` par `int.TryParse(input, out int age)` use karke exact print karein:\n`Invalid age input` (agar valid hota to `Age: {age}` print karta).", """
using System;

class Program
{
    static void Main()
    {
        string input = "abc";
        // TryParse validation likhein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        string input = "abc";
        if (int.TryParse(input, out int age))
            Console.WriteLine($"Age: {age}");
        else
            Console.WriteLine("Invalid age input");
    }
}
""", "Invalid age input", "`if (int.TryParse(input, out int age))` aur `else` branch mein exact message print karein.", 1, 15)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`int.TryParse(\"abc\", out int n)` fail hone par `n` aur return value kya honge?", "Return value `false` hoti hai aur `out` variable `default(int)` = `0` set hota hai.", 1,
                    ("Returns false, n = 0", true), ("Throws FormatException", false), ("Returns true, n = -1", false), ("Returns null", false)),
                Question("`Parse()` aur `TryParse()` mein se user form input ke liye kaunsa recommended hai?", "`TryParse()` ordinary invalid inputs par exception overhead aur crashes avoid karta hai.", 2,
                    ("Parse()", false), ("TryParse()", true), ("Explicit (int)", false), ("Boxing", false)),
                Question("`int.TryParse(null, out int x)` ka behavior kya hai?", "`TryParse` `null` input par safely `false` return karta hai aur `x = 0` set karta hai.", 3,
                    ("Throws ArgumentNullException", false), ("Returns false with x = 0", true), ("Throws FormatException", false), ("Crashes CLR", false))
            }
        },

        // ============================================================
        // LESSON 7: String to Number and Number to String
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 7,
            Title = "String to Number and Number to String",
            Slug = "csharp-string-number-conversion",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 14,
            ShortSummary = "`string → int/decimal/double`, `ToString()`, formatting specifiers (`F2`, `N2`, `C2`), aur culture impact!",
            LearningObjectivesJson = Json(new[]
            {
                "Strings ko `int`, `decimal`, `double` mein aur numbers ko `ToString()` se text mein convert karna.",
                "Format specifiers **`F2`**, **`N2`**, aur **`C2`** ka difference samajhna.",
                "Culture (`en-IN` vs `en-US` vs `InvariantCulture`) currency/number formatting ko kaise affect karta hai."
            }),
            WhatIsConcept = "Real apps mein data continuously **String ↔ Number** travel karta hai — input text se numeric calculations (`Parse`/`TryParse`), aur phir calculations se formatted receipt text (`ToString()` / `$\"{x:F2}\"`).",
            WhyWeNeedIt = "User ko raw `1499.5` ke bajay clean formatted `1,499.50` ya `₹1,499.50` dikhane aur logs/CSV/JSON mein numbers convert karne ke liye.",
            HinglishExplanation = "**String → Number:** `int.TryParse()`, `decimal.Parse()`, `double.Parse()`.\n**Number → String:**\n- `total.ToString()` → `\"500\"`\n- `price.ToString(\"F2\")` → `\"1499.50\"` (fixed 2 decimals, no comma)\n- `price.ToString(\"N2\")` → `\"1,499.50\"` (thousands separator + 2 decimals)\n- `price.ToString(\"C2\")` → Currency symbol + 2 decimals (**Culture dependent!** `en-US` = `$1,499.50`, `en-IN` = `₹1,499.50`)\n\n**Culture Tip:** Invoices/APIs mein machine-readable data ke liye `CultureInfo.InvariantCulture` (`F2`) use karein; end-user display ke liye explicit culture (`new CultureInfo(\"en-IN\")`) pass karein!",
            EnglishTechnicalDefinition = "Numeric strings convert to numbers using `Parse`/`TryParse`, while numbers format to strings via `ToString(format, IFormatProvider)` or interpolation. Standard specifiers `F2`, `N2`, and `C2` produce fixed-point, grouped numeric, and culture-specific currency strings.",
            SyntaxCode = """
int quantity = int.Parse("10");
decimal total = 1499.5m;

string raw = total.ToString();          // "1499.5"
string fixed2 = total.ToString("F2");   // "1499.50"
string grouped = total.ToString("N2");  // "1,499.50"
string inr = total.ToString("C2", new CultureInfo("en-IN"));
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        string quantityText = "10";
        int quantity = int.Parse(quantityText);

        int total = 500;
        string totalText = total.ToString();

        Console.WriteLine(quantity);
        Console.WriteLine(totalText);
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int quantity = int.Parse(quantityText);", "Text `\"10\"` ko integer `10` banaya."),
                Line("string totalText = total.ToString();", "Integer `500` ko text `\"500\"` banaya."),
                Line("Console.WriteLine(...);", "Dono converted values print hoti hain.")
            }),
            ExpectedOutput = "10\n500",
            HowItWorksInternally = "`ToString()` har `.NET` type par `System.Object` se inherited hota hai aur `IFormattable` numeric types culture provider (`CultureInfo`) ke decimal/group/currency symbols apply karte hain.",
            AspNetCoreUsage = "Invoice PDF generators, CSV exports, SMS/email alerts aur Angular UI localization exact currency formatting (`en-IN` / `en-US`) use karte hain.",
            AspNetCoreCodeExample = """
string invoiceLine = $"Total Due: {amount.ToString("C2", new CultureInfo("en-IN"))}";
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Linux Docker container mein default `C2` currency assume karna", "price.ToString(\"C2\") // may show $ or ¤ in Docker!", "price.ToString(\"C2\", new CultureInfo(\"en-IN\"))", "Explicit `CultureInfo` pass karne se consistent output milta hai."),
                Mistake("`null` variable par `.ToString()`", "object? x = null; x.ToString(); // NullReferenceException!", "x?.ToString() ?? string.Empty", "Null-safe `?.` ya `Convert.ToString()` use karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "APIs/CSV/automated tests mein `:F2` + `CultureInfo.InvariantCulture` use karein.",
                "End-user currency display mein explicit `CultureInfo` pass karein.",
                "Readable output ke liye interpolation (`$\"{price:N2}\"`) prefer karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`F2`: Fixed 2 decimals (no commas).",
                "`N2`: Commas + 2 decimals.",
                "`C2`: Currency symbol + 2 decimals (culture-dependent!)."
            }),
            Summary = "`Parse`/`TryParse` aur `ToString()`/`F2`/`N2`/`C2` formatting string-to-number aur number-to-string workflows ko accurate aur user-friendly banate hain.",
            StarterPlaygroundCode = """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal amount = 12345.6m;
        Console.WriteLine($"F2 (Invariant): {amount.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"N2 (en-US)    : {amount.ToString("N2", new CultureInfo("en-US"))}");
        Console.WriteLine($"C2 (en-US)    : {amount.ToString("C2", new CultureInfo("en-US"))}");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Format Comparison F2 vs N2 vs C2", "E-commerce", "Ek hi amount alag format specifiers mein kaise dikhta hai.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal bill = 2500.5m;
        var us = new CultureInfo("en-US");
        Console.WriteLine($"F2: {bill.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"N2: {bill.ToString("N2", us)}");
        Console.WriteLine($"C2: {bill.ToString("C2", us)}");
    }
}
""", "F2: 2500.50\nN2: 2,500.50\nC2: $2,500.50", 1),
                Example("String to decimal Calculation & Back", "Banking", "Text input se interest calculate karke formatted string banana.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal principal = decimal.Parse("10000.00", CultureInfo.InvariantCulture);
        decimal interest = principal * 0.06m;
        string summary = $"Interest: Rs. {interest.ToString("F2", CultureInfo.InvariantCulture)}";
        Console.WriteLine(summary);
    }
}
""", "Interest: Rs. 600.00", 2),
                Example("Quantity & Total Export Line (Production Style)", "Inventory", "CSV-safe invariant string formatting.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        int qty = 8;
        decimal unitPrice = 499.95m;
        string csv = $"{qty},{unitPrice.ToString("F2", CultureInfo.InvariantCulture)},{(qty * unitPrice).ToString("F2", CultureInfo.InvariantCulture)}";
        Console.WriteLine(csv);
    }
}
""", "8,499.95,3999.60", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Convert String to decimal and Format F2", "`string priceText = \"1299.5\";` ko `decimal` mein parse karke `int qty = 2;` se multiply karein aur exact print karein:\n`Total: 2599.00`", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        string priceText = "1299.5";
        int qty = 2;
        // Parse karke F2 format mein print karein
    }
}
""", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        string priceText = "1299.5";
        int qty = 2;
        decimal price = decimal.Parse(priceText, CultureInfo.InvariantCulture);
        decimal total = price * qty;
        Console.WriteLine($"Total: {total.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""", "Total: 2599.00", "`decimal.Parse(priceText, CultureInfo.InvariantCulture)` aur `ToString(\"F2\", CultureInfo.InvariantCulture)` use karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Kaunsa format specifier thousands separator + 2 decimals deta hai (bina currency symbol)?", "`N2` numeric grouping + 2 decimals deta hai.", 1,
                    ("F2", false), ("N2", true), ("C2", false), ("D2", false)),
                Question("`C2` currency formatting kis cheez par depend karti hai?", "`CultureInfo` decide karta hai ki `$`, `₹`, `€` aur separator kya honge.", 2,
                    ("Operating system RAM", false), ("CultureInfo (locale)", true), ("Variable name", false), ("Project SDK version", false)),
                Question("CSV/API numeric export ke liye kaunsa format sabse safe hai?", "`F2` with `CultureInfo.InvariantCulture` hamesha dot-decimal bina comma clash ke deta hai.", 3,
                    ("F2 with InvariantCulture", true), ("Default C2", false), ("Random spaces", false), ("ToString() without culture", false))
            }
        },

        // ============================================================
        // LESSON 8: Boxing and Unboxing
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 8,
            Title = "Boxing and Unboxing",
            Slug = "csharp-boxing-unboxing",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 14,
            ShortSummary = "Value type ko `object` mein wrap karna (Boxing) aur wapas nikalna (Unboxing), `InvalidCastException` aur performance cost!",
            LearningObjectivesJson = Json(new[]
            {
                "Boxing (value type → `object`) aur Unboxing (`object` → explicit value type) samajhna.",
                "Galat unboxing cast par **`InvalidCastException`** kyun aata hai.",
                "Modern C# Generics (`List<int>`) boxing overhead kaise avoid karte hain."
            }),
            WhatIsConcept = "- **Boxing**: Kisi **value type** (`int`, `double`, `bool`) ko **`object`** (reference type) ke andar wrap karna — compiler automatic karta hai.\n- **Unboxing**: Us boxed **`object`** se wapas exact original value type nikalna — **explicit cast** mandatory hai!",
            WhyWeNeedIt = "Purane non-generic APIs (`ArrayList`, `Hashtable`) aur `object` parameters value types store karne ke liye boxing use karte thay — iska understanding interviews aur high-performance .NET coding mein zaroori hai.",
            HinglishExplanation = "Gift box analogy:\n- **`object boxed = number;`** (**Boxing**) = `int 100` ko ek `object` gift box mein pack karke rakh diya (extra allocation + copy!).\n- **`int unboxed = (int)boxed;`** (**Unboxing**) = Box khol kar wapas exact `int` nikala!\n\n**Danger Trap:** Agar aapne `int 100` box kiya aur **`(double)boxed`** unbox karne ki koshish ki, to compile ho jaayega par runtime par **`InvalidCastException`** crash ho jaayega! Pehle exact `(int)` unbox karo, phir `double` mein convert karo.\n\n**Performance Tip:** Loops mein unnecessary boxing slow & memory-heavy hota hai — modern C# mein **`List<int>`** (Generics) use karo jisme zero boxing hoti hai!",
            EnglishTechnicalDefinition = "Boxing is the implicit conversion of a value type to `object` (or an implemented interface), allocating a wrapper object on the managed heap. Unboxing is the explicit conversion from `object` back to the exact underlying value type, throwing `InvalidCastException` if the runtime type differs.",
            SyntaxCode = """
int number = 100;
object boxedValue = number;          // Boxing (implicit)
int unboxedValue = (int)boxedValue;  // Unboxing (explicit exact type!)
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int number = 100;

        object boxedValue = number;

        int unboxedValue = (int)boxedValue;

        Console.WriteLine(unboxedValue);
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int number = 100;", "Value type `int` variable."),
                Line("object boxedValue = number;", "Boxing: value `100` ek `object` wrapper mein copy hui (independent!)."),
                Line("int unboxedValue = (int)boxedValue;", "Unboxing: exact `(int)` type check karke value nikali."),
                Line("Console.WriteLine(unboxedValue);", "`100` print hota hai.")
            }),
            ExpectedOutput = "100",
            HowItWorksInternally = "Boxing `number` ki **copy** heap par wrap karta hai — baad mein `number = 200;` change karne se `boxedValue` **`100`** hi rehta hai! Unboxing runtime type tag verify karta hai aur mismatch par `InvalidCastException` throw karta hai.",
            AspNetCoreUsage = "Modern ASP.NET Core / EF Core strongly-typed **Generics** (`List<T>`, `Dictionary<TKey, TValue>`) prefer karta hai taaki hot request paths mein boxing allocations zero rahein.",
            AspNetCoreCodeExample = """
// Avoid ArrayList (boxes every int!):
// Prefer generic List<int> (ZERO boxing):
List<int> employeeIds = new() { 101, 102, 103 };
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Wrong unbox type (`InvalidCastException`)", "object o = 100;\ndouble d = (double)o; // InvalidCastException!", "object o = 100;\ndouble d = (int)o;", "Boxed `int` ko pehle exact `(int)` unbox karein."),
                Mistake("`null` object unbox karna", "object? o = null;\nint x = (int)o!; // NullReferenceException!", "if (o is int x) { Console.WriteLine(x); }", "Pattern matching `is int x` null-safe aur type-safe hai!")
            }),
            BestPracticesJson = Json(new[]
            {
                "Hot loops aur collections mein `List<T>` / Generics use karein (zero boxing).",
                "Unboxing se pehle pattern matching (`if (boxed is int num)`) use karein.",
                "Remember: `number` badalne se boxed copy nahi badalti."
            }),
            QuickNotesJson = Json(new[]
            {
                "Boxing = value type → `object` (implicit, allocates heap copy).",
                "Unboxing = `object` → exact value type (explicit cast).",
                "Wrong unbox type → `InvalidCastException`.",
                "Use Generics (`List<int>`) to avoid boxing."
            }),
            Summary = "Boxing/unboxing legacy `object` APIs aur interviews ka classic topic hai — real .NET 8 apps mein Generics aur pattern matching se safe aur fast code likhein.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int n = 42;
        object boxed = n;
        n = 999; // Boxed copy stays 42!

        if (boxed is int unboxed)
            Console.WriteLine($"Original changed to {n}, Unboxed copy is still {unboxed}");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Invalid Unboxing Caught Safely", "Employee Management", "Boxed `int` ko `(double)` unbox karne par `InvalidCastException`.", """
using System;

class Program
{
    static void Main()
    {
        object boxed = 100;
        try
        {
            double wrong = (double)boxed;
            Console.WriteLine(wrong);
        }
        catch (InvalidCastException)
        {
            Console.WriteLine("Caught InvalidCastException: must unbox as (int) first!");
        }
    }
}
""", "Caught InvalidCastException: must unbox as (int) first!", 1),
                Example("Safe Pattern-Matching Unbox (Production Style)", "Banking", "`is int` check se zero crash risk.", """
using System;

class Program
{
    static void Main()
    {
        object? payload = 5000;
        if (payload is int txId)
            Console.WriteLine($"Safely unboxed TxId: {txId}");
        else
            Console.WriteLine("Payload is not an int");
    }
}
""", "Safely unboxed TxId: 5000", 2, isProd: true),
                Example("Boxing Independence Proof", "Inventory", "Original value mutate karne se boxed object change nahi hota.", """
using System;

class Program
{
    static void Main()
    {
        int qty = 10;
        object boxedQty = qty;
        qty = 25;
        Console.WriteLine($"qty: {qty} | boxedQty: {(int)boxedQty}");
    }
}
""", "qty: 25 | boxedQty: 10", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Box and Unbox Safely", "`int score = 88;` ko `object boxed = score;` box karein, phir `int unboxed = (int)boxed;` unbox karke exact print karein:\n`Unboxed Score: 88`", """
using System;

class Program
{
    static void Main()
    {
        // Boxing aur Unboxing karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        int score = 88;
        object boxed = score;
        int unboxed = (int)boxed;
        Console.WriteLine($"Unboxed Score: {unboxed}");
    }
}
""", "Unboxed Score: 88", "Explicit `(int)boxed` cast lagayein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`object o = 50; double d = (double)o;` ka result kya hoga?", "Boxed `int` ko directly `(double)` unbox karne par runtime `InvalidCastException` aata hai.", 1,
                    ("d = 50.0", false), ("InvalidCastException", true), ("FormatException", false), ("d = 0", false)),
                Question("Value type ko `object` mein convert karne ka process kya kehlata hai?", "Value type → `object` = **Boxing**.", 2,
                    ("Boxing", true), ("Unboxing", false), ("Parsing", false), ("Concatenation", false)),
                Question("Collections mein unnecessary boxing avoid karne ka best tareeka kya hai?", "Strongly typed Generics (`List<int>`) value types ko bina boxing store karte hain.", 3,
                    ("ArrayList", false), ("Generic List<int>", true), ("Hashtable", false), ("object[]", false))
            }
        },

        // ============================================================
        // LESSON 9: Real-Life Type Conversion in Applications
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 9,
            Title = "Real-Life Type Conversion in Applications",
            Slug = "csharp-type-conversion-real-life",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 18,
            ShortSummary = "Complete Employee, E-commerce, Banking aur Student input validation + type conversion workflows!",
            LearningObjectivesJson = Json(new[]
            {
                "Real-world raw string inputs ko `TryParse()` + business range rules se validate karna.",
                "4 enterprise domains mein complete safe conversion pipelines likhna.",
                "Validation failure messages clear aur actionable banana."
            }),
            WhatIsConcept = "Real business apps mein user inputs hamesha strings ke roop mein aate hain — unhe safely **parse, validate, calculate, aur format** karna har backend developer ka core skill hai.",
            WhyWeNeedIt = "Ek chhoti missing validation invalid negative salary, `0` quantity order, ya `150%` student marks ko database mein save kar sakti hai!",
            HinglishExplanation = "Har real-world conversion pipeline mein **3 steps** follow karo:\n1. **TryParse** (syntax check — crash mat hone do!)\n2. **Business Rule Check** (age `>= 18`, amount `> 0`, marks `0..100`)\n3. **Compute & Format** (`decimal` calculations + `:F2` display)\n\nNeeche charo full real-world examples — **Employee Management**, **E-commerce**, **Banking**, aur **Student Management** — ready to run aur inspect hain!",
            EnglishTechnicalDefinition = "Production-grade type conversion pipelines combine culture-aware `TryParse` calls with domain validation invariants before computing financial or statistical results.",
            SyntaxCode = """
if (int.TryParse(rawAge, out int age) && age >= 18 &&
    decimal.TryParse(rawSalary, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal salary) && salary > 0m)
{
    // Safe to process!
}
""",
            BasicExampleCode = """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        // Employee Management Validation
        string rawAge = "28";
        string rawSalary = "55000.50";
        string rawExp = "4.5";

        bool okAge = int.TryParse(rawAge, out int age) && age >= 18;
        bool okSal = decimal.TryParse(rawSalary, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal salary) && salary > 0m;
        bool okExp = double.TryParse(rawExp, NumberStyles.Float, CultureInfo.InvariantCulture, out double exp) && exp >= 0;

        if (okAge && okSal && okExp)
            Console.WriteLine($"Valid Employee -> Age: {age}, Salary: Rs. {salary:F2}, Exp: {exp:F1} yrs");
        else
            Console.WriteLine("Invalid employee input.");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int.TryParse(rawAge, out int age) && age >= 18", "Format + minimum-age business rule ek saath."),
                Line("decimal.TryParse(..., out decimal salary) && salary > 0m", "Invariant culture + positive salary check."),
                Line("double.TryParse(..., out double exp) && exp >= 0", "Non-negative experience validation.")
            }),
            ExpectedOutput = "Valid Employee -> Age: 28, Salary: Rs. 55000.50, Exp: 4.5 yrs",
            HowItWorksInternally = "Short-circuit `&&` guarantee karta hai ki agar `TryParse` `false` return kare to range check (`age >= 18`) evaluate hi nahi hota.",
            AspNetCoreUsage = "Exactly aisi multi-field validation real onboarding forms, checkout endpoints aur banking transfer requests ko protect karti hai.",
            AspNetCoreCodeExample = """
if (!decimal.TryParse(rawAmount, NumberStyles.Number, CultureInfo.InvariantCulture, out var amt) || amt <= 0m)
    return BadRequest("Amount must be greater than zero.");
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Sirf `TryParse` check karke negative values allow karna", "if (decimal.TryParse(\"-500\", out var amt)) { Debit(amt); }", "if (decimal.TryParse(raw, out var amt) && amt > 0m) { Debit(amt); }", "Business invariants (`> 0`, `0..100`) mandatory hain!"),
                Mistake("Marks integer division bug", "double pct = total / 3;", "double pct = (double)total / 3;", "Fraction preserve karne ke liye explicit `(double)` cast use karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Hamesha specific actionable validation error return karein.",
                "Har numeric conversion par `CultureInfo.InvariantCulture` explicitly pass karein.",
                "Domain formulas ke liye `decimal` (money) aur `double` (percentage/rating) maintain karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Pipeline: TryParse → Range Rule → Compute → Format.",
                "Always reject `<= 0` amounts & out-of-range marks.",
                "Keep money strictly in `decimal`."
            }),
            Summary = "Real apps mein type conversion aur validation saath-saath chalte hain — `TryParse` + domain rules invalid data ko safely entry point par hi rok dete hain.",
            StarterPlaygroundCode = """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        string qtyInput = "3";
        string priceInput = "499.50";

        if (int.TryParse(qtyInput, out int qty) && qty > 0 &&
            decimal.TryParse(priceInput, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price) && price > 0m)
        {
            Console.WriteLine($"Cart Total: Rs. {qty * price:F2}");
        }
        else
        {
            Console.WriteLine("Invalid cart input.");
        }
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("E-Commerce Cart Conversion", "E-commerce", "Quantity aur product price safely parse karke cart total calculate karna.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        string rawQty = "4";
        string rawPrice = "750.25";
        if (int.TryParse(rawQty, out int qty) && qty > 0 &&
            decimal.TryParse(rawPrice, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price) && price > 0m)
            Console.WriteLine($"Qty: {qty} | Unit: Rs. {price:F2} | Total: Rs. {qty * price:F2}");
        else
            Console.WriteLine("Invalid order data.");
    }
}
""", "Qty: 4 | Unit: Rs. 750.25 | Total: Rs. 3001.00", 1),
                Example("Banking Transaction Guard", "Banking", "Negative aur non-numeric transfer amounts ko reject karna.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal balance = 10000.00m;
        string rawAmount = "-500";
        if (decimal.TryParse(rawAmount, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amt) && amt > 0m && amt <= balance)
            Console.WriteLine($"Approved! Remaining: Rs. {balance - amt:F2}");
        else
            Console.WriteLine("Transaction rejected: invalid amount.");
    }
}
""", "Transaction rejected: invalid amount.", 2),
                Example("Student Marks 0–100 Validation (Production Style)", "Student Management", "Marks validate karke percentage calculate karna.", """
using System;

class Program
{
    static void Main()
    {
        string rawMath = "88", rawSci = "92";
        bool okMath = int.TryParse(rawMath, out int math) && math >= 0 && math <= 100;
        bool okSci = int.TryParse(rawSci, out int sci) && sci >= 0 && sci <= 100;

        if (okMath && okSci)
            Console.WriteLine($"Percentage: {(math + sci) / 2.0:F2}%");
        else
            Console.WriteLine("Marks must be between 0 and 100.");
    }
}
""", "Percentage: 90.00%", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Employee Registration Input Validation", "`string rawAge = \"25\";` aur `string rawSalary = \"60000.50\";` ko `TryParse` + rules (`age >= 18`, `salary > 0m`) se validate karke exact print karein:\n`Registered -> Age: 25 | Salary: Rs. 60000.50`", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        string rawAge = "25";
        string rawSalary = "60000.50";
        // Safe validation likhein
    }
}
""", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        string rawAge = "25";
        string rawSalary = "60000.50";
        bool okAge = int.TryParse(rawAge, out int age) && age >= 18;
        bool okSal = decimal.TryParse(rawSalary, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal salary) && salary > 0m;

        if (okAge && okSal)
            Console.WriteLine($"Registered -> Age: {age} | Salary: Rs. {salary:F2}");
        else
            Console.WriteLine("Invalid registration data.");
    }
}
""", "Registered -> Age: 25 | Salary: Rs. 60000.50", "`NumberStyles.Number` + `CultureInfo.InvariantCulture` ke saath `decimal.TryParse` use karein.", 1, 20)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Banking transfer validation mein `decimal.TryParse` ke saath aur kya check mandatory hai?", "Negative/zero amount ya insufficient balance rokne ke liye `amt > 0m && amt <= balance` zaroori hai.", 1,
                    ("Nothing else", false), ("amt > 0m && amt <= balance", true), ("amt.ToString().Length > 10", false), ("Boxing", false)),
                Question("Student marks validation ke liye valid range rule kya hai?", "Standard marks 0 se 100 inclusive hone chahiye (`marks >= 0 && marks <= 100`).", 2,
                    ("marks >= 0 && marks <= 100", true), ("marks != 0", false), ("marks > 100", false), ("marks < 0", false)),
                Question("`if (int.TryParse(\"abc\", out int n) && n >= 18)` mein `n >= 18` kab run hota hai?", "Short-circuit `&&` ki wajah se `TryParse` `false` aane par right side skip ho jaata hai.", 3,
                    ("Hamesha", false), ("Sirf jab TryParse true return kare", true), ("Sirf error par", false), ("Kabhi nahi", false))
            }
        },

        // ============================================================
        // LESSON 10: Type Casting in ASP.NET Core Web API
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 10,
            Title = "Type Casting in ASP.NET Core Web API",
            Slug = "csharp-type-casting-aspnetcore-api",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 20,
            ShortSummary = "Angular JSON → ASP.NET Core Model Binding vs query string `TryParse()`, DTO validation, `BadRequest`/`Ok`, aur real Employee Management API!",
            LearningObjectivesJson = Json(new[]
            {
                "Samajhna ki JSON request DTOs ke liye ASP.NET Core **model binding** automatic type conversion & validation karta hai.",
                "URL query strings (`?minAge=25`) par **`TryParse()` + `BadRequest()`** kab aur kaise use karein.",
                "Difference between manual parsing and framework model binding — aur kyun har JSON field ko manually parse nahi karna chahiye."
            }),
            WhatIsConcept = "Real full-stack Angular + .NET 8 apps mein Angular se aane wala data do raaston se aata hai:\n1. **JSON Request Body (`POST`/`PUT`)** → **ASP.NET Core Model Binding + Data Annotations** automatically convert & validate karta hai!\n2. **Query Strings / Headers (`GET`)** → Optional string params par `TryParse()` clean custom validation (`400 BadRequest`) deta hai.",
            WhyWeNeedIt = "Developers aksar galti se har JSON DTO field ko `string` banakar manually `int.Parse()` karte hain — jo redundant, error-prone aur anti-pattern hai! Right approach jaanne se APIs clean, secure aur standard-compliant banti hain.",
            HinglishExplanation = "**Full-Stack Flow (Angular → ASP.NET Core):**\n1. Angular `POST /api/employees` JSON bhejta hai: `{ \"fullName\": \"Rahul\", \"age\": 28, \"salary\": 55000.50 }`.\n2. **ASP.NET Core Model Binder** (`System.Text.Json`) supported JSON values ko directly strongly-typed C# DTO (`int Age`, `decimal Salary`) mein convert karta hai.\n3. Agar client galat type bheje (like `\"age\": \"abc\"`), to **`[ApiController]` automatically HTTP `400 Bad Request` validation JSON return kar deta hai!**\n4. **Data Annotations** (`[Range(18, 65)]`, `[Required]`) business rules automatically enforce karte hain!\n\n**Query String Case (`GET /api/employees/filter?minAge=25`):**\nYahan aap explicit custom message chahte ho to `string? minAge` + `int.TryParse(minAge, out int age)` + `BadRequest(...)` super clean aur explicit hai!\n\n**Golden Rule:** Ordinary JSON request DTOs par **Model Binding + Validation** prefer karo — har property manually `Parse()` mat karo!",
            EnglishTechnicalDefinition = "ASP.NET Core automatically deserializes and binds JSON request payloads into strongly-typed DTOs, returning `400 Bad Request` automatically on incompatible types or failed Data Annotation rules when `[ApiController]` is enabled. Manual `TryParse` is appropriate for custom query/header string parsing.",
            SyntaxCode = """
// Preferred for JSON Request Body (Model Binding + Data Annotations!)
public class CreateEmployeeDto
{
    [Required]
    public string FullName { get; set; } = string.Empty;

    [Range(18, 65)]
    public int Age { get; set; }

    [Range(1, 10000000)]
    public decimal Salary { get; set; }
}
""",
            BasicExampleCode = """
using System;

class Program
{
    // Console simulation of ASP.NET Core [HttpGet("filter")] endpoint logic
    static void FilterEmployees(string? minAge)
    {
        if (!int.TryParse(minAge, out int age))
        {
            Console.WriteLine("400 BadRequest: Please enter a valid age.");
            return;
        }

        if (age < 18)
        {
            Console.WriteLine("400 BadRequest: Minimum age must be 18.");
            return;
        }

        Console.WriteLine($"200 OK: Filter applied (MinimumAge = {age})");
    }

    static void Main()
    {
        FilterEmployees("abc");
        FilterEmployees("15");
        FilterEmployees("25");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("string? minAge", "Nullable query parameter — user parameter omit bhi kar sakta hai."),
                Line("if (!int.TryParse(minAge, out int age))", "Invalid ya missing numeric text par `400 BadRequest` return."),
                Line("if (age < 18)", "Business validation rule enforce hua."),
                Line("Console.WriteLine(\"200 OK: ...\");", "Valid request par structured `Ok(...)` response.")
            }),
            ExpectedOutput = "400 BadRequest: Please enter a valid age.\n400 BadRequest: Minimum age must be 18.\n200 OK: Filter applied (MinimumAge = 25)",
            HowItWorksInternally = "Real ASP.NET Core `[ApiController]` filter pipeline mein JSON deserialization failures aur `ModelState` validation errors controller action execute hone se **pehle hi** intercept hokar RFC 7807 `ValidationProblemDetails` (HTTP 400) return karte hain.",
            AspNetCoreUsage = "Real Employee Management Web API controller combining **`[HttpGet(\"filter\")]` `TryParse`** aur **`[HttpPost]` strongly-typed DTO model binding**!",
            AspNetCoreCodeExample = """
[HttpGet("filter")]
public IActionResult FilterEmployees(string? minAge)
{
    if (!int.TryParse(minAge, out int age))
        return BadRequest("Please enter a valid age.");

    if (age < 18)
        return BadRequest("Minimum age must be 18.");

    return Ok(new { Message = "Filter applied", MinimumAge = age });
}

// Preferred for JSON POST body — NO manual parsing!
[HttpPost]
public IActionResult CreateEmployee([FromBody] CreateEmployeeDto dto)
{
    return Ok(new { Message = "Employee created", dto.FullName, dto.Age });
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("JSON DTO mein har field `string` banakar manual `Parse` karna", "public string Age { get; set; } // anti-pattern!", "[Range(18, 65)] public int Age { get; set; }", "Framework model binding + validation clean, automatic aur Swagger-friendly hai."),
                Mistake("Invalid query input par HTTP `500` crash", "int age = int.Parse(minAge!);", "if (!int.TryParse(minAge, out int age)) return BadRequest(...);", "Client validation errors hamesha HTTP **`400 Bad Request`** honi chahiye, `500` nahi!")
            }),
            BestPracticesJson = Json(new[]
            {
                "JSON request bodies → strongly-typed DTOs + Data Annotations (`[Required]`, `[Range]`).",
                "Optional string query params / custom formats → `TryParse` + `BadRequest`.",
                "Always enable `[ApiController]` on REST API controllers for automatic 400 responses."
            }),
            QuickNotesJson = Json(new[]
            {
                "JSON Body → Use Model Binding + DTO Annotations.",
                "Query String → `TryParse` + `BadRequest` (`400`).",
                "Never manually parse every JSON property!"
            }),
            Summary = "Module 04 Complete! Ab aap console aur real ASP.NET Core Web APIs dono mein implicit/explicit casting, `Convert`, `Parse`, `TryParse`, boxing/unboxing aur model binding mastery rakhte hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void FilterEmployees(string? minAge)
    {
        if (!int.TryParse(minAge, out int age))
        {
            Console.WriteLine("400 BadRequest: Please enter a valid age.");
            return;
        }
        if (age < 18)
        {
            Console.WriteLine("400 BadRequest: Minimum age must be 18.");
            return;
        }
        Console.WriteLine($"200 OK: Filter applied (MinimumAge = {age})");
    }

    static void Main()
    {
        FilterEmployees("abc");
        FilterEmployees("16");
        FilterEmployees("24");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Simulated Query Parameter Filter (200 / 400)", "Employee Management", "`TryParse` driven API response codes (`400` vs `200`).", """
using System;

class Program
{
    static void Main()
    {
        string? minAge = "22";
        if (!int.TryParse(minAge, out int age) || age < 18)
            Console.WriteLine("400 BadRequest");
        else
            Console.WriteLine($"200 OK: MinimumAge={age}");
    }
}
""", "200 OK: MinimumAge=22", 1),
                Example("Simulated JSON Range Validation", "E-commerce", "Strong DTO model validation checks mirroring `[Range(1, 100)]`.", """
using System;

class Program
{
    static void Main()
    {
        int requestedQty = 150;
        bool isModelValid = requestedQty >= 1 && requestedQty <= 100;
        Console.WriteLine(isModelValid ? "200 OK: Added" : "400 BadRequest: Qty must be 1..100");
    }
}
""", "400 BadRequest: Qty must be 1..100", 2),
                Example("Nullable Query Param Defaulting (Production Style)", "Banking", "Optional `page` query param defaults to `1` when omitted, rejects bad text.", """
using System;

class Program
{
    static void Main()
    {
        string? pageQuery = null;
        int page = 1;
        if (!string.IsNullOrWhiteSpace(pageQuery) && (!int.TryParse(pageQuery, out page) || page < 1))
            Console.WriteLine("400 BadRequest: Invalid page");
        else
            Console.WriteLine($"200 OK: Page={page}");
    }
}
""", "200 OK: Page=1", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Simulate Employee Filter API Validation", "Ek `string? minAge = \"16\";` par `TryParse` aur `age >= 18` check lagao aur exact print karein:\n`400 BadRequest: Minimum age must be 18.`", """
using System;

class Program
{
    static void Main()
    {
        string? minAge = "16";
        // TryParse + age < 18 check likhein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        string? minAge = "16";
        if (!int.TryParse(minAge, out int age))
            Console.WriteLine("400 BadRequest: Please enter a valid age.");
        else if (age < 18)
            Console.WriteLine("400 BadRequest: Minimum age must be 18.");
        else
            Console.WriteLine($"200 OK: MinimumAge={age}");
    }
}
""", "400 BadRequest: Minimum age must be 18.", "`if (!int.TryParse(...))` -> `else if (age < 18)` branch add karein.", 1, 20, DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("ASP.NET Core JSON `POST` request body ke liye numeric conversion ka recommended tareeka kya hai?", "Strongly-typed DTO properties + `[ApiController]` model binding + Data Annotations automatically convert & validate karti hain.", 1,
                    ("Har property string banakar manual int.Parse", false), ("Strongly-typed DTO model binding + Data Annotations", true), ("Boxing into object", false), ("Disable validation", false)),
                Question("Invalid query parameter `?minAge=abc` par sahi HTTP status code kaunsa hai?", "Client input error ke liye HTTP `400 Bad Request` return karna standard hai.", 2,
                    ("200 OK", false), ("400 Bad Request", true), ("500 Internal Server Error", false), ("302 Redirect", false)),
                Question("`IActionResult` method mein invalid validation message return karne ka helper kaunsa hai?", "`BadRequest(...)` HTTP 400 response banata hai.", 3,
                    ("BadRequest(...)", true), ("Ok(...)", false), ("NotFound(...)", false), ("Console.ReadLine()", false))
            }
        }
    };
}
