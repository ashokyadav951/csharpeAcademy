using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

public static class Module03DataTypesPart1Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // LESSON 1: Introduction to C# Data Types
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 1,
            Title = "Introduction to C# Data Types",
            Slug = "csharp-data-types",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Samjhein C# Data Types kya hote hain, strong typing aur compile-time type checking kaise bugs rokti hai.",
            LearningObjectivesJson = Json(new[]
            {
                "Samajhna ki data type variable ke data ki kind, size aur allowed operations define karta hai.",
                "Variable name aur data type ka clear difference samajhna.",
                "Strongly typed language aur compile-time type checking ka fayda jaanna.",
                "Interview questions: What is strong typing? Why can't you assign a string to an int?"
            }),
            WhatIsConcept = "**Data Type** compiler ko batata hai ki kisi variable mein **kis tarah ka data** store hoga — jaise whole number (`int`), text (`string`), decimal money (`decimal`), ya true/false (`bool`).",
            WhyWeNeedIt = "Computer har cheez binary (`0` aur `1`) mein store karta hai. Data types memory size aur allowed operations decide karte hain — taaki aap `\"Rahul\" * 5` jaisi meaningless galti na kar paayein!",
            HinglishExplanation = "Real life mein dekhiye: paani **bottle** mein rakha jaata hai, paise **wallet** mein, aur files **folder** mein. Bilkul waise hi C# mein:\n- Whole number → **`int`** (`age = 25`)\n- Text → **`string`** (`employeeName = \"Rahul\"`)\n- Yes/No → **`bool`** (`isActive = true`)\n- Approximate decimal → **`double`** (`salary = 45000.50`)\n\n**What?** Data ka category tag.\n**Why?** Memory efficiency aur bug prevention.\n**When to use?** Har variable declare karte waqt sabse pehle right data type choose karo.\n\n**Strongly Typed Magic:** Agar aap `int age = \"Twenty Five\";` likhein, to C# compiler **turant CS0029 compile error** dekar rok dega — runtime crash se pehle hi!",
            EnglishTechnicalDefinition = "A data type in C# specifies the kind of value a variable can hold, its memory representation, range, and permitted operations. Because C# is strongly typed, type compatibility is strictly enforced by the compiler at compile time.",
            SyntaxCode = """
// Pattern: dataType variableName = value;
int age = 25;
string employeeName = "Rahul";
bool isActive = true;
double salary = 45000.50;
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int age = 25;
        string employeeName = "Rahul";
        bool isActive = true;
        double salary = 45000.50;

        Console.WriteLine(age);
        Console.WriteLine(employeeName);
        Console.WriteLine(isActive);
        Console.WriteLine(salary);
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int age = 25;", "`int` data type hai, `age` variable name hai, aur `25` whole-number value hai."),
                Line("string employeeName = \"Rahul\";", "Double quotes ke andar text data `string` type mein store hota hai."),
                Line("bool isActive = true;", "`bool` sirf `true` ya `false` accept karta hai."),
                Line("double salary = 45000.50;", "Decimal point wali numeric value store karta hai (financial apps mein `decimal` prefer karein!)."),
                Line("Console.WriteLine(...);", "Har variable ki value console par print hoti hai.")
            }),
            ExpectedOutput = "25\nRahul\nTrue\n45000.5",
            HowItWorksInternally = "Har data type ka compiled IL metadata fixed hota hai. Roslyn compiler har assignment, method call aur operator par type compatibility verify karta hai — isse invalid operations build stage par hi pakde jaate hain.",
            AspNetCoreUsage = "ASP.NET Core DTOs, Entity models aur SQL Server column types (`int`, `nvarchar`, `bit`, `decimal(18,2)`) directly C# data types se map hote hain!",
            AspNetCoreCodeExample = """
