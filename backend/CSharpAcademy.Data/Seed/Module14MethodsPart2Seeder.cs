using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

/// <summary>
/// Module 14: C# Methods — Part 2 (Lessons 6–10).
/// Part 2 answer distribution: Pos1=4, Pos2=4, Pos3=3, Pos4=4 (total 15).
/// Combined M14 distribution: Pos1=8, Pos2=8, Pos3=7, Pos4=7 (total 30).
/// </summary>
public static class Module14MethodsPart2Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // 6. Optional and Named Parameters
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 6,
            Title = "Optional and Named Parameters",
            Slug = "csharp-optional-named-parameters",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 15,
            ShortSummary = "Default parameter values aur `name: value` named arguments se readable, flexible calls.",
            LearningObjectivesJson = Json(new[]
            {
                "Compile-time constant default values ke saath optional parameters banana.",
                "Rule yaad rakhna: optional parameters hamesha required parameters ke BAAD aate hain.",
                "Named arguments se readability improve aur argument order flexible banana."
            }),
            WhatIsConcept = "**Optional parameters** signature mein default value rakhte hain (caller chahe to skip kare). **Named arguments** (`rate: 18m`) call site par parameter name explicitly likhne dete hain.",
            WhyWeNeedIt = "`CreateInvoice(1000, 18, 0, true, false)` dekh kar koi samajh nahi paata `true/false` kya hain! Named arguments self-documenting code banate hain.",
            HinglishExplanation = "**2 Rules:**\n1. Optional parameters hamesha **end mein** (required ke baad) likhe jaate hain.\n2. Named argument call: `Calculate(price: 500m, includeTax: true);` — koi bhi order allowed!",
            EnglishTechnicalDefinition = "Optional parameters specify compile-time constant defaults and must trail required parameters. Named arguments bind values by parameter identifier at the call site.",
            SyntaxCode = """
static void SendAlert(string msg, string level = "INFO", bool log = true)
{
    Console.WriteLine($"[{level}] {msg} (log={log})");
}
// Call: SendAlert("Disk full", log: false);
""",
            BasicExampleCode = """
using System;

class Program
{
    static void SendAlert(string message, string level = "INFO", bool urgent = false)
    {
        Console.WriteLine($"[{level}] {message} (Urgent={urgent})");
    }

    static void Main()
    {
        SendAlert("Server started");
        SendAlert("CPU high", urgent: true, level: "WARN");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("SendAlert(\"Server started\");", "Default `level = \"INFO\"` aur `urgent = false` apply hote hain."),
                Line("urgent: true, level: \"WARN\"", "Named arguments kisi bhi order mein readable call dete hain.")
            }),
            ExpectedOutput = "[INFO] Server started (Urgent=False)\n[WARN] CPU high (Urgent=True)",
            HowItWorksInternally = "Compiler missing optional arguments ko call site par hi default constant values se fill kar deta hai.",
            AspNetCoreUsage = "Service methods with `CancellationToken ct = default` optional parameter pattern ka classic example hain.",
            AspNetCoreCodeExample = """
public Task<List<LessonDto>> GetAllAsync(bool includeDrafts = false, CancellationToken ct = default)
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Optional parameter ko required se pehle rakhna", "static void Test(int x = 1, int y) { } // CS1737!", "static void Test(int y, int x = 1) { }", "Required parameters hamesha left mein aur optional right mein hone chahiye.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Multiple `bool` parameters pass karte waqt named arguments zaroor use karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Optional parameters must appear after all required parameters.",
                "Named arguments improve readability for boolean/numeric flags."
            }),
            Summary = "Optional defaults aur named arguments API calls ko kam overloads mein hi readable aur flexible banate hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Greet(string name, string prefix = "Hello") => Console.WriteLine($"{prefix}, {name}");
    static void Main() { Greet("Amit"); Greet(prefix: "Namaste", name: "Neha"); }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Shipping Fee With Optional Express", "E-commerce", "Standard default aur optional express charge.", """
using System;

class Program
{
    static int ShippingCost(int weightKg, bool express = false)
    {
        int baseFee = weightKg * 20;
        return express ? baseFee + 50 : baseFee;
    }

    static void Main()
    {
        Console.WriteLine($"Standard: {ShippingCost(2)}");
        Console.WriteLine($"Express: {ShippingCost(2, express: true)}");
    }
}
""", "Standard: 40\nExpress: 90", 1, true),
                Example("Named Order Flexibility", "Formatting", "Named args se beech wala optional skip karke last set karna.", """
