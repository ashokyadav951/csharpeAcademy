using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

/// <summary>
/// Module 06: Strings and Math — Part 2 (Lessons 7–12).
/// Covers Accessing Strings, Special Characters &amp; Raw Strings, Essential String Methods,
/// String Comparison &amp; Culture Safety, StringBuilder &amp; Performance, and the
/// E-Commerce Invoice &amp; Input Normalizer capstone challenge.
/// Balanced quiz option positions (1–4) combine with Part 1 for exact 9/9/9/9 distribution.
/// </summary>
public static class Module06MathStringsPart2Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // 7. Accessing Strings
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 7,
            Title = "Accessing Strings",
            Slug = "csharp-access-strings",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 25,
            ShortSummary = "Zero-based indexing, ^1 end index, range slicing [a..b], Substring, IndexOf, Contains, StartsWith aur EndsWith.",
            LearningObjectivesJson = Json(new[]
            {
                "Indexing (`text[0]`, `text[^1]`) aur range slicing (`text[0..5]`, `text[^4..]`) se characters/substrings nikalna.",
                "`IndexOf()`, `LastIndexOf()`, `Contains()`, `StartsWith()`, `EndsWith()` se search karna.",
                "`IndexOutOfRangeException` aur `IndexOf == -1` edge cases ko safely guard karna."
            }),
            WhatIsConcept = "C# strings character sequences hain jinka har character 0-based index par accessible hota hai. Modern C# index (`^`) aur range (`..`) syntax slicing ko clean aur expressive banate hain.",
            WhyWeNeedIt = "Account numbers mask karna (`****9012`), email se domain extract karna, ya SKU prefix (`ELEC-`) verify karna har enterprise app mein daily tasks hain.",
            HinglishExplanation = "String indexing `0` se start hoti hai (`\"CSharp\"[0]` = `'C'`).\n\n**Modern C# shortcuts:**\n- **`text[^1]`** → last character (`text[text.Length - 1]` ka short form).\n- **`text[0..4]`** → index `0` se `3` tak (`4` **exclusive** hai!).\n- **`text[^4..]`** → last 4 characters (masking ke liye best!).\n- **`text.Substring(start, length)`** → classic slice method.\n\n**Searching methods:**\n- **`IndexOf(\"@\")`** → pehli position return karta hai, **agar nahi mila to `-1`**!\n- **`LastIndexOf(\".\")`** → aakhri position.\n- **`Contains` / `StartsWith` / `EndsWith`** → `bool` return karte hain.",
            EnglishTechnicalDefinition = "String access supports zero-based indexing, System.Index from-end offsets (^), System.Range slicing ([start..end] with exclusive end), Substring extraction, and ordinal/cultural search methods such as IndexOf and StartsWith.",
            SyntaxCode = """
char first = code[0];
char last = code[^1];
string prefix = code[..4];
string tail = code[^4..];
int at = email.IndexOf('@');
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        string account = "987654321098";
        string email = "dev.team@company.com";

        string masked = "****" + account[^4..];
        int atIndex = email.IndexOf('@');
        string domain = atIndex >= 0 ? email[(atIndex + 1)..] : "N/A";

        Console.WriteLine($"First: {account[0]}, Last: {account[^1]}");
        Console.WriteLine($"Masked: {masked}");
        Console.WriteLine($"Domain: {domain}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("account[^4..]", "Last 4 characters (`\"1098\"`) slice karke `\"****\"` ke aage jodta hai."),
                Line("email.IndexOf('@')", "`@` ki index position find karta hai; na mile to `-1` return hota hai."),
                Line("atIndex >= 0 ? email[(atIndex + 1)..] : \"N/A\"", "Guard lagakar `@` ke baad wala domain safely extract karta hai.")
            }),
            ExpectedOutput = "First: 9, Last: 8\nMasked: ****1098\nDomain: company.com",
            HowItWorksInternally = "Range slicing `text[a..b]` internally `Substring` call karta hai aur naya string allocate karta hai. High-frequency zero-allocation parsing mein .NET `ReadOnlySpan<char>` (`text.AsSpan()`) use karta hai.",
            AspNetCoreUsage = "ASP.NET Core logging filters aur API responses mein sensitive fields (card/bank numbers) mask karna aur route/file extensions (`EndsWith(\".pdf\")`) validate karna isi pattern se hota hai.",
            AspNetCoreCodeExample = """