public class EmployeeDto
{
    public int Id { get; set; }              // SQL: INT
    public string FullName { get; set; } = ""; // SQL: NVARCHAR
    public decimal Salary { get; set; }      // SQL: DECIMAL(18,2)
    public bool IsActive { get; set; }       // SQL: BIT
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("String ko int mein assign karna", "int age = \"25\";", "int age = 25;", "Quotes lagane se `\"25\"` string ban jaata hai — compiler CS0029 error dega."),
                Mistake("`true` ko quotes mein likhna", "bool isActive = \"true\";", "bool isActive = true;", "`bool` literals quotes ke bina lowercase `true`/`false` hote hain.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Hamesha domain ke hisaab se sabse accurate data type chunein (money → `decimal`, count → `int`, flag → `bool`).",
                "Compile-time errors ko apna dost samjhein — woh runtime production bugs rokte hain.",
                "Interview Tip: *Explain strongly typed vs weakly typed* — C# compile time par types strictly check karta hai."
            }),
            QuickNotesJson = Json(new[]
            {
                "C# is strongly typed (compile-time checks).",
                "Wrong assignment causes CS0029 error.",
                "Types map cleanly to SQL Server columns."
            }),
            Summary = "Data types C# programs ko safe, predictable aur memory-efficient banate hain. Har variable ka fixed type compile time par verify hota hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int age = 25;
        string employeeName = "Rahul";
        bool isActive = true;
        double salary = 45000.50;

        Console.WriteLine($"{employeeName} ({age}) | Active: {isActive} | Salary: {salary}");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("E-Commerce Product Snapshot", "E-commerce", "Product record ke liye 4 core data types ek saath.", """
using System;

class Program
{
    static void Main()
    {
        int productId = 501;
        string productName = "Bluetooth Speaker";
        decimal price = 1999.50m;
        bool inStock = true;
        Console.WriteLine($"#{productId} {productName} | Rs. {price:N2} | InStock: {inStock}");
    }
}
""", "#501 Bluetooth Speaker | Rs. 1,999.50 | InStock: True", 1),
                Example("Banking Account Overview", "Banking", "Account holder info aur status flags alag data types mein.", """
using System;

class Program
{
    static void Main()
    {
        string holder = "Priya Desai";
        int accountNo = 88421;
        decimal balance = 24500.75m;
        bool isFrozen = false;
        Console.WriteLine($"{holder} (#{accountNo}) | Bal: Rs. {balance:N2} | Frozen: {isFrozen}");
    }
}
""", "Priya Desai (#88421) | Bal: Rs. 24,500.75 | Frozen: False", 2),
                Example("Student Runtime Type Inspection (Production Style)", "Student Management", "`.GetType().Name` se runtime CLR type verify karna.", """
using System;

class Program
{
    static void Main()
    {
        int rollNo = 12;
        string student = "Kabir";
        bool passed = true;
        Console.WriteLine($"rollNo: {rollNo.GetType().Name}, student: {student.GetType().Name}, passed: {passed.GetType().Name}");
    }
}
""", "rollNo: Int32, student: String, passed: Boolean", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Declare Four Core Data Types", "`int age = 28;`, `string name = \"Asha\";`, `bool isActive = true;` aur `decimal salary = 50000m;` declare karke exact print karein:\n`Asha | 28 | True | 50000`", """
using System;

class Program
{
    static void Main()
    {
        // 4 variables declare karke formatted output print karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        int age = 28;
        string name = "Asha";
        bool isActive = true;
        decimal salary = 50000m;
        Console.WriteLine($"{name} | {age} | {isActive} | {salary}");
    }
}
""", "Asha | 28 | True | 50000", "`Console.WriteLine($\"{name} | {age} | {isActive} | {salary}\");` use karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`int age = \"25\";` likhne par kya hota hai?", "C# strongly typed language hai; string ko int mein assign karne par CS0029 compile error aata hai.", 1,
                    ("Automatically 25 ban jaata hai", false), ("Compile-time error (CS0029)", true), ("0 store hota hai", false), ("Runtime exception aata hai", false)),
                Question("`int.GetType().Name` CLR mein kya print karta hai?", "C# keyword `int` internally `System.Int32` ka alias hai.", 2,
                    ("Integer", false), ("Int32", true), ("Number", false), ("VarInt", false)),
                Question("Debugging Tip: Compile-time type check ka sabse bada benefit kya hai?", "Type mismatch bugs user tak pahunchne se pehle build time par pakde jaate hain.", 3,
                    ("Code bina database ke chalta hai", false), ("Bugs runtime se pehle compile time par pakde jaate hain", true), ("Memory unlimited ho jaati hai", false), ("Semicolon ki zaroorat nahi padti", false))
            }
        },

        // ============================================================
        // LESSON 2: Integer Data Types
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 2,
            Title = "Integer Data Types",
            Slug = "csharp-integer-types",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 18,
            ShortSummary = "Saare 8 integer types (byte, sbyte, short, ushort, int, uint, long, ulong) ke size, range, suffix aur overflow handling.",
            LearningObjectivesJson = Json(new[]
            {
                "8 integer types ke memory sizes (1, 2, 4, 8 bytes) aur signed/unsigned ranges yaad rakhna.",
                "Samajhna ki `int` default choice kyun hai aur kab `long` chahiye.",
                "`checked` block ke saath integer overflow safely samajhna."
            }),
            WhatIsConcept = "Whole numbers (bina decimal point ke) store karne ke liye C# mein **8 integral types** hain — 4 **signed** (negative + positive) aur 4 **unsigned** (sirf zero + positive).",
            WhyWeNeedIt = "Employee age (`byte`) ko 8 bytes nahi chahiye, jabki global social-media views ya database big IDs (`long`) `int` ki 2.14 billion limit cross kar sakte hain!",
            HinglishExplanation = "Ye **8 integer types** table yaad kar lo (interviews mein bahut poochha jaata hai!):\n- **`byte`** (1 byte, 0 to 255) — Age, RGB color, file bytes\n- **`sbyte`** (1 byte, -128 to 127) — Small signed offset/temp\n- **`short`** (2 bytes, -32,768 to 32,767) — Year, small ID\n- **`ushort`** (2 bytes, 0 to 65,535) — Network port (e.g., `5080`, `4200`)\n- **`int`** (4 bytes, -2.14B to +2.14B) — **Default choice!** Quantity, count, roll no\n- **`uint`** (4 bytes, 0 to 4.29B) — Non-negative counters\n- **`long`** (8 bytes, ±9.22 × 10¹⁸) — Big IDs, timestamps, large inventory/views (`L` suffix)\n- **`ulong`** (8 bytes, 0 to 1.84 × 10¹⁹) — Huge positive counters (`UL` suffix)\n\n**Overflow Alert:** Agar `byte` (`255`) mein `1` add karo, to default `unchecked` mode mein woh wrap hokar **`0`** ban jaata hai! Safe production math ke liye `checked { ... }` block use karein jo `OverflowException` throw karke silent corruption rokta hai.",
            EnglishTechnicalDefinition = "C# provides eight fixed-width integer types: signed (`sbyte`, `short`, `int`, `long`) and unsigned (`byte`, `ushort`, `uint`, `ulong`) spanning 8 to 64 bits. Arithmetic overflow wraps silently unless executed in a `checked` context.",
            SyntaxCode = """
byte age = 25;             // 1 byte (0..255)
sbyte delta = -10;         // 1 byte (-128..127)
short year = 2026;         // 2 bytes
ushort port = 5080;        // 2 bytes (0..65535)
int qty = 150;             // 4 bytes (default whole number)
uint likes = 50000u;       // 4 bytes unsigned
long globalId = 9000000000L; // 8 bytes ('L' suffix)
ulong bigCount = 18000000000UL; // 8 bytes unsigned
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        byte employeeAge = 29;
        ushort apiPort = 5080;
        int productQuantity = 450;
        long totalInventory = 5_000_000_000L;

        Console.WriteLine($"Age (byte max {byte.MaxValue}): {employeeAge}");
        Console.WriteLine($"Port (ushort): {apiPort}");
        Console.WriteLine($"Product Qty (int): {productQuantity}");
        Console.WriteLine($"Total Inventory (long): {totalInventory:N0}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("byte employeeAge = 29;", "0–255 range age aur small percentages ke liye perfect hai."),
                Line("ushort apiPort = 5080;", "TCP/UDP ports hamesha 0–65535 hote hain — `ushort` exact match!"),
                Line("int productQuantity = 450;", "Fast 32-bit default type — readable aur CPU-friendly."),
                Line("long totalInventory = 5_000_000_000L;", "Digit separator `_` readability badhata hai; `L` suffix `long` banata hai.")
            }),
            ExpectedOutput = "Age (byte max 255): 29\nPort (ushort): 5080\nProduct Qty (int): 450\nTotal Inventory (long): 5,000,000,000",
            HowItWorksInternally = "Modern 64-bit CPUs aur .NET libraries sabse zyada `int` (`Int32`) aur `long` (`Int64`) optimize karti hain. Small types (`byte`, `short`) arrays/files mein memory bachate hain, par local counters ke liye `int` hi best default hai.",
            AspNetCoreUsage = "SQL Server **`INT`** maps to C# `int`, **`BIGINT`** maps to `long` (high-traffic audit/transaction tables), **`TINYINT`** maps to `byte`, and **`SMALLINT`** maps to `short`.",
            AspNetCoreCodeExample = """
public class AuditLogEntity
{
    public long Id { get; set; }          // SQL BIGINT (billions of rows!)
    public int UserId { get; set; }       // SQL INT
    public byte RetryCount { get; set; }  // SQL TINYINT (0..255)
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("`int` range se bada literal", "int views = 5000000000;", "long views = 5_000_000_000L;", "`int.MaxValue` ~2.14 billion hai — usse bada number `long` mein rakhein (CS0266)."),
                Mistake("Negative number unsigned mein", "uint balance = -50;", "int balance = -50;", "Unsigned types negative numbers allow nahi karte (CS0031)."),
                Mistake("Silent overflow ignore karna", "byte b = 255; b++; // wraps to 0!", "checked { byte b = 255; b++; } // throws OverflowException", "Critical counters mein `checked` block use karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Default whole numbers ke liye hamesha `int` use karein unless range ya memory specifically demands `byte`/`long`.",
                "Large readable numbers mein digit separator `_` use karein (`1_000_000`).",
                "High-volume DB primary keys (e.g., bank transactions) ke liye `long` choose karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`int` (4 bytes): -2.14B to +2.14B (default).",
                "`long` (8 bytes): use `L` suffix for huge IDs.",
                "`byte` (1 byte): 0 to 255.",
                "Use `checked` to catch silent overflow."
            }),
            Summary = "8 integer types aapko memory aur numeric range par exact control dete hain. General whole numbers ke liye `int` aur billion+ IDs ke liye `long` best choice hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine($"byte: {byte.MinValue} to {byte.MaxValue}");
        Console.WriteLine($"short: {short.MinValue} to {short.MaxValue}");
        Console.WriteLine($"int: {int.MinValue:N0} to {int.MaxValue:N0}");
        Console.WriteLine($"long max: {long.MaxValue:N0}");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Student Roll Number & Customer Count", "Student Management", "`int` se roll numbers aur `long` se platform-wide learners count.", """
