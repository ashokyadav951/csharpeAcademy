using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

/// <summary>
/// Module 13: C# Arrays — Part 1 (Lessons 1–5).
/// Part 1 answer distribution: Pos1=4, Pos2=4, Pos3=4, Pos4=3 (total 15).
/// </summary>
public static class Module13ArraysPart1Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // 1. Introduction to C# Arrays
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 1,
            Title = "Introduction to C# Arrays",
            Slug = "csharp-arrays-introduction",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Ek hi variable name mein multiple same-type values store karne ka fixed-size ordered collection — C# array.",
            LearningObjectivesJson = Json(new[]
            {
                "Samajhna ki array kya hai aur alag-alag variables ki jagah arrays kyun zaroori hain.",
                "Same data type aur fixed size ke core array rules jaanna.",
                "Basic array declare, initialize aur access karna."
            }),
            WhatIsConcept = "**Array** ek **fixed-size, strongly-typed, ordered collection** hai jo memory mein **ek hi data type** ki multiple values ko ek common name ke under store karta hai.",
            WhyWeNeedIt = "Agar 50 students ke marks store karne hon, to `mark1`, `mark2` ... `mark50` likhna aur loop karna impossible lagta hai. Ek hi `int[] marks` array se saari values easily loop, sort, sum aur search ho jaati hain.",
            HinglishExplanation = "**Array = labeled locker row:**\n- Har locker same type ki cheez rakhta hai (`int[]` mein sirf `int`, `string[]` mein sirf `string`).\n- Locker numbering **`0`** se start hoti hai (`marks[0]`, `marks[1]`, ...).\n- Banate waqt size fixed hota hai (`new int[5]` hamesha 5 slots hi rakhega).",
            EnglishTechnicalDefinition = "In C#, an array is a reference type that stores a fixed-size sequential collection of elements of the same data type, accessed via zero-based integer indices.",
            SyntaxCode = """
dataType[] arrayName = { value1, value2, value3 };
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int[] marks = { 85, 90, 78 };
        Console.WriteLine(marks[0]);
        Console.WriteLine(marks[1]);
        Console.WriteLine(marks[2]);
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int[] marks = { 85, 90, 78 };", "3 integer elements wala array create karta hai."),
                Line("Console.WriteLine(marks[0]);", "Pehla element hamesha index `0` par hota hai (`85`)."),
                Line("marks[2]", "Aakhiri valid index `Length - 1` (`2` → `78`).")
            }),
            ExpectedOutput = "85\n90\n78",
            HowItWorksInternally = "Arrays managed heap par contiguous elements store karte hain, isliye index lookup `O(1)` instant time mein hota hai.",
            AspNetCoreUsage = "Fixed lookups (month names, allowed file extensions, status codes) aur low-overhead DTO buffers mein arrays use hote hain.",
            AspNetCoreCodeExample = """
