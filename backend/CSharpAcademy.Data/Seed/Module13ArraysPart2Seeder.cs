using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

/// <summary>
/// Module 13: C# Arrays — Part 2 (Lessons 6–10).
/// Part 2 answer distribution: Pos1=4, Pos2=4, Pos3=3, Pos4=4 (total 15).
/// Combined M13 distribution: Pos1=8, Pos2=8, Pos3=7, Pos4=7 (total 30).
/// </summary>
public static class Module13ArraysPart2Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // 6. Single-Dimensional Arrays
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 6,
            Title = "Single-Dimensional Arrays",
            Slug = "csharp-single-dimensional-arrays",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "1D linear lists — declaration, iteration, filtering aur basic aggregate statistics (min, max, average).",
            LearningObjectivesJson = Json(new[]
            {
                "Single-dimensional array se total, average, min aur max calculate karna.",
                "Condition ke basis par count/filter operations likhna.",
                "Empty array safety checks apply karna."
            }),
            WhatIsConcept = "**Single-dimensional (1D) array** elements ki ek simple linear row hai jahan sirf **ek index** (`arr[i]`) use hota hai — jaise daily sales, student marks ya sensor readings.",
            WhyWeNeedIt = "80% real-world array tasks — summaries, averages, thresholds, leaderboards — 1D arrays par single-pass `O(n)` loops se solve hote hain.",
            HinglishExplanation = "**Min/Max Golden Trick:**\n`int min = 0;` galat bug hai agar sab numbers positive hon! Hamesha **`int min = arr[0];`** aur **`int max = arr[0];`** se initialize karein (after checking `arr.Length > 0`).",
            EnglishTechnicalDefinition = "A single-dimensional array stores elements linearly along one axis, supporting O(1) indexed access and O(n) single-pass aggregations.",
            SyntaxCode = """
int min = data[0], max = data[0], sum = 0;
foreach (int n in data)
{
    if (n < min) min = n;
    if (n > max) max = n;
    sum += n;
}
""",
            BasicExampleCode = """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        int[] sales = { 120, 450, 300, 180 };
        int sum = 0, max = sales[0], min = sales[0];

        foreach (int s in sales)
        {
            sum += s;
            if (s > max) max = s;
            if (s < min) min = s;
        }
        double avg = (double)sum / sales.Length;
        Console.WriteLine($"Sum={sum}, Min={min}, Max={max}, Avg={avg.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("max = sales[0], min = sales[0]", "Real array values se seed karte hain taaki min=0 jaisa bug na aaye."),
                Line("(double)sum / sales.Length", "Integer division avoid karne ke liye `(double)` cast.")
            }),
            ExpectedOutput = "Sum=1050, Min=120, Max=450, Avg=262.50",
            HowItWorksInternally = "Single-pass traversal CPU cache locality ka poora fayda uthata hai kyunki memory contiguous hoti hai.",
            AspNetCoreUsage = "Dashboard KPI cards (daily min/max/avg latency, revenue stats) single-pass aggregations use karte hain.",
            AspNetCoreCodeExample = """
