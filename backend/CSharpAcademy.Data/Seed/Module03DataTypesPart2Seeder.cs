using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

public static class Module03DataTypesPart2Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // LESSON 6: Char and String Data Types
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 6,
            Title = "Char and String Data Types",
            Slug = "csharp-char-and-string",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 16,
            ShortSummary = "Single character (`char`, single quotes) vs text (`string`, double quotes), Unicode basics, length aur string immutability.",
            LearningObjectivesJson = Json(new[]
            {
                "`char grade = 'A';` aur `string gradeText = \"A\";` ka exact difference samajhna.",
                "Unicode character basics aur single vs double quotes rule jaanna.",
                "Empty string (`\"\"`), `.Length`, concatenation, interpolation aur string immutability samajhna."
            }),
            WhatIsConcept = "**`char`** ek **single Unicode character** store karta hai (`'A'`), jabki **`string`** zero ya zyada characters ki sequence (poora text) store karta hai (`\"Rahul\"`).",
            WhyWeNeedIt = "Names, emails, product titles, passwords aur addresses `string` mein store hote hain; single-letter grades (`'A'`), currency/gender codes (`'M'`, `'F'`) `char` mein compact store hote hain.",
            HinglishExplanation = "**Quotes ka rule pakka yaad rakhein:**\n- **`char`** → **Single quotes `' '`** — sirf **1 character** (`'A'`, `'9'`, `'₹'`).\n- **`string`** → **Double quotes `\" \"`** — 0, 1 ya hazaron characters (`\"\"`, `\"A\"`, `\"Rahul\"`).\n\n**Immutability Magic:** C# mein `string` **immutable** hoti hai — matlab ek baar ban gayi to uska original text memory mein change nahi hota! Jab aap `name = name + \" Sharma\";` karte hain, to C# ek **bilkul naya string** bana kar variable ko us par point kara deta hai.\n\n*(Note: Deep string methods jaise `Substring`, `Split`, `StringBuilder` alag Strings module mein cover honge.)*",
            EnglishTechnicalDefinition = "`char` (`System.Char`) represents a single 16-bit UTF-16 code unit enclosed in single quotes. `string` (`System.String`) represents an immutable sequence of UTF-16 characters enclosed in double quotes.",
            SyntaxCode = """
char grade = 'A';             // Single quotes (1 character)
string empty = "";            // Empty string (or string.Empty)
string firstName = "Rahul";   // Double quotes (text)
int len = firstName.Length;   // 5
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        char grade = 'A';
        string firstName = "Rahul";
        string lastName = "Sharma";

        string fullName = firstName + " " + lastName;

        Console.WriteLine(grade);
        Console.WriteLine(fullName);
        Console.WriteLine($"Welcome {fullName}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("char grade = 'A';", "Single UTF-16 character (`'A'`) single quotes mein."),
                Line("string firstName = \"Rahul\";", "Double quotes string literal."),
                Line("string fullName = firstName + \" \" + lastName;", "Naya string create hota hai kyunki strings immutable hain."),
                Line("Console.WriteLine($\"Welcome {fullName}\");", "Interpolation se clean greeting output.")
            }),
            ExpectedOutput = "A\nRahul Sharma\nWelcome Rahul Sharma",
            HowItWorksInternally = "`char` value type hai (2 bytes UTF-16), jabki `string` immutable reference type hai. Immutability ki wajah se strings thread-safe hoti hain aur compiler literal strings ko *intern* (reuse) kar sakta hai.",
            AspNetCoreUsage = "SQL Server **`CHAR(1)`** single codes (`'A'`, `'M'`) ke liye aur **`NVARCHAR(MAX)`** text/names/emails ke liye use hote hain — DTOs mein `string FullName { get; set; } = string.Empty;` null warnings avoid karta hai.",
            AspNetCoreCodeExample = """
public class StudentDto
{
    public string FullName { get; set; } = string.Empty; // Safe non-null default
    public char Grade { get; set; }
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("`char` mein double quotes ya 2 chars", "char g = \"A\";", "char g = 'A';", "Double quotes `string` banate hain — `char` mein assign karna CS0029 error deta hai."),
                Mistake("`string` ko mutable samajhna", "string s = \"hi\";\ns.ToUpper();\nConsole.WriteLine(s); // still 'hi'!", "string s = \"hi\";\ns = s.ToUpper();\nConsole.WriteLine(s); // 'HI'", "`ToUpper()` naya string return karta hai — result assign karna zaroori hai!")
            }),
            BestPracticesJson = Json(new[]
            {
                "Empty text ke liye `string.Empty` ya `\"\"` use karein (null ke bajay jab empty valid ho).",
                "Char vs String: single character comparison/grade code → `char`; general text → `string`.",
                "Strings immutable hain — method return values reassign karna na bhoolna."
            }),
            QuickNotesJson = Json(new[]
            {
                "`char` = `'A'` (single quotes, 2 bytes UTF-16).",
                "`string` = `\"A\"` (double quotes, immutable).",
                "`s.ToUpper()` returns a NEW string."
            }),
            Summary = "`char` single Unicode characters aur `string` immutable text data handle karta hai — single vs double quotes rule C# fundamentals ka must-know rule hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        char currency = '₹';
        string item = "Notebook";
        Console.WriteLine($"{item} ({item.Length} chars) | Symbol: {currency}");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Student Grade char vs string", "Student Management", "`char 'A'` aur `string \"A\"` ka difference clearly show karta hai.", """
using System;

