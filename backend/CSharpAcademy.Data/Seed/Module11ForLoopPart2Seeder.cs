using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

/// <summary>
/// Module 11: C# For Loop — Part 2 (Lessons 6–10).
/// Covers Nested For Loops, Multiplication Table, Number &amp; Star Patterns,
/// Practical Applications, and Multiplication Table &amp; Pattern Generator Challenge.
/// Part 2 answer distribution: Pos1=4, Pos2=4, Pos3=3, Pos4=4 (total 15).
/// Combined M11 distribution: Pos1=8, Pos2=8, Pos3=7, Pos4=7 (total 30).
/// </summary>
public static class Module11ForLoopPart2Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // 6. Nested For Loops
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 6,
            Title = "Nested For Loops",
            Slug = "csharp-nested-for-loops",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 20,
            ShortSummary = "Rows × Columns 2D iteration, seat booking maps, matrix traversal aur O(n²) performance awareness.",
            LearningObjectivesJson = Json(new[]
            {
                "Outer loop (rows) aur inner loop (columns) ka exact execution count (`outer * inner`) calculate karna.",
                "2D grids (theatre seats, matrices, multiplication grids) print karna.",
                "Same variable name `i` shadow/conflict avoid karke `row`/`col` naming use karna."
            }),
            WhatIsConcept = "Jab ek `for` loop ke andar doosra `for` loop ho, usse **nested `for` loop** kehte hain. Outer loop ke **1 iteration** par inner loop apni **poori range** complete karta hai.",
            WhyWeNeedIt = "Har 2D structure — cinema seat charts, spreadsheet rows × columns, calendars, matrices, aur pair comparisons — nested loops se process hota hai.",
            HinglishExplanation = "**Total Runs = Outer × Inner!**\n- `row = 1..3` × `col = 1..4` = **`12` total inner executions**.\n- **Naming rule:** `i` aur `j` ki jagah meaningful names `row` aur `col` use karein!\n- **Performance alert:** Agar `n = 10,000` ho, to nested loop `n² = 100,000,000` runs karega! Large datasets par `Dictionary`/`HashSet` consider karein.",
            EnglishTechnicalDefinition = "A nested for loop places an inner loop inside an outer loop body, executing rows × columns total iterations—ideal for 2D grids but carrying O(n × m) time complexity.",
            SyntaxCode = """
for (int row = 1; row <= rows; row++)
{
    for (int col = 1; col <= cols; col++)
    {
        // runs rows * cols times
    }
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        for (int row = 1; row <= 2; row++)
        {
            for (int seat = 1; seat <= 3; seat++)
            {
                Console.Write($"R{row}S{seat} ");
            }
            Console.WriteLine();
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("for (int row = 1; row <= 2; row++)", "Outer loop controls 2 rows."),
                Line("for (int seat = 1; seat <= 3; seat++)", "Inner loop prints 3 seats per row (`2 × 3 = 6`)."),
                Line("Console.WriteLine();", "Moves cursor to next row line.")
            }),
            ExpectedOutput = "R1S1 R1S2 R1S3 \nR2S1 R2S2 R2S3 ",
            HowItWorksInternally = "Inner loop initializes fresh on EVERY outer iteration, executing completely before the outer iterator increments.",
            AspNetCoreUsage = "2D warehouse bin coordinates, seating charts, and monthly/day reporting matrices rely on nested iteration.",
            AspNetCoreCodeExample = """
for (int r = 0; r < grid.GetLength(0); r++)
    for (int c = 0; c < grid.GetLength(1); c++)
        sum += grid[r, c];
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Inner loop mein outer loop ka variable reuse karna", "for (int i = 0; i < 3; i++)\n    for (int i = 0; i < 3; i++) { } // CS0136!", "for (int row = 0; row < 3; row++)\n    for (int col = 0; col < 3; col++) { }", "C# nested scope mein same local variable name reuse compile error (CS0136) deta hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Meaningful names `row`/`col` use karein aur O(n²) cost bada dataset hone par dhyaan mein rakhein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Total inner runs = `outerCount * innerCount`.",
                "Never reuse the same counter variable name in inner scope."
            }),
            Summary = "Nested `for` loops 2D grids aur matrices ko cleanly process karte hain jab readable counter names aur complexity awareness rakhi jaye.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        for (int r = 1; r <= 2; r++)
        {
            for (int c = 1; c <= 2; c++)
                Console.Write($"({r},{c}) ");
            Console.WriteLine();
        }
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Warehouse Shelf Bin Grid", "Inventory Management", "2 aisles × 3 bins grid coordinates print karna.", """
using System;