private static readonly string[] AllowedExtensions = { ".jpg", ".png", ".pdf" };
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Different data types mix karna", "int[] nums = { 1, \"two\", 3 }; // CS0029!", "int[] nums = { 1, 2, 3 };", "Typed array mein sab elements same data type ke hone chahiye.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Plural meaningful names use karein: `marks`, `prices`, `employees`."
            }),
            QuickNotesJson = Json(new[]
            {
                "Arrays are fixed-size, same-type, and zero-indexed.",
                "Element lookup by index is O(1)."
            }),
            Summary = "Arrays multiple same-type values ko ek single ordered, zero-indexed variable mein neatly store karte hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        string[] fruits = { "Mango", "Apple", "Banana" };
        Console.WriteLine(fruits[0]);
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Store Product Prices", "E-commerce", "Prices array banakar first aur last price print karna.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal[] prices = { 199.50m, 499.00m, 899.99m };
        Console.WriteLine($"First: {prices[0].ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Last: {prices[prices.Length - 1].ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""", "First: 199.50\nLast: 899.99", 1, true),
                Example("Store Department Names", "HR System", "String array mein department codes store karke display karna.", """
using System;

class Program
{
    static void Main()
    {
        string[] depts = { "IT", "HR", "Finance" };
        Console.WriteLine($"Dept 1: {depts[0]}");
        Console.WriteLine($"Dept 2: {depts[1]}");
        Console.WriteLine($"Count: {depts.Length}");
    }
}
""", "Dept 1: IT\nDept 2: HR\nCount: 3", 2),
                Example("Boolean Feature Flags", "App Config", "3 features ke enabled states ek `bool[]` mein rakhna.", """
using System;

class Program
{
    static void Main()
    {
        bool[] flags = { true, false, true };
        Console.WriteLine($"DarkMode={flags[0]}, Beta={flags[1]}, Alerts={flags[2]}");
    }
}
""", "DarkMode=True, Beta=False, Alerts=True", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Create City Names Array",
                    "`string[] cities = { \"Delhi\", \"Mumbai\", \"Pune\" };` banayein aur teenon cities alag line par print karein.",
                    """
using System;

class Program
{
    static void Main()
    {
        // cities array declare karein aur indices 0, 1, 2 print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        string[] cities = { "Delhi", "Mumbai", "Pune" };
        Console.WriteLine(cities[0]);
        Console.WriteLine(cities[1]);
        Console.WriteLine(cities[2]);
    }
}
""",
                    "Delhi\nMumbai\nPune",
                    "Indexes 0, 1 aur 2 ko `Console.WriteLine` se print karein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("C# array ke elements ka data type kaisa hota hai?",
                    "Ek array mein saare elements declared type (same type) ke hone chahiye.",
                    1,
                    ("Sab elements same data type ke hote hain", true),
                    ("Har element alag type ka ho sakta hai", false),
                    ("Sirf `string` allowed hai", false),
                    ("Sirf numbers allowed hain", false)),
                Question("C# mein array ka size kab fix hota hai?",
                    "Array creation ke time length set hoti hai aur baad mein in-place resize nahi hoti.",
                    2,
                    ("Program exit par", false),
                    ("Array creation ke time", true),
                    ("Har loop run par", false),
                    ("Kabhi fix nahi hota", false)),
                Question("Array ke pehle element ko kis index se access karte hain?",
                    "C# arrays zero-based hote hain — pehla element index `0` par hota hai.",
                    3,
                    ("1", false),
                    ("-1", false),
                    ("0", true),
                    ("first", false))
            }
        },

        // ============================================================
        // 2. Creating and Initializing Arrays
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 2,
            Title = "Creating and Initializing Arrays",
            Slug = "csharp-creating-initializing-arrays",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "`new` keyword, explicit size, shorthand `{ ... }`, aur uninitialized elements ki exact default values.",
            LearningObjectivesJson = Json(new[]
            {
                "3 common tariko se array create aur initialize karna.",
                "`int`, `double`, `bool`, `string` arrays ki default values jaanna.",
                "Declare-first vs declare-and-initialize syntax difference samajhna."
            }),
            WhatIsConcept = "C# mein array banane ke multiple clean syntax options hain: **`new T[size]`**, **`new T[] { ... }`**, aur shorthand **`{ ... }`**. Uninitialized slots ko compiler type ki **default value** se bhar deta hai.",
            WhyWeNeedIt = "Kabhi aapko exact size pata hota hai par values baad mein aati hain (`new int[5]`), aur kabhi values pehle se known hoti hain (`{ 10, 20, 30 }`).",
            HinglishExplanation = "**Default Values when using `new T[size]`:**\n- `int` / `long` → `0`\n- `double` / `decimal` → `0`\n- `bool` → `false`\n- `string` / reference types → `null`\n\n**Syntax Rule:** Shorthand `{ 1, 2 }` sirf declaration line par kaam karta hai; baad mein assign karne ke liye `new int[] { 1, 2 }` likhna zaroori hai.",
            EnglishTechnicalDefinition = "Arrays can be allocated with explicit size via new T[n] (populating elements with default(T)), or initialized immediately with initializer lists.",
            SyntaxCode = """
int[] a = new int[3];              // { 0, 0, 0 }
int[] b = new int[] { 10, 20 };    // explicit
int[] c = { 10, 20, 30 };          // shorthand
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int[] numbers = new int[3];
        bool[] flags = new bool[2];
        string?[] names = new string?[2];

        Console.WriteLine($"int default: {numbers[0]}");
        Console.WriteLine($"bool default: {flags[0]}");
        Console.WriteLine($"string default is null: {names[0] == null}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("new int[3]", "3 slots reserve karta hai; sab `0` initialize hote hain."),
                Line("new bool[2]", "2 slots reserve karta hai; sab `false`."),
                Line("new string?[2]", "Reference type slots default mein `null` hote hain.")
            }),
            ExpectedOutput = "int default: 0\nbool default: False\nstring default is null: True",
            HowItWorksInternally = "CLR heap allocation ke turant baad memory zero-fill karta hai taaki uninitialized garbage values kabhi na milein.",
            AspNetCoreUsage = "Empty responses mein `Array.Empty<T>()` use karke zero unnecessary heap allocations hoti hain.",
            AspNetCoreCodeExample = """