using System;

class Program
{
    static void Main()
    {
        int rollNumber = 1042;
        int classStrength = 60;
        long totalPlatformStudents = 3_500_000_000L;
        Console.WriteLine($"Roll: {rollNumber}/{classStrength} | Global: {totalPlatformStudents:N0}");
    }
}
""", "Roll: 1042/60 | Global: 3,500,000,000", 1),
                Example("Safe Overflow Detection with checked", "Inventory", "Silent `byte` wrap-around vs `checked` OverflowException demo.", """
using System;

class Program
{
    static void Main()
    {
        byte maxQty = 255;
        Console.WriteLine($"Before: {maxQty}");
        try
        {
            byte overflowed = checked((byte)(maxQty + 1));
            Console.WriteLine(overflowed);
        }
        catch (OverflowException)
        {
            Console.WriteLine("Overflow caught safely with checked block!");
        }
    }
}
""", "Before: 255\nOverflow caught safely with checked block!", 2),
                Example("Signed vs Unsigned Offsets (Production Style)", "Banking", "`sbyte`, `short`, `uint`, `ulong` ranges clearly separated.", """
using System;

class Program
{
    static void Main()
    {
        sbyte tempOffset = -5;
        short branchCode = 1024;
        uint dailyTxCount = 45000u;
        ulong lifetimeEvents = 95_000_000_000UL;
        Console.WriteLine($"Offset: {tempOffset} | Branch: {branchCode} | Daily: {dailyTxCount} | Lifetime: {lifetimeEvents:N0}");
    }
}
""", "Offset: -5 | Branch: 1024 | Daily: 45000 | Lifetime: 95,000,000,000", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Choose Right Integer Types", "`byte age = 24;`, `int rollNo = 105;` aur `long views = 3_000_000_000L;` declare karke exact print karein:\n`Age: 24 | Roll: 105 | Views: 3000000000`", """
using System;