using System;

class Program
{
    static void PrintTag(string name, string role = "User", bool active = true)
    {
        Console.WriteLine($"{name} | {role} | Active={active}");
    }

    static void Main()
    {
        PrintTag("Riya", active: false);
    }
}
""", "Riya | User | Active=False", 2),
                Example("Discount Default Percentage", "Finance", "Default 5% vs custom 15% discount.", """
using System;
using System.Globalization;

class Program
{
    static decimal ApplyDiscount(decimal price, decimal percent = 5m)
        => price - (price * percent / 100m);

    static void Main()
    {
        Console.WriteLine(ApplyDiscount(200m).ToString("F2", CultureInfo.InvariantCulture));
        Console.WriteLine(ApplyDiscount(200m, 15m).ToString("F2", CultureInfo.InvariantCulture));
    }
}
""", "190.00\n170.00", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Build FormatPrice Optional Method",
                    "`static string FormatPrice(decimal amount, string currency = \"INR\")` likhein jo `$\"{currency} {amount.ToString(\"F2\", CultureInfo.InvariantCulture)}\"` return kare. Default aur `currency: \"USD\"` dono calls print karein.",
                    """
using System;
using System.Globalization;

class Program
{
    // FormatPrice likhein

    static void Main()
    {
        Console.WriteLine(FormatPrice(100m));
        Console.WriteLine(FormatPrice(10m, currency: "USD"));
    }
}
""",
                    """
using System;
using System.Globalization;

class Program
{
    static string FormatPrice(decimal amount, string currency = "INR")
    {
        return $"{currency} {amount.ToString("F2", CultureInfo.InvariantCulture)}";
    }

    static void Main()
    {
        Console.WriteLine(FormatPrice(100m));
        Console.WriteLine(FormatPrice(10m, currency: "USD"));
    }
}
""",
                    "INR 100.00\nUSD 10.00",
                    "`currency = \"INR\"` second optional parameter rakhein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Method signature mein optional parameters kahan place karne hote hain?",
                    "Saare required parameters ke baad right side mein.",
                    4,
                    ("Bilkul start mein", false),
                    ("Kahi bhi chalega", false),
                    ("Sirf static class mein", false),
                    ("Saare required parameters ke baad", true)),
                Question("Beech wala optional parameter skip karke third parameter set karne ka sahi tareeqa kya hai?",
                    "Named argument (`third: value`) use karke skip kiya ja sakta hai.",
                    1,
                    ("Named argument use karein", true),
                    ("Double comma `,,` likhein", false),
                    ("Keyword `skip` likhein", false),
                    ("Possible nahi hai", false)),
                Question("Named arguments ka sabse practical benefit kya hai?",
                    "Boolean/numeric arguments ka meaning call site par instantly clear hota hai.",
                    2,
                    ("Runtime memory zero karta hai", false),
                    ("Call-site readability improve karta hai", true),
                    ("Garbage collector disable karta hai", false),
                    ("Exception ignore karta hai", false))
            }
        },

        // ============================================================
        // 7. ref and out Parameters
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 7,
            Title = "ref and out Parameters",
            Slug = "csharp-ref-out-parameters",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 20,
            ShortSummary = "Call-by-reference keywords `ref` aur `out` — `TryParse` pattern aur swap/multiple output values.",
            LearningObjectivesJson = Json(new[]
            {
                "`ref` aur `out` mein exact initialization difference explain karna.",
                "Real-world `TryParse` jaisa `bool TryDivide(..., out int result)` method banana.",
                "`ref` se two variables swap ya value update karna."
            }),
            WhatIsConcept = "Default C# value arguments copy hote hain. **`ref`** aur **`out`** method ko **caller ke original variable ko directly read/write** karne dete hain!",
            WhyWeNeedIt = "Kabhi method ko status (`bool`) ke saath ek extra computed value return karni hoti hai (jaise `int.TryParse(text, out int age)`). `out` aur `ref` yeh safely possible banate hain.",
            HinglishExplanation = "**`ref` vs `out` exact rule:**\n| Feature | `ref` | `out` |\n|---|---|---|\n| Caller initialize kare? | **YES (mandatory)** | No (can be uninitialized) |\n| Method assign kare? | Optional | **YES (mandatory before return)** |\n| Best use | Modify existing variable (`Swap`) | Return extra output (`TryParse`) |",
            EnglishTechnicalDefinition = "ref passes an initialized variable by reference for bidirectional updates, whereas out passes a variable by reference that the callee must assign before returning.",
            SyntaxCode = """