string maskedCard = cardNumber.Length >= 4
    ? $"****-****-{cardNumber[^4..]}"
    : "****";
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("IndexOf ke -1 return ko check na karna", "string domain = email.Substring(email.IndexOf('@') + 1);", "int idx = email.IndexOf('@');\nstring domain = idx >= 0 ? email[(idx + 1)..] : string.Empty;", "Agar `@` absent ho to `-1 + 1 = 0` se poori string silently return ho jaati hai (ya negative start par crash)."),
                Mistake("Range ke end index ko inclusive samajhna", "string s = \"CSharp\"[0..2]; // Expecting CSh", "string s = \"CSharp\"[0..2]; // \"CS\" (end exclusive)", "`[start..end]` mein `end` index include nahi hota.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Slicing se pehle `Length` check karein taaki `ArgumentOutOfRangeException` na aaye.",
                "`IndexOf` ka result hamesha `>= 0` verify karein.",
                "File extension aur prefix checks mein `StringComparison.OrdinalIgnoreCase` pass karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`text[^1]` = last character.",
                "`text[a..b]` excludes index `b`.",
                "`IndexOf()` returns `-1` when not found."
            }),
            Summary = "Index (`^`), range (`..`), aur guarded search methods string extraction aur masking ko clean aur crash-proof banate hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        string sku = "ELEC-9042";
        Console.WriteLine($"Prefix: {sku[..4]}");
        Console.WriteLine($"Is Electronics: {sku.StartsWith("ELEC-", StringComparison.OrdinalIgnoreCase)}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Banking Account Masking", "Banking", "Sensitive account number ke sirf last 4 digits visible rakhna with length guard.", """
using System;

class Program
{
    static void Main()
    {
        string accountNo = "450012349012";
        string masked = accountNo.Length >= 4
            ? "XXXX-" + accountNo[^4..]
            : "XXXX";

        Console.WriteLine($"Masked Account: {masked}");
    }
}
""", "Masked Account: XXXX-9012", 1, true),
                Example("Extract Email Domain", "Employee Management", "`IndexOf('@')` guard ke saath employee email se domain nikalna.", """
using System;

class Program
{
    static void Main()
    {
        string email = "anita.verma@acme.in";
        int at = email.IndexOf('@');
        string domain = at >= 0 ? email[(at + 1)..] : "INVALID";

        Console.WriteLine($"Domain: {domain}");
        Console.WriteLine($"Ends with .in: {email.EndsWith(".in", StringComparison.OrdinalIgnoreCase)}");
    }
}
""", "Domain: acme.in\nEnds with .in: True", 2, true),
                Example("Inventory SKU Prefix & Missing Search", "Inventory Management", "`StartsWith`, `Contains` aur missing character ke liye `IndexOf == -1` demonstrate karna.", """
using System;

class Program
{
    static void Main()
    {
        string sku = "BOOK-7781";
        Console.WriteLine($"Starts BOOK-: {sku.StartsWith("BOOK-", StringComparison.Ordinal)}");
        Console.WriteLine($"Contains 77: {sku.Contains("77", StringComparison.Ordinal)}");
        Console.WriteLine($"Index of X: {sku.IndexOf('X')}");
    }
}
""", "Starts BOOK-: True\nContains 77: True\nIndex of X: -1", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Mask Card Number & Extract Domain",
                    "`card = \"5123456789014321\"` aur `email = \"user@shop.com\"` diye hain. Last 4 digits mask karke aur email domain slice karke print karein:\n`Card: ****4321`\n`Domain: shop.com`",
                    """
using System;

class Program
{
    static void Main()
    {
        string card = "5123456789014321";
        string email = "user@shop.com";

        // Mask aur domain extract karke 2 lines print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        string card = "5123456789014321";
        string email = "user@shop.com";

        string masked = "****" + card[^4..];
        int at = email.IndexOf('@');
        string domain = at >= 0 ? email[(at + 1)..] : string.Empty;

        Console.WriteLine($"Card: {masked}");
        Console.WriteLine($"Domain: {domain}");
    }
}
""",
                    "Card: ****4321\nDomain: shop.com",
                    "`card[^4..]` aur `email.IndexOf('@')` + `email[(at + 1)..]` use karein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 1
                Question("Agar koi substring `IndexOf()` se nahi milti, to kya return hota hai?",
                    "`IndexOf()` aur `LastIndexOf()` substring absent hone par `-1` return karte hain.",
                    1,
                    ("-1", true),
                    ("0", false),
                    ("null", false),
                    ("ArgumentException throw hota hai", false)),
                // Pos 3
                QuestionWithCode("Is code ka exact output kya hoga?",
                    "string word = \"CSharp\";\nConsole.WriteLine(word[1..4]);",
                    "Start index `1` (`'S'`) inclusive hai aur end index `4` (`'r'`) exclusive hai → `\"Sha\"`.",
                    2,
                    ("CSha", false),
                    ("Shar", false),
                    ("Sha", true),
                    ("har", false)),
                // Pos 4
                Question("String `code` ke last 4 characters slice karne ka modern C# syntax kya hai?",
                    "`^4..` end se 4th character se end tak slice karta hai.",
                    3,
                    ("code[4..]", false),
                    ("code[..4]", false),
                    ("code[^1..4]", false),
                    ("code[^4..]", true))
            }
        },

        // ============================================================
        // 8. Special Characters, Escape Sequences & Verbatim/Raw Strings
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 8,
            Title = "Special Characters, Escape Sequences & Verbatim/Raw Strings",
            Slug = "csharp-string-special-characters",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 20,
            ShortSummary = "Escape sequences (\\\", \\\\, \\n, \\t), verbatim strings (@\"...\") aur C# 11/.NET 8 raw string literals (\"\"\"...\"\"\").",
            LearningObjectivesJson = Json(new[]
            {
                "Escape sequences (`\\\"`, `\\'`, `\\\\`, `\\n`, `\\t`) ko sahi tarah use karna.",
                "Windows file paths aur multiline text ke liye verbatim strings (`@\"...\"`) samajhna.",
                "Raw string literals (`\"\"\"...\"\"\"`) se JSON/SQL/XML templates bina escaping ke clean likhna."
            }),
            WhatIsConcept = "Double quotes, backslashes, tabs, aur newlines jaisi special characters normal string mein direct nahi likhi ja sakti. C# iske liye **escape sequences**, **verbatim strings (`@\"...\"`)**, aur **raw string literals (`\"\"\"...\"\"\"`)** deta hai.",
            WhyWeNeedIt = "File paths (`C:\\Reports\\2026\\sales.csv`), quotes inside text, aur JSON API payloads bina raw/verbatim strings ke unreadable `\\\\` aur `\\\"` mess ban jaate hain.",
            HinglishExplanation = "Teen levels of readability:\n1. **Escape Sequences** (normal string):\n   - `\\\"` → double quote, `\\'` → single quote, `\\\\` → backslash\n   - `\\n` → new line, `\\t` → tab\n2. **Verbatim String (`@\"...\"`)**:\n   - Backslash ko literal treat karta hai (`@\"C:\\Logs\\app.log\"`).\n   - Double quote dikhane ke liye `\"\"` likhte hain.\n3. **Raw String Literal (`\"\"\"...\"\"\"`)** — C# 11 / .NET 8 superpower!\n   - Closing `\"\"\"` ki indentation ke hisaab se leading spaces automatically strip ho jaati hain!\n   - JSON, HTML, SQL templates mein **zero escaping** chahiye!",
            EnglishTechnicalDefinition = "C# supports backslash escape sequences in regular literals, verbatim literals (@\"...\") that disable backslash escaping, and raw string literals (\"\"\"...\"\"\") that preserve literal quotes, newlines, and trimmed relative indentation.",
            SyntaxCode = """"
string quoted = "Say \"Hello\"";
string path = @"C:\Exports\Invoices\2026.csv";
string json = """
{
  "status": "ok"
}
""";
"""",
            BasicExampleCode = """"
using System;

class Program
{
    static void Main()
    {
        string message = "Status:\t\"Approved\"";
        string path = @"C:\Data\Exports\orders.csv";
        string json = """
            { "orderId": 101, "paid": true }
            """;

        Console.WriteLine(message);
        Console.WriteLine(path);
        Console.WriteLine(json);
    }
}
"""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("\"Status:\\t\\\"Approved\\\"\"", "`\\t` tab lagata hai aur `\\\"` literal double quotes print karta hai."),
                Line("@\"C:\\Data\\Exports\\orders.csv\"", "`@` ki wajah se har `\\` literal backslash hai — `\\\\` likhne ki zaroorat nahi."),
                Line("\"\"\" ... \"\"\"", "Raw string literal indentation trim karke clean JSON string banata hai.")
            }),
            ExpectedOutput = "Status:\t\"Approved\"\nC:\\Data\\Exports\\orders.csv\n{ \"orderId\": 101, \"paid\": true }",
            HowItWorksInternally = "All three literal forms compile down to ordinary immutable `System.String` objects in IL metadata — runtime par koi extra overhead nahi hota.",
            AspNetCoreUsage = "ASP.NET Core integration tests aur SQL query builders mein raw string literals (`\"\"\"...\"\"\"`) aur interpolated raw strings (`$\"\"\"...\"\"\"`) JSON payloads aur SQL ko dramatically readable banate hain.",
            AspNetCoreCodeExample = """"
string sql = """
    SELECT Id, Name
    FROM Employees
    WHERE IsActive = 1
    """;
"""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Normal string mein unescaped backslash likhna", "string p = \"C:\\new\\test.txt\"; // \\n newline, \\t tab!", "string p = @\"C:\\new\\test.txt\";", "Normal string mein `\\n` newline aur `\\t` tab ban jata hai!"),
                Mistake("Raw string ke content ko closing quotes se kam indent karna", "string s = \"\"\"\nhello\n    \"\"\";", "string s = \"\"\"\n    hello\n    \"\"\";", "Har content line ko closing `\"\"\"` ke barabar ya usse zyada indent karna zaroori hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "File paths cross-platform build karne ke liye `Path.Combine()` use karein, hard-coded slashes nahi.",
                "JSON/SQL/XML multiline literals ke liye C# 11+ raw string literals (`\"\"\"...\"\"\"`) prefer karein.",
                "Interpolated raw string mein literal JSON braces chahiye to `$$\"\"\"...{{...}}\"\"\"` pattern use karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`@\"C:\\Logs\"` = verbatim (no backslash escaping).",
                "`\"\"\"...\"\"\"` = raw string literal (zero quote escaping).",
                "`\\n` = newline, `\\t` = tab, `\\\"` = quote."
            }),
            Summary = "Escape sequences, verbatim strings, aur raw string literals special characters aur multiline templates ko clean aur bug-free rakhte hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Item\tQty\nBook\t3");
        Console.WriteLine(@"Path: C:\Academy\demo.cs");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Inventory Export File Path", "Inventory Management", "Verbatim string `@\"...\"` ke saath Windows export path cleanly store aur print karna.", """
using System;