return results.Count == 0 ? Array.Empty<string>() : results.ToArray();
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Re-assignment mein `new int[]` chhod dena", "int[] x;\nx = { 1, 2, 3 }; // CS1525!", "int[] x;\nx = new int[] { 1, 2, 3 };", "Declaration line ke baad `new T[]` likhna mandatory hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Empty arrays ke liye `new T[0]` ki jagah `Array.Empty<T>()` prefer karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Numeric defaults are `0`, `bool` is `false`, reference types are `null`.",
                "`{ 1, 2 }` shorthand only works at the declaration line."
            }),
            Summary = "Exact size known ho to `new T[size]`, values known hon to `{ ... }` aur re-assign par `new T[] { ... }` use karein.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int[] scores = new int[3];
        scores[0] = 50;
        Console.WriteLine($"{scores[0]}, {scores[1]}, {scores[2]}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("All 3 Initialization Styles", "Basics", "Size-based, explicit aur shorthand teeno syntax compare karna.", """
using System;

class Program
{
    static void Main()
    {
        int[] a = new int[2];
        a[0] = 5;
        int[] b = new int[] { 10, 20 };
        int[] c = { 30, 40 };
        Console.WriteLine($"a[0]={a[0]}, a[1]={a[1]}");
        Console.WriteLine($"b[1]={b[1]}, c[0]={c[0]}");
    }
}
""", "a[0]=5, a[1]=0\nb[1]=20, c[0]=30", 1, true),
                Example("Assign Array After Declaration", "Patterns", "Variable pehle declare karke conditional array assign karna.", """
using System;

class Program
{
    static void Main()
    {
        bool weekend = true;
        string[] shifts;
        shifts = weekend ? new string[] { "Morning" } : new string[] { "Morning", "Evening" };
        Console.WriteLine($"Shifts count: {shifts.Length}");
    }
}
""", "Shifts count: 1", 2),
                Example("Zero-Allocation Empty Array", "Performance", "`Array.Empty<T>()` ka safe use.", """
using System;

class Program
{
    static void Main()
    {
        string[] errors = Array.Empty<string>();
        Console.WriteLine($"Errors: {errors.Length}");
    }
}
""", "Errors: 0", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Initialize Array With Default & Assigned Slot",
                    "`int[] qty = new int[3];` banayein, sirf `qty[1] = 7;` set karein, aur `qty[0],qty[1],qty[2]` comma-separated print karein.",
                    """
using System;

class Program
{
    static void Main()
    {
        int[] qty = new int[3];
        // qty[1] ko 7 set karein aur teeno print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int[] qty = new int[3];
        qty[1] = 7;
        Console.WriteLine($"{qty[0]},{qty[1]},{qty[2]}");
    }
}
""",
                    "0,7,0",
                    "`qty[1] = 7;` assign karke `$\"{qty[0]},{qty[1]},{qty[2]}\"` print karein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`string[] names = new string[3];` declare karne ke baad `names[0]` kya hota hai?",
                    "Reference types (like `string`) ka default value `null` hota hai.",
                    4,
                    ("\"\"", false),
                    ("\"0\"", false),
                    ("false", false),
                    ("null", true)),
                Question("`int[] scores = new int[4];` mein `scores[2]` ki initial value kya hogi?",
                    "Integer array ke sab uninitialized slots default `0` hote hain.",
                    1,
                    ("0", true),
                    ("-1", false),
                    ("null", false),
                    ("Random garbage value", false)),
                Question("Kaunsa statement declaration line ke BAAD compile error dega?",
                    "Shorthand `{ 1, 2 }` sirf declaration ke time valid hai; later assignment mein `new int[]` chahiye.",
                    2,
                    ("`a = new int[] { 1, 2 };`", false),
                    ("`a = { 1, 2 };`", true),
                    ("`a = new int[2];`", false),
                    ("`a = Array.Empty<int>();`", false))
            }
        },

        // ============================================================
        // 3. Accessing Array Elements
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 3,
            Title = "Accessing Array Elements",
            Slug = "csharp-accessing-array-elements",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Zero-based indexing, `^1` index-from-end syntax, safe bounds checks, aur `IndexOutOfRangeException`.",
            LearningObjectivesJson = Json(new[]
            {
                "Valid index range `0` se `Length - 1` calculate karna.",
                "Modern C# `^1` (last element) operator samajhna.",
                "`IndexOutOfRangeException` ko cause aur safe guard check ke saath handle karna."
            }),
            WhatIsConcept = "Har array element apne **zero-based integer index** (`array[index]`) se read aur write hota hai. Agar index `< 0` ya `>= array.Length` ho, runtime **`IndexOutOfRangeException`** throw karta hai.",
            WhyWeNeedIt = "Production crashes ka ek top cause off-by-one array indexing hai (`arr[arr.Length]`). Safe bounds checking aapke apps ko reliable banati hai.",
            HinglishExplanation = "**Valid Index Rule:**\nAgar `Length = 4` hai:\n- Valid indices: **`0, 1, 2, 3`**\n- `arr[4]` → **CRASH (`IndexOutOfRangeException`)!**\n- `arr[^1]` → **C# 8+ shortcut for last element** (`arr[arr.Length - 1]`)!",
            EnglishTechnicalDefinition = "Array elements are read and assigned using zero-based indices within [0, Length - 1]. Out-of-bounds access raises IndexOutOfRangeException at runtime.",
            SyntaxCode = """
int first = nums[0];
int last = nums[nums.Length - 1];
int alsoLast = nums[^1]; // C# 8+
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        string[] days = { "Mon", "Tue", "Wed", "Thu" };
        Console.WriteLine($"First: {days[0]}");
        Console.WriteLine($"Third: {days[2]}");
        Console.WriteLine($"Last: {days[^1]}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("days[0]", "Index 0 → `Mon`."),
                Line("days[2]", "Index 2 (3rd item) → `Wed`."),
                Line("days[^1]", "Index-from-end → `Thu`.")
            }),
            ExpectedOutput = "First: Mon\nThird: Wed\nLast: Thu",
            HowItWorksInternally = "CLR har array access par fast bounds check karta hai taaki C/C++ jaisa memory corruption kabhi na ho.",
            AspNetCoreUsage = "Query parameter ya route se aaye index ko array lookup se pehle validate karna mandatory security practice hai.",
            AspNetCoreCodeExample = """
if (index < 0 || index >= roles.Length)
    return BadRequest("Invalid role index.");
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Last element ke liye `arr[arr.Length]` access karna", "Console.WriteLine(days[days.Length]); // CRASH!", "Console.WriteLine(days[days.Length - 1]);", "Valid max index hamesha `Length - 1` hota hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Dynamic index use karne se pehle `index >= 0 && index < arr.Length` check karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Valid range is `0` to `Length - 1`.",
                "`^1` cleanly accesses the last element."
            }),
            Summary = "Zero-based bounds check (`0 <= index < Length`) `IndexOutOfRangeException` ko completely eliminate karta hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int[] data = { 10, 20, 30 };
        Console.WriteLine(data[^1]);
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Safe Index Guard", "Validation", "User-provided index ko bounds check se safely read karna.", """
using System;