if (values.Length == 0) return new StatsDto(0, 0, 0);
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("`min = 0` initialize karna", "int min = 0; // returns 0 instead of 120!", "int min = sales[0];", "Hamesha first element (`arr[0]`) se min/max start karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Average calculate karne se pehle `arr.Length > 0` check karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Initialize `min` and `max` from `arr[0]`, not `0`.",
                "Cast to `double` before dividing integer sum by `Length`."
            }),
            Summary = "1D arrays single-pass `O(n)` loops se fast summaries, min/max, aur averages compute karte hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int[] temps = { 28, 32, 25, 35 };
        int max = temps[0];
        foreach (int t in temps) if (t > max) max = t;
        Console.WriteLine($"Max: {max}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Count Passing Students", "Student Results", "Threshold `>= 40` pass karne wale students count karna.", """
using System;

class Program
{
    static void Main()
    {
        int[] marks = { 35, 78, 40, 29, 91 };
        int passed = 0;
        foreach (int m in marks)
        {
            if (m >= 40) passed++;
        }
        Console.WriteLine($"Passed: {passed}/{marks.Length}");
    }
}
""", "Passed: 3/5", 1, true),
                Example("String Joining Report", "Formatting", "`string.Join` se 1D array ko clean CSV line mein print karna.", """
using System;

class Program
{
    static void Main()
    {
        string[] tags = { "csharp", "dotnet", "arrays" };
        Console.WriteLine($"Tags: {string.Join(" | ", tags)}");
    }
}
""", "Tags: csharp | dotnet | arrays", 2),
                Example("Find Minimum Temperature", "Weather", "Negative aur positive readings mein accurate min dhoondhna.", """
using System;

class Program
{
    static void Main()
    {
        int[] temps = { -2, 5, -9, 1 };
        int min = temps[0];
        for (int i = 1; i < temps.Length; i++)
        {
            if (temps[i] < min) min = temps[i];
        }
        Console.WriteLine($"Coldest: {min}C");
    }
}
""", "Coldest: -9C", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Find Max Value in 1D Array",
                    "`int[] nums = { 14, 62, 38, 91, 27 };` ka maximum value print karein: `Max: 91`.",
                    """
using System;

class Program
{
    static void Main()
    {
        int[] nums = { 14, 62, 38, 91, 27 };
        int max = nums[0];
        // loop se max nikal kar print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int[] nums = { 14, 62, 38, 91, 27 };
        int max = nums[0];
        for (int i = 1; i < nums.Length; i++)
        {
            if (nums[i] > max) max = nums[i];
        }
        Console.WriteLine($"Max: {max}");
    }
}
""",
                    "Max: 91",
                    "`if (nums[i] > max) max = nums[i];` likhein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Positive numbers array `{ 50, 80, 90 }` ka minimum nikalte waqt `int min = 0;` kyun galat hai?",
                    "`0` har element se chhota hai, isliye final result galat `0` aa jaayega.",
                    4,
                    ("Compile error deta hai", false),
                    ("Exception throw karta hai", false),
                    ("Average kharab karta hai", false),
                    ("Output galat `0` aa jaayega instead of `50`", true)),
                Question("Integer sum aur length se accurate decimal average nikalne ka sahi tareeqa kya hai?",
                    "`(double)sum / arr.Length` floating-point division perform karta hai.",
                    1,
                    ("`(double)sum / arr.Length`", true),
                    ("`sum / arr.Length`", false),
                    ("`(int)(sum / arr.Length)`", false),
                    ("`sum % arr.Length`", false)),
                Question("`string.Join(\", \", arr)` kya karta hai?",
                    "Sab array elements ko separator `\", \"` se jodkar ek single string banata hai.",
                    2,
                    ("Array sort karta hai", false),
                    ("Elements ko separator ke saath ek string mein jodta hai", true),
                    ("Duplicates delete karta hai", false),
                    ("Array reverse karta hai", false))
            }
        },

        // ============================================================
        // 7. Multidimensional Arrays
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 7,
            Title = "Multidimensional Arrays",
            Slug = "csharp-multidimensional-arrays",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 20,
            ShortSummary = "Rectangular 2D arrays (`int[,]`), `GetLength(0)` / `GetLength(1)`, rows × columns aur matrix traversal.",
            LearningObjectivesJson = Json(new[]
            {
                "Rectangular 2D array `T[,]` declare aur initialize karna.",
                "`Length` vs `GetLength(0)` (rows) vs `GetLength(1)` (columns) difference samajhna.",
                "Nested `for` loops se matrix row-wise display aur sum karna."
            }),
            WhatIsConcept = "**Rectangular 2D array (`int[,]`)** ek uniform table/matrix hota hai jismein **har row mein exact same number of columns** hote hain.",
            WhyWeNeedIt = "Seating charts, game boards, spreadsheets aur math matrices 2D row/column indexing (`matrix[row, col]`) se natural aur fast handle hote hain.",
            HinglishExplanation = "**Critical Difference:**\n`int[,] grid = new int[2, 3];`\n- `grid.Length` → **`6`** (total cells `2 × 3`)\n- `grid.GetLength(0)` → **`2`** (rows)\n- `grid.GetLength(1)` → **`3`** (columns)",
            EnglishTechnicalDefinition = "A multidimensional rectangular array (T[,]) stores elements in a uniform grid where all rows share the same column count; dimensions are queried via GetLength(dimension).",
            SyntaxCode = """
int[,] matrix = { { 1, 2, 3 }, { 4, 5, 6 } };
int rows = matrix.GetLength(0);
int cols = matrix.GetLength(1);
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int[,] grid = { { 1, 2, 3 }, { 4, 5, 6 } };
        for (int r = 0; r < grid.GetLength(0); r++)
        {
            for (int c = 0; c < grid.GetLength(1); c++)
            {
                Console.Write($"{grid[r, c]} ");
            }
            Console.WriteLine();
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("grid.GetLength(0)", "Row count (`2`)."),
                Line("grid.GetLength(1)", "Column count (`3`)."),
                Line("grid[r, c]", "Comma-separated single bracket indexing.")
            }),
            ExpectedOutput = "1 2 3 \n4 5 6 ",
            HowItWorksInternally = "CLR rectangular array ko ek single contiguous flat memory block mein row-major order mein store karta hai.",
            AspNetCoreUsage = "Grid/matrix exports, pricing tables aur seating-availability maps rectangular arrays par fast run karte hain.",
            AspNetCoreCodeExample = """