class Program
{
    static void Main()
    {
        string folder = @"C:\Inventory\Reports\2026";
        string label = "File Path: \"" + folder + "\\stock.csv\"";
        Console.WriteLine(folder);
        Console.WriteLine(label);
    }
}
""", "C:\\Inventory\\Reports\\2026\nFile Path: \"C:\\Inventory\\Reports\\2026\\stock.csv\"", 1, true),
                Example("Tab-Formatted Console Report", "Employee Management", "`\\t` aur `\\n` escape sequences se compact receipt/table header print karna.", """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Code\tDept\nE101\tHR\nE102\tIT");
    }
}
""", "Code\tDept\nE101\tHR\nE102\tIT", 2),
                Example("API JSON Payload via Raw String", "E-commerce", "Raw string literal `\"\"\"...\"\"\"` se bina escaping ke clean JSON template banana.", """"
using System;

class Program
{
    static void Main()
    {
        string payload = """
            {
              "sku": "MON-27",
              "qty": 2
            }
            """;
        Console.WriteLine(payload);
    }
}
"""", "{\n  \"sku\": \"MON-27\",\n  \"qty\": 2\n}", 3, true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Format Path & Multiline Header",
                    "Verbatim string use karke path `C:\\Reports\\daily.csv` aur raw string literal se exact line `{\"ok\":true}` print karein.\nExpected output:\n`C:\\Reports\\daily.csv`\n`{\"ok\":true}`",
                    """
using System;

class Program
{
    static void Main()
    {
        // Verbatim path aur raw JSON string print karein
    }
}
""",
                    """"
using System;

class Program
{
    static void Main()
    {
        string path = @"C:\Reports\daily.csv";
        string json = """
            {"ok":true}
            """;

        Console.WriteLine(path);
        Console.WriteLine(json);
    }
}
"""",
                    "C:\\Reports\\daily.csv\n{\"ok\":true}",
                    "`@\"C:\\Reports\\daily.csv\"` aur triple-quote raw string literal use karein.",
                    1,
                    10,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 2
                Question("Normal string `\"C:\\new\\test\"` mein kya problem hoti hai?",
                    "`\\n` newline aur `\\t` tab escape sequence ban jaate hain; path ke liye `@\"...\"` ya `\\\\` chahiye.",
                    1,
                    ("Compilation error aata hai", false),
                    ("`\\n` newline aur `\\t` tab ki tarah interpret hote hain", true),
                    ("String empty ho jati hai", false),
                    ("Koi problem nahi hoti", false)),
                // Pos 1
                Question("Verbatim string `@\"C:\\Temp\\app.log\"` mein kitne backslashes print honge?",
                    "Verbatim string mein har backslash literal hota hai — exact 2 backslashes print honge.",
                    2,
                    ("2", true),
                    ("4", false),
                    ("1", false),
                    ("0", false)),
                // Pos 3
                Question("C# 11 / .NET 8 mein bina escaping ke multiline JSON template likhne ka sabse clean tareeka kaunsa hai?",
                    "Raw string literals (`\"\"\"...\"\"\"`) quotes aur newlines ko bina escape kiye preserve karte hain.",
                    3,
                    ("Single quotes '...'", false),
                    ("StringBuilder.AppendChar", false),
                    ("Raw string literal \"\"\"...\"\"\"", true),
                    ("Double dollar $$' '", false))
            }
        },

        // ============================================================
        // 9. Essential String Methods
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 9,
            Title = "Essential String Methods",
            Slug = "csharp-string-methods",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 25,
            ShortSummary = "Trim, ToUpperInvariant/ToLowerInvariant, Replace, Remove, Insert, PadLeft/PadRight aur Split(RemoveEmptyEntries).",
            LearningObjectivesJson = Json(new[]
            {
                "Messy user inputs ko `Trim()`, `ToLowerInvariant()`, aur `Replace()` se normalize karna.",
                "`PadLeft()` / `PadRight()` aur `Insert()` / `Remove()` se formatted IDs/codes banana.",
                "`Split()` with `StringSplitOptions.RemoveEmptyEntries | TrimEntries` se CSV records cleanly parse karna."
            }),
            WhatIsConcept = "`System.String` ke built-in transformation methods text cleaning, normalization, formatting, aur parsing ko readable method chains mein handle karte hain.",
            WhyWeNeedIt = "Real user data kabhi clean nahi hota — extra spaces, mixed casing (`  Rahul.K@DEMO.Com  `), double commas CSV mein, aur inconsistent ID padding sab production bugs banate hain.",
            HinglishExplanation = "Data cleaning toolbox ke top methods:\n- **`Trim()` / `TrimStart()` / `TrimEnd()`** → leading/trailing spaces hatata hai.\n- **`ToUpperInvariant()` / `ToLowerInvariant()`** → culture-safe case conversion (login emails, SKU codes).\n- **`Replace(old, new)`** → substring/char replace karta hai.\n- **`PadLeft(5, '0')` / `PadRight(10, '.')`** → fixed-width strings (`\"42\"` → `\"00042\"`).\n- **`Insert(idx, val)` / `Remove(idx, count)`** → specific position par edit.\n- **`Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)`** → ek hi line mein split + empty remove + trim!",
            EnglishTechnicalDefinition = "System.String provides pure, non-mutating manipulation methods including Trim, culture-invariant casing, Replace, Insert, Remove, PadLeft/PadRight, and Split with StringSplitOptions flags.",
            SyntaxCode = """
string email = raw.Trim().ToLowerInvariant();
string code = "42".PadLeft(5, '0'); // "00042"
string[] parts = csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        string rawInput = "  Laptop ,  Mouse , , Keyboard  ";
        string[] items = rawInput.Split(
            ',',
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        string invId = "42".PadLeft(5, '0');

        Console.WriteLine($"Count: {items.Length}");
        Console.WriteLine($"Items: {string.Join(" | ", items)}");
        Console.WriteLine($"Invoice: INV-{invId}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries", "Bina loop ke empty elements drop aur har item trim hota hai."),
                Line("\"42\".PadLeft(5, '0')", "Total width 5 banane ke liye left mein `'0'` pad karta hai (`\"00042\"`)."),
                Line("string.Join(\" | \", items)", "Cleaned array items ko display format mein print karta hai.")
            }),
            ExpectedOutput = "Count: 3\nItems: Laptop | Mouse | Keyboard\nInvoice: INV-00042",
            HowItWorksInternally = "Har transformation method immutable pattern follow karke naya string return karta hai. `Split` ke saath `TrimEntries` flag .NET 5+ mein available hai aur manual `.Select(x => x.Trim())` se clean aur faster hai.",
            AspNetCoreUsage = "ASP.NET Core import APIs aur user registration handlers incoming CSV tags, usernames, aur phone numbers ko save karne se pehle `Trim().ToLowerInvariant()` / `Replace` se normalize karte hain.",
            AspNetCoreCodeExample = """
string normalizedEmail = dto.Email.Trim().ToLowerInvariant();
string[] tags = dto.TagsCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Split ke empty entries ko ignore na karna", "var parts = \"a,,b\".Split(','); // Length 3!", "var parts = \"a,,b\".Split(',', StringSplitOptions.RemoveEmptyEntries);", "Bina `RemoveEmptyEntries` ke consecutive commas empty `\"\"` items banate hain."),
                Mistake("s.Trim() call karke reassign bhool jana", "email.Trim();\nSave(email);", "email = email.Trim();", "String immutable hone ki wajah se `email` unchanged reh jata hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Machine keys/emails normalize karne ke liye `ToLowerInvariant()` / `ToUpperInvariant()` use karein.",
                "CSV strings split karte waqt `RemoveEmptyEntries | TrimEntries` combine karein.",
                "Long method chains se readability maintain karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`\"7\".PadLeft(4, '0')` → `\"0007\"`.",
                "`Split` flags can be combined with bitwise `|`.",
                "`Replace(\"-\", \"\")` removes dashes cleanly."
            }),
            Summary = "Essential string methods messy real-world input ko clean, normalized aur structured application data mein convert karte hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        string phone = "+91-98765-43210";
        Console.WriteLine(phone.Replace("-", ""));
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Employee Email Normalization", "Employee Management", "Whitespace trim, case normalize aur accidental double-dot cleanup.", """
using System;