class Program
{
    static void Main()
    {
        string[] tiers = { "Free", "Pro", "Enterprise" };
        int index = 5;

        if (index >= 0 && index < tiers.Length)
            Console.WriteLine(tiers[index]);
        else
            Console.WriteLine($"Index {index} out of range (0..{tiers.Length - 1})");
    }
}
""", "Index 5 out of range (0..2)", 1, true),
                Example("Read & Update Element", "Inventory", "Specific warehouse slot ko update karke verify karna.", """
using System;

class Program
{
    static void Main()
    {
        int[] stock = { 12, 8, 20 };
        stock[1] = 15;
        Console.WriteLine($"Updated slot 1: {stock[1]}");
    }
}
""", "Updated slot 1: 15", 2),
                Example("Catching IndexOutOfRangeException", "Error Handling", "Out-of-bounds error ko safely catch karke message dikhana.", """
using System;

class Program
{
    static void Main()
    {
        int[] a = { 1, 2 };
        try
        {
            Console.WriteLine(a[2]);
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("Caught out-of-range index!");
        }
    }
}
""", "Caught out-of-range index!", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Print First and Last Element Safely",
                    "`string[] tabs = { \"Home\", \"Docs\", \"Quiz\", \"Profile\" };` ke pehle aur last elements print karein: `Home - Profile`.",
                    """