int total = 0;
for (int r = 0; r < matrix.GetLength(0); r++)
    for (int c = 0; c < matrix.GetLength(1); c++)
        total += matrix[r, c];
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Outer loop mein `grid.Length` use karna", "for (int r = 0; r < grid.Length; r++) // CRASH!", "for (int r = 0; r < grid.GetLength(0); r++)", "`Length` total cell count (`6`) return karta hai, row count (`2`) nahi!")
            }),
            BestPracticesJson = Json(new[]
            {
                "`GetLength(0)` rows aur `GetLength(1)` columns ke liye explicitly use karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`GetLength(0)` = rows, `GetLength(1)` = columns, `Length` = rows × cols.",
                "Access elements with `[row, col]`, not `[row][col]`."
            }),
            Summary = "2D rectangular arrays uniform tables aur matrices ko nested loops + `GetLength` ke saath cleanly model karte hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int[,] m = { { 10, 20 }, { 30, 40 } };
        Console.WriteLine(m[1, 0]);
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Row-Wise Marks Sum", "Student Results", "2 students × 3 subjects ke total marks print karna.", """
using System;

class Program
{
    static void Main()
    {
        int[,] scores = { { 70, 80, 90 }, { 60, 75, 85 } };
        for (int r = 0; r < scores.GetLength(0); r++)
        {
            int sum = 0;
            for (int c = 0; c < scores.GetLength(1); c++) sum += scores[r, c];
            Console.WriteLine($"Student {r + 1}: {sum}");
        }
    }
}
""", "Student 1: 240\nStudent 2: 220", 1, true),
                Example("Length vs GetLength Demo", "Basics", "2×4 grid ke total vs dimension sizes check karna.", """
using System;

class Program
{
    static void Main()
    {
        int[,] g = new int[2, 4];
        Console.WriteLine($"Length={g.Length}, Rows={g.GetLength(0)}, Cols={g.GetLength(1)}");
    }
}
""", "Length=8, Rows=2, Cols=4", 2),
                Example("Cinema Seat Status", "Booking", "O = open, X = booked display grid.", """
using System;

class Program
{
    static void Main()
    {
        char[,] seats = { { 'O', 'X' }, { 'O', 'O' } };
        int booked = 0;
        for (int r = 0; r < seats.GetLength(0); r++)
            for (int c = 0; c < seats.GetLength(1); c++)
                if (seats[r, c] == 'X') booked++;
        Console.WriteLine($"Booked: {booked}");
    }
}
""", "Booked: 1", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Sum All Elements in 2x2 Matrix",
                    "`int[,] m = { { 2, 3 }, { 4, 5 } };` ke sab elements sum karke `Total: 14` print karein.",
                    """
using System;