class Program
{
    static void Main()
    {
        for (int aisle = 1; aisle <= 2; aisle++)
        {
            for (int bin = 1; bin <= 3; bin++)
            {
                Console.Write(bin == 3 ? $"A{aisle}-B{bin}" : $"A{aisle}-B{bin} ");
            }
            Console.WriteLine();
        }
    }
}
""", "A1-B1 A1-B2 A1-B3\nA2-B1 A2-B2 A2-B3", 1, true),
                Example("Total Iterations Counter", "Student Results", "`3 × 4 = 12` exact inner count prove karna.", """
using System;

class Program
{
    static void Main()
    {
        int total = 0;
        for (int i = 1; i <= 3; i++)
        {
            for (int j = 1; j <= 4; j++)
            {
                total++;
            }
        }
        Console.WriteLine($"Total Runs: {total}");
    }
}
""", "Total Runs: 12", 2),
                Example("Pair Comparison Grid", "E-commerce", "Distinct ordered pairs `(i, j)` jahan `j > i`.", """
using System;

class Program
{
    static void Main()
    {
        for (int i = 1; i <= 3; i++)
        {
            for (int j = i + 1; j <= 3; j++)
            {
                Console.WriteLine($"Pair: ({i}, {j})");
            }
        }
    }
}
""", "Pair: (1, 2)\nPair: (1, 3)\nPair: (2, 3)", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Print 2×3 Coordinate Grid",
                    "Nested `for` loops se exact 2 lines print karein:\n`(1,1) (1,2) (1,3)`\n`(2,1) (2,2) (2,3)`",
                    """
using System;

class Program
{
    static void Main()
    {
        // Nested row/col loops likhein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        for (int row = 1; row <= 2; row++)
        {
            for (int col = 1; col <= 3; col++)
            {
                Console.Write(col == 3 ? $"({row},{col})" : $"({row},{col}) ");
            }
            Console.WriteLine();
        }
    }
}
""",
                    "(1,1) (1,2) (1,3)\n(2,1) (2,2) (2,3)",
                    "Last column (`col == 3`) ke baad trailing space avoid karein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 4
                Question("`for (int i = 1; i <= 4; i++)` ke andar `for (int j = 1; j <= 5; j++)` kitni baar chalega?",
                    "Total runs = `outer × inner` = `4 × 5 = 20`.",
                    1,
                    ("9 baar", false),
                    ("4 baar", false),
                    ("5 baar", false),
                    ("20 baar", true)),
                // Pos 1
                Question("Inner loop mein outer counter ka same name (`i`) reuse karne par kya hota hai?",
                    "C# nested local variable shadowing forbid karta hai → compile error (CS0136).",
                    2,
                    ("Compilation error (CS0136)", true),
                    ("Inner `i` silently override karta hai", false),
                    ("Loop fast ho jata hai", false),
                    ("Koi farak nahi padta", false)),
                // Pos 2
                Question("Equal-size nested loop (`n × n`) ka time complexity kya hota hai?",
                    "Outer `n` × inner `n` = quadratic O(n²).",
                    3,
                    ("O(n)", false),
                    ("O(n^2)", true),
                    ("O(1)", false),
                    ("O(log n)", false))
            }
        },

        // ============================================================
        // 7. Multiplication Table Using For Loop
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 7,
            Title = "Multiplication Table Using For Loop",
            Slug = "csharp-for-loop-multiplication-table",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Formatted multiplication tables (single aur range tables) string interpolation aur alignment ke saath.",
            LearningObjectivesJson = Json(new[]
            {
                "Single multiplication table (`n × 1..10`) formatted print karna.",
                "Nested `for` loop se multiple tables (e.g., 2 to 4) generate karna."
            }),
            WhatIsConcept = "Multiplication table `for` loop ka classic beginner exercise hai jo interpolation, arithmetic, aur formatted output alignment ek saath practice karata hai.",
            WhyWeNeedIt = "Same formula pricing charts (qty × unitPrice), EMI preview rows, aur tax lookup tables generate karne mein directly kaam aata hai.",
            HinglishExplanation = "Ek number `n` ke liye `1` se `10` tak `n * i` print karna:\n```csharp\nfor (int i = 1; i <= 5; i++)\n{\n    Console.WriteLine($\"{n} x {i} = {n * i}\");\n}\n```\nMulti-table grid ke liye bahar ek aur `for (int n = 2; n <= 4; n++)` lagao!",
            EnglishTechnicalDefinition = "Multiplication tables demonstrate counter-based arithmetic iteration paired with aligned interpolated string formatting across single or nested numeric ranges.",
            SyntaxCode = """
