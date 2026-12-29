using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

/// <summary>
/// Seeds the 6 C# How To sidebar topics:
/// Add Two Numbers, Reverse a String, Find Max &amp; Min, Check Palindrome, Count Words in String, Format Currency.
/// </summary>
public static class RemainingSidebarHowToSeeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        BuildHowTo(moduleId, 1, "Add Two Numbers", "csharp-howto-add-two-numbers",
            "Two integers ya decimals add karna aur user strings ko `TryParse` se safely parse karna.",
            "int sum = a + b;",
            """
using System;
class Program
{
    static void Main()
    {
        int a = 15, b = 27;
        Console.WriteLine($"Sum = {a + b}");
    }
}
""", "Sum = 42",
            """
using System;
class Program
{
    static void Main()
    {
        if (int.TryParse("10", out int x) && int.TryParse("25", out int y))
            Console.WriteLine(x + y);
    }
}
""", "35",
            """
using System;
using System.Globalization;
class Program
{
    static void Main() => Console.WriteLine((12.5m + 7.25m).ToString("F2", CultureInfo.InvariantCulture));
}
""", "19.75",
            "Add 18 and 24", "`int a = 18, b = 24;` ka sum `42` print karein.",
            "using System;\nclass Program { static void Main() { int a = 18, b = 24; /* print sum */ } }",
            "using System;\nclass Program { static void Main() { int a = 18, b = 24; Console.WriteLine(a + b); } }",
            "42", "String input ko safely integer mein add karne se pehle kya karein?", "`int.TryParse`", "Money add karne ke liye best type?", "`decimal`", "`5 + 3` ka output?", "`8`"),

        BuildHowTo(moduleId, 2, "Reverse a String", "csharp-howto-reverse-string",
            "`ToCharArray()` + `Array.Reverse()` se kisi bhi string ko cleanly reverse karna.",
            "char[] chars = text.ToCharArray();\nArray.Reverse(chars);\nstring reversed = new string(chars);",
            """
using System;
class Program
{
    static void Main()
    {
        string text = "Academy";
        char[] chars = text.ToCharArray();
        Array.Reverse(chars);
        Console.WriteLine(new string(chars));
    }
}
""", "ymedacA",
            """
using System;
class Program
{
    static void Main()
    {
        string s = "CSharp";
        string rev = "";
        for (int i = s.Length - 1; i >= 0; i--) rev += s[i];
        Console.WriteLine(rev);
    }
}
""", "prahSC",
            """
using System;
class Program
{
    static void Main()
    {
        string s = "12345";
        char[] c = s.ToCharArray();
        Array.Reverse(c);
        Console.WriteLine(new string(c));
    }
}
""", "54321",
            "Reverse \"HELLO\"", "`\"HELLO\"` ko reverse karke `OLLEH` print karein.",
            "using System;\nclass Program { static void Main() { string s = \"HELLO\"; /* reverse & print */ } }",
            "using System;\nclass Program { static void Main() { char[] c = \"HELLO\".ToCharArray(); Array.Reverse(c); Console.WriteLine(new string(c)); } }",
            "OLLEH", "Strings immutable hoti hain — reverse ke liye kya use karte hain?", "`char[]` + `Array.Reverse`", "String ko character array banane ka method?", "`ToCharArray()`", "`\"abc\"` reversed kya hoga?", "`\"cba\"`"),

        BuildHowTo(moduleId, 3, "Find Max & Min", "csharp-howto-find-max-min",
            "`Math.Max`/`Math.Min` aur array loop / LINQ `.Max()` / `.Min()` se extreme values nikalna.",
            "int max = nums.Max();\nint min = nums.Min();",
            """
using System;
using System.Linq;
class Program
{
    static void Main()
    {
        int[] nums = { 42, 7, 89, 15 };
        Console.WriteLine($"Min={nums.Min()}, Max={nums.Max()}");
    }
}
""", "Min=7, Max=89",
            """
using System;
class Program
{
    static void Main() => Console.WriteLine($"Max={Math.Max(14, 29)}, Min={Math.Min(14, 29)}");
}
""", "Max=29, Min=14",
            """
using System;
class Program
{
    static void Main()
    {
        int[] nums = { 10, 50, 25 };
        int min = nums[0], max = nums[0];
        foreach (int n in nums) { if (n < min) min = n; if (n > max) max = n; }
        Console.WriteLine($"{min}..{max}");
    }
}
""", "10..50",
            "Find Min and Max", "`int[] nums = { 9, 3, 12, 6 };` ke liye `Min=3, Max=12` print karein.",
            "using System;\nusing System.Linq;\nclass Program { static void Main() { int[] nums = { 9, 3, 12, 6 }; /* print Min/Max */ } }",
            "using System;\nusing System.Linq;\nclass Program { static void Main() { int[] nums = { 9, 3, 12, 6 }; Console.WriteLine($\"Min={nums.Min()}, Max={nums.Max()}\"); } }",
            "Min=3, Max=12", "Manual loop mein `min` kis value se start karein?", "`nums[0]`", "Do numbers ka bada value helper?", "`Math.Max(a, b)`", "Empty array par `.Min()` kya karta hai?", "`InvalidOperationException` throw karta hai"),

        BuildHowTo(moduleId, 4, "Check Palindrome", "csharp-howto-check-palindrome",
            "Case-insensitive palindrome check (`\"Madam\"` → forward == reverse!).",
            "bool isPalindrome = s.Equals(reversed, StringComparison.OrdinalIgnoreCase);",
            """
using System;
class Program
{
    static void Main()
    {
        string word = "Madam";
        char[] c = word.ToCharArray();
        Array.Reverse(c);
        bool isPal = word.Equals(new string(c), StringComparison.OrdinalIgnoreCase);
        Console.WriteLine($"{word}: {isPal}");
    }
}
""", "Madam: True",
            """
using System;
class Program
{
    static void Main()
    {
        string w = "Code";
        char[] c = w.ToCharArray();
        Array.Reverse(c);
        Console.WriteLine(w.Equals(new string(c), StringComparison.OrdinalIgnoreCase));
    }
}
""", "False",
            """
using System;
class Program
{
    static void Main()
    {
        string s = "1221";
        char[] c = s.ToCharArray();
        Array.Reverse(c);
        Console.WriteLine(s == new string(c));
    }
}
""", "True",
            "Check \"Level\" Palindrome", "`\"Level\"` case-insensitive palindrome check print karein (`True`).",
            "using System;\nclass Program { static void Main() { string w = \"Level\"; /* check */ } }",
            "using System;\nclass Program { static void Main() { string w = \"Level\"; char[] c = w.ToCharArray(); Array.Reverse(c); Console.WriteLine(w.Equals(new string(c), StringComparison.OrdinalIgnoreCase)); } }",
            "True", "Case-insensitive compare ke liye best option?", "`StringComparison.OrdinalIgnoreCase`", "`\"Radar\"` palindrome hai?", "Haan (`True`)", "`\"Hello\"` palindrome hai?", "Nahi (`False`)"),

        BuildHowTo(moduleId, 5, "Count Words in String", "csharp-howto-count-words",
            "`Split` with `StringSplitOptions.RemoveEmptyEntries` se extra spaces safely ignore karke word count.",
            "int words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;",
            """
using System;
class Program
{
    static void Main()
    {
        string sentence = "  Learn   C#   in Hinglish  ";
        string[] parts = sentence.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Console.WriteLine($"Words: {parts.Length}");
    }
}
""", "Words: 4",
            """
using System;
class Program
{
    static void Main()
    {
        string empty = "   ";
        Console.WriteLine(empty.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length);
    }
}
""", "0",
            """
using System;
class Program
{
    static void Main()
    {
        string t = "ASP.NET Core Web API";
        Console.WriteLine(t.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length);
    }
}
""", "4",
            "Count Words Ignoring Extra Spaces", "`\"  C#  is  awesome  \"` ka word count print karein (`3`).",
            "using System;\nclass Program { static void Main() { string s = \"  C#  is  awesome  \"; /* print count */ } }",
            "using System;\nclass Program { static void Main() { string s = \"  C#  is  awesome  \"; Console.WriteLine(s.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length); } }",
            "3", "Extra spaces ignore karne ka enum flag?", "`StringSplitOptions.RemoveEmptyEntries`", "Only-spaces string ka word count?", "`0`", "`\"One Two\"` ka word count?", "`2`"),

        BuildHowTo(moduleId, 6, "Format Currency", "csharp-howto-format-currency",
            "Culture-aware INR/USD formatting (`CultureInfo`) aur safe `F2`/`N2` decimal output.",
            "amount.ToString(\"C2\", new CultureInfo(\"en-US\"))",
            """
using System;
using System.Globalization;
class Program
{
    static void Main()
    {
        decimal price = 1499.5m;
        Console.WriteLine($"USD: {price.ToString("C2", CultureInfo.GetCultureInfo("en-US"))}");
        Console.WriteLine($"Fixed: {price.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""", "USD: $1,499.50\nFixed: 1499.50",
            """
using System;
using System.Globalization;
class Program
{
    static void Main()
    {
        decimal n = 12345.678m;
        Console.WriteLine(n.ToString("N2", CultureInfo.InvariantCulture));
    }
}
""", "12,345.68",
            """
using System;
using System.Globalization;
class Program
{
    static void Main() => Console.WriteLine((99.9m).ToString("F2", CultureInfo.InvariantCulture));
}
""", "99.90",
            "Format 2500.5 With N2", "`2500.5m` ko `InvariantCulture` + `N2` format mein print karein (`2,500.50`).",
            "using System;\nusing System.Globalization;\nclass Program { static void Main() { decimal amt = 2500.5m; /* format N2 */ } }",
            "using System;\nusing System.Globalization;\nclass Program { static void Main() { decimal amt = 2500.5m; Console.WriteLine(amt.ToString(\"N2\", CultureInfo.InvariantCulture)); } }",
            "2,500.50", "Currency values store karne ka best C# data type?", "`decimal`", "Machine-independent decimal formatting ke liye?", "`CultureInfo.InvariantCulture`", "`N2` aur `F2` mein main difference?", "`N2` thousands comma separator add karta hai")
    };

    private static Lesson BuildHowTo(
        int moduleId, int order, string title, string slug, string summary, string syntax,
        string basicCode, string basicOut, string ex2Code, string ex2Out, string ex3Code, string ex3Out,
        string taskTitle, string taskDesc, string starter, string solution, string taskOut,
        string q1, string a1, string q2, string a2, string q3, string a3) => new()
    {
        ModuleId = moduleId, OrderIndex = order, Title = title, Slug = slug,
        DifficultyLevel = DifficultyLevel.Beginner, EstimatedMinutes = 10,
        ShortSummary = summary,
        LearningObjectivesJson = Json(new[] { $"{title} ko step-by-step C# mein likhna.", "Edge cases handle karna.", "Runner par live verify karna." }),
        WhatIsConcept = $"Practical C# recipe: **{title}** — {summary}",
        WhyWeNeedIt = "Interview questions aur real-world utilities mein yeh snippet baar-baar kaam aata hai.",
        HinglishExplanation = $"{title} ko bilkul clean, concise aur edge-case-safe tareeqe se likhne ki quick recipe!",
        EnglishTechnicalDefinition = $"A concise, production-safe C# How-To recipe demonstrating {title}.",
        SyntaxCode = syntax,
        BasicExampleCode = basicCode,
        LineByLineExplanationJson = Json(new[] { Line(title, "Minimal complete runnable C# solution.") }),
        ExpectedOutput = basicOut,
        HowItWorksInternally = "Uses built-in .NET 8 standard library APIs for reliability and clarity.",
        AspNetCoreUsage = $"{title} helper utility ke roop mein APIs/services mein directly reuse hota hai.",
        AspNetCoreCodeExample = syntax,
        CommonMistakesJson = Json(new[] { Mistake("Edge cases ignore karna (empty/null/culture)", "// assume happy path", "// validate input & specify culture", "Always handle blank input and use explicit CultureInfo.") }),
        BestPracticesJson = Json(new[] { "Reusable pure helper methods banayein." }),
        QuickNotesJson = Json(new[] { $"Quick recipe: {title}." }),
        Summary = $"Aapne {title} ko cleanly implement karna seekh liya!",
        StarterPlaygroundCode = basicCode,
        IsPublished = true,
        Examples = new List<LessonExample>
        {
            Example($"{title} — Standard", "How To", "Primary solution.", basicCode, basicOut, 1, true),
            Example($"{title} — Alternative / Edge Case", "Edge Case", "Alternate approach or edge case.", ex2Code, ex2Out, 2),
            Example($"{title} — Quick Snippet", "Snippet", "Short practical variation.", ex3Code, ex3Out, 3)
        },
        Exercises = new List<PracticeExercise>
        {
            Exercise(taskTitle, taskDesc, starter, solution, taskOut, "Exact expected output print karein.", 1, 10, DifficultyLevel.Beginner)
        },
        QuizQuestions = new List<QuizQuestion>
        {
            Question(q1, $"{a1} sahi hai.", 1, (a1, true), ("None", false), ("Never", false), ("Skip", false)),
            Question(q2, $"{a2} sahi hai.", 2, ("Wrong", false), (a2, true), ("Ignored", false), ("Null", false)),
            Question(q3, $"{a3} sahi hai.", 3, ("Error", false), ("Zero", false), (a3, true), ("Unknown", false))
        }
    };
}