class Program
{
    static void Main()
    {
        int[,] m = { { 2, 3 }, { 4, 5 } };
        int total = 0;
        // nested for loop se total nikalen
        Console.WriteLine($"Total: {total}");
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int[,] m = { { 2, 3 }, { 4, 5 } };
        int total = 0;
        for (int r = 0; r < m.GetLength(0); r++)
        {
            for (int c = 0; c < m.GetLength(1); c++)
            {
                total += m[r, c];
            }
        }
        Console.WriteLine($"Total: {total}");
    }
}
""",
                    "Total: 14",
                    "`m.GetLength(0)` aur `m.GetLength(1)` bounds use karein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`int[,] g = new int[3, 5];` ke liye `g.GetLength(1)` kya return karega?",
                    "Dimension `0` rows (`3`) aur dimension `1` columns (`5`) return karta hai.",
                    3,
                    ("3", false),
                    ("15", false),
                    ("5", true),
                    ("2", false)),
                Question("`int[,] g = new int[3, 5];` ke liye `g.Length` kya return karega?",
                    "`Length` total cell count (`3 × 5 = 15`) return karta hai.",
                    4,
                    ("3", false),
                    ("5", false),
                    ("8", false),
                    ("15", true)),
                Question("Rectangular 2D array element access ka sahi syntax kaunsa hai?",
                    "Rectangular arrays comma syntax `g[row, col]` use karte hain.",
                    1,
                    ("`g[row, col]`", true),
                    ("`g[row][col]`", false),
                    ("`g(row, col)`", false),
                    ("`g.row.col`", false))
            }
        },

        // ============================================================
        // 8. Jagged Arrays
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 8,
            Title = "Jagged Arrays",
            Slug = "csharp-jagged-arrays",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 20,
            ShortSummary = "Array of arrays (`int[][]`) — har row ki apni independent length!",
            LearningObjectivesJson = Json(new[]
            {
                "Jagged array `T[][]` declare aur allocate karna.",
                "Different row lengths ke saath nested iteration likhna.",
                "Rectangular (`[,]`) vs jagged (`[][]`) choice samajhna."
            }),
            WhatIsConcept = "**Jagged array (`int[][]`)** ek **array of arrays** hai — matlab har row ek separate inner 1D array hoti hai jiski **apni alag length** ho sakti hai.",
            WhyWeNeedIt = "Real-world groups uniform nahi hote! Team A mein 2 members ho sakte hain aur Team B mein 5. Rectangular 2D array memory waste karega, jagged array exact fit allocate karta hai.",
            HinglishExplanation = "**Syntax Trick:**\n- Rectangular: `int[,] grid = new int[2, 3];` (fixed columns)\n- Jagged: `int[][] teams = new int[2][];` (`teams[0] = new int[2];`, `teams[1] = new int[4];`)\n- Inner loop bound: **`teams[r].Length`**!",
            EnglishTechnicalDefinition = "A jagged array is an array whose elements are independent 1D arrays, enabling rows of varying lengths and double-bracket indexing (arr[row][col]).",
            SyntaxCode = """
int[][] jagged = new int[2][];
jagged[0] = new int[] { 1, 2 };
jagged[1] = new int[] { 3, 4, 5 };
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int[][] teams = new int[2][];
        teams[0] = new int[] { 10, 20 };
        teams[1] = new int[] { 30, 40, 50 };

        for (int r = 0; r < teams.Length; r++)
        {
            Console.WriteLine($"Team {r + 1} (size {teams[r].Length}): {string.Join(", ", teams[r])}");
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("new int[2][]", "Outer array of 2 null inner array references banata hai."),
                Line("teams[0] = new int[] { 10, 20 };", "Row 0 ko 2 elements diye."),
                Line("teams[1] = new int[] { 30, 40, 50 };", "Row 1 ko 3 elements diye — totally independent!")
            }),
            ExpectedOutput = "Team 1 (size 2): 10, 20\nTeam 2 (size 3): 30, 40, 50",
            HowItWorksInternally = "Outer array heap references store karta hai har alag inner array block ke liye.",
            AspNetCoreUsage = "Variable-length grouped buckets (orders per day, seats per row with aisle gaps) jagged arrays se cleanly model hote hain.",
            AspNetCoreCodeExample = """
foreach (var row in jaggedScores)
    total += row.Length;
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Inner array allocate kiye bina access karna", "int[][] a = new int[2][];\na[0][0] = 5; // NullReferenceException!", "a[0] = new int[3];\na[0][0] = 5;", "Har row array ko use se pehle initialize karna zaroori hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Variable row lengths ke liye jagged (`[][]`), uniform matrix ke liye rectangular (`[,]`) use karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Jagged rows can have completely different lengths.",
                "Access with `[row][col]`, and check `arr[row].Length` in the inner loop."
            }),
            Summary = "Jagged arrays (`T[][]`) uneven row sizes ko zero wasted slots ke saath cleanly store karte hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        string[][] groups = { new[] { "A", "B" }, new[] { "C", "D", "E" } };
        Console.WriteLine(groups[1][2]);
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Sum Variable-Length Batches", "Orders", "Alag-alag size wale daily order batches ka total count.", """
using System;

class Program
{
    static void Main()
    {
        int[][] batches = { new[] { 10, 20 }, new[] { 5 }, new[] { 30, 40, 50 } };
        int total = 0;
        for (int i = 0; i < batches.Length; i++)
            for (int j = 0; j < batches[i].Length; j++)
                total += batches[i][j];
        Console.WriteLine($"Grand Total: {total}");
    }
}
""", "Grand Total: 155", 1, true),
                Example("Department Employee Lists", "HR", "Har department ke alag headcount print karna.", """