class Program
{
    static void Main()
    {
        char grade = 'A';
        string gradeText = "A";
        Console.WriteLine($"grade type: {grade.GetType().Name} | value: {grade}");
        Console.WriteLine($"gradeText type: {gradeText.GetType().Name} | len: {gradeText.Length}");
    }
}
""", "grade type: Char | value: A\ngradeText type: String | len: 1", 1),
                Example("String Immutability Proof", "Employee Management", "`ToUpper()` original string ko change nahi karta.", """
using System;

class Program
{
    static void Main()
    {
        string dept = "engineering";
        string upperDept = dept.ToUpper();
        Console.WriteLine($"Original: {dept}");
        Console.WriteLine($"New Copy: {upperDept}");
    }
}
""", "Original: engineering\nNew Copy: ENGINEERING", 2),
                Example("Unicode Char & Empty Check (Production Style)", "Inventory", "Empty string validation aur Unicode character check.", """
using System;

class Program
{
    static void Main()
    {
        string note = string.Empty;
        char rackCode = 'B';
        Console.WriteLine($"Rack: {rackCode} | Has Note: {note.Length > 0}");
    }
}
""", "Rack: B | Has Note: False", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Store and Display Student Grade", "`string name = \"Meera\";` aur `char grade = 'A';` declare karke exact print karein:\n`Meera (5 chars) -> Grade: A`", """
using System;

class Program
{
    static void Main()
    {
        // name, grade aur name.Length print karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        string name = "Meera";
        char grade = 'A';
        Console.WriteLine($"{name} ({name.Length} chars) -> Grade: {grade}");
    }
}
""", "Meera (5 chars) -> Grade: A", "Grade ke liye single quotes `'A'` aur length ke liye `name.Length` use karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`char grade = 'A';` aur `string gradeText = \"A\";` mein main difference kya hai?", "`char` ek single UTF-16 character value type hai; `string` characters ki immutable reference sequence hai.", 1,
                    ("Koi farak nahi", false), ("`char` single char (single quotes); `string` text sequence (double quotes)", true), ("`char` sirf digits leta hai", false), ("`string` mutable hai", false)),
                QuestionWithCode("Is code ka output kya hoga?", "string s = \"csharp\";\ns.ToUpper();\nConsole.WriteLine(s);", "Strings immutable hoti hain; `s.ToUpper()` ka return value assign nahi kiya gaya isliye `s` unchanged rehta hai.", 2,
                    ("CSHARP", false), ("csharp", true), ("Compile error", false), ("Empty", false)),
                Question("`char` literal kis quotes mein likha jaata hai?", "`char` single quotes `' '` mein likha jaata hai.", 3,
                    ("Single quotes ' '", true), ("Double quotes \" \"", false), ("Backticks ` `", false), ("Parentheses ( )", false))
            }
        },

        // ============================================================
        // LESSON 7: var Keyword and Type Inference
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 7,
            Title = "var Keyword and Type Inference",
            Slug = "csharp-var-keyword",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 14,
            ShortSummary = "`var` compile-time type inference hai (NOT dynamic!), inferred types, invalid usages aur readability guidelines.",
            LearningObjectivesJson = Json(new[]
            {
                "`var` ka exact compile-time type inference samajhna.",
                "`var` vs `dynamic` ka crystal-clear difference jaanna.",
                "Invalid `var` usages (uninitialized, null, reassigned different type) identify karna."
            }),
            WhatIsConcept = "**`var`** ek implicitly typed local variable keyword hai — compiler right-hand side ki value dekhkar variable ka **strong static type** khud guess (infer) kar leta hai.",
            WhyWeNeedIt = "Lambe generic types (`Dictionary<string, List<EmployeeDto>> map = new Dictionary<...>()`) ko repeat kiye bina crisp aur clean likhne ke liye `var` bahut helpful hai!",
            HinglishExplanation = "**Sabse bada Interview Myth tod do:**\n**`var` != `dynamic`!**\n- **`var`** **compile-time** par strong type ban jaata hai (`var age = 30;` → exact `int`!). Baad mein `age = \"thirty\";` karoge to **CS0029 compile error** aayega!\n- **`dynamic`** runtime par type check bypass karta hai — typos runtime crash ban jaate hain!\n\n**Kab `var` use karein?** Jab right side se type obvious ho (`var emp = new Employee();`, `var count = 0;`).\n**Kab explicit type better hai?** Jab return type unclear ho (`decimal total = CalculateTotal();`).",
            EnglishTechnicalDefinition = "The `var` keyword enables compile-time type inference for local variables. The compiler determines the exact static type from the mandatory initializer expression; `var` is strictly typed and fundamentally different from `dynamic`.",
            SyntaxCode = """
var employeeName = "Rahul";  // Inferred as string
var employeeAge = 30;        // Inferred as int
var salary = 55000.50m;      // Inferred as decimal
var isActive = true;         // Inferred as bool