class Program
{
    static void Main()
    {
        string raw = "  Sonia..Kapoor@ACME.Com  ";
        string clean = raw.Trim().Replace("..", ".").ToLowerInvariant();
        Console.WriteLine($"Clean Email: {clean}");
    }
}
""", "Clean Email: sonia.kapoor@acme.com", 1, true),
                Example("E-commerce CSV Parsing", "E-commerce", "Messy CSV line ko `RemoveEmptyEntries | TrimEntries` se clean array mein parse karna.", """
using System;

class Program
{
    static void Main()
    {
        string csv = "  Shoes , , Watch , Bag  ";
        string[] products = csv.Split(
            ',',
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        Console.WriteLine($"Parsed: {products.Length}");
        Console.WriteLine(string.Join(", ", products));
    }
}
""", "Parsed: 3\nShoes, Watch, Bag", 2, true),
                Example("Inventory Padded Invoice Code", "Inventory Management", "`PadLeft` aur `Insert` se structured invoice reference banana.", """
using System;

class Program
{
    static void Main()
    {
        string num = "87".PadLeft(5, '0');
        string code = $"INV{num}".Insert(3, "-");
        Console.WriteLine(code);
    }
}
""", "INV-00087", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Clean Customer CSV Record",
                    "`raw = \"  AARAV  ,  Aarav@Demo.COM , 42  \"` ko split (`RemoveEmptyEntries | TrimEntries`), email lowercase aur id `PadLeft(4, '0')` karke print karein:\n`Name: AARAV`\n`Email: aarav@demo.com`\n`ID: CUST-0042`",
                    """
using System;

class Program
{
    static void Main()
    {
        string raw = "  AARAV  ,  Aarav@Demo.COM , 42  ";

        // Split, normalize aur PadLeft se exact 3 lines print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        string raw = "  AARAV  ,  Aarav@Demo.COM , 42  ";
        string[] parts = raw.Split(
            ',',
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        Console.WriteLine($"Name: {parts[0]}");
        Console.WriteLine($"Email: {parts[1].ToLowerInvariant()}");
        Console.WriteLine($"ID: CUST-{parts[2].PadLeft(4, '0')}");
    }
}
""",
                    "Name: AARAV\nEmail: aarav@demo.com\nID: CUST-0042",
                    "`parts[1].ToLowerInvariant()` aur `parts[2].PadLeft(4, '0')` use karein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 4
                QuestionWithCode("Is code ka output kya hoga?",
                    "string s = \"  Hi  \";\ns.Trim();\nConsole.WriteLine(s.Length);",
                    "`s.Trim()` ka return value assign nahi hua, isliye original string length `6` (2+2+2) hi rehti hai.",
                    1,
                    ("2", false),
                    ("4", false),
                    ("0", false),
                    ("6", true)),
                // Pos 2
                Question("`\"a, , b\".Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)` kitne elements return karega?",
                    "Blank whitespace-only entry trim hone ke baad empty ban jati hai aur remove ho jaati hai → 2 items (`\"a\"`, `\"b\"`).",
                    2,
                    ("3", false),
                    ("2", true),
                    ("4", false),
                    ("1", false)),
                // Pos 1
                Question("String `\"9\"` ko `\"0009\"` banane ke liye kaunsa method use karenge?",
                    "`PadLeft(4, '0')` total length 4 banane ke liye left mein `'0'` add karta hai.",
                    3,
                    ("\"9\".PadLeft(4, '0')", true),
                    ("\"9\".PadRight(4, '0')", false),
                    ("\"9\".Insert(0, \"0000\")", false),
                    ("\"9\".TrimStart('0')", false))
            }
        },

        // ============================================================
        // 10. String Comparison & Culture Safety
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 10,
            Title = "String Comparison & Culture Safety",
            Slug = "csharp-string-comparison",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 25,
            ShortSummary = "== vs string.Equals(), StringComparison.Ordinal / OrdinalIgnoreCase, Turkish-I pitfall aur string.Compare().",
            LearningObjectivesJson = Json(new[]
            {
                "`string.Equals(a, b, StringComparison.OrdinalIgnoreCase)` ko `.ToLower() ==` ke better alternative ke roop mein use karna.",
                "`Ordinal`, `OrdinalIgnoreCase`, aur `CurrentCulture` ke beech difference samajhna (including Turkish-I bug).",
                "`string.Compare()` se deterministic sorting logic likhna."
            }),
            WhatIsConcept = "String comparison decide karta hai ki do strings equal hain ya sorting order mein kaun pehle aayega. `StringComparison` enum exact rules (byte-level ordinal vs human culture) control karta hai.",
            WhyWeNeedIt = "Emails, promo codes, API keys, aur roles compare karte waqt culture-dependent comparison ya `.ToLower() ==` silent security bugs aur unnecessary memory allocations create kar sakta hai.",
            HinglishExplanation = "**Beginner habit (avoid in production):**\n`if (email.ToLower() == \"admin@site.com\")` ❌\nProblem 1: Extra temporary string allocate karta hai.\nProblem 2: Turkish locale (`tr-TR`) mein `'I'.ToLower()` dotless `'ı'` ban jata hai — **`\"ADMIN\"` ya `\"FILE\"` fail ho sakta hai!**\n\n**Professional way:**\n`if (string.Equals(email, \"admin@site.com\", StringComparison.OrdinalIgnoreCase))` ✅\n- **`Ordinal`** → exact case-sensitive match (passwords, tokens, IDs).\n- **`OrdinalIgnoreCase`** → culture-safe case-insensitive match (emails, promo codes, headers).\n- **`CurrentCulture` / `CurrentCultureIgnoreCase`** → user-facing alphabetical sorting (UI lists).\n- **`string.Compare(a, b, comparison)`** → `< 0` (a pehle), `0` (equal), `> 0` (a baad mein).",
            EnglishTechnicalDefinition = "StringComparison specifies exact lexical semantics. Ordinal and OrdinalIgnoreCase perform fast, culture-agnostic UTF-16 comparisons without allocating intermediate strings, preventing locale defects such as the Turkish-I problem.",
            SyntaxCode = """
bool sameEmail = string.Equals(input, stored, StringComparison.OrdinalIgnoreCase);
bool exactToken = string.Equals(tokenA, tokenB, StringComparison.Ordinal);
int order = string.Compare("SKU-10", "SKU-20", StringComparison.Ordinal); // < 0
""",
            BasicExampleCode = """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        string inputEmail = "User@Demo.COM";
        string dbEmail = "user@demo.com";

        bool match = string.Equals(inputEmail, dbEmail, StringComparison.OrdinalIgnoreCase);
        bool exact = string.Equals(inputEmail, dbEmail, StringComparison.Ordinal);
        int sortResult = string.Compare("ALPHA", "BETA", StringComparison.Ordinal);