using System;

class Program
{
    static void Main()
    {
        string[] tabs = { "Home", "Docs", "Quiz", "Profile" };
        // first aur last element print karein
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        string[] tabs = { "Home", "Docs", "Quiz", "Profile" };
        Console.WriteLine($"{tabs[0]} - {tabs[tabs.Length - 1]}");
    }
}
""",
                    "Home - Profile",
                    "`tabs[0]` aur `tabs[tabs.Length - 1]` (ya `tabs[^1]`) use karein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("4-element array mein `arr[4]` access karne par kya hota hai?",
                    "Valid indices `0..3` hote hain, isliye `arr[4]` runtime `IndexOutOfRangeException` throw karta hai.",
                    3,
                    ("0 return hota hai", false),
                    ("null return hota hai", false),
                    ("`IndexOutOfRangeException` throw hota hai", true),
                    ("Last element return hota hai", false)),
                Question("C# 8+ mein array ka last element access karne ka short syntax kaunsa hai?",
                    "`^1` index-from-end syntax last element ko reference karta hai.",
                    4,
                    ("`arr[-1]`", false),
                    ("`arr[last]`", false),
                    ("`arr[0]`", false),
                    ("`arr[^1]`", true)),
                Question("6-element array ka maximum valid index kya hai?",
                    "`Length - 1` = `6 - 1` = `5`.",
                    1,
                    ("5", true),
                    ("6", false),
                    ("4", false),
                    ("7", false))
            }
        },

        // ============================================================
        // 4. Array Length and Looping
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 4,
            Title = "Array Length and Looping",
            Slug = "csharp-array-length-looping",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "`Length` property, `for` vs `foreach` loops, aur kab kaunsa loop best choice hai.",
            LearningObjectivesJson = Json(new[]
            {
                "`array.Length` se dynamic iteration bounds likhna.",
                "`for` aur `foreach` dono se arrays traverse karna.",
                "Samajhna ki `foreach` read-only iteration ke liye hai jabki `for` index + modify ke liye."
            }),
            WhatIsConcept = "`array.Length` total element count batata hai. Hum arrays par **`for`** (index-based read/write) ya **`foreach`** (clean read-only traversal) se iterate karte hain.",
            WhyWeNeedIt = "Hardcoded limit (`i < 5`) toot jaati hai jab array size badalta hai. `i < arr.Length` ya `foreach` code ko safe aur maintainable banate hain.",
            HinglishExplanation = "**`for` vs `foreach` quick rule:**\n- **`foreach`** → jab sirf har value **padhni** ho (no index needed, no element replacement).\n- **`for`** → jab **index number** chahiye ya array element **modify** karna ho (`marks[i] += 5;`).",
            EnglishTechnicalDefinition = "The Length property returns the total element count of an array. foreach offers concise read-only traversal, whereas for provides explicit index access for mutation.",
            SyntaxCode = """