using System;

class Program
{
    static void Main()
    {
        string[][] depts = { new[] { "Aarav", "Diya" }, new[] { "Kabir", "Meera", "Rohan" } };
        for (int i = 0; i < depts.Length; i++)
            Console.WriteLine($"Dept {i + 1}: {depts[i].Length} staff");
    }
}
""", "Dept 1: 2 staff\nDept 2: 3 staff", 2),
                Example("Total Elements Across Rows", "Stats", "Outer `foreach` se total cell count calculate karna.", """
using System;

class Program
{
    static void Main()
    {
        int[][] rows = { new[] { 1 }, new[] { 2, 3, 4 } };
        int cells = 0;
        foreach (int[] r in rows) cells += r.Length;
        Console.WriteLine($"Cells: {cells}");
    }
}
""", "Cells: 4", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Count Total Elements in Jagged Array",
                    "`int[][] data = { new[] { 1, 2 }, new[] { 3, 4, 5, 6 } };` mein total elements count karke `Total: 6` print karein.",
                    """
using System;

class Program
{
    static void Main()
    {
        int[][] data = { new[] { 1, 2 }, new[] { 3, 4, 5, 6 } };
        int count = 0;
        // outer loop se data[i].Length add karein
        Console.WriteLine($"Total: {count}");
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int[][] data = { new[] { 1, 2 }, new[] { 3, 4, 5, 6 } };
        int count = 0;
        for (int i = 0; i < data.Length; i++)
        {
            count += data[i].Length;
        }
        Console.WriteLine($"Total: {count}");
    }
}
""",
                    "Total: 6",
                    "`count += data[i].Length;` use karein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Jagged array aur rectangular array mein main difference kya hai?",
                    "Jagged array (`[][]`) mein har row ki apni different length ho sakti hai.",
                    2,
                    ("Jagged sirf strings ke liye hota hai", false),
                    ("Jagged array mein har row ki length alag ho sakti hai", true),
                    ("Rectangular array zyada rows rakhta hai", false),
                    ("Dono identical hain", false)),
                Question("`int[][] a = new int[2][];` likhne ke baad turant `a[0][0] = 5;` chalane par kya hoga?",
                    "Inner row arrays default `null` hote hain, isliye `NullReferenceException` throw hota hai.",
                    3,
                    ("5 assign ho jaayega", false),
                    ("0 return hoga", false),
                    ("`NullReferenceException` throw hoga", true),
                    ("Compile error aayega", false)),
                Question("Jagged array ke row `r` ki length kaise milti hai?",
                    "Har row ek independent 1D array hai, isliye `arr[r].Length` use hota hai.",
                    4,
                    ("`arr.GetLength(1)`", false),
                    ("`arr.Size(r)`", false),
                    ("`arr.Cols`", false),
                    ("`arr[r].Length`", true))
            }
        },

        // ============================================================
        // 9. Array Methods and Sorting
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 9,
            Title = "Array Methods and Sorting",
            Slug = "csharp-array-methods-sorting",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 20,
            ShortSummary = "Built-in static helpers: `Array.Sort()`, `Array.Reverse()`, `Array.IndexOf()`, `Array.Copy()`, aur `Array.Clear()`.",
            LearningObjectivesJson = Json(new[]
            {
                "`Array.Sort` aur `Array.Reverse` se ascending/descending sorting karna.",
                "`Array.IndexOf` se exact index lookup (`-1` when missing) karna.",
                "`Array.Copy` aur `Array.Clear` ka safe in-place behavior samajhna."
            }),
            WhatIsConcept = "C# `System.Array` class powerful ready-made static methods deti hai: **`Sort`, `Reverse`, `IndexOf`, `Copy`, aur `Clear`** — taaki aapko har baar manual bubble sort na likhna pade!",
            WhyWeNeedIt = "Production code mein built-in CLR algorithms heavily tested, fast (`O(n log n)` introspective sort) aur bug-free hote hain.",
            HinglishExplanation = "**Top 5 Array Methods:**\n- `Array.Sort(arr)` → **in-place** ascending sort\n- `Array.Reverse(arr)` → **in-place** order flip (descending = Sort + Reverse!)\n- `Array.IndexOf(arr, val)` → pehla matching index (nahi mile to **`-1`**)\n- `Array.Copy(src, dst, count)` → elements safe copy\n- `Array.Clear(arr, index, count)` → slots ko default value (`0`/`null`) reset",
            EnglishTechnicalDefinition = "System.Array provides static utilities for in-place sorting (Sort), reversing (Reverse), linear lookup (IndexOf), copying (Copy), and resetting elements (Clear).",
            SyntaxCode = """