class Program
{
    static void Main()
    {
        // Sahi integer types declare karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        byte age = 24;
        int rollNo = 105;
        long views = 3_000_000_000L;
        Console.WriteLine($"Age: {age} | Roll: {rollNo} | Views: {views}");
    }
}
""", "Age: 24 | Roll: 105 | Views: 3000000000", "`long` literal ke end mein `L` lagana mat bhoolna!", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`byte` data type ki maximum value kya hoti hai?", "`byte` 1 byte (8 bits) unsigned hota hai: `0` to `255`.", 1,
                    ("127", false), ("255", true), ("256", false), ("32767", false)),
                Question("3 billion (`3_000_000_000`) store karne ke liye kaunsa signed type chahiye?", "`int.MaxValue` ~2.14B hota hai — 3B ke liye `long` (`Int64`) chahiye.", 2,
                    ("short", false), ("int", false), ("long", true), ("sbyte", false)),
                Question("Silent integer wrap-around ko catch karne ke liye kaunsa C# block use hota hai?", "`checked` block overflow hone par `OverflowException` throw karta hai.", 3,
                    ("checked", true), ("sealed", false), ("readonly", false), ("using", false))
            }
        },

        // ============================================================
        // LESSON 3: Floating Point Data Types
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 3,
            Title = "Floating Point Data Types",
            Slug = "csharp-floating-point-types",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 14,
            ShortSummary = "`float` aur `double` mein memory size, precision, `f` suffix aur floating-point precision limitations samjhein.",
            LearningObjectivesJson = Json(new[]
            {
                "`float` (4 bytes) vs `double` (8 bytes) difference samajhna.",
                "Float literals par `f` suffix kyun mandatory hai.",
                "`0.1 + 0.2 == 0.3` precision limitation ko code mein dekhna."
            }),
            WhatIsConcept = "Decimal-point (fractional) approximate numbers ke liye C# mein 2 binary floating-point types hain: **`float`** (single precision) aur **`double`** (double precision).",
            WhyWeNeedIt = "Temperature (`36.5f`), distance (`125.6789`), GPS coordinates, 3D game physics, aur scientific formulas ke liye fast fractional arithmetic chahiye hota hai.",
            HinglishExplanation = "**Comparison shortcut:**\n- **`float`** (4 bytes): ~6–7 digits precision. Suffix **`f`** lagana **mandatory** hai (`36.5f`)!\n- **`double`** (8 bytes): ~15–17 digits precision. C# mein fractional numbers ka **default** type (`125.6789`).\n\n**Shocking Precision Reality:**\nBinary floating-point `0.1` aur `0.2` ko 100% exact store nahi kar sakta — isliye `0.1 + 0.2` actually **`0.30000000000000004`** deta hai! Isi wajah se **paisa/salary/bank balance** mein `float`/`double` kabhi use mat karo — wahan **`decimal`** lagta hai (Lesson 4!).",
            EnglishTechnicalDefinition = "`float` (32-bit IEEE 754) and `double` (64-bit IEEE 754) represent approximate binary floating-point numbers offering ~6–7 and ~15–17 significant digits of precision respectively. Because base-2 representations cannot exactly encode most base-10 fractions, small rounding artifacts occur.",
            SyntaxCode = """