// Invalid examples:
// var x;          // ERROR CS0818: must be initialized
// var y = null;   // ERROR CS0815: cannot infer type from null
// employeeAge = "thirty"; // ERROR CS0029: type locked as int!
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        var employeeName = "Rahul";
        var employeeAge = 30;
        var salary = 55000.50m;
        var isActive = true;

        Console.WriteLine(employeeName);
        Console.WriteLine(employeeAge);
        Console.WriteLine(salary);
        Console.WriteLine(isActive);
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("var employeeName = \"Rahul\";", "Compiler infers `System.String`."),
                Line("var employeeAge = 30;", "Compiler infers `System.Int32` (`int`)."),
                Line("var salary = 55000.50m;", "`m` suffix ki wajah se compiler infers `System.Decimal`."),
                Line("var isActive = true;", "Compiler infers `System.Boolean` (`bool`).")
            }),
            ExpectedOutput = "Rahul\n30\n55000.50\nTrue",
            HowItWorksInternally = "IL output mein `var` word exist hi nahi karta! `var x = 10;` aur `int x = 10;` **100% byte-for-byte identical** IL bytecode generate karte hain.",
            AspNetCoreUsage = "LINQ queries aur EF Core projections mein anonymous/generic types ke liye `var` har production C# file mein standard hai.",
            AspNetCoreCodeExample = """
var activeEmployees = await _db.Employees
    .AsNoTracking()
    .Where(e => e.IsActive)
    .ToListAsync();
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Uninitialized `var`", "var total;", "var total = 0m;", "Initializer ke bina type infer nahi ho sakta (CS0818)."),
                Mistake("`var` ko `null` se initialize karna", "var user = null;", "User? user = null;", "Compiler `null` ka specific class/type guess nahi kar sakta (CS0815)."),
                Mistake("`var` ka type baad mein change karna", "var count = 5; count = \"five\";", "var count = 5; count = 10;", "`count` compile-time par `int` lock ho chuka hai (CS0029).")
            }),
            BestPracticesJson = Json(new[]
            {
                "`var` sirf local variables mein allowed hai (method params, return types ya class fields mein nahi).",
                "Right side obvious ho tab `var` use karein; ambiguity ho to explicit type likhein.",
                "Financial literals par `m` suffix lagana mat bhoolna warna `var` `double` infer kar lega!"
            }),
            QuickNotesJson = Json(new[]
            {
                "`var` is compile-time strongly typed (NOT `dynamic`).",
                "Zero performance difference vs explicit types.",
                "Cannot initialize `var` without value or with bare `null`."
            }),
            Summary = "`var` modern C# ko concise rakhta hai bina type safety khoye — compile-time inference ki wajah se ye `dynamic` se completely alag aur safe hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        var name = "Sneha";
        var age = 26;
        var balance = 12000.50m;
        var active = true;
        Console.WriteLine($"{name.GetType().Name}, {age.GetType().Name}, {balance.GetType().Name}, {active.GetType().Name}");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Inferred Runtime Type Names", "Employee Management", "Proof ki `var` exact strong CLR types infer karta hai.", """
using System;

class Program
{
    static void Main()
    {
        var id = 101;
        var fullName = "Karan Mehta";
        var pay = 65000.00m;
        Console.WriteLine($"{id.GetType().Name} | {fullName.GetType().Name} | {pay.GetType().Name}");
    }
}
""", "Int32 | String | Decimal", 1),
                Example("Double vs Decimal Suffix Trap with var", "E-commerce", "`100.50` -> Double, `100.50m` -> Decimal!", """
using System;

class Program
{
    static void Main()
    {
        var approxPrice = 100.50;
        var exactPrice = 100.50m;
        Console.WriteLine($"approx: {approxPrice.GetType().Name} | exact: {exactPrice.GetType().Name}");
    }
}
""", "approx: Double | exact: Decimal", 2),
                Example("Clear Use with Object Creation (Production Style)", "Banking", "`var` repetition remove karke clean instantiation.", """
using System;

class BankAccount { public string Owner { get; set; } = ""; public decimal Balance { get; set; } }

class Program
{
    static void Main()
    {
        var account = new BankAccount { Owner = "Neha", Balance = 5000m };
        Console.WriteLine($"{account.Owner}: Rs. {account.Balance:N2}");
    }
}
""", "Neha: Rs. 5,000.00", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Verify var Inferred Types", "`var count = 10;`, `var price = 99.5m;` aur `var city = \"Pune\";` declare karke unke CLR type names print karein:\n`Int32 | Decimal | String`", """
using System;

class Program
{
    static void Main()
    {
        // var variables aur .GetType().Name print karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        var count = 10;
        var price = 99.5m;
        var city = "Pune";
        Console.WriteLine($"{count.GetType().Name} | {price.GetType().Name} | {city.GetType().Name}");
    }
}
""", "Int32 | Decimal | String", "`price = 99.5m` par `m` zaroor lagayein taaki `Decimal` infer ho.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`var x = 10; x = \"hi\";` ka result kya hoga?", "`var` compile-time par `int` infer karta hai, isliye string assign karne par CS0029 compile error aata hai.", 1,
                    ("x string ban jaayega", false), ("Compile-time error (CS0029)", true), ("Runtime warning", false), ("0 print hoga", false)),
                Question("Inme se kaunsi `var` declaration VALID hai?", "Compiler needs a non-null initializer expression to infer type.", 2,
                    ("var a;", false), ("var b = null;", false), ("var c = 100m;", true), ("public var D = 5;", false)),
                Question("`var` aur `dynamic` mein kya difference hai?", "`var` compile-time strongly typed hai; `dynamic` runtime par resolve hota hai.", 3,
                    ("Dono identical hain", false), ("`var` compile-time strong type; `dynamic` runtime-resolved", true), ("`var` slower hota hai", false), ("`dynamic` safer hota hai", false))
            }
        },

        // ============================================================
        // LESSON 8: Value Types and Reference Types
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 8,
            Title = "Value Types and Reference Types",
            Slug = "csharp-value-and-reference-types",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 16,
            ShortSummary = "Value types (copy of data) vs Reference types (copy of reference) aur `string` ka immutable behavior.",
            LearningObjectivesJson = Json(new[]
            {
                "Value types (`int`, `decimal`, `double`, `float`, `bool`, `char`, `struct`) vs Reference types (`string`, `array`, `class`, `object`).",
                "Assignment par independent copy vs shared reference behavior samajhna.",
                "Why `string` is a reference type yet behaves safely like a value when reassigned."
            }),
            WhatIsConcept = "C# mein har data type 2 main categories mein aata hai:\n- **Value Type**: Variable seedha **actual value** store karta hai.\n- **Reference Type**: Variable actual object ka **reference (address)** store karta hai.",
            WhyWeNeedIt = "Ye samjhe bina subtle bugs aate hain — jaise ek object/array copy karke modify karne par **original variable bhi unexpectedly badal jaata hai**!",
            HinglishExplanation = "**Best Analogy:**\n- **Value Type** = **Photocopy**! `int b = a;` matlab `b` ko ek independent copy mili. `b = 99;` karne se `a` ko farak nahi padta!\n- **Reference Type** = **Google Doc Link**! `var acc2 = acc1;` matlab dono ek hi document ko point karte hain! `acc2.Balance = 999;` karne se `acc1.Balance` **bhi 999 ho jaayega**!\n\n**Special Case (`string`):** `string` technically **reference type** hai, par **immutable** hone ki wajah se `s2 = \"new\";` original `s1` ko kabhi corrupt nahi karta!\n\n**Accurate Memory Note:** Beginners aksar sunte hain *'value types stack par, reference types heap par'* — par real .NET runtime mein actual allocation context par depend karta hai (jaise class ke andar ka `int` field us object ke saath heap par store hota hai, aur closures/async methods local values ko lift kar sakte hain). Core difference **copy semantics** hai!",
            EnglishTechnicalDefinition = "Value types (`int`, `decimal`, `double`, `float`, `bool`, `char`, `struct`, `enum`) copy their actual data upon assignment. Reference types (`class`, `string`, arrays, `object`) copy a reference pointing to the underlying object. Exact runtime memory placement depends on context.",
            SyntaxCode = """