static void Swap(ref int a, ref int b) { (a, b) = (b, a); }
static bool TryDivide(int a, int b, out int result)
{
    if (b == 0) { result = 0; return false; }
    result = a / b;
    return true;
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void AddBonus(ref int salary, int bonus) => salary += bonus;

    static bool TryParsePositive(string text, out int value)
    {
        bool ok = int.TryParse(text, out value);
        return ok && value > 0;
    }

    static void Main()
    {
        int sal = 5000;
        AddBonus(ref sal, 500);
        Console.WriteLine($"Salary: {sal}");

        if (TryParsePositive("42", out int num))
            Console.WriteLine($"Parsed: {num}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("AddBonus(ref sal, 500);", "`sal` pehle initialized (`5000`) tha; method ke baad `5500` ho gaya."),
                Line("out int num", "Inline `out` declaration (C# 7+) clean aur concise hai.")
            }),
            ExpectedOutput = "Salary: 5500\nParsed: 42",
            HowItWorksInternally = "Instead of copying the value, CLR passes the managed pointer address of the caller's variable.",
            AspNetCoreUsage = "`int.TryParse`, `Dictionary.TryGetValue(key, out var val)` aur parsers `out` pattern constantly use karte hain.",
            AspNetCoreCodeExample = """
if (cache.TryGetValue(key, out var item)) return item;
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Call site par `ref`/`out` keyword bhoolna", "AddBonus(sal, 500); // CS1620!", "AddBonus(ref sal, 500);", "Declaration aur call site DONO par `ref`/`out` likhna mandatory hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Multiple values return karne ke liye modern C# tuples `(int Min, int Max)` bhi consider karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`ref`: caller must initialize BEFORE calling.",
                "`out`: method must assign BEFORE returning."
            }),
            Summary = "`ref` existing variable ko modify karne ke liye aur `out` extra result (`Try*` pattern) return karne ke liye ideal hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void DoubleIt(ref int n) => n *= 2;
    static void Main() { int x = 7; DoubleIt(ref x); Console.WriteLine(x); }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Swap Two Numbers With ref", "Classic", "Temporary variable se original caller vars swap karna.", """
using System;

class Program
{
    static void Swap(ref int a, ref int b)
    {
        int temp = a;
        a = b;
        b = temp;
    }

    static void Main()
    {
        int x = 10, y = 20;
        Swap(ref x, ref y);
        Console.WriteLine($"x={x}, y={y}");
    }
}
""", "x=20, y=10", 1, true),
                Example("Safe TryDivide With out", "Validation", "Zero divisor par `false` return karke crash bachana.", """
using System;

class Program
{
    static bool TryDivide(int a, int b, out int quotient)
    {
        if (b == 0) { quotient = 0; return false; }
        quotient = a / b;
        return true;
    }

    static void Main()
    {
        Console.WriteLine(TryDivide(20, 4, out int q) ? $"Q={q}" : "Invalid");
        Console.WriteLine(TryDivide(20, 0, out _) ? "OK" : "Cannot divide by zero");
    }
}
""", "Q=5\nCannot divide by zero", 2),
                Example("Multiple Outputs via out", "Aggregation", "Ek hi call se min aur max dono return karna.", """
using System;

class Program
{
    static void GetMinMax(int a, int b, out int min, out int max)
    {
        min = a < b ? a : b;
        max = a > b ? a : b;
    }

    static void Main()
    {
        GetMinMax(15, 7, out int lo, out int hi);
        Console.WriteLine($"Min={lo}, Max={hi}");
    }
}
""", "Min=7, Max=15", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Implement IncrementByRef",
                    "`static void Triple(ref int value)` likhein jo variable ko 3× kare. `int n = 4;` pass karke `12` print karein.",
                    """
using System;

class Program
{
    // Triple method likhein

    static void Main()
    {
        int n = 4;
        // Triple call karein
        Console.WriteLine(n);
    }
}
""",
                    """
using System;

class Program
{
    static void Triple(ref int value)
    {
        value *= 3;
    }

    static void Main()
    {
        int n = 4;
        Triple(ref n);
        Console.WriteLine(n);
    }
}
""",
                    "12",
                    "Call site par bhi `ref n` likhna na bhulein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`out` parameter ko method ke andar return se pehle kya karna mandatory hai?",
                    "Callee method ko har exit path se pehle `out` parameter assign karna zaroori hai.",
                    3,
                    ("Sirf read karna", false),
                    ("Null set karna", false),
                    ("Value assign karna", true),
                    ("Kuch zaroori nahi", false)),
                Question("`ref` parameter call karne se pehle caller side par kya rule hai?",
                    "`ref` variable call se pehle initialized hona mandatory hai.",
                    4,
                    ("Uninitialized hona chahiye", false),
                    ("Constant hona chahiye", false),
                    ("Static hona chahiye", false),
                    ("Initialized hona mandatory hai", true)),
                Question("`Dictionary.TryGetValue(key, out var val)` kis keyword pattern ka example hai?",
                    "`Try*` methods success bool return karte hain aur result `out` parameter mein dete hain.",
                    1,
                    ("`out` parameter pattern", true),
                    ("`params` pattern", false),
                    ("Overloading only", false),
                    ("Constructor chaining", false))
            }
        },

        // ============================================================
        // 8. Value and Reference Type Parameters
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 8,
            Title = "Value and Reference Type Parameters",
            Slug = "csharp-value-reference-parameters",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 15,
            ShortSummary = "By-default value copy (`int`) vs reference copy (`int[]`), aur `string` immutability surprise!",
            LearningObjectivesJson = Json(new[]
            {
                "Samajhna ki value type copy karne se original variable kyun nahi badalta.",
                "Samajhna ki array/object parameter ke elements mutate karne se caller ka data kyun badalta hai.",
                "Explain karna ki `string` reference type hokar bhi caller mein kyun change nahi hota."
            }),
            WhatIsConcept = "C# mein arguments default **by value** pass hote hain: value type (`int`) ki **value copy** hoti hai, aur reference type (`int[]`) ke **reference ki copy** hoti hai (dono same object ko point karte hain!).",
            WhyWeNeedIt = "Unexpected side-effects debugging mein ghante bachaata hai jab aapko pata ho ki kaunsa method call caller ka data mutate kar sakta hai aur kaunsa nahi.",
            HinglishExplanation = "**3 Quick Tests:**\n1. `int x = 5;` pass karo → method mein `x = 99;` → bahar **`5`** hi rahega!\n2. `int[] a = { 1 };` pass karo → method mein `a[0] = 99;` → bahar **`99`** ban jaayega!\n3. `string s = \"Hi\";` pass karo → method mein `s = \"Bye\";` → bahar **`\"Hi\"`** hi rahega (immutable + reference reassigned locally)!",
            EnglishTechnicalDefinition = "By default, C# passes both value and reference arguments by value: mutating a copied value type leaves the caller unchanged, while mutating members of a copied object reference affects the shared instance.",
            SyntaxCode = """
static void ChangeInt(int x) => x = 99;       // caller unchanged
static void ChangeArr(int[] a) => a[0] = 99;  // caller sees 99!
""",
            BasicExampleCode = """
using System;

class Program
{
    static void ModifyNumber(int n) => n = 99;
    static void ModifyArray(int[] arr) => arr[0] = 99;

    static void Main()
    {
        int num = 5;
        int[] nums = { 5 };
        ModifyNumber(num);
        ModifyArray(nums);
        Console.WriteLine($"num={num}, nums[0]={nums[0]}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("ModifyNumber(num);", "Copy modify hui — original `num` `5` hi raha."),
                Line("ModifyArray(nums);", "Same array reference mutate hua — `nums[0]` `99` ban gaya!")
            }),
            ExpectedOutput = "num=5, nums[0]=99",
            HowItWorksInternally = "Value copy duplicates stack data; reference copy duplicates the pointer value pointing to the same managed heap instance.",
            AspNetCoreUsage = "Service methods should avoid silently mutating caller DTOs/lists unless explicitly documented.",
            AspNetCoreCodeExample = """
var copy = input.ToArray(); // defensive copy before mutating
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Method ke andar `arr = new int[] { 99 }` se caller array replace karne ki umeed", "static void Reset(int[] a) { a = new int[] { 0 }; }", "static void Reset(int[] a) { a[0] = 0; } // or use ref", "Reference parameter reassign karne se sirf local copy badalti hai jab tak `ref` na ho.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Unexpected mutation avoid karne ke liye defensive copy (`Array.Copy`) ya read-only views use karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Mutating an array's element affects the caller's array.",
                "`string` is immutable, so reassigning it inside a method never changes the caller."
            }),
            Summary = "Value vs reference parameter semantics samajhne se silent state-mutation bugs vanish ho jaate hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Change(string s) => s = "New";
    static void Main() { string x = "Old"; Change(x); Console.WriteLine(x); }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("String Remains Unchanged", "Immutability", "String reassign se caller variable nahi badalta.", """
using System;

class Program
{
    static void Rename(string title) => title = "Updated";

    static void Main()
    {
        string doc = "Original";
        Rename(doc);
        Console.WriteLine(doc);
    }
}
""", "Original", 1, true),
                Example("Array Reassign Without ref", "Pointer Copy", "Local `arr = new ...` caller ka reference nahi badalta.", """
using System;

class Program
{
    static void Replace(int[] arr) => arr = new int[] { 100 };

    static void Main()
    {
        int[] data = { 1 };
        Replace(data);
        Console.WriteLine(data[0]);
    }
}
""", "1", 2),
                Example("Defensive Copy Before Edit", "Safety", "Original array protect karne ke liye copy mutate karna.", """
using System;

class Program
{
    static int[] AddTen(int[] source)
    {
        int[] copy = new int[source.Length];
        Array.Copy(source, copy, source.Length);
        copy[0] += 10;
        return copy;
    }

    static void Main()
    {
        int[] orig = { 5 };
        int[] mod = AddTen(orig);
        Console.WriteLine($"orig={orig[0]}, mod={mod[0]}");
    }
}
""", "orig=5, mod=15", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Predict and Verify Array Mutation",
                    "`static void SetFirst(int[] a)` banayein jo `a[0] = 50;` set kare. `int[] nums = { 1, 2 };` pass karke `nums[0]` print karein (`50`).",
                    """
using System;

class Program
{
    // SetFirst likhein

    static void Main()
    {
        int[] nums = { 1, 2 };
        // call SetFirst(nums)
        Console.WriteLine(nums[0]);
    }
}
""",
                    """
using System;

class Program
{
    static void SetFirst(int[] a)
    {
        a[0] = 50;
    }

    static void Main()
    {
        int[] nums = { 1, 2 };
        SetFirst(nums);
        Console.WriteLine(nums[0]);
    }
}
""",
                    "50",
                    "`a[0] = 50;` caller ke array ko update kar dega.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`int x = 5;` ko `void Change(int n) { n = 99; }` mein pass karne ke baad `x` kya hoga?",
                    "`int` value type hai — copy change hui, original `5` safe raha.",
                    2,
                    ("99", false),
                    ("5", true),
                    ("0", false),
                    ("Error", false)),
                Question("`int[] a = { 5 };` ko `void Change(int[] arr) { arr[0] = 99; }` mein pass karne ke baad `a[0]` kya hoga?",
                    "Dono references same heap array ko point karte hain — `a[0]` `99` ho jaata hai!",
                    3,
                    ("5", false),
                    ("0", false),
                    ("99", true),
                    ("null", false)),
                Question("`string` parameter reassign karne par caller ka string kyun nahi badalta?",
                    "`string` immutable hota hai aur local reference copy reassign hoti hai.",
                    4,
                    ("String value type hai", false),
                    ("Compiler optimize karke delete kar deta hai", false),
                    ("Sirf arrays badalte hain", false),
                    ("`string` immutable hai aur local reference copy badalti hai", true))
            }
        },

        // ============================================================
        // 9. Static and Instance Methods
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 9,
            Title = "Static and Instance Methods",
            Slug = "csharp-static-instance-methods",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 15,
            ShortSummary = "Class-level `static` helpers vs object-level instance methods (`new MyClass().Method()`).",
            LearningObjectivesJson = Json(new[]
            {
                "`static` aur instance methods ko call syntax se pehchaanna.",
                "Samajhna ki stateless utility methods `static` kyun hoti hain.",
                "Object state use karne wale methods instance methods kyun banate hain."
            }),
            WhatIsConcept = "**`static` method** class ke naam se directly call hoti hai (`Math.Sqrt(16)`). **Instance method** object ke through call hoti hai (`account.Deposit(500)`), kyunki woh us object ka data use karti hai.",
            WhyWeNeedIt = "Pure helper logic ke liye object banana wasteful hai (`static`), jabki alag-alag users/accounts ke state ke saath kaam karne ke liye instance methods zaroori hain.",
            HinglishExplanation = "**Easy Rule:**\n- Does it need object data (`this.Balance`, `this.Name`)? → **Instance method** (`var acc = new Account(); acc.Show();`).\n- Only depends on parameters? → **`static` method** (`MathHelper.Double(5)`).",
            EnglishTechnicalDefinition = "Static methods belong to the type itself and cannot access instance state directly, whereas instance methods operate on a specific object created with new.",
            SyntaxCode = """
class Greeter
{
    public static void StaticHi() => Console.WriteLine("Static Hi");
    public void InstanceHi() => Console.WriteLine("Instance Hi");
}
// Greeter.StaticHi();
// new Greeter().InstanceHi();
""",
            BasicExampleCode = """
using System;

class Counter
{
    public int Value;
    public void Increment() => Value++;
    public static string Info() => "Counter helper v1";
}

class Program
{
    static void Main()
    {
        Console.WriteLine(Counter.Info());
        Counter c = new Counter();
        c.Increment();
        c.Increment();
        Console.WriteLine($"Value: {c.Value}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("Counter.Info()", "Static method bina object banaye class name se call hua."),
                Line("Counter c = new Counter(); c.Increment();", "Instance method object `c` ke `Value` state ko modify karta hai.")
            }),
            ExpectedOutput = "Counter helper v1\nValue: 2",
            HowItWorksInternally = "Instance methods implicitly receive a hidden `this` reference pointing to the target object; static methods do not.",
            AspNetCoreUsage = "Extension/utility helpers `static` hote hain, jabki DI services (`IOrderService`) instance methods expose karti hain.",
            AspNetCoreCodeExample = """
public static decimal RoundMoney(decimal v) => Math.Round(v, 2);
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Static method se instance method bina object call karna", "public static void Main() { InstanceHi(); } // CS0120!", "new Greeter().InstanceHi();", "Instance members ke liye object instance banana mandatory hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Stateless pure helpers `static` rakhein; stateful behavior instance methods mein rakhein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Static = called on ClassName; Instance = called on object variable.",
                "Instance methods receive `this`; static methods do not."
            }),
            Summary = "Static helpers aur instance methods ka right mix clean, object-oriented C# architecture ki foundation hai.",
            StarterPlaygroundCode = """
using System;

class Helper
{
    public static int Add(int a, int b) => a + b;
    public int Double(int x) => x * 2;
}

class Program
{
    static void Main()
    {
        Console.WriteLine(Helper.Add(2, 3));
        Console.WriteLine(new Helper().Double(4));
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Built-in Math.Max Static Call", "Framework", "Static framework methods ka daily use.", """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine($"Max: {Math.Max(12, 25)}");
    }
}
""", "Max: 25", 1, true),
                Example("Two Independent Object Instances", "State", "Har object instance apna separate state maintain karta hai.", """
using System;

class Wallet
{
    public int Balance;
    public void Add(int amount) => Balance += amount;
}

class Program
{
    static void Main()
    {
        Wallet w1 = new Wallet();
        Wallet w2 = new Wallet();
        w1.Add(100);
        w2.Add(500);
        Console.WriteLine($"W1={w1.Balance}, W2={w2.Balance}");
    }
}
""", "W1=100, W2=500", 2),
                Example("Static Formatter + Instance Data", "Combined", "Dono concepts ek hi class mein saath use karna.", """
using System;

class Badge
{
    public string Owner = "";
    public static string Prefix() => "ID:";
    public string Render() => $"{Prefix()} {Owner}";
}

class Program
{
    static void Main()
    {
        var b = new Badge { Owner = "Rohan" };
        Console.WriteLine(b.Render());
    }
}
""", "ID: Rohan", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Call Static and Instance Methods",
                    "`Greeter` class mein `public static string Tag() => \"APP\";` aur `public string Hello(string n) => $\"Hi {n}\";` banayein aur dono output print karein.",
                    """
using System;

class Greeter
{
    // Tag aur Hello likhein
}

class Program
{
    static void Main()
    {
        Console.WriteLine(Greeter.Tag());
        var g = new Greeter();
        Console.WriteLine(g.Hello("Asha"));
    }
}
""",
                    """
using System;

class Greeter
{
    public static string Tag() => "APP";
    public string Hello(string n) => $"Hi {n}";
}

class Program
{
    static void Main()
    {
        Console.WriteLine(Greeter.Tag());
        var g = new Greeter();
        Console.WriteLine(g.Hello("Asha"));
    }
}
""",
                    "APP\nHi Asha",
                    "`Tag` par `static` lagayein, `Hello` par nahi.",
                    1,
                    15,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Instance method ko call karne se pehle kya banana zaroori hota hai?",
                    "Instance method ek specific object instance ke through call hota hai.",
                    1,
                    ("Class ka object (`new`)", true),
                    ("Static variable", false),
                    ("Enum", false),
                    ("Interface file", false)),
                Question("`static` method ke andar kaunsa keyword direct access NAHI ho sakta?",
                    "`static` methods kisi object instance se linked nahi hote, isliye `this` unavailable hai.",
                    2,
                    ("`return`", false),
                    ("`this`", true),
                    ("`if`", false),
                    ("`for`", false)),
                Question("`Math.Sqrt(16)` kis type ka method call hai?",
                    "`Math` class ke naam se direct call hua hai — `static` method.",
                    4,
                    ("Instance method", false),
                    ("Constructor", false),
                    ("Destructor", false),
                    ("Static method", true))
            }
        },

        // ============================================================
        // 10. Practical Challenge – Calculator Using Methods
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 10,
            Title = "Practical Challenge – Calculator Using Methods",
            Slug = "csharp-methods-calculator-challenge",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 25,
            ShortSummary = "Capstone Challenge: Add, Subtract, Multiply aur safe Divide methods with division-by-zero protection!",
            LearningObjectivesJson = Json(new[]
            {
                "4 operations ko separate reusable return-value methods mein design karna.",
                "`TryDivide` pattern se division-by-zero crash cleanly prevent karna.",
                "`CultureInfo.InvariantCulture` se consistent decimal results print karna."
            }),
            WhatIsConcept = "Is capstone mein aap ek modular **Method-Based Calculator** banayenge — har arithmetic operation ek clean, testable method hoga!",
            WhyWeNeedIt = "Saare Module 14 concepts (parameters, return values, `out` safe validation, invariant formatting, clean decomposition) ek complete program mein combine hote hain.",
            HinglishExplanation = "**Required Methods:**\n- `Add(double a, double b)`\n- `Subtract(double a, double b)`\n- `Multiply(double a, double b)`\n- `TryDivide(double a, double b, out double result)` (zero par `false` return!)",
            EnglishTechnicalDefinition = "A modular calculator decomposing arithmetic into typed returning methods and guarding division by zero using the TryDivide out-parameter pattern.",
            SyntaxCode = """
static double Add(double a, double b) => a + b;
static bool TryDivide(double a, double b, out double result) { ... }
""",
            BasicExampleCode = """
using System;
using System.Globalization;

class Program
{
    static double Add(double a, double b) => a + b;
    static double Subtract(double a, double b) => a - b;
    static double Multiply(double a, double b) => a * b;

    static bool TryDivide(double a, double b, out double result)
    {
        if (b == 0) { result = 0; return false; }
        result = a / b;
        return true;
    }

    static string Fmt(double v) => v.ToString("F2", CultureInfo.InvariantCulture);

    static void Main()
    {
        Console.WriteLine($"Add: {Fmt(Add(10, 4))}");
        Console.WriteLine($"Sub: {Fmt(Subtract(10, 4))}");
        Console.WriteLine($"Mul: {Fmt(Multiply(10, 4))}");
        Console.WriteLine(TryDivide(10, 4, out double q) ? $"Div: {Fmt(q)}" : "Cannot divide by zero");
        Console.WriteLine(TryDivide(10, 0, out _) ? "OK" : "Cannot divide by zero");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("Add / Subtract / Multiply", "Separate pure methods — easily unit-testable."),
                Line("TryDivide(..., out double result)", "Zero divisor par safe `false` return — koi `Infinity`/`NaN` surprise nahi!")
            }),
            ExpectedOutput = "Add: 14.00\nSub: 6.00\nMul: 40.00\nDiv: 2.50\nCannot divide by zero",
            HowItWorksInternally = "Each arithmetic call returns a `double` directly; `TryDivide` guards IEEE-754 infinity before division.",
            AspNetCoreUsage = "Real calculators/finance APIs separate pure math functions from HTTP/UI formatting.",
            AspNetCoreCodeExample = """
if (!calculator.TryDivide(a, b, out var res)) return BadRequest("Divisor cannot be zero.");
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Double division by zero ignore karna", "double x = 10.0 / 0.0; // prints Infinity!", "if (b == 0) { result = 0; return false; }", "Double mein `10.0 / 0.0` exception nahi balki `Infinity` deta hai — explicit guard lagayein!")
            }),
            BestPracticesJson = Json(new[]
            {
                "Floating-point output ko `CultureInfo.InvariantCulture` se format karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "In C#, `double / 0.0` returns `Infinity` instead of throwing — always check `b == 0`.",
                "Use `TryDivide` for clean error handling."
            }),
            Summary = "Module 14 complete! Aap ab clean, modular, overloaded, `ref`/`out`, aur static/instance methods likh sakte hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static double Add(double a, double b) => a + b;
    static void Main() => Console.WriteLine(Add(5, 3));
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("All Operations Negative Input", "Edge Case", "Negative values ke saath accurate results.", """
using System;
using System.Globalization;

class Program
{
    static double Add(double a, double b) => a + b;
    static double Mul(double a, double b) => a * b;
    static void Main()
    {
        Console.WriteLine($"Add={Add(-5, 3).ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Mul={Mul(-5, 3).ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""", "Add=-2.00\nMul=-15.00", 1, true),
                Example("Chaining Method Calls", "Composition", "`(2 + 3) * 4` ek single readable line mein.", """
using System;

class Program
{
    static int Add(int a, int b) => a + b;
    static int Mul(int a, int b) => a * b;
    static void Main() => Console.WriteLine(Mul(Add(2, 3), 4));
}
""", "20", 2),
                Example("Safe Zero Divisor Check", "Safety", "Explicit guard avoids `Infinity`.", """
using System;

class Program
{
    static bool TryDivide(double a, double b, out double r)
    {
        if (b == 0) { r = 0; return false; }
        r = a / b;
        return true;
    }
    static void Main() => Console.WriteLine(TryDivide(9, 0, out _));
}
""", "False", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Build Calculator Helper Methods",
                    "`Add(int a, int b)`, `Sub(int a, int b)`, aur `TryDivide(int a, int b, out int r)` likhein. Output: `Add=12, Sub=6, Div=3, Zero=False`.",
                    """
using System;

class Program
{
    // Add, Sub, TryDivide likhein

    static void Main()
    {
        bool ok = TryDivide(9, 3, out int q);
        bool zero = TryDivide(9, 0, out _);
        Console.WriteLine($"Add={Add(9, 3)}, Sub={Sub(9, 3)}, Div={q}, Zero={zero}");
    }
}
""",
                    """
using System;

class Program
{
    static int Add(int a, int b) => a + b;
    static int Sub(int a, int b) => a - b;
    static bool TryDivide(int a, int b, out int r)
    {
        if (b == 0) { r = 0; return false; }
        r = a / b;
        return true;
    }

    static void Main()
    {
        bool ok = TryDivide(9, 3, out int q);
        bool zero = TryDivide(9, 0, out _);
        Console.WriteLine($"Add={Add(9, 3)}, Sub={Sub(9, 3)}, Div={q}, Zero={zero}");
    }
}
""",
                    "Add=12, Sub=6, Div=3, Zero=False",
                    "`TryDivide` mein `if (b == 0) { r = 0; return false; }` likhein.",
                    1,
                    20,
                    DifficultyLevel.Intermediate)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("C# mein `10.0 / 0.0` (double division by zero) ka result kya hota hai?",
                    "IEEE-754 floating-point rules ke mutabiq `Infinity` return hota hai, exception nahi!",
                    1,
                    ("`Infinity` return hota hai", true),
                    ("Hamesha `DivideByZeroException`", false),
                    ("0 return hota hai", false),
                    ("Compile error aata hai", false)),
                Question("Calculator operations ko separate methods mein likhne ka fayda kya hai?",
                    "Har operation independently reuse, read aur unit test ho sakta hai.",
                    2,
                    ("Program slow ho jaata hai", false),
                    ("Har operation cleanly reusable aur testable hota hai", true),
                    ("Code duplicate hota hai", false),
                    ("Sirf integer support milta hai", false)),
                Question("`TryDivide(10, 0, out double res)` ko kya return karna chahiye?",
                    "Invalid division par `res = 0` set karke `false` return karein.",
                    3,
                    ("`true` aur `res = Infinity`", false),
                    ("`true` aur `res = -1`", false),
                    ("`false` aur `res = 0`", true),
                    ("`null`", false))
            }
        }
    };
}