for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"{n} x {i,2} = {n * i,3}");
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int n = 7;
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"{n} x {i} = {n * i}");
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int n = 7;", "Table number."),
                Line("$\"{n} x {i} = {n * i}\"", "Dynamic expression `n * i` directly interpolated.")
            }),
            ExpectedOutput = "7 x 1 = 7\n7 x 2 = 14\n7 x 3 = 21\n7 x 4 = 28\n7 x 5 = 35",
            HowItWorksInternally = "Har round ek integer multiply + formatted string interpolation run karta hai.",
            AspNetCoreUsage = "Same loop structure bulk quantity price matrices (`1 unit..10 units`) aur installment tables banata hai.",
            AspNetCoreCodeExample = """
for (int qty = 1; qty <= 5; qty++)
    rows.Add($"{qty} pcs = {qty * unitPrice:F2}");
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Loop variable ko table number se overwrite karna", "for (int i = 1; i <= 5; i++) { i = n * i; }", "Console.WriteLine($\"{n} x {i} = {n * i}\");", "`i` modify karne se iteration count toot jaata hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Fixed-width alignment (`{val,3}`) se clean tabular output banayein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Never mutate the loop counter `i` to store calculation results.",
                "Use `{i,2}` width specifiers for tidy columns."
            }),
            Summary = "Multiplication tables `for` loops, arithmetic aur clean formatted string alignment ko solidify karti hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int n = 5;
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"{n} x {i} = {n * i}");
        }
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Pricing Quantity Chart", "E-commerce", "1 se 4 units ka bulk price chart.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal unitPrice = 249.50m;
        for (int qty = 1; qty <= 4; qty++)
        {
            decimal total = qty * unitPrice;
            Console.WriteLine($"{qty} x {unitPrice.ToString("F2", CultureInfo.InvariantCulture)} = {total.ToString("F2", CultureInfo.InvariantCulture)}");
        }
    }
}
""", "1 x 249.50 = 249.50\n2 x 249.50 = 499.00\n3 x 249.50 = 748.50\n4 x 249.50 = 998.00", 1, true),
                Example("Mini Tables Range (2 to 3)", "Student Results", "Nested loop se table 2 aur table 3 (1..3 tak).", """
using System;

class Program
{
    static void Main()
    {
        for (int t = 2; t <= 3; t++)
        {
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"{t} x {i} = {t * i}");
            }
        }
    }
}
""", "2 x 1 = 2\n2 x 2 = 4\n2 x 3 = 6\n3 x 1 = 3\n3 x 2 = 6\n3 x 3 = 9", 2),
                Example("Reverse Table (5 down to 1)", "Banking", "Reverse multiplier order mein table print karna.", """
using System;

class Program
{
    static void Main()
    {
        int n = 4;
        for (int i = 5; i >= 1; i--)
        {
            Console.WriteLine($"{n} x {i} = {n * i}");
        }
    }
}
""", "4 x 5 = 20\n4 x 4 = 16\n4 x 3 = 12\n4 x 2 = 8\n4 x 1 = 4", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Table of 6 (1 to 5)",
                    "`for` loop se `6` ka table `1` se `5` tak exact format mein print karein:\n`6 x 1 = 6`\n`6 x 2 = 12`\n`6 x 3 = 18`\n`6 x 4 = 24`\n`6 x 5 = 30`",
                    """
using System;

class Program
{
    static void Main()
    {
        int n = 6;
        // 1 se 5 tak table print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int n = 6;
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"{n} x {i} = {n * i}");
        }
    }
}
""",
                    "6 x 1 = 6\n6 x 2 = 12\n6 x 3 = 18\n6 x 4 = 24\n6 x 5 = 30",
                    "`Console.WriteLine($\"{n} x {i} = {n * i}\");` likhein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 3
                Question("Interpolation `$\"{n} x {i} = {n * i}\"` mein `{n * i}` kya karta hai?",
                    "Braces ke andar arbitrary C# expressions evaluate hokar output mein insert hote hain.",
                    1,
                    ("Literal text `n * i` print karta hai", false),
                    ("Compilation error deta hai", false),
                    ("`n * i` calculate karke result format karta hai", true),
                    ("`i` ko overwrite karta hai", false)),
                // Pos 4
                Question("`for (int i = 1; i <= 5; i++) { i = 6 * i; }` galat kyun hai?",
                    "Loop counter `i` ko result se overwrite karne par next iteration bound toot jaata hai.",
                    2,
                    ("Multiplication disallowed hai", false),
                    ("Integer overflow hoga", false),
                    ("Output slow hoga", false),
                    ("Loop counter `i` corrupt ho kar iterations miss/break kar dega", true)),
                // Pos 1
                Question("Width specifier `{val,3}` kya karta hai?",
                    "Positive width value ko right-align karke 3 characters mein format karti hai.",
                    3,
                    ("Value ko minimum 3 chars width mein right-align karta hai", true),
                    ("Value ko 3 se multiply karta hai", false),
                    ("3 decimal places add karta hai", false),
                    ("3 times repeat karta hai", false))
            }
        },

        // ============================================================
        // 8. Number and Star Patterns
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 8,
            Title = "Number and Star Patterns",
            Slug = "csharp-for-loop-patterns",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 25,
            ShortSummary = "Right triangle, inverted triangle, number pyramid aur square star patterns using nested loops & StringBuilder.",
            LearningObjectivesJson = Json(new[]
            {
                "Row number (`row`) ke relation se inner loop limit (`col <= row`, `rows - row + 1`) derive karna.",
                "Star triangles, inverted triangles, aur number triangles reliably build karna."
            }),
            WhatIsConcept = "**Pattern printing** logical thinking sharpen karta hai — outer loop **number of lines (rows)** decide karta hai aur inner loop **har line par kitne stars/numbers** print honge.",
            WhyWeNeedIt = "Technical interviews aur algorithmic thinking dono mein row-to-column formulas derive karna core problem-solving skill hai.",
            HinglishExplanation = "**Pattern Golden Formula:**\n- **Right Triangle:** `col <= row` → row 1: 1 star, row 2: 2 stars, row 3: 3 stars.\n- **Inverted Triangle:** `row` high se `1` tak (`for (int row = n; row >= 1; row--)`) + `col <= row`.\n- **Number Triangle:** `'*'` ki jagah `col` print karo (`1`, `12`, `123`)!",
            EnglishTechnicalDefinition = "Console patterns map outer-loop row indices to inner-loop character counts, strengthening mastery of nested bounds and string construction.",
            SyntaxCode = """
for (int row = 1; row <= rows; row++)
{
    for (int col = 1; col <= row; col++)
        Console.Write("*");
    Console.WriteLine();
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int rows = 4;
        for (int row = 1; row <= rows; row++)
        {
            for (int col = 1; col <= row; col++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("for (int row = 1; row <= rows; row++)", "4 lines total."),
                Line("for (int col = 1; col <= row; col++)", "Line `row` prints exact `row` stars.")
            }),
            ExpectedOutput = "*\n**\n***\n****",
            HowItWorksInternally = "Inner bound depends dynamically on outer variable `row`, yielding `1 + 2 + ... + n = n(n+1)/2` characters.",
            AspNetCoreUsage = "Same dynamic row/column generation builds ASCII reports, progress bars, and CSV/HTML matrix renders.",
            AspNetCoreCodeExample = """