// Value type (independent copy)
int a = 10;
int b = a;
b = 20; // a is STILL 10!

// Reference type (shared object reference)
var arr1 = new int[] { 1, 2 };
var arr2 = arr1;
arr2[0] = 99; // arr1[0] is NOW 99 too!
""",
            BasicExampleCode = """
using System;

class Account { public decimal Balance; }

class Program
{
    static void Main()
    {
        // Value type behavior
        int x = 100;
        int y = x;
        y = 200;
        Console.WriteLine($"Value Types -> x: {x}, y: {y}");

        // Reference type behavior
        Account a1 = new Account { Balance = 1000m };
        Account a2 = a1;
        a2.Balance = 5000m;
        Console.WriteLine($"Ref Types -> a1.Balance: {a1.Balance}, a2.Balance: {a2.Balance}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int y = x; y = 200;", "Value copy hui, isliye `x` unchanged (`100`) raha."),
                Line("Account a2 = a1;", "Dono variables same `Account` object reference point karte hain."),
                Line("a2.Balance = 5000m;", "Ek hi object update hua — `a1.Balance` bhi `5000` dikhta hai!")
            }),
            ExpectedOutput = "Value Types -> x: 100, y: 200\nRef Types -> a1.Balance: 5000, a2.Balance: 5000",
            HowItWorksInternally = "Copy semantics type category se guarantee hote hain (value = bitwise copy, reference = pointer/reference copy). Actual physical storage (stack vs heap vs CPU register) CLR JIT optimizations aur enclosing scope par depend karta hai.",
            AspNetCoreUsage = "EF Core entities reference types (`class`) hoti hain — change tracker same reference instance ko track karke `SaveChangesAsync()` par SQL `UPDATE` fire karta hai.",
            AspNetCoreCodeExample = """
var emp = await _db.Employees.FindAsync(id);
emp.Salary = 60000m; // Tracked reference object mutated!
await _db.SaveChangesAsync();
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Reference copy ko independent clone samajhna", "var copy = originalList;\ncopy.Add(5); // Mutates originalList!", "var copy = new List<int>(originalList);", "Independent copy chahiye to naya object create karein."),
                Mistake("Over-simplified stack/heap claim in interview", "Value types always live on stack.", "Value types copy by value; storage depends on context (e.g., fields in classes live on heap).", "Nuanced accurate answer senior interviews mein impress karta hai!")
            }),
            BestPracticesJson = Json(new[]
            {
                "Reference types assign karte waqt aware rahein ki mutation dono variables ko affect karega.",
                "Immutable designs (`string`, `record`) unexpected shared-state bugs eliminate karte hain.",
                "Nullable reference checks (`string?`) se `NullReferenceException` rokein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Value Types: `int`, `decimal`, `double`, `float`, `bool`, `char`, `struct`.",
                "Reference Types: `string`, `array`, `class`, `object`.",
                "`string` is a reference type, but immutable."
            }),
            Summary = "Value vs Reference types ka core difference **copy behavior** hai — independent photocopy vs shared link. `string` immutable hone se shared-mutation bugs se bacha rehta hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        string s1 = "Hello";
        string s2 = s1;
        s2 = "World";
        Console.WriteLine($"Strings (immutable ref) -> s1: {s1}, s2: {s2}");

        int[] nums1 = { 10, 20 };
        int[] nums2 = nums1;
        nums2[0] = 99;
        Console.WriteLine($"Arrays (mutable ref) -> nums1[0]: {nums1[0]}, nums2[0]: {nums2[0]}");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Employee Salary Copy (Value Type)", "Employee Management", "`decimal` value copy hone par original safe rehta hai.", """
using System;

