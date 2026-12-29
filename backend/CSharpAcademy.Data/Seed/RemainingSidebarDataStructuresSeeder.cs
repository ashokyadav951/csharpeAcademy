using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

/// <summary>
/// Seeds the 5 C# Data Structures sidebar topics: List&lt;T&gt;, Dictionary&lt;K, V&gt;, HashSet&lt;T&gt;, Queue&lt;T&gt;, Stack&lt;T&gt;.
/// </summary>
public static class RemainingSidebarDataStructuresSeeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        BuildDs(moduleId, 1, "C# List<T>", "csharp-list-t",
            "Dynamic resizable array — `Add`, `Remove`, `Contains`, `Count`, aur indexing.",
            "`List<T>` ek dynamic collection hai jo Zaroorat ke hisaab se automatically grow aur shrink hoti hai!",
            "Fixed array (`int[5]`) jab kam pad jaaye to `List<int>` use karo — `.Add()` karte raho bina size soche!",
            "var items = new List<string> { \"A\", \"B\" };\nitems.Add(\"C\");",
            """
using System;
using System.Collections.Generic;
class Program
{
    static void Main()
    {
        var names = new List<string> { "Aarav", "Diya" };
        names.Add("Kabir");
        names.Remove("Diya");
        Console.WriteLine($"{string.Join(", ", names)} (Count={names.Count})");
    }
}
""", "Aarav, Kabir (Count=2)",
            """
using System;
using System.Collections.Generic;
class Program { static void Main() { var n = new List<int> { 10, 20 }; Console.WriteLine(n.Contains(20)); } }
""", "True",
            """
using System;
using System.Collections.Generic;
class Program { static void Main() { var n = new List<int> { 3, 1, 2 }; n.Sort(); Console.WriteLine(string.Join(",", n)); } }
""", "1,2,3",
            "Add and Count List Items", "`List<int>` mein `5, 10, 15` add karke `Count=3` print karein.",
            "using System;\nusing System.Collections.Generic;\nclass Program { static void Main() { var list = new List<int>(); /* Add 3 items */ Console.WriteLine($\"Count={list.Count}\"); } }",
            "using System;\nusing System.Collections.Generic;\nclass Program { static void Main() { var list = new List<int> { 5, 10, 15 }; Console.WriteLine($\"Count={list.Count}\"); } }",
            "Count=3", "List<T> mein element count property?", "`Count`", "End mein item add karne ka method?", "`Add`", "List fixed size hoti hai?", "Nahi, dynamic resize hoti hai"),

        BuildDs(moduleId, 2, "C# Dictionary<K, V>", "csharp-dictionary-kv",
            "Fast `O(1)` key-value lookups aur safe `TryGetValue` access.",
            "`Dictionary<TKey, TValue>` unique keys ke saath values map karta hai — instant lookup!",
            "Student roll no se name, ya product code se price — `Dictionary` `O(1)` mein dhoondh leta hai!",
            "var map = new Dictionary<string, int> { [\"IN\"] = 91 };",
            """
using System;
using System.Collections.Generic;
class Program
{
    static void Main()
    {
        var prices = new Dictionary<string, int> { ["Pen"] = 20, ["Book"] = 120 };
        if (prices.TryGetValue("Book", out int p))
            Console.WriteLine($"Book={p}");
    }
}
""", "Book=120",
            """
using System;
using System.Collections.Generic;
class Program { static void Main() { var d = new Dictionary<int, string> { [1] = "One" }; Console.WriteLine(d.ContainsKey(2)); } }
""", "False",
            """
using System;
using System.Collections.Generic;
class Program { static void Main() { var d = new Dictionary<string, int> { ["A"] = 1 }; d["A"] = 5; Console.WriteLine(d["A"]); } }
""", "5",
            "Safe Lookup With TryGetValue", "Dictionary `{ [\"A\"] = 10 }` se `\"A\"` read karke `10` print karein.",
            "using System;\nusing System.Collections.Generic;\nclass Program { static void Main() { var d = new Dictionary<string, int> { [\"A\"] = 10 }; /* TryGetValue */ } }",
            "using System;\nusing System.Collections.Generic;\nclass Program { static void Main() { var d = new Dictionary<string, int> { [\"A\"] = 10 }; if (d.TryGetValue(\"A\", out int v)) Console.WriteLine(v); } }",
            "10", "Missing key par exception avoid karne ka method?", "`TryGetValue`", "Duplicate keys allowed hain?", "Nahi, keys unique honi chahiye", "Average lookup complexity?", "`O(1)`"),

        BuildDs(moduleId, 3, "C# HashSet<T>", "csharp-hashset-t",
            "Unique items only — auto deduplication aur ultra-fast `O(1)` `Contains()`.",
            "`HashSet<T>` duplicate values ko silently ignore karta hai aur fast membership check deta hai.",
            "Unique tags, unique emails ya visited URLs track karne ke liye `HashSet<T>` gold standard hai!",
            "var tags = new HashSet<string> { \"csharp\", \"csharp\", \"dotnet\" };",
            """
using System;
using System.Collections.Generic;
class Program
{
    static void Main()
    {
        var tags = new HashSet<string> { "api", "sql", "api" };
        Console.WriteLine($"Unique Count={tags.Count}");
    }
}
""", "Unique Count=2",
            """
using System;
using System.Collections.Generic;
class Program { static void Main() { var s = new HashSet<int> { 1, 2 }; Console.WriteLine(s.Add(2)); } }
""", "False",
            """
using System;
using System.Collections.Generic;
class Program { static void Main() { var s = new HashSet<string> { "A", "B" }; Console.WriteLine(s.Contains("B")); } }
""", "True",
            "Deduplicate Array With HashSet", "`new HashSet<int>(new[] { 1, 2, 2, 3, 3 })` ka `Count` print karein (`3`).",
            "using System;\nusing System.Collections.Generic;\nclass Program { static void Main() { int[] arr = { 1, 2, 2, 3, 3 }; /* HashSet count */ } }",
            "using System;\nusing System.Collections.Generic;\nclass Program { static void Main() { int[] arr = { 1, 2, 2, 3, 3 }; Console.WriteLine(new HashSet<int>(arr).Count); } }",
            "3", "Duplicate item `Add` karne par `HashSet.Add` kya return karta hai?", "`false`", "HashSet ka primary use?", "Unique items + fast lookup", "`Contains` average complexity?", "`O(1)`"),

        BuildDs(moduleId, 4, "C# Queue<T>", "csharp-queue-t",
            "FIFO (First-In, First-Out) — `Enqueue`, `Dequeue`, `Peek`.",
            "`Queue<T>` line/queue jaisa kaam karta hai: jo pehle aaya, woh pehle serve hoga!",
            "Print jobs, ticket counters aur background message queues FIFO `Queue<T>` use karte hain.",
            "var q = new Queue<string>();\nq.Enqueue(\"Job1\");\nvar next = q.Dequeue();",
            """
using System;
using System.Collections.Generic;
class Program
{
    static void Main()
    {
        var q = new Queue<string>();
        q.Enqueue("First");
        q.Enqueue("Second");
        Console.WriteLine($"Peek={q.Peek()}, Dequeue={q.Dequeue()}, Left={q.Count}");
    }
}
""", "Peek=First, Dequeue=First, Left=1",
            """
using System;
using System.Collections.Generic;
class Program { static void Main() { var q = new Queue<int>(); Console.WriteLine(q.TryDequeue(out _)); } }
""", "False",
            """
using System;
using System.Collections.Generic;
class Program { static void Main() { var q = new Queue<int>(); q.Enqueue(10); q.Enqueue(20); Console.WriteLine(q.Dequeue()); } }
""", "10",
            "Dequeue First Ticket", "Queue mein `\"T1\"` aur `\"T2\"` enqueue karke pehla item dequeue karke print karein (`T1`).",
            "using System;\nusing System.Collections.Generic;\nclass Program { static void Main() { var q = new Queue<string>(); q.Enqueue(\"T1\"); q.Enqueue(\"T2\"); /* print first */ } }",
            "using System;\nusing System.Collections.Generic;\nclass Program { static void Main() { var q = new Queue<string>(); q.Enqueue(\"T1\"); q.Enqueue(\"T2\"); Console.WriteLine(q.Dequeue()); } }",
            "T1", "Queue kis order ko follow karta hai?", "FIFO (First-In, First-Out)", "Item add karne ka method?", "`Enqueue`", "Bina remove kiye front item dekhna?", "`Peek`"),

        BuildDs(moduleId, 5, "C# Stack<T>", "csharp-stack-t",
            "LIFO (Last-In, First-Out) — `Push`, `Pop`, `Peek`.",
            "`Stack<T>` plate pile jaisa kaam karta hai: jo last mein rakha, woh sabse pehle niklega!",
            "Browser Back button, Undo (Ctrl+Z) aur call stack sab LIFO `Stack<T>` hain!",
            "var st = new Stack<string>();\nst.Push(\"Page1\");\nvar back = st.Pop();",
            """
using System;
using System.Collections.Generic;
class Program
{
    static void Main()
    {
        var st = new Stack<string>();
        st.Push("Home");
        st.Push("Docs");
        Console.WriteLine($"Pop={st.Pop()}, Top={st.Peek()}");
    }
}
""", "Pop=Docs, Top=Home",
            """
using System;
using System.Collections.Generic;
class Program { static void Main() { var st = new Stack<int>(); Console.WriteLine(st.TryPop(out _)); } }
""", "False",
            """
using System;
using System.Collections.Generic;
class Program { static void Main() { var st = new Stack<int>(); st.Push(1); st.Push(2); Console.WriteLine(st.Pop()); } }
""", "2",
            "Pop Last Undo Action", "Stack mein `\"Edit\"` aur `\"Delete\"` push karke `Pop()` print karein (`Delete`).",
            "using System;\nusing System.Collections.Generic;\nclass Program { static void Main() { var st = new Stack<string>(); st.Push(\"Edit\"); st.Push(\"Delete\"); /* pop & print */ } }",
            "using System;\nusing System.Collections.Generic;\nclass Program { static void Main() { var st = new Stack<string>(); st.Push(\"Edit\"); st.Push(\"Delete\"); Console.WriteLine(st.Pop()); } }",
            "Delete", "Stack kis order ko follow karta hai?", "LIFO (Last-In, First-Out)", "Top par item rakhne ka method?", "`Push`", "Undo feature kis structure ka classic example hai?", "`Stack<T>`")
    };

    private static Lesson BuildDs(
        int moduleId, int order, string title, string slug, string summary, string what, string hinglish, string syntax,
        string basicCode, string basicOut, string ex2Code, string ex2Out, string ex3Code, string ex3Out,
        string taskTitle, string taskDesc, string starter, string solution, string taskOut,
        string q1, string a1, string q2, string a2, string q3, string a3) => new()
    {
        ModuleId = moduleId, OrderIndex = order, Title = title, Slug = slug,
        DifficultyLevel = DifficultyLevel.Intermediate, EstimatedMinutes = 15,
        ShortSummary = summary,
        LearningObjectivesJson = Json(new[] { $"{title} operations samajhna.", "Right data structure choose karna.", "Practical example aur exercise complete karna." }),
        WhatIsConcept = what,
        WhyWeNeedIt = $"{title} real-world collections ko fast, clean aur type-safe banata hai.",
        HinglishExplanation = hinglish,
        EnglishTechnicalDefinition = $"{title} is a generic collection in System.Collections.Generic.",
        SyntaxCode = syntax,
        BasicExampleCode = basicCode,
        LineByLineExplanationJson = Json(new[] { Line(title, "Core methods demonstrated with real console output.") }),
        ExpectedOutput = basicOut,
        HowItWorksInternally = "Generic collections in System.Collections.Generic avoid boxing and provide type safety.",
        AspNetCoreUsage = $"{title} caches, request processing, DTO lists aur deduplication mein daily use hota hai.",
        AspNetCoreCodeExample = syntax,
        CommonMistakesJson = Json(new[] { Mistake("Empty collection se unsafe read karna", "// throws InvalidOperationException", "// use TryGetValue / TryDequeue / TryPop", "Always guard missing keys or empty stacks/queues.") }),
        BestPracticesJson = Json(new[] { "Always use generic collections from `System.Collections.Generic`." }),
        QuickNotesJson = Json(new[] { $"{title} lives in `System.Collections.Generic`." }),
        Summary = $"{title} aapko efficient aur expressive C# data handling deta hai.",
        StarterPlaygroundCode = basicCode,
        IsPublished = true,
        Examples = new List<LessonExample>
        {
            Example($"{title} — Core Demo", "Data Structures", "Main runnable example.", basicCode, basicOut, 1, true),
            Example($"{title} — Safety Check", "Safety", "Safe lookup/empty check.", ex2Code, ex2Out, 2),
            Example($"{title} — Common Operation", "Operations", "Everyday usage pattern.", ex3Code, ex3Out, 3)
        },
        Exercises = new List<PracticeExercise>
        {
            Exercise(taskTitle, taskDesc, starter, solution, taskOut, "Exact expected output match karein.", 1, 15, DifficultyLevel.Intermediate)
        },
        QuizQuestions = new List<QuizQuestion>
        {
            Question(q1, $"{a1} sahi hai.", 1, (a1, true), ("None", false), ("Wrong", false), ("Deprecated", false)),
            Question(q2, $"{a2} sahi hai.", 2, ("Skip", false), (a2, true), ("Random", false), ("Null", false)),
            Question(q3, $"{a3} sahi hai.", 3, ("Never", false), ("Always crash", false), (a3, true), ("Unknown", false))
        }
    };
}