Array.Sort(nums);
Array.Reverse(nums);
int idx = Array.IndexOf(nums, 42);
Array.Copy(src, dst, count);
Array.Clear(nums, 0, 2);
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int[] scores = { 70, 20, 90, 40 };
        Array.Sort(scores);
        Console.WriteLine($"Asc: {string.Join(", ", scores)}");

        Array.Reverse(scores);
        Console.WriteLine($"Desc: {string.Join(", ", scores)}");

        Console.WriteLine($"Index of 70: {Array.IndexOf(scores, 70)}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("Array.Sort(scores);", "Original array ko hi ascending (`20, 40, 70, 90`) sort karta hai."),
                Line("Array.Reverse(scores);", "Ab flip hokar descending (`90, 70, 40, 20`) ban jaata hai."),
                Line("Array.IndexOf(scores, 70)", "`70` ab index `1` par hai.")
            }),
            ExpectedOutput = "Asc: 20, 40, 70, 90\nDesc: 90, 70, 40, 20\nIndex of 70: 1",
            HowItWorksInternally = "`Array.Sort` uses IntroSort (QuickSort + HeapSort + InsertionSort hybrid) for guaranteed `O(n log n)` worst-case time.",
            AspNetCoreUsage = "Small fixed arrays ke rankings, leaderboard sorting aur buffer resets mein `System.Array` helpers optimal hain.",
            AspNetCoreCodeExample = """
var copy = new int[original.Length];
Array.Copy(original, copy, original.Length);
Array.Sort(copy);
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Assume karna ki `Array.Sort` naya array return karta hai", "var sorted = Array.Sort(scores); // void!", "Array.Sort(scores);", "`Array.Sort` aur `Array.Reverse` `void` hain — original array ko in-place modify karte hain!")
            }),
            BestPracticesJson = Json(new[]
            {
                "Original order preserve karna ho to pehle `Array.Copy` karke clone sort karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`Sort` and `Reverse` modify the array in place (return `void`).",
                "`IndexOf` returns `-1` when not found."
            }),
            Summary = "`Array.Sort`, `Reverse`, `IndexOf`, `Copy`, aur `Clear` se common array operations single-line aur fast ho jaate hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int[] a = { 5, 1, 9, 3 };
        Array.Sort(a);
        Console.WriteLine(string.Join(" ", a));
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Copy Before Sorting", "Safe Clone", "Original array unchanged rakh kar sorted copy banana.", """
using System;

class Program
{
    static void Main()
    {
        int[] original = { 30, 10, 20 };
        int[] copy = new int[original.Length];
        Array.Copy(original, copy, original.Length);
        Array.Sort(copy);
        Console.WriteLine($"Orig: {string.Join(",", original)}");
        Console.WriteLine($"Copy: {string.Join(",", copy)}");
    }
}
""", "Orig: 30,10,20\nCopy: 10,20,30", 1, true),
                Example("Array.Clear Resets to Default", "Memory Reset", "Pehle 2 integer slots ko default `0` reset karna.", """
using System;

class Program
{
    static void Main()
    {
        int[] buffer = { 9, 8, 7, 6 };
        Array.Clear(buffer, 0, 2);
        Console.WriteLine(string.Join(",", buffer));
    }
}
""", "0,0,7,6", 2),
                Example("IndexOf Missing Item", "Lookup", "Item na milne par `-1` sentinel check karna.", """
using System;

class Program
{
    static void Main()
    {
        string[] codes = { "A1", "B2", "C3" };
        int idx = Array.IndexOf(codes, "Z9");
        Console.WriteLine(idx == -1 ? "Not Found" : $"At {idx}");
    }
}
""", "Not Found", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Sort Descending & Find Index",
                    "`int[] nums = { 15, 42, 8, 23 };` ko descending order mein sort karke print karein (`42,23,15,8`).",
                    """
using System;