string bar = new string('#', filledBlocks) + new string('-', totalBlocks - filledBlocks);
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Inner loop mein WriteLine() use karna", "for (int col = 1; col <= row; col++)\n    Console.WriteLine(\"*\");", "for (int col = 1; col <= row; col++)\n    Console.Write(\"*\");\nConsole.WriteLine();", "`WriteLine()` har star ko alag line par daal kar pattern tod deta hai!")
            }),
            BestPracticesJson = Json(new[]
            {
                "Inner loop mein `Console.Write`, aur outer loop ke end mein ek `Console.WriteLine` use karein.",
                "Large patterns ke liye `StringBuilder` use karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Triangle: `col <= row`. Inverted: outer `row = n; row >= 1; row--`.",
                "`Console.Write` inside inner loop; `Console.WriteLine` once per row."
            }),
            Summary = "Pattern printing nested loop bounds aur dynamic row-column relationships ko deeply clear karta hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        for (int r = 1; r <= 3; r++)
        {
            for (int c = 1; c <= r; c++) Console.Write(c);
            Console.WriteLine();
        }
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Inverted Star Triangle", "Student Results", "4 stars se 1 star tak descending triangle.", """
using System;

class Program
{
    static void Main()
    {
        for (int row = 4; row >= 1; row--)
        {
            for (int col = 1; col <= row; col++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }
    }
}
""", "****\n***\n**\n*", 1, true),
                Example("Number Triangle (1..row)", "Student Results", "Har row par `1` se `row` tak digits.", """
using System;

class Program
{
    static void Main()
    {
        for (int row = 1; row <= 4; row++)
        {
            for (int col = 1; col <= row; col++)
            {
                Console.Write(col);
            }
            Console.WriteLine();
        }
    }
}
""", "1\n12\n123\n1234", 2),
                Example("Centered Star Pyramid", "Inventory Management", "Spaces + odd stars (`2 * row - 1`) se pyramid.", """
using System;

class Program
{
    static void Main()
    {
        int rows = 3;
        for (int row = 1; row <= rows; row++)
        {
            for (int s = 1; s <= rows - row; s++) Console.Write(" ");
            for (int st = 1; st <= (2 * row - 1); st++) Console.Write("*");
            Console.WriteLine();
        }
    }
}
""", "  *\n ***\n*****", 3, true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Print 4-Row Number Triangle",
                    "Nested `for` loops se exact 4 lines print karein:\n`1`\n`12`\n`123`\n`1234`",
                    """
using System;

class Program
{
    static void Main()
    {
        // Number triangle print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        for (int row = 1; row <= 4; row++)
        {
            for (int col = 1; col <= row; col++)
            {
                Console.Write(col);
            }
            Console.WriteLine();
        }
    }
}
""",
                    "1\n12\n123\n1234",
                    "Inner loop mein `Console.Write(col)` aur row ke end mein `Console.WriteLine()`.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 2
                Question("Pattern printing mein inner loop ke andar `Console.WriteLine(\"*\")` likhne se kya hoga?",
                    "`WriteLine` har star ke baad newline daal deta hai — saare stars ek vertical column mein print ho jaate hain.",
                    1,
                    ("Square print hoga", false),
                    ("Har star nayi line par print hoga (pattern break ho jayega)", true),
                    ("Compilation error", false),
                    ("Reverse pyramid banega", false)),
                // Pos 3
                Question("Centered pyramid ke row `r` (1-based) mein kitne stars print hote hain?",
                    "Odd sequence `1, 3, 5, ...` formula `2 * r - 1` se milta hai.",
                    2,
                    ("r", false),
                    ("r + 1", false),
                    ("2 * r - 1", true),
                    ("r * r", false)),
                // Pos 4
                Question("Inverted 4-row triangle (`****`, `***`, `**`, `*`) ke outer loop ka sahi header kaunsa hai?",
                    "Outer counter `4` se `1` tak decrement karne par `col <= row` shrinking rows deta hai.",
                    3,
                    ("for (int row = 1; row <= 4; row++)", false),
                    ("for (int row = 1; row >= 4; row--)", false),
                    ("for (int row = 4; row <= 1; row++)", false),
                    ("for (int row = 4; row >= 1; row--)", true))
            }
        },

        // ============================================================
        // 9. Practical For Loop Applications
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 9,
            Title = "Practical For Loop Applications",
            Slug = "csharp-for-loop-practical-applications",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 20,
            ShortSummary = "Real enterprise `for` loops: invoice totals, compound interest growth, factorial, aur batch averaging.",
            LearningObjectivesJson = Json(new[]
            {
                "Accumulator aur min/max tracking `for` loops mein accurately apply karna.",
                "Compound interest schedule, cart total, aur batch averages `CultureInfo.InvariantCulture` ke saath compute karna."
            }),
            WhatIsConcept = "Patterns ke alawa production code mein `for` loops totals calculate karte hain, monthly schedules generate karte hain, min/max scan karte hain aur formatted batches build karte hain.",
            WhyWeNeedIt = "Business reports (quarterly sales, payroll total, compound interest) fixed-count deterministic iteration par directly dependent hain.",
            HinglishExplanation = "**Top 3 Production `for` Patterns:**\n1. **Accumulator Sum:** `decimal total = 0m; for (...) total += prices[i];`\n2. **Running Schedule:** Har saal ka balance compound karo (`balance *= (1m + rate)`).\n3. **Min/Max Scan:** First element ko `min`/`max` seed karo (kabhi `0` se nahi — negative prices mein bug hoga!).",
            EnglishTechnicalDefinition = "Practical for loops compute financial aggregations, running compound schedules, and single-pass extrema over indexed datasets with deterministic termination.",
            SyntaxCode = """
decimal total = 0m;
for (int i = 0; i < prices.Length; i++)
{
    total += prices[i];
}
""",
            BasicExampleCode = """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal[] items = { 499.50m, 1200.00m, 300.50m };
        decimal total = 0m;