float temperature = 36.5f;   // 'f' suffix required!
double distance = 125.6789;  // default floating-point type
double sciValue = 1.5e4;     // 15000 (scientific notation)
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        float temperature = 36.5f;
        double distance = 125.6789;

        Console.WriteLine(temperature);
        Console.WriteLine(distance);
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("float temperature = 36.5f;", "`f` suffix ke bina `36.5` `double` mana jaata hai aur CS0664 error aata hai."),
                Line("double distance = 125.6789;", "Default 64-bit binary floating-point type — high scientific precision.")
            }),
            ExpectedOutput = "36.5\n125.6789",
            HowItWorksInternally = "IEEE 754 numbers sign, exponent aur mantissa bits store karte hain. Binary fractions powers of `1/2` (`0.5`, `0.25`, `0.125`) exact store karte hain, par `0.1` (`1/10`) infinite repeating binary ban jaata hai!",
            AspNetCoreUsage = "Maps/Logistics APIs (`latitude`, `longitude`), analytics ratios, aur IoT sensor dashboards `double` use karte hain.",
            AspNetCoreCodeExample = """
public sealed record GeoLocationDto(double Latitude, double Longitude, float AccuracyMeters);
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("`float` par `f` suffix bhoolna", "float temp = 36.5;", "float temp = 36.5f;", "`double` ko implicitly `float` mein convert nahi kiya ja sakta (CS0664)."),
                Mistake("`double` ko `==` se compare karna", "bool ok = (0.1 + 0.2) == 0.3; // FALSE!", "bool ok = Math.Abs((0.1 + 0.2) - 0.3) < 0.0001;", "Floating-point equality ke liye tolerance (`epsilon`) use karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Scientific/GPS/sensor data → `double` (default).",
                "Memory-sensitive graphics/Unity vectors → `float`.",
                "Money/financial values → **NEVER** `float`/`double`; always `decimal`!"
            }),
            QuickNotesJson = Json(new[]
            {
                "`float`: 4 bytes, ~6–7 digits, suffix `f`.",
                "`double`: 8 bytes, ~15–17 digits, default.",
                "`0.1 + 0.2 == 0.3` is `False` in IEEE 754!"
            }),
            Summary = "`float` aur `double` fast approximate fractional math ke liye best hain — financial calculations mein inki binary precision limitation se bachein.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        double a = 0.1;
        double b = 0.2;
        Console.WriteLine($"0.1 + 0.2 = {a + b}");
        Console.WriteLine($"Equals 0.3? {(a + b) == 0.3}");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Precision Demo (0.1 + 0.2)", "Banking", "Why binary floating-point shouldn't be used for exact bank money.", """
using System;

class Program
{
    static void Main()
    {
        double sum = 0.1 + 0.2;
        Console.WriteLine($"Sum: {sum}");
        Console.WriteLine($"Exact == 0.3: {sum == 0.3}");
        Console.WriteLine($"Tolerance match: {Math.Abs(sum - 0.3) < 0.000001}");
    }
}
""", "Sum: 0.30000000000000004\nExact == 0.3: False\nTolerance match: True", 1),
                Example("Inventory Warehouse Weight & Temp", "Inventory", "Cold-storage temperature (`float`) aur shipment weight (`double`).", """
using System;

class Program
{
    static void Main()
    {
        float storageTempC = 4.2f;
        double totalWeightKg = 148.755;
        Console.WriteLine($"Cold Storage: {storageTempC} C | Weight: {totalWeightKg} kg");
    }
}
""", "Cold Storage: 4.2 C | Weight: 148.755 kg", 2),
                Example("Student Percentage Precision (Production Style)", "Student Management", "Explicit floating-point division + `:F2` formatting.", """
using System;

class Program
{
    static void Main()
    {
        double pct = (double)435 / 500 * 100;
        Console.WriteLine($"Percentage: {pct:F2}%");
    }
}
""", "Percentage: 87.00%", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Declare float and double Properly", "`float temp = 37.2f;` aur `double km = 42.195;` declare karke exact print karein:\n`Temp: 37.2 | Distance: 42.195`", """
using System;