class Program
{
    static void Main()
    {
        int[] nums = { 15, 42, 8, 23 };
        // Sort aur Reverse use karein
        Console.WriteLine(string.Join(",", nums));
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int[] nums = { 15, 42, 8, 23 };
        Array.Sort(nums);
        Array.Reverse(nums);
        Console.WriteLine(string.Join(",", nums));
    }
}
""",
                    "42,23,15,8",
                    "`Array.Sort(nums);` ke baad `Array.Reverse(nums);` call karein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`Array.IndexOf(arr, value)` element na milne par kya return karta hai?",
                    "Standard .NET sentinel `-1` return hota hai.",
                    1,
                    ("-1", true),
                    ("0", false),
                    ("null", false),
                    ("Exception throw karta hai", false)),
                Question("`Array.Clear(intArr, 0, 2)` integer array ke pehle 2 elements ko kya set karta hai?",
                    "`Clear` slots ko unki type default value (`int` ke liye `0`) par reset karta hai (length same rehti hai).",
                    2,
                    ("Elements delete karke size chhota karta hai", false),
                    ("Default value `0` par reset karta hai", true),
                    ("-1 set karta hai", false),
                    ("Sort kar deta hai", false)),
                Question("Original array bina badle sorted version pane ke liye pehle kaunsa method call karna chahiye?",
                    "`Array.Copy` se clone banakar copy ko `Array.Sort` karein.",
                    4,
                    ("`Array.Reverse`", false),
                    ("`Array.Clear`", false),
                    ("`Array.IndexOf`", false),
                    ("`Array.Copy`", true))
            }
        },

        // ============================================================
        // 10. Practical Challenge – Student Marks Management
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 10,
            Title = "Practical Challenge – Student Marks Management",
            Slug = "csharp-array-student-marks-challenge",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 25,
            ShortSummary = "Capstone Challenge: Marks display, total, average, min/max, sorted copy aur search ek hi complete C# program mein!",
            LearningObjectivesJson = Json(new[]
            {
                "1D array ke saare core skills (loop, aggregate, copy, sort, search) combine karna.",
                "Original array order preserve karke sorted copy display karna.",
                "`CultureInfo.InvariantCulture` se clean summary report print karna."
            }),
            WhatIsConcept = "Is capstone challenge mein aap ek complete **Student Marks Management Console Utility** banayenge jo real exam analytics compute karti hai.",
            WhyWeNeedIt = "Saare Module 13 array concepts (declaration, indexing, looping, min/max, `Array.Copy`, `Array.Sort`, `Array.IndexOf`) ek practical program mein verify hote hain.",
            HinglishExplanation = "**6 Required Features:**\n1. Display original marks\n2. Total & Average (`F2`, invariant culture)\n3. Min & Max\n4. Sorted copy (ascending)\n5. Search specific mark using `Array.IndexOf`",
            EnglishTechnicalDefinition = "A capstone array program integrating linear aggregation, safe cloning via Array.Copy, sorting via Array.Sort, and lookup via Array.IndexOf.",
            SyntaxCode = """