        Console.WriteLine($"IgnoreCase: {match}");
        Console.WriteLine($"Ordinal Exact: {exact}");
        Console.WriteLine($"ALPHA < BETA: {sortResult < 0}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("string.Equals(inputEmail, dbEmail, StringComparison.OrdinalIgnoreCase)", "Zero allocation aur locale-safe case-insensitive comparison (`True`)."),
                Line("string.Equals(inputEmail, dbEmail, StringComparison.Ordinal)", "Exact byte-level case-sensitive comparison (`False`)."),
                Line("string.Compare(\"ALPHA\", \"BETA\", StringComparison.Ordinal)", "Negative value return karta hai kyunki `\"ALPHA\"` pehle aata hai.")
            }),
            ExpectedOutput = "IgnoreCase: True\nOrdinal Exact: False\nALPHA < BETA: True",
            HowItWorksInternally = "`Ordinal` comparison runtime mein vectorized SIMD instructions se seedha UTF-16 code units compare karta hai — culture tables load nahi karni padti, isliye yeh sabse fast aur predictable option hai.",
            AspNetCoreUsage = "ASP.NET Core authentication, role checks, HTTP header matching, aur promo-code validation endpoints hamesha `OrdinalIgnoreCase` ya `Ordinal` comparison use karte hain.",
            AspNetCoreCodeExample = """
bool isValidPromo = string.Equals(
    request.PromoCode?.Trim(),
    "WELCOME10",
    StringComparison.OrdinalIgnoreCase);
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Email/role compare ke liye .ToLower() == use karna", "if (role.ToLower() == \"admin\") { }", "if (string.Equals(role, \"admin\", StringComparison.OrdinalIgnoreCase)) { }", "`.ToLower()` extra string allocate karta hai aur Turkish jaise locales mein fail ho sakta hai."),
                Mistake("Security token comparison mein IgnoreCase lagana", "string.Equals(token, expected, StringComparison.OrdinalIgnoreCase)", "string.Equals(token, expected, StringComparison.Ordinal)", "Tokens/keys case-sensitive hote hain; IgnoreCase security weak karta hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Machine identifiers (SKU, role, header, email) ke liye `Ordinal` ya `OrdinalIgnoreCase` explicitly pass karein.",
                "UI alphabetical lists sort karte waqt hi `CurrentCulture` use karein.",
                "Dictionary mein case-insensitive keys ke liye `StringComparer.OrdinalIgnoreCase` pass karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Prefer `string.Equals(a, b, StringComparison.OrdinalIgnoreCase)` over `.ToLower() ==`.",
                "`Ordinal` is fastest & immune to Turkish-I culture bugs.",
                "`string.Compare` returns `< 0`, `0`, or `> 0`."
            }),
            Summary = "Explicit `StringComparison` rules allocation kam karte hain, cross-locale bugs khatam karte hain aur authentication/search ko reliable banate hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(string.Equals("SAVE20", "save20", StringComparison.OrdinalIgnoreCase));
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Authentication Email Check", "Authentication", "Null-safe `string.Equals` with `OrdinalIgnoreCase` login lookup.", """
using System;

class Program
{
    static void Main()
    {
        string? entered = "  Admin@App.IO ";
        string stored = "admin@app.io";

        bool matched = string.Equals(entered?.Trim(), stored, StringComparison.OrdinalIgnoreCase);
        Console.WriteLine($"Email Match: {matched}");
    }
}
""", "Email Match: True", 1, true),
                Example("E-commerce Promo Code Matcher", "E-commerce", "Case-insensitive promo code matching bina `.ToLower()` allocation ke.", """
using System;

class Program
{
    static void Main()
    {
        string userCode = "festive15";
        bool valid = string.Equals(userCode, "FESTIVE15", StringComparison.OrdinalIgnoreCase);
        Console.WriteLine($"Promo Valid: {valid}");
    }
}
""", "Promo Valid: True", 2, true),
                Example("Turkish-I Culture Demo & Ordinal Sort", "Banking", "Culture-safe comparison vs `Ordinal` sorting behavior (`string.Compare`).", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        var tr = new CultureInfo("tr-TR");
        bool cultureResult = StringComparer.Create(tr, ignoreCase: true).Equals("FILE", "file");
        bool ordinalResult = string.Equals("FILE", "file", StringComparison.OrdinalIgnoreCase);
        int sortCmp = string.Compare("INV-01", "INV-02", StringComparison.Ordinal);

        Console.WriteLine($"tr-TR FILE==file: {cultureResult}");
        Console.WriteLine($"Ordinal FILE==file: {ordinalResult}");
        Console.WriteLine($"INV-01 before INV-02: {sortCmp < 0}");
    }
}
""", "tr-TR FILE==file: False\nOrdinal FILE==file: True\nINV-01 before INV-02: True", 3, true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Safe Email & Promo Code Matcher",
                    "`email = \"Rahul@Site.COM\"`, `storedEmail = \"rahul@site.com\"` aur `promo = \"sale10\"` diye hain. `string.Equals` with `OrdinalIgnoreCase` aur `Ordinal` se print karein:\n`Email OK: True`\n`Promo Exact: False`\n`Promo IgnoreCase: True`",
                    """
using System;

class Program
{
    static void Main()
    {
        string email = "Rahul@Site.COM";
        string storedEmail = "rahul@site.com";
        string promo = "sale10";

        // string.Equals se exact 3 lines print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        string email = "Rahul@Site.COM";
        string storedEmail = "rahul@site.com";
        string promo = "sale10";

        Console.WriteLine($"Email OK: {string.Equals(email, storedEmail, StringComparison.OrdinalIgnoreCase)}");
        Console.WriteLine($"Promo Exact: {string.Equals(promo, "SALE10", StringComparison.Ordinal)}");
        Console.WriteLine($"Promo IgnoreCase: {string.Equals(promo, "SALE10", StringComparison.OrdinalIgnoreCase)}");
    }
}
""",
                    "Email OK: True\nPromo Exact: False\nPromo IgnoreCase: True",
                    "Teeno comparisons mein `StringComparison.OrdinalIgnoreCase` ya `StringComparison.Ordinal` pass karein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 3
                Question("Production code mein email/role case-insensitive compare karne ka best tareeka kaunsa hai?",
                    "`string.Equals` + `OrdinalIgnoreCase` bina extra allocation ke aur culture-safe tarike se compare karta hai.",
                    1,
                    ("a.ToLower() == b.ToLower()", false),
                    ("a == b", false),
                    ("string.Equals(a, b, StringComparison.OrdinalIgnoreCase)", true),
                    ("a.ToUpper().Equals(b)", false)),
                // Pos 4
                Question("Turkish locale (`tr-TR`) mein `string.Equals(\"FILE\", \"file\", ...)` kis comparison mein `False` de sakta hai?",
                    "Culture-sensitive comparison mein `'I'`/`'i'` mapping alag hoti hai; `OrdinalIgnoreCase` is bug se immune hai.",
                    2,
                    ("StringComparison.OrdinalIgnoreCase", false),
                    ("Ordinal exact check with same case", false),
                    ("string.CompareLength", false),
                    ("Culture-sensitive comparison (e.g. tr-TR)", true)),
                // Pos 2
                Question("`string.Compare(\"A\", \"B\", StringComparison.Ordinal)` kaisa value return karta hai?",
                    "`\"A\"` lexicographically `\"B\"` se pehle aata hai, isliye negative integer (`< 0`) return hota hai.",
                    3,
                    ("Positive integer (> 0)", false),
                    ("Negative integer (< 0)", true),
                    ("Zero (0)", false),
                    ("Boolean true", false))
            }
        },

        // ============================================================
        // 11. StringBuilder & String Performance
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 11,
            Title = "StringBuilder & String Performance",
            Slug = "csharp-stringbuilder-performance",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 25,
            ShortSummary = "Mutable StringBuilder (System.Text), Append/AppendLine/Replace/Clear, Capacity vs Length aur loop performance.",
            LearningObjectivesJson = Json(new[]
            {
                "Samajhna ki loop ke andar `string +=` O(n²) memory allocations kyun karta hai.",
                "`StringBuilder` ke core methods (`Append`, `AppendLine`, `Insert`, `Replace`, `Clear`, `ToString`) use karna.",
                "Kab `StringBuilder` use karein aur kab normal interpolation/Concat better hai — practical engineering judgment."
            }),
            WhatIsConcept = "`System.Text.StringBuilder` ek **mutable character buffer** hai jo baar-baar naye `string` objects banaye bina text build, insert, replace aur clear karne deta hai.",
            WhyWeNeedIt = "Agar aap 10,000-row CSV ya large HTML invoice loop ke andar `result += row` se banayenge, to har iteration mein poora text copy hoga — slow CPU + heavy Garbage Collection pressure!",
            HinglishExplanation = "Normal `string` ko **stone tablet** samjho (har edit = naya tablet). **`StringBuilder` ek whiteboard** hai — usi buffer par likhte jao, erase/replace karo, aur end mein ek baar `.ToString()` se final snapshot nikal lo!\n\nKey methods:\n- **`Append(val)` / `AppendLine(val)`** → buffer ke end mein add karta hai.\n- **`Insert(idx, val)` / `Replace(old, new)`** → buffer ke andar direct edit.\n- **`Clear()`** → buffer reset karta hai (`Length = 0`, capacity reuse hoti hai!).\n- **`Length` vs `Capacity`** → current chars vs allocated buffer size.\n\n**When NOT to use `StringBuilder`:** Sirf 2–4 fixed strings jodna ho (`$\"{first} {last}\"`) to normal interpolation faster aur cleaner hai!",
            EnglishTechnicalDefinition = "StringBuilder maintains a resizable mutable character buffer (chunked array) for amortized O(1) appends, preventing quadratic copying and GC pressure caused by repeated immutable string concatenation inside loops.",
            SyntaxCode = """
var sb = new StringBuilder(capacity: 128);
sb.Append("Order: ").AppendLine("101");
sb.Replace("101", "102");
string result = sb.ToString();
""",
            BasicExampleCode = """
using System;
using System.Text;

class Program
{
    static void Main()
    {
        var sb = new StringBuilder(capacity: 64);
        sb.AppendLine("ID,Product");

        for (int i = 1; i <= 3; i++)
        {
            sb.Append(i).Append(",Item-").AppendLine(i.ToString());
        }

        string output = sb.ToString().ReplaceLineEndings("\n");
        Console.Write(output);
        Console.WriteLine($"Length: {output.Length}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("var sb = new StringBuilder(capacity: 64);", "Initial 64-char buffer reserve hota hai taaki resize kam ho."),
                Line("sb.Append(i).Append(\",Item-\").AppendLine(i.ToString());", "Fluent chaining se har row usi mutable buffer mein append hoti hai."),
                Line("Console.Write(sb.ToString());", "End mein sirf 1 final `string` object generate hota hai (`AppendLine` newline already add kar chuka hai).")
            }),
            ExpectedOutput = "ID,Product\n1,Item-1\n2,Item-2\n3,Item-3\nLength: 38",
            HowItWorksInternally = "`StringBuilder` internally `char[]` chunk buffers use karta hai. Jab chunk bhar jata hai to naya chunk link hota hai (poora purana content copy kiye bina), aur `.ToString()` ke waqt exact length ka single `string` banta hai.",
            AspNetCoreUsage = "ASP.NET Core CSV/report exporters, email body builders, aur structured diagnostic dump builders loops mein `StringBuilder` use karte hain (extreme hot paths mein `StringBuilder` pooling via `ObjectPool`).",
            AspNetCoreCodeExample = """