class Program
{
    static void Main()
    {
        // float aur double variables likhein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        float temp = 37.2f;
        double km = 42.195;
        Console.WriteLine($"Temp: {temp} | Distance: {km}");
    }
}
""", "Temp: 37.2 | Distance: 42.195", "`37.2f` par `f` suffix zaroor lagayein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`float rate = 3.5;` par compiler error kyun aata hai?", "`3.5` default mein `double` literal hai; `float` ke liye `3.5f` likhna padta hai.", 1,
                    ("float banned hai", false), ("`f` suffix missing hai (default literal is `double`)", true), ("decimal point allowed nahi", false), ("semicolon missing hai", false)),
                Question("`(0.1 + 0.2) == 0.3` ka result `double` mein kya hota hai?", "Binary floating-point representation ki wajah se `0.1 + 0.2 = 0.30000000000000004`, so result `False` hai.", 2,
                    ("True", false), ("False", true), ("Null", false), ("Compile error", false)),
                Question("Approx `15–17` digits precision kis type mein hoti hai?", "`double` (64-bit IEEE 754) ~15–17 digits precision deta hai.", 3,
                    ("float", false), ("double", true), ("byte", false), ("short", false))
            }
        },

        // ============================================================
        // LESSON 4: Decimal Data Type
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 4,
            Title = "Decimal Data Type",
            Slug = "csharp-decimal-type",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Financial accuracy ke liye `decimal` (16 bytes, `m` suffix), float vs double vs decimal, aur GST/salary examples.",
            LearningObjectivesJson = Json(new[]
            {
                "Samajhna ki `decimal` base-10 high-precision arithmetic kyun deta hai.",
                "`float`, `double` aur `decimal` ko size, precision aur use-case par compare karna.",
                "GST, salary, cart total aur banking transactions ke liye explicit rounding note samajhna."
            }),
            WhatIsConcept = "**`decimal`** C# ka **128-bit (16 bytes) base-10** numeric type hai jisme ~28–29 significant digits precision hoti hai — specifically **financial aur monetary** calculations ke liye banaya gaya hai.",
            WhyWeNeedIt = "E-commerce aur Banking mein ek paisa (`0.01`) ka rounding bug hazaron transactions mein bada audit discrepancy ban sakta hai! `0.1m + 0.2m` hamesha exact **`0.3m`** hota hai.",
            HinglishExplanation = "**Quick Table — `float` vs `double` vs `decimal`:**\n- `float` → 4 bytes | ~6–7 digits | Suffix `f` | Games/temp\n- `double` → 8 bytes | ~15–17 digits | Default | Science/GPS\n- **`decimal`** → **16 bytes** | **28–29 digits** | **Suffix `m`** | **Salary, GST, Prices, Banking!**\n\n**Important Production Note:** `decimal` financial decimal arithmetic ke liye best default hai, par **actual banking/ERP systems** mein currency rounding rules (e.g., `Math.Round(val, 2, MidpointRounding.AwayFromZero)`), ISO currency codes aur multi-currency precision rules bhi explicitly define karne padte hain!\n\n**Kab NA use karein?** 3D graphics, ML matrices, ya ultra-high-frequency physics loops mein — wahan `decimal` `double` se slower aur 2x memory leta hai.",
            EnglishTechnicalDefinition = "`decimal` is a 128-bit base-10 floating-point type in C# providing 28–29 significant digits of precision with no binary rounding artifacts for decimal fractions. It requires the `m` or `M` suffix for literals and is preferred for financial math alongside explicit rounding policies.",
            SyntaxCode = """
decimal productPrice = 1499.99m;  // 'm' suffix mandatory!
decimal gst = 18m;
decimal rounded = Math.Round(productPrice, 2, MidpointRounding.AwayFromZero);
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        decimal productPrice = 1499.99m;
        decimal gst = 18m;

        decimal gstAmount = productPrice * gst / 100m;
        decimal finalPrice = productPrice + gstAmount;

        Console.WriteLine($"GST: {gstAmount}");
        Console.WriteLine($"Final Price: {finalPrice}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("decimal productPrice = 1499.99m;", "Base product price exact base-10 decimal mein."),
                Line("decimal gst = 18m;", "GST percentage literal `m` suffix ke saath."),
                Line("decimal gstAmount = productPrice * gst / 100m;", "Exact GST = `1499.99 * 18 / 100 = 269.9982`."),
                Line("decimal finalPrice = productPrice + gstAmount;", "Total = `1769.9882` (billing par rounding apply karte hain: `1769.99`).")
            }),
            ExpectedOutput = "GST: 269.9982\nFinal Price: 1769.9882",
            HowItWorksInternally = "`decimal` binary powers of 2 ki jagah **powers of 10** (`10^-scale`) mein numbers store karta hai — isliye `0.1m`, `0.01m`, `1499.99m` 100% exact rehte hain!",
            AspNetCoreUsage = "EF Core SQL Server migrations mein har `decimal` property par explicit precision define karni chahiye: `[Column(TypeName = \"decimal(18,2)\")]` taaki silent SQL truncation warnings na aayein.",
            AspNetCoreCodeExample = """
public class ProductEntity
{
    public int Id { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Suffix `m` bhoolna", "decimal tax = 0.18;", "decimal tax = 0.18m;", "CS0664: `double` cannot implicitly convert to `decimal`."),
                Mistake("`decimal` aur `double` direct mix karna", "decimal a = 10m; double b = 2.5; var c = a + b;", "decimal a = 10m; decimal b = 2.5m; var c = a + b;", "Compiler `decimal` + `double` mix karne se rokta hai (CS0019).")
            }),
            BestPracticesJson = Json(new[]
            {
                "Hamesha currency, tax, salary aur invoice totals mein `decimal` use karein.",
                "Final payable invoices par explicit `Math.Round(amount, 2, MidpointRounding.AwayFromZero)` apply karein.",
                "SQL Server mein `DECIMAL(18,2)` (ya higher precision where required) explicitly configure karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`decimal` = 16 bytes, 28–29 digits, suffix `m`.",
                "`0.1m + 0.2m == 0.3m` is `True`!",
                "Define explicit rounding rules in real billing systems."
            }),
            Summary = "`decimal` financial accuracy ka gold standard hai — exact base-10 storage aur explicit rounding rules se paisa-accurate applications banti hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine($"decimal 0.1m + 0.2m == 0.3m -> {(0.1m + 0.2m) == 0.3m}");
        decimal raw = 1769.9882m;
        Console.WriteLine($"Rounded Payable: Rs. {Math.Round(raw, 2, MidpointRounding.AwayFromZero):N2}");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Employee Monthly Salary Calculation", "Employee Management", "Basic, HRA aur exact PF deduction with `decimal`.", """