class Program
{
    static void Main()
    {
        decimal originalSalary = 40000m;
        decimal projectedSalary = originalSalary;
        projectedSalary += 5000m;
        Console.WriteLine($"Original: {originalSalary} | Projected: {projectedSalary}");
    }
}
""", "Original: 40000 | Projected: 45000", 1),
                Example("Inventory Cart Array Shared Reference", "Inventory", "Reference type array mutate karne par dono references change hote hain.", """
using System;

class Program
{
    static void Main()
    {
        int[] stockA = { 50, 30 };
        int[] stockB = stockA;
        stockB[1] = 10;
        Console.WriteLine($"stockA[1]: {stockA[1]} | stockB[1]: {stockB[1]}");
    }
}
""", "stockA[1]: 10 | stockB[1]: 10", 2),
                Example("Immutable String Behavior (Production Style)", "Student Management", "`string` reference type hone ke baad bhi safe copy-like behavior deta hai.", """
using System;

class Program
{
    static void Main()
    {
        string originalName = "Ananya";
        string aliasName = originalName;
        aliasName = "Ananya Singh";
        Console.WriteLine($"original: {originalName} | alias: {aliasName}");
    }
}
""", "original: Ananya | alias: Ananya Singh", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Compare Value vs Reference Copy", "Ek `int a = 5; int b = a; b = 50;` aur ek `int[] x = { 5 }; int[] y = x; y[0] = 50;` run karke exact print karein:\n`Value a=5, b=50 | Ref x[0]=50, y[0]=50`", """
using System;

class Program
{
    static void Main()
    {
        // Value aur Reference copy demonstrate karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        int a = 5;
        int b = a;
        b = 50;

        int[] x = { 5 };
        int[] y = x;
        y[0] = 50;

        Console.WriteLine($"Value a={a}, b={b} | Ref x[0]={x[0]}, y[0]={y[0]}");
    }
}
""", "Value a=5, b=50 | Ref x[0]=50, y[0]=50", "`int` independent copy banata hai, jabki `int[]` shared reference copy karta hai.", 1, 15)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Inme se kaunsa **Reference Type** hai?", "`string`, `class`, `array` aur `object` reference types hain.", 1,
                    ("int", false), ("decimal", false), ("string", true), ("bool", false)),
                QuestionWithCode("Is code ka exact output kya hoga?", "int[] a = { 1, 2 };\nint[] b = a;\nb[0] = 9;\nConsole.WriteLine(a[0]);", "Arrays reference types hain, so `a` aur `b` same array object share karte hain.", 2,
                    ("1", false), ("9", true), ("2", false), ("Compile error", false)),
                Question("Value type vs Reference type ke baare mein kaunsa statement sabse accurate hai?", "Assignment semantics hamesha fixed hain; physical stack/heap placement runtime aur context par depend karta hai.", 3,
                    ("Value types copy values; physical placement depends on runtime context", true), ("Value types are always stored in SQL Server", false), ("Reference types cannot be null", false), ("string is a mutable value type", false))
            }
        },

        // ============================================================
        // LESSON 9: Real-Life Data Types Examples
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 9,
            Title = "Real-Life Data Types Examples",
            Slug = "csharp-data-types-real-life-examples",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 18,
            ShortSummary = "Complete Employee Management, E-commerce, Banking aur Student Management models right C# data types ke saath.",
            LearningObjectivesJson = Json(new[]
            {
                "Real business requirements dekhkar optimal C# data types choose karna.",
                "Har domain entity (Employee, Product, Bank Account, Student) ka justify selection samajhna.",
                "End-to-end runnable formatted summaries build karna."
            }),
            WhatIsConcept = "Is lesson mein hum Module 03 ke saare data types — `int`, `decimal`, `double`, `bool`, `char`, `string` — ko **4 full real-life enterprise domains** mein apply karte hain.",
            WhyWeNeedIt = "Real backend projects mein sabse common design decision hota hai: *is field ke liye `int`, `long`, `double`, `decimal`, `bool`, ya `string` kaunsa sahi hai?* Galat choice baad mein expensive DB migrations aur rounding bugs karati hai!",
            HinglishExplanation = "Har domain mein type choice ke peeche clear **reasoning** hoti hai:\n- **IDs & Counts** → `int` (ya high-volume ke liye `long`)\n- **Money (Salary, Price, Balance)** → **`decimal`**\n- **Ratings / Percentage / Experience** → **`double`**\n- **Active / Available / Passed flags** → **`bool`**\n- **Single-letter Grade** → **`char`**\n- **Names / Descriptions** → **`string`**\n\nNeeche charo complete examples — Employee Management, E-commerce, Banking, aur Student Management — runnable aur verified expected outputs ke saath diye gaye hain!",
            EnglishTechnicalDefinition = "Selecting accurate primitive and reference types for domain models preserves data integrity, aligns cleanly with relational database schemas, eliminates rounding errors in financial arithmetic, and communicates intent clearly.",
            SyntaxCode = """