int[] sorted = new int[marks.Length];
Array.Copy(marks, sorted, marks.Length);
Array.Sort(sorted);
int idx = Array.IndexOf(marks, target);
""",
            BasicExampleCode = """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        int[] marks = { 78, 92, 64, 85, 71 };
        int sum = 0, min = marks[0], max = marks[0];

        foreach (int m in marks)
        {
            sum += m;
            if (m < min) min = m;
            if (m > max) max = m;
        }
        double avg = (double)sum / marks.Length;

        int[] sorted = new int[marks.Length];
        Array.Copy(marks, sorted, marks.Length);
        Array.Sort(sorted);

        int searchIdx = Array.IndexOf(marks, 85);

        Console.WriteLine($"Marks: {string.Join(", ", marks)}");
        Console.WriteLine($"Total={sum}, Avg={avg.ToString("F2", CultureInfo.InvariantCulture)}, Min={min}, Max={max}");
        Console.WriteLine($"Sorted: {string.Join(", ", sorted)}");
        Console.WriteLine($"Search 85 -> Index {searchIdx}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("Array.Copy(marks, sorted, marks.Length);", "Original array untouched rakhne ke liye clone banate hain."),
                Line("Array.Sort(sorted);", "Copy ko ascending order mein sort karte hain."),
                Line("Array.IndexOf(marks, 85)", "Original order mein `85` ka index `3` nikalta hai.")
            }),
            ExpectedOutput = "Marks: 78, 92, 64, 85, 71\nTotal=390, Avg=78.00, Min=64, Max=92\nSorted: 64, 71, 78, 85, 92\nSearch 85 -> Index 3",
            HowItWorksInternally = "Aggregation runs in O(n), sorting clone runs in O(n log n), and lookup runs in O(n).",
            AspNetCoreUsage = "Exam dashboards exact is pattern se stats compute karke DTO return karte hain.",
            AspNetCoreCodeExample = """
return new MarksSummaryDto(total, avg, min, max, sorted);
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Search se pehle original array ko hi sort kar dena", "Array.Sort(marks); int i = Array.IndexOf(marks, 85);", "Array.Copy(marks, sorted, marks.Length); Array.Sort(sorted);", "In-place sort karne se original index positions badal jaati hain!")
            }),
            BestPracticesJson = Json(new[]
            {
                "Summary output mein `CultureInfo.InvariantCulture` use karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Clone before sorting when original index positions matter.",
                "Guard empty arrays before accessing `marks[0]` or dividing."
            }),
            Summary = "Module 13 complete! Aap ab 1D, 2D rectangular, jagged arrays, aur `System.Array` helpers confidently use kar sakte hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int[] marks = { 50, 90, 70 };
        Array.Sort(marks);
        Console.WriteLine($"Min={marks[0]}, Max={marks[^1]}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("All Same Marks Edge Case", "Edge Case", "Min, Max aur Avg sab equal hone par clean output.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        int[] marks = { 80, 80, 80 };
        int sum = 0, min = marks[0], max = marks[0];
        foreach (int m in marks) { sum += m; if (m < min) min = m; if (m > max) max = m; }
        double avg = (double)sum / marks.Length;
        Console.WriteLine($"Min={min}, Max={max}, Avg={avg.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""", "Min=80, Max=80, Avg=80.00", 1, true),
                Example("Top 2 Scores Using Sort + Reverse", "Leaderboard", "Descending sort ke baad top 2 values display karna.", """
using System;

class Program
{
    static void Main()
    {
        int[] marks = { 55, 91, 74, 88 };
        Array.Sort(marks);
        Array.Reverse(marks);
        Console.WriteLine($"Top 2: {marks[0]}, {marks[1]}");
    }
}
""", "Top 2: 91, 88", 2),
                Example("Search Missing Mark", "Lookup", "Absent mark par clear message print karna.", """
using System;

class Program
{
    static void Main()
    {
        int[] marks = { 60, 72, 85 };
        int pos = Array.IndexOf(marks, 100);
        Console.WriteLine(pos >= 0 ? $"Found at {pos}" : "Mark 100 not found");
    }
}
""", "Mark 100 not found", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Build Student Marks Summary",
                    "`int[] marks = { 60, 90, 75 };` ke liye print karein: `Total=225, Min=60, Max=90, Index75=2`.",
                    """
using System;

class Program
{
    static void Main()
    {
        int[] marks = { 60, 90, 75 };
        int total = 0, min = marks[0], max = marks[0];
        // sum, min, max, aur IndexOf(marks, 75) compute karein
        int idx = Array.IndexOf(marks, 75);
        Console.WriteLine($"Total={total}, Min={min}, Max={max}, Index75={idx}");
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int[] marks = { 60, 90, 75 };
        int total = 0, min = marks[0], max = marks[0];
        foreach (int m in marks)
        {
            total += m;
            if (m < min) min = m;
            if (m > max) max = m;
        }
        int idx = Array.IndexOf(marks, 75);
        Console.WriteLine($"Total={total}, Min={min}, Max={max}, Index75={idx}");
    }
}
""",
                    "Total=225, Min=60, Max=90, Index75=2",
                    "Original array sort na karein warna `idx` badal jaayega.",
                    1,
                    20,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Original array ke indices preserve karke sorted marks dikhane ke liye kya karna chahiye?",
                    "Pehle `Array.Copy` se duplicate banayein, phir duplicate par `Array.Sort` chalayein.",
                    1,
                    ("`Array.Copy` karke clone ko sort karein", true),
                    ("Original array ko direct sort karein", false),
                    ("`Array.Clear` call karein", false),
                    ("Loop ulta chalayein", false)),
                Question("`marks = { 60, 90, 75 }` par `Array.IndexOf(marks, 75)` kya return karega?",
                    "`75` index `2` par hai (0-based indexing).",
                    2,
                    ("1", false),
                    ("2", true),
                    ("3", false),
                    ("-1", false)),
                Question("Student Marks Management mein `min` aur `max` kis value se initialize karne chahiye?",
                    "`marks[0]` se start karna negative/positive sab datasets ke liye accurate hota hai.",
                    3,
                    ("`min = 0, max = 0`", false),
                    ("`min = 100, max = 100`", false),
                    ("`min = marks[0], max = marks[0]`", true),
                    ("`min = -1, max = 1`", false))
            }
        }
    };
}