var csv = new StringBuilder();
csv.AppendLine("EmpId,Name,Salary");
foreach (var emp in employees)
{
    csv.Append(emp.Id).Append(',').Append(emp.Name).Append(',').AppendLine(emp.Salary.ToString("F2", CultureInfo.InvariantCulture));
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Loop mein string += use karna", "string csv = \"\";\nfor (int i = 0; i < 5000; i++) csv += i + \",\";", "var sb = new StringBuilder();\nfor (int i = 0; i < 5000; i++) sb.Append(i).Append(',');", "5000 iterations mein `+=` ~5000 temporary large strings allocate karta hai."),
                Mistake("2 strings jodne ke liye unnecessary StringBuilder banana", "var sb = new StringBuilder();\nsb.Append(first).Append(\" \").Append(last);", "string full = $\"{first} {last}\";", "Known small count ke liye interpolation simpler aur zero-extra-object hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Loops ya unknown iteration count ke string building ke liye `StringBuilder` use karein.",
                "Rough size pata ho to constructor mein initial `capacity` dein.",
                "`sb.Append(a).Append(b)` likhein — `sb.Append($\"{a}{b}\")` se extra formatting avoid hoti hai (though .NET 6+ has interpolated handler)."
            }),
            QuickNotesJson = Json(new[]
            {
                "`StringBuilder` is mutable (`System.Text`).",
                "`Length` = chars currently stored; `Capacity` = buffer size.",
                "Use interpolation for 2–4 strings; `StringBuilder` for loops."
            }),
            Summary = "`StringBuilder` loops mein massive memory aur speed bachata hai jabki simple fixed-part text ke liye interpolation best rehta hai.",
            StarterPlaygroundCode = """
using System;
using System.Text;

class Program
{
    static void Main()
    {
        var sb = new StringBuilder();
        sb.Append("Hello").Append(' ').Append("World!");
        Console.WriteLine(sb.ToString());
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("E-commerce Invoice Lines Builder", "E-commerce", "Multiple order items ko loop mein `StringBuilder` se formatted receipt text mein assemble karna.", """
using System;
using System.Globalization;
using System.Text;

class Program
{
    static void Main()
    {
        string[] items = { "Pen", "Notebook" };
        decimal[] prices = { 25.00m, 120.50m };

        var sb = new StringBuilder();
        sb.AppendLine("=== RECEIPT ===");
        for (int i = 0; i < items.Length; i++)
        {
            sb.Append(items[i])
              .Append(": ")
              .AppendLine(prices[i].ToString("F2", CultureInfo.InvariantCulture));
        }

        Console.Write(sb.ToString());
    }
}
""", "=== RECEIPT ===\nPen: 25.00\nNotebook: 120.50", 1, true),
                Example("Replace & Clear Buffer Reuse", "Employee Management", "Existing `StringBuilder` buffer mein `Replace` aur `Clear()` se reuse demonstrate karna.", """
using System;
using System.Text;

class Program
{
    static void Main()
    {
        var sb = new StringBuilder("Hello {NAME}");
        sb.Replace("{NAME}", "Devika");
        Console.WriteLine(sb.ToString());

        sb.Clear();
        Console.WriteLine($"After Clear Length: {sb.Length}");
        sb.Append("Done");
        Console.WriteLine(sb.ToString());
    }
}
""", "Hello Devika\nAfter Clear Length: 0\nDone", 2, true),
                Example("Audit Log Builder (Capacity Note)", "Banking", "Audit log parts build karke final single message emit karna.", """
using System;
using System.Text;

class Program
{
    static void Main()
    {
        var log = new StringBuilder(capacity: 64);
        log.Append("[AUDIT] ");
        log.Append("Action=Transfer ");
        log.Append("Status=OK");
        Console.WriteLine(log.ToString());
        Console.WriteLine($"Has Buffer: {log.Capacity >= log.Length}");
    }
}
""", "[AUDIT] Action=Transfer Status=OK\nHas Buffer: True", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Generate Inventory CSV with StringBuilder",
                    "Header `SKU,Qty` aur 3 rows (`A1,10`, `A2,20`, `A3,30`) ek `for` loop aur `StringBuilder` use karke print karein.\nExpected output:\n`SKU,Qty`\n`A1,10`\n`A2,20`\n`A3,30`",
                    """
using System;
using System.Text;

class Program
{
    static void Main()
    {
        var sb = new StringBuilder();
        // Header + loop rows append karke print karein
    }
}
""",
                    """
using System;
using System.Text;