// Domain Type Mapping Blueprint
int employeeId = 101;
string employeeName = "Rahul";
decimal salary = 55000.00m;
double experience = 4.5;
bool isActive = true;
char grade = 'A';
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        // Employee Management Complete Example
        int employeeId = 101;
        string employeeName = "Rahul Sharma";
        decimal salary = 55000.00m;
        double experience = 4.5;
        bool isActive = true;
        char grade = 'A';

        Console.WriteLine("=== Employee Management ===");
        Console.WriteLine($"ID: {employeeId} | Name: {employeeName}");
        Console.WriteLine($"Salary: Rs. {salary:N2} | Exp: {experience} yrs");
        Console.WriteLine($"Active: {isActive} | Grade: {grade}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int employeeId = 101;", "Unique whole-number identifier."),
                Line("string employeeName = \"Rahul Sharma\";", "Full text name."),
                Line("decimal salary = 55000.00m;", "Exact currency arithmetic."),
                Line("double experience = 4.5;", "Fractional years (`4.5`) ke liye ideal."),
                Line("bool isActive = true;", "Active/inactive status flag."),
                Line("char grade = 'A';", "Single-character performance grade.")
            }),
            ExpectedOutput = "=== Employee Management ===\nID: 101 | Name: Rahul Sharma\nSalary: Rs. 55,000.00 | Exp: 4.5 yrs\nActive: True | Grade: A",
            HowItWorksInternally = "In exact C# data types ko EF Core seamlessly SQL Server columns mein map karta hai: `int -> INT`, `string -> NVARCHAR`, `decimal -> DECIMAL(18,2)`, `double -> FLOAT`, `bool -> BIT`, `char -> NCHAR(1)`.",
            AspNetCoreUsage = "Real ASP.NET Core APIs mein yahi models Entities, DTOs aur Angular TypeScript interfaces ke beech end-to-end strong contract banate hain.",
            AspNetCoreCodeExample = """
public sealed record BankAccountDto(
    string AccountHolder,
    decimal AccountBalance,
    int TransactionCount,
    bool IsAccountActive);
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Account balance ke liye `double`", "double accountBalance = 25000.50;", "decimal accountBalance = 25000.50m;", "Financial balances mein `decimal` mandatory standard hai."),
                Mistake("Phone/Roll ID confusion", "int phoneNumber = 9876543210; // overflows int!", "string phoneNumber = \"9876543210\";", "Phone numbers par math nahi hoti aur leading zeros preserve karne ke liye `string` use hota hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Numbers jinpar math nahi hoti (Phone, PIN code, Zip) unhe `string` mein store karein.",
                "Financial amounts hamesha `decimal` aur counts hamesha `int`/`long`.",
                "Single flags hamesha `bool` (`IsActive`, `IsAvailable`, `IsPassed`)."
            }),
            QuickNotesJson = Json(new[]
            {
                "Phone/Postal Code → `string` (not `int`).",
                "Money → `decimal`, Experience/% → `double`.",
                "Grade → `char`, Flags → `bool`."
            }),
            Summary = "Employee, E-commerce, Banking aur Student examples dikhate hain ki right data type selection real enterprise systems ko accurate aur bug-free banata hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int productId = 205;
        string productName = "Smart Watch";
        decimal productPrice = 4999.00m;
        int quantity = 15;
        bool isAvailable = quantity > 0;

        Console.WriteLine($"#{productId} {productName} | Rs. {productPrice:N2} | Qty: {quantity} | Available: {isAvailable}");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("E-Commerce Product Model", "E-commerce", "ProductId (`int`), Name (`string`), Price (`decimal`), Qty (`int`), IsAvailable (`bool`).", """
using System;

class Program
{
    static void Main()
    {
        int productId = 301;
        string productName = "Wireless Earbuds";
        decimal productPrice = 2499.00m;
        int quantity = 8;
        bool isAvailable = quantity > 0;

        Console.WriteLine($"Product: #{productId} {productName}");
        Console.WriteLine($"Price: Rs. {productPrice:N2} | Qty: {quantity} | Available: {isAvailable}");
    }
}
""", "Product: #301 Wireless Earbuds\nPrice: Rs. 2,499.00 | Qty: 8 | Available: True", 1),
                Example("Banking Account Record", "Banking", "AccountHolder (`string`), Balance (`decimal`), TxCount (`int`), IsActive (`bool`).", """
using System;

class Program
{
    static void Main()
    {
        string accountHolder = "Vikram Nair";
        decimal accountBalance = 84500.50m;
        int transactionCount = 14;
        bool isAccountActive = true;

        Console.WriteLine($"Holder: {accountHolder} | Active: {isAccountActive}");
        Console.WriteLine($"Balance: Rs. {accountBalance:N2} | Tx Count: {transactionCount}");
    }
}
""", "Holder: Vikram Nair | Active: True\nBalance: Rs. 84,500.50 | Tx Count: 14", 2),
                Example("Student Management Profile (Production Style)", "Student Management", "StudentName (`string`), RollNo (`int`), Percentage (`double`), Grade (`char`), IsPassed (`bool`).", """
using System;

class Program
{
    static void Main()
    {
        string studentName = "Pooja Verma";
        int rollNumber = 42;
        double percentage = 88.5;
        char grade = 'A';
        bool isPassed = percentage >= 40.0;

        Console.WriteLine($"Student: {studentName} (Roll #{rollNumber})");
        Console.WriteLine($"Percentage: {percentage:F1}% | Grade: {grade} | Passed: {isPassed}");
    }
}
""", "Student: Pooja Verma (Roll #42)\nPercentage: 88.5% | Grade: A | Passed: True", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Build Student Result Summary", "Student variables (`string name = \"Riya\";`, `int roll = 7;`, `double pct = 91.5;`, `char grade = 'A';`, `bool passed = true;`) se exact print karein:\n`Riya (#7) | 91.5% | Grade: A | Passed: True`", """
using System;