using System;

class Program
{
    static void Main()
    {
        decimal basic = 45000.00m;
        decimal hra = 13500.00m;
        decimal pf = Math.Round(basic * 0.12m, 2, MidpointRounding.AwayFromZero);
        decimal net = basic + hra - pf;
        Console.WriteLine($"Net Salary: Rs. {net:N2} (PF: Rs. {pf:N2})");
    }
}
""", "Net Salary: Rs. 53,100.00 (PF: Rs. 5,400.00)", 1),
                Example("Shopping Cart Total with Rounded GST", "E-commerce", "Real billing precision with `MidpointRounding.AwayFromZero`.", """
using System;

class Program
{
    static void Main()
    {
        decimal price = 1499.99m;
        decimal gstAmount = Math.Round(price * 0.18m, 2, MidpointRounding.AwayFromZero);
        decimal total = price + gstAmount;
        Console.WriteLine($"Price: {price:N2} | GST: {gstAmount:N2} | Payable: {total:N2}");
    }
}
""", "Price: 1,499.99 | GST: 270.00 | Payable: 1,769.99", 2),
                Example("Bank Account Transfer Balance (Production Style)", "Banking", "Exact base-10 arithmetic bina rounding drift ke.", """
using System;

class Program
{
    static void Main()
    {
        decimal balance = 1000.00m;
        balance -= 0.10m;
        balance -= 0.20m;
        Console.WriteLine($"Exact Balance: Rs. {balance:N2} (== 999.70m? {balance == 999.70m})");
    }
}
""", "Exact Balance: Rs. 999.70 (== 999.70m? True)", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Compute Exact GST Amount", "`decimal price = 1000m;` aur `decimal gstRate = 18m;` use karke GST aur final price exact print karein:\n`GST: 180.00 | Total: 1180.00`", """
using System;

class Program
{
    static void Main()
    {
        // decimal calculation yahan likhein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        decimal price = 1000m;
        decimal gstRate = 18m;
        decimal gst = price * gstRate / 100m;
        decimal total = price + gst;
        Console.WriteLine($"GST: {gst:F2} | Total: {total:F2}");
    }
}
""", "GST: 180.00 | Total: 1180.00", "`decimal gst = price * gstRate / 100m;` aur `:F2` formatting use karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`decimal` literal ke end mein kaunsa suffix lagta hai?", "`m` (ya `M`) suffix `decimal` literal batata hai.", 1,
                    ("f", false), ("d", false), ("m", true), ("L", false)),
                Question("`decimal` kitne bytes memory leta hai?", "`decimal` 128-bit = **16 bytes** memory leta hai.", 2,
                    ("4 bytes", false), ("8 bytes", false), ("16 bytes", true), ("32 bytes", false)),
                Question("`0.1m + 0.2m == 0.3m` ka result kya hota hai?", "Base-10 arithmetic ki wajah se exact `True` milta hai.", 3,
                    ("True", true), ("False", false), ("Compile error", false), ("NaN", false))
            }
        },

        // ============================================================
        // LESSON 5: Boolean Data Type
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 5,
            Title = "Boolean Data Type",
            Slug = "csharp-boolean-type",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 12,
            ShortSummary = "`bool` (`true`/`false`), comparison expressions, `if` decision-making aur real application flags.",
            LearningObjectivesJson = Json(new[]
            {
                "`bool` type sirf `true` ya `false` hold karta hai — `1`/`0` nahi!",
                "Comparison operators (`>`, `<`, `==`, `!=`, `>=`, `<=`) se boolean results banana.",
                "Logical conditions aur `if` blocks mein real-world flags use karna."
            }),
            WhatIsConcept = "**`bool`** (Boolean) C# ka logical data type hai jo sirf 2 possible values store karta hai: **`true`** ya **`false`**.",
            WhyWeNeedIt = "Har application decision — *kya user logged in hai? kya payment pass hua? kya product stock mein hai?* — `bool` values se control hota hai!",
            HinglishExplanation = "Sochiye light switch: ya **ON (`true`)** ya **OFF (`false`)**!\n\n- C/C++ mein `1` aur `0` true/false ki tarah chal jaate hain, par **C# mein `if (1)` compile error hai** — condition strictly `bool` honi chahiye!\n- Comparison operators automatically `bool` return karte hain:\n  - `balance >= amount` → `true` / `false`\n  - `stockQty > 0` → `true` / `false`\n\nNaming tip: Booleans ka naam hamesha `is`, `has`, `can` se shuru karein (`isLoggedIn`, `hasPermission`, `canCheckout`).",
            EnglishTechnicalDefinition = "The `bool` keyword aliases `System.Boolean`, which holds exactly two logical values: `true` or `false`. Boolean expressions produced by relational and logical operators drive conditional branching in C#.",
            SyntaxCode = """