class Program
{
    static void Main()
    {
        var sb = new StringBuilder();
        sb.AppendLine("SKU,Qty");
        for (int i = 1; i <= 3; i++)
        {
            sb.Append('A').Append(i).Append(',').AppendLine((i * 10).ToString());
        }

        Console.Write(sb.ToString());
    }
}
""",
                    "SKU,Qty\nA1,10\nA2,20\nA3,30",
                    "`sb.AppendLine(\"SKU,Qty\");` aur `for (int i = 1; i <= 3; i++)` use karein; `Console.Write(sb.ToString())` extra blank line avoid karta hai.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 1
                Question("Loop ke andar 10,000 rows concatenate karne ke liye `StringBuilder` kyun prefer karte hain?",
                    "`StringBuilder` mutable buffer use karta hai, isliye repeated full-string copying aur GC pressure avoid hota hai.",
                    1,
                    ("Kyunki yeh mutable buffer use karke allocations aur copying dramatically kam karta hai", true),
                    ("Kyunki yeh integers ko automatic round karta hai", false),
                    ("Kyunki normal `string` mein `+` allowed nahi hai", false),
                    ("Kyunki `StringBuilder` value type hai", false)),
                // Pos 3
                Question("`sb.Clear()` call karne par kya hota hai?",
                    "`Clear()` `Length` ko `0` karta hai lekin existing allocated capacity ko reuse ke liye rakhta hai.",
                    2,
                    ("Variable null ho jata hai", false),
                    ("Object garbage collect ho jata hai", false),
                    ("Length 0 ho jata hai aur buffer reuse hota hai", true),
                    ("Compilation error aata hai", false)),
                // Pos 2
                Question("Sirf `firstName` aur `lastName` ko space ke saath ek baar jodna ho to kya best choice hai?",
                    "Chhote fixed count ke strings ke liye interpolation `$\"{firstName} {lastName}\"` cleaner aur faster hai.",
                    3,
                    ("StringBuilder(1024)", false),
                    ("String interpolation $\"{firstName} {lastName}\"", true),
                    ("Manual char array loop", false),
                    ("string.Compare()", false))
            }
        },

        // ============================================================
        // 12. E-Commerce Invoice & Input Normalizer (Capstone Challenge)
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 12,
            Title = "E-Commerce Invoice & Input Normalizer",
            Slug = "csharp-math-strings-code-challenge",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 35,
            ShortSummary = "Module 06 capstone: messy inputs normalize karo, Math se tax/discount/boxes calculate karo aur StringBuilder se receipt banao.",
            LearningObjectivesJson = Json(new[]
            {
                "String cleaning (`Trim`, `ToLowerInvariant`, `Split`, `OrdinalIgnoreCase`) ko ek real checkout pipeline mein combine karna.",
                "Financial calculations (`Math.Round` `AwayFromZero`, `Math.Clamp`, `Math.Ceiling`) ko locale-independently apply karna.",
                "Masked account number (`[^4..]`) aur clean formatted receipt **`StringBuilder`** se generate karna."
            }),
            WhatIsConcept = "Yeh Module 06 ka **capstone coding challenge** hai jisme aap `System.Math` aur `System.String`/`StringBuilder` ke sab core skills ek realistic E-commerce checkout receipt generator mein apply karte hain.",
            WhyWeNeedIt = "Real ASP.NET Core endpoints kabhi isolated single concept use nahi karte — ek checkout flow mein input cleanup, validation, rounding, box calculation, masking, aur output formatting sab ek saath chalte hain.",
            HinglishExplanation = "Is challenge mein aapko **messy E-commerce order data** milta hai:\n1. Customer **name** aur **email** ko trim + normalize karein (`ToLowerInvariant()`).\n2. **Raw CSV prices** (`\"499.50, 1200.00, 250.25\"`) ko split karke `InvariantCulture` se sum karein.\n3. **Promo code** ko `StringComparison.OrdinalIgnoreCase` se match karein (`SAVE20` → `20%`), aur `Math.Clamp(..., 0m, 0.30m)` lagayein.\n4. Discount aur `18%` GST ko **`Math.Round(..., 2, MidpointRounding.AwayFromZero)`** se round karein.\n5. Shipping boxes **`Math.Ceiling`** se calculate karein.\n6. Account number ko **`****` + `account[^4..]`** se mask karein.\n7. Poora receipt **`StringBuilder`** + `CultureInfo.InvariantCulture` se formatted print karein!",
            EnglishTechnicalDefinition = "A capstone checkout pipeline integrating input normalization (Trim, Split, OrdinalIgnoreCase), deterministic financial rounding (Math.Round AwayFromZero, Clamp, Ceiling), sensitive-data masking (Range slicing), and buffered receipt generation (StringBuilder).",
            SyntaxCode = """
decimal discount = Math.Round(subtotal * rate, 2, MidpointRounding.AwayFromZero);
decimal gst = Math.Round((subtotal - discount) * 0.18m, 2, MidpointRounding.AwayFromZero);
int boxes = (int)Math.Ceiling((double)itemCount / perBox);
string masked = "****" + accountNo[^4..];
""",
            BasicExampleCode = """
using System;
using System.Globalization;
using System.Text;