        for (int i = 0; i < items.Length; i++)
        {
            total += items[i];
        }

        Console.WriteLine($"Total: {total.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("decimal total = 0m;", "Accumulator starts at `0m`."),
                Line("total += items[i];", "Har line item total mein add hota hai.")
            }),
            ExpectedOutput = "Total: 2000.00",
            HowItWorksInternally = "Sequential index access over contiguous arrays is CPU cache-friendly and allocates zero extra memory.",
            AspNetCoreUsage = "Payroll services, invoice line summations, and loan amortization schedules use exact `decimal` `for` loops.",
            AspNetCoreCodeExample = """
for (int i = 0; i < lines.Count; i++)
    subtotal += lines[i].Qty * lines[i].UnitPrice;
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Min/Max ko 0 se initialize karna", "int max = 0; // fails if all values are negative!", "int max = scores[0];", "First element se seed karne par negative arrays bhi accurately handle hote hain.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Monetary accumulations hamesha `decimal` mein karein.",
                "Min/max ko array ke first element (`arr[0]`) se initialize karein after non-empty guard."
            }),
            QuickNotesJson = Json(new[]
            {
                "Seed `min`/`max` with `arr[0]`, never blindly with `0`.",
                "Use `decimal` for financial schedules."
            }),
            Summary = "Production `for` loops cache-friendly aggregations, financial schedules aur clean single-pass scans perform karte hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int fact = 1;
        for (int i = 1; i <= 5; i++) fact *= i;
        Console.WriteLine($"5! = {fact}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Banking Compound Interest (3 Years)", "Banking", "Yearly 10% compounded balance schedule.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal balance = 1000m;
        decimal rate = 0.10m;

        for (int year = 1; year <= 3; year++)
        {
            balance = Math.Round(balance * (1m + rate), 2, MidpointRounding.AwayFromZero);
            Console.WriteLine($"Year {year}: {balance.ToString("F2", CultureInfo.InvariantCulture)}");
        }
    }
}
""", "Year 1: 1100.00\nYear 2: 1210.00\nYear 3: 1331.00", 1, true),
                Example("Single-Pass Min & Max Scores", "Student Results", "First element se seed karke exact min/max find karna.", """
using System;

class Program
{
    static void Main()
    {
        int[] scores = { 72, 91, 64, 88 };
        int min = scores[0];
        int max = scores[0];

        for (int i = 1; i < scores.Length; i++)
        {
            if (scores[i] < min) min = scores[i];
            if (scores[i] > max) max = scores[i];
        }

        Console.WriteLine($"Min: {min}, Max: {max}");
    }
}
""", "Min: 64, Max: 91", 2),
                Example("Factorial Calculation (5!)", "Employee Management", "Cumulative product accumulator (`*=`).", """
using System;

class Program
{
    static void Main()
    {
        int n = 5;
        int factorial = 1;

        for (int i = 1; i <= n; i++)
        {
            factorial *= i;
        }

        Console.WriteLine($"5! = {factorial}");
    }
}
""", "5! = 120", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Compute Cart Subtotal & Average",
                    "`decimal[] prices = { 100m, 200m, 300m };` ko `for` loop se sum karke exact 2 lines print karein (`InvariantCulture` F2):\n`Total: 600.00`\n`Average: 200.00`",
                    """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal[] prices = { 100m, 200m, 300m };
        // for loop se Total aur Average print karein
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
        decimal[] prices = { 100m, 200m, 300m };
        decimal total = 0m;

        for (int i = 0; i < prices.Length; i++)
        {
            total += prices[i];
        }

        decimal avg = total / prices.Length;
        Console.WriteLine($"Total: {total.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Average: {avg.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""",
                    "Total: 600.00\nAverage: 200.00",
                    "`total += prices[i]` aur `total / prices.Length` use karein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 1
                Question("Array mein `max` value find karte waqt `int max = 0;` se initialize karna kab fail hota hai?",
                    "Agar saare elements negative hon (e.g. `{-5, -2, -9}`), to galat answer `0` aa jayega; `arr[0]` use karein!",
                    1,
                    ("Jab array ke saare elements negative hon", true),
                    ("Jab array mein even numbers hon", false),
                    ("Jab array sorted ho", false),
                    ("Kabhi fail nahi hota", false)),
                // Pos 2
                Question("Compound interest `balance = 1000m`, `10%` yearly 2 years ke baad kitna hoga?",
                    "Year 1: `1100.00`, Year 2: `1100 * 1.10 = 1210.00`.",
                    2,
                    ("1200.00", false),
                    ("1210.00", true),
                    ("1110.00", false),
                    ("1331.00", false)),
                // Pos 3
                Question("Factorial accumulator ko `0` ki jagah `1` se initialize kyun karte hain?",
                    "Kyunki `0` se multiply karne par product hamesha `0` hi reh jaata hai.",
                    3,
                    ("Memory bachane ke liye", false),
                    ("C# `0` allow nahi karta", false),
                    ("Kyunki `0 * i` hamesha `0` deta hai", true),
                    ("Decimal conversion ke liye", false))
            }
        },

        // ============================================================
        // 10. Practical Challenge – Multiplication Table & Pattern Generator
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 10,
            Title = "Practical Challenge – Multiplication Table & Pattern Generator",
            Slug = "csharp-for-loop-pattern-generator",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 30,
            ShortSummary = "Module 11 capstone: reusable `for` + nested `for` + StringBuilder generator for tables & star patterns.",
            LearningObjectivesJson = Json(new[]
            {
                "Single-loop multiplication table generator aur nested-loop star triangle generator cleanly modularize karna.",
                "`StringBuilder` aur `ReplaceLineEndings(\"\\n\")` se OS-independent multi-line output generate karna."
            }),
            WhatIsConcept = "Yeh Module 11 ka **capstone challenge** hai jo forward `for` loops, nested `for` loops, input validation, aur `StringBuilder` formatting ko ek clean **Table & Pattern Generator** mein combine karta hai.",
            WhyWeNeedIt = "Modular generator methods (`BuildTable`, `BuildTriangle`, `BuildInvertedTriangle`) real formatting utilities ka exact blueprint hain.",
            HinglishExplanation = "### Requirements\n1. Validate `n` (`1..12`) aur `rows` (`1..10`) — invalid par clear message!\n2. **`PrintTable(n, limit)`** → `n x 1 = ...` through `n x limit = ...`.\n3. **`PrintTriangle(rows)`** → right star triangle (`*`, `**`, `***`, ...).",
            EnglishTechnicalDefinition = "A capstone generator combining validated counter loops, nested pattern iteration, and buffered output assembly via StringBuilder.",
            SyntaxCode = """
static void PrintTable(int n, int limit) { ... }
static void PrintTriangle(int rows) { ... }
""",
            BasicExampleCode = """
using System;
using System.Text;

class Program
{
    static string BuildTable(int n, int limit)
    {
        var sb = new StringBuilder();
        for (int i = 1; i <= limit; i++)
        {
            sb.AppendLine($"{n} x {i} = {n * i}");
        }
        return sb.ToString().ReplaceLineEndings("\n");
    }

    static string BuildTriangle(int rows)
    {
        var sb = new StringBuilder();
        for (int r = 1; r <= rows; r++)
        {
            for (int c = 1; c <= r; c++) sb.Append('*');
            sb.AppendLine();
        }
        return sb.ToString().ReplaceLineEndings("\n");
    }

    static void Main()
    {
        Console.Write(BuildTable(4, 3));
        Console.Write(BuildTriangle(3));
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("BuildTable(4, 3)", "Generates `4 x 1..3` lines using a single `for` loop."),
                Line("BuildTriangle(3)", "Generates 3-row star triangle via nested `for` loops."),
                Line(".ReplaceLineEndings(\"\\n\")", "Guarantees identical newlines across Windows and Linux.")
            }),
            ExpectedOutput = "4 x 1 = 4\n4 x 2 = 8\n4 x 3 = 12\n*\n**\n***",
            HowItWorksInternally = "StringBuilder avoids repeated string reallocations while building multi-line formatted blocks.",
            AspNetCoreUsage = "Same generator helper style produces downloadable plain-text reports, invoices, and preview artifacts cleanly.",
            AspNetCoreCodeExample = """