class Program
{
    static void Main()
    {
        // Student variables declare aur print karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        string name = "Riya";
        int roll = 7;
        double pct = 91.5;
        char grade = 'A';
        bool passed = true;
        Console.WriteLine($"{name} (#{roll}) | {pct:F1}% | Grade: {grade} | Passed: {passed}");
    }
}
""", "Riya (#7) | 91.5% | Grade: A | Passed: True", "`{pct:F1}%` format aur single-quoted `char grade = 'A';` use karein.", 1, 15)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("10-digit Indian mobile number (`9876543210`) store karne ke liye best C# type kya hai?", "Mobile number par math nahi hoti, `int` overflow ho jaata hai, aur leading zeros preserve karne ke liye `string` best hai.", 1,
                    ("int", false), ("short", false), ("string", true), ("char", false)),
                Question("Banking `AccountBalance` field ke liye kaunsa type choose karna chahiye?", "Financial amounts ke liye base-10 precision wala `decimal` standard hai.", 2,
                    ("float", false), ("double", false), ("decimal", true), ("byte", false)),
                Question("E-commerce `IsAvailable` status flag ke liye kaunsa type best hai?", "Yes/No ya Available/Out-of-stock ke liye `bool` best choice hai.", 3,
                    ("bool", true), ("int", false), ("string", false), ("char", false))
            }
        },

        // ============================================================
        // LESSON 10: C# Data Types Code Challenge
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 10,
            Title = "C# Data Types Code Challenge",
            Slug = "csharp-data-types-code-challenge",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 20,
            ShortSummary = "Module 03 Capstone Challenge: Employee Salary and Profile Summary — saare 7 core data types combine karein!",
            LearningObjectivesJson = Json(new[]
            {
                "Ek complete profile summary mein `int`, `string`, `decimal`, `double`, `char`, aur `bool` ko accurately apply karna.",
                "Monthly salary se annual salary calculate karna (`monthlySalary * 12`).",
                "Exact formatted console output automated runner tests ke against verify karna."
            }),
            WhatIsConcept = "Is **Employee Salary and Profile Summary** challenge mein aap Module 03 mein seekhe **saare essential data types** ek real enterprise HR profile summary mein combine karenge!",
            WhyWeNeedIt = "Real backend coding tasks aur technical interviews mein type selection precision, clean naming aur exact output specification hi quality determine karte hain.",
            HinglishExplanation = "Aapke **9 exact requirements**:\n1. Employee ID (`int`) = `1001`\n2. Employee Name (`string`) = `\"Rahul Sharma\"`\n3. Age (`int`) = `28`\n4. Monthly Salary (`decimal`) = `55000.00m`\n5. Performance Rating (`double`) = `4.8`\n6. Grade (`char`) = `'A'`\n7. Active Status (`bool`) = `true`\n8. Annual Salary calculate karo (`monthlySalary * 12`)\n9. Exact formatted summary print karo!\n\nNeeche **Practice Exercise** mein apna solution likho aur **Check Solution** click karke real `.NET 8` runner se grade karao!",
            EnglishTechnicalDefinition = "A capstone Module 03 challenge integrating `int`, `string`, `decimal`, `double`, `char`, and `bool` to compute annual compensation and print a formatted HR employee profile verified against exact expected stdout.",
            SyntaxCode = """
int employeeId = 1001;
string employeeName = "Rahul Sharma";
int age = 28;
decimal monthlySalary = 55000.00m;
double rating = 4.8;
char grade = 'A';
bool isActive = true;
decimal annualSalary = monthlySalary * 12m;
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int employeeId = 1001;
        string employeeName = "Rahul Sharma";
        int age = 28;
        decimal monthlySalary = 55000.00m;
        double rating = 4.8;
        char grade = 'A';
        bool isActive = true;
        decimal annualSalary = monthlySalary * 12m;

        Console.WriteLine("=== Employee Profile ===");
        Console.WriteLine($"ID: {employeeId} | Name: {employeeName} | Age: {age}");
        Console.WriteLine($"Monthly Salary: Rs. {monthlySalary:N2}");
        Console.WriteLine($"Annual Salary: Rs. {annualSalary:N2}");
        Console.WriteLine($"Rating: {rating:F1} | Grade: {grade} | Active: {isActive}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int employeeId = 1001; int age = 28;", "Whole-number HR fields."),
                Line("decimal monthlySalary = 55000.00m;", "Exact financial salary with `m` suffix."),
                Line("double rating = 4.8;", "Fractional rating score."),
                Line("char grade = 'A'; bool isActive = true;", "Single grade char + boolean status flag."),
                Line("decimal annualSalary = monthlySalary * 12m;", "Computed annual compensation in exact `decimal`.")
            }),
            ExpectedOutput = "=== Employee Profile ===\nID: 1001 | Name: Rahul Sharma | Age: 28\nMonthly Salary: Rs. 55,000.00\nAnnual Salary: Rs. 6,60,000.00\nRating: 4.8 | Grade: A | Active: True",
            HowItWorksInternally = "Check Solution button real `CSharpAcademy.Runner` ko code bhejkar compile aur execute karta hai — agar culture formatting (`6,60,000.00` vs `660,000.00`) differ kare to standard `:N2` with your locale or `:F2` verify karein!",
            AspNetCoreUsage = "Real HR microservices mein aisa clean DTO model JSON API response ke roop mein Angular dashboard ko serve kiya jaata hai.",
            AspNetCoreCodeExample = """
public sealed record EmployeeProfileSummaryDto(
    int EmployeeId,
    string EmployeeName,
    int Age,
    decimal MonthlySalary,
    decimal AnnualSalary,
    double PerformanceRating,
    char Grade,
    bool IsActive);
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Annual salary mein `double` use karna", "double annual = 55000 * 12;", "decimal annualSalary = monthlySalary * 12m;", "Salary calculations hamesha `decimal` mein rakhein."),
                Mistake("Grade double quotes mein", "char grade = \"A\";", "char grade = 'A';", "`char` single quotes `'A'` maangta hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Note: Indian locale `Rs. 6,60,000.00` vs Invariant `Rs. 660,000.00` — server culture consistent rakhne ke liye `:F2` ya `CultureInfo.InvariantCulture` real APIs mein best hota hai!",
                "Har field ke liye accurate type aur meaningful camelCase name choose karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "7 fields, 6 distinct C# data types!",
                "Annual Salary = `monthlySalary * 12m`.",
                "Module 03 Complete!"
            }),
            Summary = "Shabaash! Module 03 Complete! Ab aap C# ke saare fundamental data types — integer, float, double, decimal, bool, char, string, var, aur value vs reference types — real-world apps mein confidently use kar sakte hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int employeeId = 1001;
        string employeeName = "Rahul Sharma";
        int age = 28;
        decimal monthlySalary = 55000.00m;
        double rating = 4.8;
        char grade = 'A';
        bool isActive = true;
        decimal annualSalary = monthlySalary * 12m;

        Console.WriteLine("=== Employee Profile ===");
        Console.WriteLine($"ID: {employeeId} | Name: {employeeName} | Age: {age}");
        Console.WriteLine($"Monthly Salary: Rs. {monthlySalary:F2}");
        Console.WriteLine($"Annual Salary: Rs. {annualSalary:F2}");
        Console.WriteLine($"Rating: {rating:F1} | Grade: {grade} | Active: {isActive}");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("E-Commerce Annual Subscription Summary", "E-commerce", "Monthly plan fee se annual billing summary.", """