for (int i = 0; i < arr.Length; i++)
    Console.WriteLine($"{i}: {arr[i]}");

foreach (var item in arr)
    Console.WriteLine(item);
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        string[] skills = { "C#", "SQL", "Angular" };
        Console.WriteLine($"Total Skills: {skills.Length}");

        foreach (string skill in skills)
        {
            Console.WriteLine($"- {skill}");
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("skills.Length", "Total `3` elements return karta hai."),
                Line("foreach (string skill in skills)", "Har element cleanly read karta hai bina manual index variable ke.")
            }),
            ExpectedOutput = "Total Skills: 3\n- C#\n- SQL\n- Angular",
            HowItWorksInternally = "Arrays par `foreach` ko C# compiler internally fast index-based `for` loop mein compile karta hai — zero enumerator overhead!",
            AspNetCoreUsage = "Response mapping aur validation loops mein `foreach` readability ke liye standard hai.",
            AspNetCoreCodeExample = """
foreach (var item in request.Items)
    total += item.Price * item.Quantity;
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("`foreach` iteration variable ko reassign karna", "foreach (int m in marks) { m += 5; } // CS1656!", "for (int i = 0; i < marks.Length; i++) { marks[i] += 5; }", "`foreach` variable read-only hota hai; elements modify karne ke liye `for` use karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Read-only traversal ke liye `foreach` use karein; index/update ke liye `for`."
            }),
            QuickNotesJson = Json(new[]
            {
                "Always use `< arr.Length`, never `<= arr.Length`.",
                "Compiler optimizes `foreach` over arrays into index-based loops."
            }),
            Summary = "`arr.Length`, `for`, aur `foreach` saath milkar clean, safe, zero-overhead array iteration dete hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int[] nums = { 2, 4, 6 };
        foreach (int n in nums)
            Console.WriteLine(n * 2);
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Indexed List With For Loop", "Student Results", "Roll number (index + 1) ke saath marks display karna.", """
using System;

class Program
{
    static void Main()
    {
        int[] marks = { 72, 88, 91 };
        for (int i = 0; i < marks.Length; i++)
        {
            Console.WriteLine($"Roll {i + 1}: {marks[i]}");
        }
    }
}
""", "Roll 1: 72\nRoll 2: 88\nRoll 3: 91", 1, true),
                Example("Sum Cart Using Foreach", "E-commerce", "Foreach se order line totals add karna.", """
using System;

class Program
{
    static void Main()
    {
        int[] items = { 120, 250, 80 };
        int total = 0;
        foreach (int price in items)
        {
            total += price;
        }
        Console.WriteLine($"Total: {total}");
    }
}
""", "Total: 450", 2),
                Example("Reverse Loop Over Array", "History", "Recent logs ko last-to-first order mein print karna.", """
using System;

class Program
{
    static void Main()
    {
        string[] logs = { "Login", "View", "Logout" };
        for (int i = logs.Length - 1; i >= 0; i--)
        {
            Console.WriteLine(logs[i]);
        }
    }
}
""", "Logout\nView\nLogin", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Calculate Sum With Foreach",
                    "`int[] scores = { 10, 20, 30, 40 };` ko `foreach` se loop karke `Sum: 100` print karein.",
                    """