class Program
{
    static void Main()
    {
        string rawEmail = "  Buyer@Shop.COM ";
        string promo = "save10";
        decimal subtotal = 1000.00m;

        decimal rate = string.Equals(promo, "SAVE10", StringComparison.OrdinalIgnoreCase)
            ? Math.Clamp(0.10m, 0m, 0.30m)
            : 0m;
        decimal total = Math.Round(subtotal * (1 - rate), 2, MidpointRounding.AwayFromZero);

        var sb = new StringBuilder();
        sb.AppendLine($"Email: {rawEmail.Trim().ToLowerInvariant()}");
        sb.AppendLine($"Payable: {total.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.Write(sb.ToString());
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("string.Equals(promo, \"SAVE10\", StringComparison.OrdinalIgnoreCase)", "Culture-safe case-insensitive promo verification."),
                Line("Math.Clamp(0.10m, 0m, 0.30m)", "Discount rate kabhi `30%` cap cross nahi kar sakti."),
                Line("Math.Round(..., 2, MidpointRounding.AwayFromZero)", "Exact commercial 2-decimal rounding."),
                Line("sb.AppendLine(...)", "Clean buffered output generation.")
            }),
            ExpectedOutput = "Email: buyer@shop.com\nPayable: 900.00",
            HowItWorksInternally = "Pipeline deterministic flow follow karta hai: sanitize → parse (`InvariantCulture`) → compute (`decimal` + explicit rounding) → mask → format via `StringBuilder`.",
            AspNetCoreUsage = "Real ASP.NET Core checkout/invoice endpoints isi exact sequence ko service layer (`OrderPricingService`) mein execute karte hain aur DTO response return karte hain.",
            AspNetCoreCodeExample = """
decimal discount = Math.Round(subtotal * clampedRate, 2, MidpointRounding.AwayFromZero);
decimal gst = Math.Round((subtotal - discount) * 0.18m, 2, MidpointRounding.AwayFromZero);
string maskedAccount = $"****{dto.AccountNumber[^4..]}";
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("GST discount se pehle calculate karna (galat business order)", "decimal gst = Math.Round(subtotal * 0.18m, 2);", "decimal taxable = subtotal - discount;\ndecimal gst = Math.Round(taxable * 0.18m, 2, MidpointRounding.AwayFromZero);", "Standard taxable invoice flow mein GST discounted taxable amount par lagta hai."),
                Mistake("Decimal parsing mein CultureInfo.InvariantCulture skip karna", "decimal price = decimal.Parse(token);", "decimal price = decimal.Parse(token, CultureInfo.InvariantCulture);", "Non-English OS locales `.` ko parse nahi kar paayenge ya galat value bana denge.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Hamesha `decimal` use karein money ke liye; `double` float error la sakta hai.",
                "Har step (subtotal, discount, taxable, GST, grand total) clearly named variables mein rakhein.",
                "Logs/receipts mein account numbers hamesha masked print karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Clean → Parse → Clamp → Round → Mask → Build Receipt.",
                "GST = `(Subtotal - Discount) * 0.18m`, rounded `AwayFromZero`.",
                "Use `InvariantCulture` for both parsing and formatting."
            }),
            Summary = "Is capstone mein aapne Math, String normalization, comparison, masking aur StringBuilder ko ek real production-style invoice generator mein combine kiya.",
            StarterPlaygroundCode = """
using System;
using System.Globalization;
using System.Text;

class Program
{
    static void Main()
    {
        decimal subtotal = 1949.75m;
        decimal discount = Math.Round(subtotal * 0.20m, 2, MidpointRounding.AwayFromZero);
        decimal gst = Math.Round((subtotal - discount) * 0.18m, 2, MidpointRounding.AwayFromZero);
        Console.WriteLine($"Total: {(subtotal - discount + gst).ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Step 1: Input Normalizer", "E-commerce", "Messy customer name, email, promo code aur CSV items clean karna.", """
using System;

class Program
{
    static void Main()
    {
        string rawName = "  rahul sharma  ";
        string rawEmail = "  Rahul.Sharma@Demo.COM ";
        string rawCsv = "  499.50 , 1200.00 , , 250.25 ";

        string name = rawName.Trim();
        string email = rawEmail.Trim().ToLowerInvariant();
        string[] tokens = rawCsv.Split(
            ',',
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Email: {email}");
        Console.WriteLine($"Price Count: {tokens.Length}");
    }
}
""", "Name: rahul sharma\nEmail: rahul.sharma@demo.com\nPrice Count: 3", 1, true),
                Example("Step 2: Financial Rounding Breakdown", "Banking", "Subtotal, clamped discount, taxable amount, GST (`AwayFromZero`) aur shipping boxes calculate karna.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal subtotal = 1949.75m;
        decimal rate = Math.Clamp(0.20m, 0m, 0.30m);
        decimal discount = Math.Round(subtotal * rate, 2, MidpointRounding.AwayFromZero);
        decimal taxable = subtotal - discount;
        decimal gst = Math.Round(taxable * 0.18m, 2, MidpointRounding.AwayFromZero);
        decimal grandTotal = taxable + gst;
        int boxes = (int)Math.Ceiling(5.0 / 2.0);

        Console.WriteLine($"Discount: {discount.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"GST: {gst.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Grand Total: {grandTotal.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Boxes: {boxes}");
    }
}
""", "Discount: 389.95\nGST: 280.76\nGrand Total: 1840.56\nBoxes: 3", 2, true),
                Example("Step 3: Final Receipt Builder", "E-commerce", "Masked account number aur formatted multi-line invoice `StringBuilder` se render karna.", """
using System;
using System.Globalization;
using System.Text;

class Program
{
    static void Main()
    {
        string account = "123456789012";
        string masked = "****" + account[^4..];
        decimal grandTotal = 1840.56m;

        var sb = new StringBuilder();
        sb.AppendLine("=== INVOICE ===");
        sb.AppendLine($"Account: {masked}");
        sb.AppendLine(string.Create(CultureInfo.InvariantCulture, $"Total: {grandTotal:F2}"));
        Console.Write(sb.ToString());
    }
}
""", "=== INVOICE ===\nAccount: ****9012\nTotal: 1840.56", 3, true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Build Complete Invoice & Input Normalizer",
                    "Given messy customer inputs:\n- `rawName = \"  rahul sharma  \"`\n- `rawEmail = \"  Rahul.Sharma@Demo.COM \"`\n- `rawPrices = \"499.50, 1200.00, 250.25\"`\n- `promo = \"save20\"` (`SAVE20` → `20%`, clamped `0–30%`)\n- `itemCount = 5`, `perBox = 2`\n- `account = \"123456789012\"`\n\nExact 7 lines print karein (`CultureInfo.InvariantCulture` + `MidpointRounding.AwayFromZero` + `StringBuilder`):\n`Customer: rahul sharma`\n`Email: rahul.sharma@demo.com`\n`Subtotal: 1949.75`\n`Discount: 389.95`\n`GST: 280.76`\n`Total: 1840.56`\n`Boxes: 3 | Account: ****9012`",
                    """
using System;
using System.Globalization;
using System.Text;

class Program
{
    static void Main()
    {
        string rawName = "  rahul sharma  ";
        string rawEmail = "  Rahul.Sharma@Demo.COM ";
        string rawPrices = "499.50, 1200.00, 250.25";
        string promo = "save20";
        int itemCount = 5;
        int perBox = 2;
        string account = "123456789012";

        // Complete pipeline implement karke exact 7 lines print karein
    }
}
""",
                    """
using System;
using System.Globalization;
using System.Text;

class Program
{
    static void Main()
    {
        string rawName = "  rahul sharma  ";
        string rawEmail = "  Rahul.Sharma@Demo.COM ";
        string rawPrices = "499.50, 1200.00, 250.25";
        string promo = "save20";
        int itemCount = 5;
        int perBox = 2;
        string account = "123456789012";

        string name = rawName.Trim();
        string email = rawEmail.Trim().ToLowerInvariant();
        string[] tokens = rawPrices.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        decimal subtotal = 0m;
        foreach (string token in tokens)
        {
            subtotal += decimal.Parse(token, CultureInfo.InvariantCulture);
        }

        decimal discountRate = string.Equals(promo, "SAVE20", StringComparison.OrdinalIgnoreCase)
            ? Math.Clamp(0.20m, 0m, 0.30m)
            : 0m;
        decimal discount = Math.Round(subtotal * discountRate, 2, MidpointRounding.AwayFromZero);
        decimal taxable = subtotal - discount;
        decimal gst = Math.Round(taxable * 0.18m, 2, MidpointRounding.AwayFromZero);
        decimal total = taxable + gst;
        int boxes = (int)Math.Ceiling((double)itemCount / perBox);
        string masked = "****" + account[^4..];

        var sb = new StringBuilder();
        sb.AppendLine($"Customer: {name}");
        sb.AppendLine($"Email: {email}");
        sb.AppendLine(string.Create(CultureInfo.InvariantCulture, $"Subtotal: {subtotal:F2}"));
        sb.AppendLine(string.Create(CultureInfo.InvariantCulture, $"Discount: {discount:F2}"));
        sb.AppendLine(string.Create(CultureInfo.InvariantCulture, $"GST: {gst:F2}"));
        sb.AppendLine(string.Create(CultureInfo.InvariantCulture, $"Total: {total:F2}"));
        sb.AppendLine($"Boxes: {boxes} | Account: {masked}");

        Console.Write(sb.ToString());
    }
}
""",
                    "Customer: rahul sharma\nEmail: rahul.sharma@demo.com\nSubtotal: 1949.75\nDiscount: 389.95\nGST: 280.76\nTotal: 1840.56\nBoxes: 3 | Account: ****9012",
                    "`Split` + `decimal.Parse(..., InvariantCulture)` + `OrdinalIgnoreCase` + `Math.Clamp` + `Math.Round(..., AwayFromZero)` + `Math.Ceiling` + `account[^4..]` + `StringBuilder` step-by-step combine karein.",
                    1,
                    30,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 4
                Question("E-commerce invoice mein GST (`18%`) kis amount par lagna chahiye jab promo discount valid ho?",
                    "Standard taxable billing mein GST discounted taxable amount (`subtotal - discount`) par lagta hai.",
                    1,
                    ("Sirf shipping cost par", false),
                    ("Discount add karke", false),
                    ("Double subtotal par", false),
                    ("Discounted taxable amount (`subtotal - discount`) par", true)),
                // Pos 1
                Question("Account number `\"123456789012\"` ko `\"****9012\"` mask karne ka safest modern expression kaunsa hai?",
                    "Length check + range slice `account[^4..]` crash-safe masking deta hai.",
                    2,
                    ("account.Length >= 4 ? \"****\" + account[^4..] : \"****\"", true),
                    ("\"****\" + account[..4]", false),
                    ("account.Replace(\"1\", \"*\")", false),
                    ("account.Substring(4, 12)", false)),
                // Pos 3
                Question("CSV price strings ko different OS locales par safely parse karne ke liye kya pass karna chahiye?",
                    "`CultureInfo.InvariantCulture` hamesha dot `.` decimal separator ko reliably parse karta hai.",
                    3,
                    ("StringComparison.Ordinal", false),
                    ("MidpointRounding.ToEven", false),
                    ("CultureInfo.InvariantCulture", true),
                    ("StringSplitOptions.None", false))
            }
        }
    };
}