bool isLoggedIn = true;
bool hasPermission = false;
bool isEligible = age >= 18;
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        bool isLoggedIn = true;
        bool hasPermission = false;

        Console.WriteLine(isLoggedIn);
        Console.WriteLine(hasPermission);
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("bool isLoggedIn = true;", "User session active hai ya nahi track karta hai."),
                Line("bool hasPermission = false;", "Role/authorization gate represent karta hai."),
                Line("Console.WriteLine(isLoggedIn);", "C# console par capital `True` / `False` print karta hai.")
            }),
            ExpectedOutput = "True\nFalse",
            HowItWorksInternally = "Memory mein `bool` normally 1 byte occupy karta hai. Branching instructions (`if`, `while`) IL `brtrue`/`brfalse` opcodes ke through `bool` flag check karti hain.",
            AspNetCoreUsage = "SQL Server **`BIT`** columns directly C# `bool` properties (`IsActive`, `IsPublished`, `IsEmailVerified`) mein map hoti hain aur Authorization guards control karti hain.",
            AspNetCoreCodeExample = """
if (!user.IsActive || !user.IsEmailVerified)
{
    return Forbid();
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("`if (1)` likhna (C/C++ habit)", "if (1) { Console.WriteLine(\"Yes\"); }", "bool active = true; if (active) { Console.WriteLine(\"Yes\"); }", "C# mein integers boolean mein convert nahi hote (CS0029)."),
                Mistake("`=` (assign) vs `==` (compare)", "if (isPaid = true) { ... }", "if (isPaid) { ... }", "Single `=` value overwrite kar deta hai — `bool` ko seedha `if (isPaid)` likhein!")
            }),
            BestPracticesJson = Json(new[]
            {
                "`if (isActive == true)` ki jagah clean `if (isActive)` likhein.",
                "Positive clear names rakhein (`isEnabled` instead of `isNotDisabled`).",
                "Compound checks ko named bool variables mein todo taaki debugging aasaan ho."
            }),
            QuickNotesJson = Json(new[]
            {
                "`bool` accepts only `true` or `false` (not `1`/`0`).",
                "Console prints `True` / `False`.",
                "Write `if (isReady)` not `if (isReady == true)`."
            }),
            Summary = "`bool` application control-flow aur permissions ka heart hai. Descriptive names aur direct comparisons code ko readable aur bug-free rakhte hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        bool paymentSuccess = true;
        int stock = 4;
        bool canDeliver = paymentSuccess && stock > 0;
        Console.WriteLine($"Can Deliver Order: {canDeliver}");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("E-Commerce Availability & Payment Check", "E-commerce", "Payment success aur product availability se order confirm karna.", """
using System;

class Program
{
    static void Main()
    {
        bool isAvailable = true;
        bool isPaymentSuccess = true;
        if (isAvailable && isPaymentSuccess)
            Console.WriteLine("Order Confirmed!");
        else
            Console.WriteLine("Order Pending");
    }
}
""", "Order Confirmed!", 1),
                Example("Employee Active Status Check", "Employee Management", "Payroll run se pehle active flag validate karna.", """
using System;

class Program
{
    static void Main()
    {
        string emp = "Ritu";
        bool isActive = false;
        Console.WriteLine($"Include {emp} in payroll? {isActive}");
    }
}
""", "Include Ritu in payroll? False", 2),
                Example("Banking Sufficient Balance Expression (Production Style)", "Banking", "Comparison operator se boolean flag derive karna.", """
using System;

class Program
{
    static void Main()
    {
        decimal balance = 12000m;
        decimal transferAmount = 15000m;
        bool hasEnoughBalance = balance >= transferAmount;
        Console.WriteLine($"Transfer Approved: {hasEnoughBalance}");
    }
}
""", "Transfer Approved: False", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Check Payment & Stock Using bool", "`int stock = 5;` aur `bool isPaid = true;` use karke `bool canShip = isPaid && stock > 0;` compute karein aur exact print karein:\n`Can Ship: True`", """
using System;

class Program
{
    static void Main()
    {
        // Boolean check likhein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        int stock = 5;
        bool isPaid = true;
        bool canShip = isPaid && stock > 0;
        Console.WriteLine($"Can Ship: {canShip}");
    }
}
""", "Can Ship: True", "`bool canShip = isPaid && stock > 0;` likhkar print karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Kya C# mein `bool flag = 1;` valid hai?", "Nahi! C# mein `bool` sirf `true` ya `false` accept karta hai.", 1,
                    ("Haan, 1 means true", false), ("Nahi, compile error (CS0029)", true), ("Sirf Debug mode mein", false), ("Sirf static fields mein", false)),
                Question("`Console.WriteLine(5 > 3);` kya print karega?", "`5 > 3` true evaluate hota hai aur console par `True` print hota hai.", 2,
                    ("1", false), ("true", false), ("True", true), ("5", false)),
                Question("Inme se kaunsa `if` check sabse clean C# best practice hai?", "Boolean variable ko directly `if (isValid)` likhna cleanest hota hai.", 3,
                    ("if (isValid == true)", false), ("if (isValid)", true), ("if (isValid != false)", false), ("if (isValid.ToString() == \"True\")", false))
            }
        }
    };
}