using System;

class Program
{
    static void Main()
    {
        int[] scores = { 10, 20, 30, 40 };
        int sum = 0;
        // foreach se sum calculate karein
        Console.WriteLine($"Sum: {sum}");
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int[] scores = { 10, 20, 30, 40 };
        int sum = 0;
        foreach (int s in scores)
        {
            sum += s;
        }
        Console.WriteLine($"Sum: {sum}");
    }
}
""",
                    "Sum: 100",
                    "`foreach (int s in scores) { sum += s; }` likhein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Array ke elements ko in-place modify karne ke liye kaunsa loop sahi hai?",
                    "`foreach` variable read-only hota hai; `arr[i]` update karne ke liye `for` loop chahiye.",
                    2,
                    ("`foreach` loop", false),
                    ("`for` loop with index", true),
                    ("`switch` statement", false),
                    ("Koi bhi nahi", false)),
                Question("`for (int i = 0; i <= arr.Length; i++)` mein kya bug hai?",
                    "`<=` last iteration par `i == arr.Length` access karta hai → `IndexOutOfRangeException`.",
                    3,
                    ("Slow execution", false),
                    ("Compile error", false),
                    ("Last iteration par `IndexOutOfRangeException`", true),
                    ("Pehla element skip hoga", false)),
                Question("`foreach` loop arrays par runtime performance mein kaisa hota hai?",
                    "C# compiler array `foreach` ko direct indexed loop mein compile karta hai — practically identical speed.",
                    4,
                    ("10x slower", false),
                    ("Memory leak karta hai", false),
                    ("Sirf debug build mein chalta hai", false),
                    ("Fast — compiler internally indexed loop banata hai", true))
            }
        },

        // ============================================================
        // 5. Modifying Array Elements
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 5,
            Title = "Modifying Array Elements",
            Slug = "csharp-modifying-array-elements",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Single slot updates, bulk transformation loops (grace marks, discounts), aur simulated input validation.",
            LearningObjectivesJson = Json(new[]
            {
                "Single aur bulk array elements ko `for` loop se safely modify karna.",
                "Clamping/validation apply karna (jaise marks cap at 100).",
                "User input simulation mein `TryParse` ke saath array values populate karna."
            }),
            WhatIsConcept = "Array size fixed hota hai, **lekin uske andar ki values mutable hoti hain**! Aap kisi bhi valid index par nayi value assign (`arr[i] = newValue;`) kar sakte hain.",
            WhyWeNeedIt = "Real applications mein batch updates common hote hain — grace marks add karna, festival discount apply karna, ya input entries ko parse karke store karna.",
            HinglishExplanation = "**Validation Rule:** Value update karte waqt boundary check lagayein — jaise grace marks add karne ke baad score `100` se zyada nahi jaana chahiye (`if (marks[i] > 100) marks[i] = 100;`).",
            EnglishTechnicalDefinition = "Although an array's length is immutable once allocated, individual elements can be updated in place by assigning new values via valid zero-based indices.",
            SyntaxCode = """