return Content(BuildTable(number, limit), "text/plain");
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Invalid rows <= 0 validate na karna", "BuildTriangle(-3); // silently returns empty", "if (rows < 1 || rows > 10) return \"Invalid rows\\n\";", "Explicit guards keep generator utilities safe.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Multi-line pattern building mein `StringBuilder` use karein aur `ReplaceLineEndings(\"\\n\")` normalize karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Keep generator methods pure (return `string`) for easy testing.",
                "Guard `n` and `rows` bounds first."
            }),
            Summary = "Is capstone mein aapne `for`, nested `for`, validation aur `StringBuilder` ko clean reusable generator utility mein combine kiya.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        for (int i = 1; i <= 3; i++)
            Console.WriteLine($"3 x {i} = {3 * i}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Table Generator (5 x 1..4)", "Student Results", "Validated `BuildTable` output.", """
using System;
using System.Text;

class Program
{
    static void Main()
    {
        int n = 5, limit = 4;
        var sb = new StringBuilder();
        for (int i = 1; i <= limit; i++)
            sb.AppendLine($"{n} x {i} = {n * i}");
        Console.Write(sb.ToString().ReplaceLineEndings("\n"));
    }
}
""", "5 x 1 = 5\n5 x 2 = 10\n5 x 3 = 15\n5 x 4 = 20", 1, true),
                Example("Right + Inverted Diamond Half", "Student Results", "Growing aur shrinking triangle combination.", """
using System;

class Program
{
    static void Main()
    {
        for (int r = 1; r <= 3; r++)
        {
            for (int c = 1; c <= r; c++) Console.Write('*');
            Console.WriteLine();
        }
        for (int r = 2; r >= 1; r--)
        {
            for (int c = 1; c <= r; c++) Console.Write('*');
            Console.WriteLine();
        }
    }
}
""", "*\n**\n***\n**\n*", 2),
                Example("Invalid Range Guard Demo", "Employee Management", "Out-of-range table parameter safely reject karna.", """
using System;

class Program
{
    static string Generate(int n)
    {
        if (n < 1 || n > 12) return "Invalid number";
        return $"Table ready for {n}";
    }

    static void Main()
    {
        Console.WriteLine(Generate(15));
        Console.WriteLine(Generate(7));
    }
}
""", "Invalid number\nTable ready for 7", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Build Combined Table & Triangle Generator",
                    "`n = 3`, `limit = 3`, `rows = 3` diye hain. `for` loop + nested `for` loop se exact 6 lines print karein:\n`3 x 1 = 3`\n`3 x 2 = 6`\n`3 x 3 = 9`\n`*`\n`**`\n`***`",
                    """
using System;

class Program
{
    static void Main()
    {
        int n = 3, limit = 3, rows = 3;
        // Table (3 lines) + star triangle (3 lines) print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int n = 3, limit = 3, rows = 3;

        for (int i = 1; i <= limit; i++)
        {
            Console.WriteLine($"{n} x {i} = {n * i}");
        }

        for (int r = 1; r <= rows; r++)
        {
            for (int c = 1; c <= r; c++)
            {
                Console.Write('*');
            }
            Console.WriteLine();
        }
    }
}
""",
                    "3 x 1 = 3\n3 x 2 = 6\n3 x 3 = 9\n*\n**\n***",
                    "Pehle single `for` table loop, phir nested `for` star triangle loop chalayein.",
                    1,
                    30,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 4
                Question("Multi-line table/pattern builder mein `StringBuilder` + `ReplaceLineEndings(\"\\n\")` kyun useful hai?",
                    "`StringBuilder` allocations kam karta hai aur `ReplaceLineEndings` Windows/Linux output identical rakhta hai.",
                    1,
                    ("Sirf colors add karne ke liye", false),
                    ("Integer overflow rokne ke liye", false),
                    ("Loops bypass karne ke liye", false),
                    ("Kam allocations aur OS-independent newlines ke liye", true)),
                // Pos 1
                Question("Generator method `BuildTable(n, limit)` ko `void` ki jagah `string` return karna kyun better hai?",
                    "Pure `string` return value easily unit-test, save-to-file ya HTTP response mein reuse ho sakti hai.",
                    2,
                    ("Easy unit testing aur multiple outputs (console/file/API) mein reuse ke liye", true),
                    ("Syntax chhota karne ke liye", false),
                    ("`for` loop sirf `string` methods mein chalta hai", false),
                    ("Exception disable karne ke liye", false)),
                // Pos 2
                Question("Growing (1..3) + shrinking (2..1) pattern mein doosra loop `3` ki jagah `2` se kyun start hota hai?",
                    "Taaki middle peak row `***` duplicate na ho!",
                    3,
                    ("Compiler error avoid karne ke liye", false),
                    ("Peak row `***` duplicate na ho isliye", true),
                    ("`row--` sirf 2 se chalta hai", false),
                    ("Memory error se bachne ke liye", false))
            }
        }
    };
}