using System;

class Program
{
    static void Main()
    {
        int planId = 9;
        string planName = "Pro Cloud";
        decimal monthlyFee = 499.00m;
        bool autoRenew = true;
        Console.WriteLine($"Plan #{planId} {planName} | Yearly: Rs. {monthlyFee * 12m:F2} | AutoRenew: {autoRenew}");
    }
}
""", "Plan #9 Pro Cloud | Yearly: Rs. 5988.00 | AutoRenew: True", 1),
                Example("Banking Yearly Interest Preview", "Banking", "Principal (`decimal`), Rate (`double`), Active (`bool`).", """
using System;

class Program
{
    static void Main()
    {
        int accountId = 7005;
        decimal balance = 50000.00m;
        decimal yearlyInterest = balance * 0.04m;
        Console.WriteLine($"Account #{accountId} | Yearly Interest: Rs. {yearlyInterest:F2}");
    }
}
""", "Account #7005 | Yearly Interest: Rs. 2000.00", 2),
                Example("Inventory Reorder Valuation (Production Style)", "Inventory", "Multi-type stock status check.", """
using System;

class Program
{
    static void Main()
    {
        string sku = "TAB-10";
        int qty = 20;
        decimal unitPrice = 15000.00m;
        char zone = 'C';
        bool ready = qty > 0;
        Console.WriteLine($"{sku} [Zone {zone}] | Total: Rs. {qty * unitPrice:F2} | Ready: {ready}");
    }
}
""", "TAB-10 [Zone C] | Total: Rs. 300000.00 | Ready: True", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Employee Salary and Profile Summary", "Use accurate data types (`int`, `string`, `decimal`, `double`, `char`, `bool`) to store Rahul Sharma's profile (`1001`, `28`, `55000.00m`, `4.8`, `'A'`, `true`), compute annual salary (`monthlySalary * 12m`), and print exact 5 lines (using `:F2` for locale-independent consistency):\n`=== Employee Profile ===`\n`ID: 1001 | Name: Rahul Sharma | Age: 28`\n`Monthly Salary: Rs. 55000.00`\n`Annual Salary: Rs. 660000.00`\n`Rating: 4.8 | Grade: A | Active: True`", """
using System;

class Program
{
    static void Main()
    {
        // Saare required data types declare karke formatted profile print karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        int employeeId = 1001;
        string employeeName = "Rahul Sharma";
        int age = 28;
        decimal monthlySalary = 55000.00m;
        double rating = 4.8;
        char grade = 'A';
        bool isActive = true;
        decimal annualSalary = monthlySalary * 12m;

        Console.WriteLine("=== Employee Profile ===");
        Console.WriteLine($"ID: {employeeId} | Name: {employeeName} | Age: {age}");
        Console.WriteLine($"Monthly Salary: Rs. {monthlySalary:F2}");
        Console.WriteLine($"Annual Salary: Rs. {annualSalary:F2}");
        Console.WriteLine($"Rating: {rating:F1} | Grade: {grade} | Active: {isActive}");
    }
}
""", "=== Employee Profile ===\nID: 1001 | Name: Rahul Sharma | Age: 28\nMonthly Salary: Rs. 55000.00\nAnnual Salary: Rs. 660000.00\nRating: 4.8 | Grade: A | Active: True", "`:F2` formatting use karein (`Rs. {monthlySalary:F2}`) taaki culture comma mismatch na ho.", 1, 30, DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Employee Profile challenge mein `monthlySalary` aur `annualSalary` ke liye best data type kaunsa hai?", "Financial salary calculations mein exact `decimal` use hota hai.", 1,
                    ("float", false), ("double", false), ("decimal", true), ("int", false)),
                Question("Employee `grade = 'A'` ke liye sahi C# type kaunsa hai?", "Single letter grade ke liye `char` (single quotes) perfect hai.", 2,
                    ("char", true), ("bool", false), ("byte", false), ("decimal", false)),
                Question("Culture-independent 2 decimal output ke liye `N2` aur `F2` mein se kaunsa consistent hai?", "`:F2` without thousands comma culture-independent fixed format deta hai.", 3,
                    ("F2", true), ("N2", false), ("C2", false), ("P0", false))
            }
        }
    };
}