for (int i = 0; i < marks.Length; i++)
{
    marks[i] = Math.Min(100, marks[i] + 5);
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int[] marks = { 45, 78, 98 };
        for (int i = 0; i < marks.Length; i++)
        {
            marks[i] = Math.Min(100, marks[i] + 5);
            Console.WriteLine($"Student {i + 1}: {marks[i]}");
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("marks[i] + 5", "Har student ko 5 grace marks milte hain."),
                Line("Math.Min(100, ...)", "98 + 5 = 103 ko max valid mark `100` par clamp karta hai.")
            }),
            ExpectedOutput = "Student 1: 50\nStudent 2: 83\nStudent 3: 100",
            HowItWorksInternally = "In-place assignment seedha existing heap slot ko overwrite karta hai — zero extra array allocation!",
            AspNetCoreUsage = "Batch price recalculations aur in-place data normalization pipelines mutable array slots use karti hain.",
            AspNetCoreCodeExample = """
for (int i = 0; i < items.Length; i++)
    items[i] = Math.Round(items[i] * 0.90m, 2);
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Negative ya invalid values validate na karna", "marks[0] = -15;", "if (input >= 0 && input <= 100) marks[0] = input;", "Business range validate karke hi array update karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "`TryParse` + range check use karke simulated/user input arrays fill karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Array length is fixed, but element values are mutable.",
                "Use `Math.Min`/`Math.Max` to keep updated values inside valid limits."
            }),
            Summary = "In-place `for` loop updates aur range validation se array data cleanly aur safely transform hota hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int[] scores = { 10, 20, 30 };
        scores[1] = 25;
        Console.WriteLine(string.Join(", ", scores));
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Apply 10% Price Discount", "E-commerce", "Sab product prices par 10% off apply karna.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal[] prices = { 100m, 250m, 500m };
        for (int i = 0; i < prices.Length; i++)
        {
            prices[i] = prices[i] * 0.90m;
            Console.WriteLine(prices[i].ToString("F2", CultureInfo.InvariantCulture));
        }
    }
}
""", "90.00\n225.00\n450.00", 1, true),
                Example("Parse Raw Strings Into Int Array", "Input Validation", "`TryParse` se valid marks load karna, invalid ko 0 rakhna.", """
using System;

class Program
{
    static void Main()
    {
        string[] raw = { "80", "abc", "92" };
        int[] marks = new int[raw.Length];
        for (int i = 0; i < raw.Length; i++)
        {
            marks[i] = int.TryParse(raw[i], out int v) ? v : 0;
        }
        Console.WriteLine(string.Join(",", marks));
    }
}
""", "80,0,92", 2),
                Example("Replace Negative Stock With Zero", "Inventory", "Corrupted negative quantities normalize karna.", """
using System;

class Program
{
    static void Main()
    {
        int[] stock = { 5, -3, 12, -1 };
        for (int i = 0; i < stock.Length; i++)
        {
            if (stock[i] < 0) stock[i] = 0;
        }
        Console.WriteLine(string.Join(" ", stock));
    }
}
""", "5 0 12 0", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Double Every Array Value",
                    "`int[] nums = { 3, 5, 7 };` ke har element ko `for` loop se double karein aur `6,10,14` print karein.",
                    """
using System;

class Program
{
    static void Main()
    {
        int[] nums = { 3, 5, 7 };
        // for loop se nums[i] *= 2 karein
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
        int[] nums = { 3, 5, 7 };
        for (int i = 0; i < nums.Length; i++)
        {
            nums[i] *= 2;
        }
        Console.WriteLine(string.Join(",", nums));
    }
}
""",
                    "6,10,14",
                    "`for (int i = 0; i < nums.Length; i++) nums[i] *= 2;` likhein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Kya C# mein ek initialized array ke elements ki value change ho sakti hai?",
                    "Array length fixed rehti hai, par individual elements valid index par mutable hote hain.",
                    1,
                    ("Haan, valid index par assign karke", true),
                    ("Nahi, arrays immutable hote hain", false),
                    ("Sirf string arrays mein", false),
                    ("Sirf constructor ke andar", false)),
                Question("`marks[i] = Math.Min(100, marks[i] + 5);` kya ensure karta hai?",
                    "Grace marks add karne ke baad score kabhi `100` se zyada na ho.",
                    2,
                    ("Score minimum 100 rahe", false),
                    ("Score maximum 100 tak capped rahe", true),
                    ("Score negative ho jaaye", false),
                    ("Array double size ka bane", false)),
                Question("Raw string input ko array mein safely integer parse karne ke liye kya best hai?",
                    "`int.TryParse` invalid input par crash kiye bina `false` return karta hai.",
                    3,
                    ("Direct `(int)str` cast", false),
                    ("`Convert.ToBoolean`", false),
                    ("`int.TryParse`", true),
                    ("`goto` loop", false))
            }
        }
    };
}
