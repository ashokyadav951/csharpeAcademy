using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

/// <summary>
/// Module 15: C# Classes — Part 1 (Lessons 1–5).
/// Part 1 answer distribution: Pos1=4, Pos2=4, Pos3=4, Pos4=3 (total 15).
/// </summary>
public static class Module15ClassesPart1Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // 1. Introduction to Classes and Objects
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 1,
            Title = "Introduction to Classes and Objects",
            Slug = "csharp-classes-objects-introduction",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Blueprint (`class`) vs real instance (`object`) — real-world modeling se Object-Oriented Programming ki shuruaat.",
            LearningObjectivesJson = Json(new[]
            {
                "Samajhna ki class ek blueprint/template hoti hai aur object uska actual instance.",
                "Real-world entities (Car, Student, Employee, Product) ko data + behavior mein todna.",
                "Ek simple class se multiple independent objects banana."
            }),
            WhatIsConcept = "**Class** ek **blueprint** (naksha) hai jo data (properties) aur behavior (methods) define karti hai. **Object** us blueprint se bana **real runtime instance** hai (`new Car()`).",
            WhyWeNeedIt = "Alag-alag loose variables (`emp1Name`, `emp1Salary`, `emp2Name`, `emp2Salary`) manage karna impossible ho jaata hai! Class related data aur logic ko ek neat unit mein group karti hai.",
            HinglishExplanation = "**Real-Life Analogy:**\n- **Class (`Car`)** = Ghar ya Car ka **design blueprint** (sirf ek baar banta hai).\n- **Objects (`car1`, `car2`)** = Us design se bani **asli cars** — har car ka apna color, speed aur model hota hai!",
            EnglishTechnicalDefinition = "A class is a reference type blueprint defining state (fields/properties) and behavior (methods). An object is a concrete instance allocated from that class at runtime.",
            SyntaxCode = """
class Car
{
    public string Brand = "";
}
Car c1 = new Car();
""",
            BasicExampleCode = """
using System;

class Car
{
    public string Brand = "";
    public int Speed;
}

class Program
{
    static void Main()
    {
        Car car1 = new Car { Brand = "Tata", Speed = 100 };
        Car car2 = new Car { Brand = "Honda", Speed = 120 };
        Console.WriteLine($"{car1.Brand}: {car1.Speed} km/h");
        Console.WriteLine($"{car2.Brand}: {car2.Speed} km/h");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("class Car { ... }", "Blueprint define karta hai: har car mein `Brand` aur `Speed` hoga."),
                Line("Car car1 = new Car ...", "Memory mein pehla independent object banata hai."),
                Line("Car car2 = new Car ...", "Doosra independent object — `car1` se totally separate!")
            }),
            ExpectedOutput = "Tata: 100 km/h\nHonda: 120 km/h",
            HowItWorksInternally = "Classes are reference types: object data managed heap par allocate hota hai aur variable uska reference hold karta hai.",
            AspNetCoreUsage = "Har Entity (`Lesson`, `CourseModule`, `Employee`), DTO, aur Service ASP.NET Core mein ek class hai.",
            AspNetCoreCodeExample = """
public class ProductDto { public int Id { get; set; } public string Name { get; set; } = ""; }
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Class aur object ko same samajhna", "Car.Speed = 100; // CS0120!", "Car c = new Car(); c.Speed = 100;", "Non-static members class par nahi, object instance par access hote hain.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Class names singular PascalCase noun rakhein: `Employee`, `Order`, `Student`."
            }),
            QuickNotesJson = Json(new[]
            {
                "Class = Blueprint; Object = Instance.",
                "Each object keeps its own copy of instance data."
            }),
            Summary = "Classes data + behavior ko reusable blueprints mein organize karti hain jisse multiple independent objects bante hain.",
            StarterPlaygroundCode = """
using System;

class Book
{
    public string Title = "";
}

class Program
{
    static void Main()
    {
        Book b = new Book { Title = "C# Basics" };
        Console.WriteLine(b.Title);
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Two Independent Student Objects", "Student System", "Do objects ke alag marks store aur print karna.", """
using System;

class Student
{
    public string Name = "";
    public int Marks;
}

class Program
{
    static void Main()
    {
        Student s1 = new Student { Name = "Aarav", Marks = 85 };
        Student s2 = new Student { Name = "Diya", Marks = 92 };
        Console.WriteLine($"{s1.Name}={s1.Marks}, {s2.Name}={s2.Marks}");
    }
}
""", "Aarav=85, Diya=92", 1, true),
                Example("Changing One Object Leaves Other Safe", "Independence", "Har object ka state isolated rehta hai.", """
using System;

class Counter { public int Count; }

class Program
{
    static void Main()
    {
        Counter a = new Counter { Count = 10 };
        Counter b = new Counter { Count = 20 };
        a.Count += 5;
        Console.WriteLine($"a={a.Count}, b={b.Count}");
    }
}
""", "a=15, b=20", 2),
                Example("Product Blueprint Example", "E-commerce", "Real-world catalog item class.", """
using System;
using System.Globalization;

class Product
{
    public string Name = "";
    public decimal Price;
}

class Program
{
    static void Main()
    {
        Product p = new Product { Name = "Keyboard", Price = 1299.50m };
        Console.WriteLine($"{p.Name}: {p.Price.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""", "Keyboard: 1299.50", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Create Dog Class & Object",
                    "`Dog` class banayein `public string Name = \"\";` ke saath. Object banakar `Name = \"Buddy\"` set karein aur `Buddy` print karein.",
                    """
using System;

class Dog
{
    // Name field add karein
}

class Program
{
    static void Main()
    {
        // Dog object banayein aur Name print karein
    }
}
""",
                    """
using System;

class Dog
{
    public string Name = "";
}

class Program
{
    static void Main()
    {
        Dog d = new Dog { Name = "Buddy" };
        Console.WriteLine(d.Name);
    }
}
""",
                    "Buddy",
                    "`Dog d = new Dog { Name = \"Buddy\" }; Console.WriteLine(d.Name);` likhein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Class aur Object mein exact relationship kya hai?",
                    "Class blueprint hoti hai aur Object us blueprint se bana concrete instance.",
                    1,
                    ("Class blueprint hai, Object uska instance", true),
                    ("Object blueprint hai, Class uska instance", false),
                    ("Dono ek hi cheez hain", false),
                    ("Object sirf loops mein banta hai", false)),
                Question("C# class ke naming ke liye kaunsi convention standard hai?",
                    "Classes singular PascalCase noun names use karti hain (`Employee`, `Product`).",
                    2,
                    ("camelCase plural", false),
                    ("PascalCase singular noun", true),
                    ("ALL_CAPS", false),
                    ("snake_case", false)),
                Question("Ek hi class se banaye gaye do objects (`a` aur `b`) ka instance data kaisa hota hai?",
                    "Har `new` object apne alag heap state ko maintain karta hai.",
                    3,
                    ("Hamesha merged rehta hai", false),
                    ("Ek badalne par doosra delete hota hai", false),
                    ("Dono independent copies rakhte hain", true),
                    ("Sirf static fields allowed hain", false))
            }
        },

        // ============================================================
        // 2. Creating Classes and Objects
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 2,
            Title = "Creating Classes and Objects",
            Slug = "csharp-creating-classes-objects",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "`new` keyword, object initializer syntax, dot `.` member access, aur target-typed `new()`.",
            LearningObjectivesJson = Json(new[]
            {
                "Classic `new`, target-typed `new()`, aur object initializer syntax likhna.",
                "Dot operator (`.`) se object ke members read/write karna.",
                "Uninitialized reference variable par `NullReferenceException` samajhna."
            }),
            WhatIsConcept = "Object create karne ke liye **`new`** keyword use hota hai (`new Student()`). Uske members dot operator (**`student.Name`**) se access hote hain.",
            WhyWeNeedIt = "Object initializer `{ Name = \"Asha\", Age = 22 }` verbose property-by-property lines ko clean, readable block mein badal deta hai.",
            HinglishExplanation = "**3 Clean Ways:**\n1. Classic: `Student s = new Student();`\n2. Var + new: `var s = new Student();`\n3. Target-typed (C# 9+): `Student s = new() { Name = \"Asha\" };`",
            EnglishTechnicalDefinition = "Objects are instantiated using the new operator, optionally populated via object initializers, and accessed through the member access operator (.).",
            SyntaxCode = """
Employee emp = new()
{
    Name = "Rohan",
    Role = "Developer"
};
Console.WriteLine(emp.Name);
""",
            BasicExampleCode = """
using System;

class Laptop
{
    public string Brand = "";
    public int RamGb;
}

class Program
{
    static void Main()
    {
        Laptop l1 = new Laptop();
        l1.Brand = "Dell";
        l1.RamGb = 16;

        Laptop l2 = new() { Brand = "HP", RamGb = 8 };
        Console.WriteLine($"{l1.Brand} {l1.RamGb}GB | {l2.Brand} {l2.RamGb}GB");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("Laptop l1 = new Laptop();", "Pehle empty object banaya, phir `.` operator se fields set kiye."),
                Line("Laptop l2 = new() { ... };", "Modern C# 9+ target-typed `new()` with object initializer.")
            }),
            ExpectedOutput = "Dell 16GB | HP 8GB",
            HowItWorksInternally = "Object initializer internally pehle constructor call karta hai, phir har listed member assign karta hai.",
            AspNetCoreUsage = "Mapping EF Core entities to DTOs mein object initializers har controller/service mein use hote hain.",
            AspNetCoreCodeExample = """
return new UserDto { Id = user.Id, Email = user.Email };
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("`new` bhool kar `null` object access karna", "Laptop l = null; Console.WriteLine(l.Brand); // NullRef!", "Laptop l = new();", "Dot operator use karne se pehle object instantiated aur non-null hona chahiye.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Related properties populate karne ke liye object initializer syntax prefer karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`new()` infers the class name from the variable type (C# 9+).",
                "Accessing a member on `null` throws `NullReferenceException`."
            }),
            Summary = "`new`, object initializers aur dot `.` operator clean aur readable object creation banate hain.",
            StarterPlaygroundCode = """
using System;

class City { public string Name = ""; }

class Program
{
    static void Main()
    {
        City c = new() { Name = "Jaipur" };
        Console.WriteLine(c.Name);
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Array of Objects", "Collection", "Multiple `Item` objects ko array mein store aur loop karna.", """
using System;

class Item { public string Name = ""; }

class Program
{
    static void Main()
    {
        Item[] items = { new() { Name = "Pen" }, new() { Name = "Book" } };
        foreach (var item in items) Console.WriteLine(item.Name);
    }
}
""", "Pen\nBook", 1, true),
                Example("Target-Typed new()", "Modern C#", "Less repetition with `new()`.", """
using System;

class Order { public int Id; }

class Program
{
    static void Main()
    {
        Order o = new() { Id = 101 };
        Console.WriteLine($"Order #{o.Id}");
    }
}
""", "Order #101", 2),
                Example("Prevent NullReferenceException", "Safety", "Null check before dot access.", """
using System;

class Profile { public string User = ""; }

class Program
{
    static void Main()
    {
        Profile? p = null;
        Console.WriteLine(p != null ? p.User : "No profile");
    }
}
""", "No profile", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Initialize Object With Initializer",
                    "`Phone` class (`Brand`, `StorageGb`) banayein. Object initializer se `\"Pixel\"`, `128` set karke `Pixel 128GB` print karein.",
                    """
using System;

class Phone
{
    public string Brand = "";
    public int StorageGb;
}

class Program
{
    static void Main()
    {
        // Phone object initializer use karein
    }
}
""",
                    """
using System;

class Phone
{
    public string Brand = "";
    public int StorageGb;
}

class Program
{
    static void Main()
    {
        Phone p = new() { Brand = "Pixel", StorageGb = 128 };
        Console.WriteLine($"{p.Brand} {p.StorageGb}GB");
    }
}
""",
                    "Pixel 128GB",
                    "`Phone p = new() { Brand = \"Pixel\", StorageGb = 128 };` likhein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Object create karne ke liye C# mein kaunsa operator use hota hai?",
                    "`new` keyword memory allocate karke object banata hai.",
                    4,
                    ("`create`", false),
                    ("`alloc`", false),
                    ("`build`", false),
                    ("`new`", true)),
                Question("`null` object reference par `.Property` access karne par kaunsa exception aata hai?",
                    "`NullReferenceException` throw hota hai.",
                    1,
                    ("`NullReferenceException`", true),
                    ("`FormatException`", false),
                    ("`OverflowException`", false),
                    ("`DivideByZeroException`", false)),
                Question("C# 9+ mein `Laptop l = new() { Brand = \"Dell\" };` kya use kar raha hai?",
                    "Target-typed `new()` expression variable type se class infer karta hai.",
                    2,
                    ("Dynamic typing", false),
                    ("Target-typed `new()` with object initializer", true),
                    ("Reflection", false),
                    ("Boxing", false))
            }
        },

        // ============================================================
        // 3. Fields and Properties
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 3,
            Title = "Fields and Properties",
            Slug = "csharp-fields-properties",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Private backing fields, `get`/`set` properties, auto-properties (`{ get; set; }`) aur read-only computed properties.",
            LearningObjectivesJson = Json(new[]
            {
                "Fields aur properties ka practical difference samajhna.",
                "Auto-properties aur computed expression-bodied properties likhna.",
                "`private set` se controlled read-only exposure banana."
            }),
            WhatIsConcept = "**Field** class ke andar raw variable hota hai (usually `private`). **Property** us data ka controlled public gateway hoti hai using **`get`** aur **`set`** accessors!",
            WhyWeNeedIt = "Public raw fields par koi bhi `emp.Salary = -99999;` set kar sakta hai. Properties aapko validation, read-only access aur future changes (bina callers todne ke) deti hain.",
            HinglishExplanation = "**Standard C# Rule:**\n- Fields: **`private`** (camelCase or `_camelCase`)\n- Properties: **`public`** (PascalCase)\n- Simple data ho → **Auto-property**: `public string Name { get; set; } = \"\";`\n- Calculated data ho → **Read-only computed**: `public string FullName => $\"{First} {Last}\";`",
            EnglishTechnicalDefinition = "Fields store internal object state, while properties expose controlled access via get and set accessors—including auto-implemented and computed read-only forms.",
            SyntaxCode = """
public string Name { get; set; } = "";
public int Age { get; private set; }
public string Label => $"{Name} ({Age})";
""",
            BasicExampleCode = """
using System;

class Person
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string FullName => $"{FirstName} {LastName}";
}

class Program
{
    static void Main()
    {
        var p = new Person { FirstName = "Aarav", LastName = "Sharma" };
        Console.WriteLine(p.FullName);
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("{ get; set; }", "Compiler internally hidden private backing field bana deta hai."),
                Line("FullName => ...", "Computed read-only property — value har access par calculate hoti hai.")
            }),
            ExpectedOutput = "Aarav Sharma",
            HowItWorksInternally = "IL level par properties `get_PropName()` aur `set_PropName(value)` methods ban jaate hain.",
            AspNetCoreUsage = "EF Core entities, JSON serialization (System.Text.Json) aur model binding **properties** par kaam karte hain, public fields par nahi!",
            AspNetCoreCodeExample = """
public class LoginRequest { public string Email { get; set; } = ""; }
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("DTO/Model mein properties ke bajay public fields likhna", "public string Email; // skipped by System.Text.Json default!", "public string Email { get; set; } = \"\";", "API models aur entities mein hamesha public properties use karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Default auto-properties `{ get; set; }` use karein; validation chahiye to backing field add karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "JSON serialization & EF Core expect public properties, not fields.",
                "`{ get; private set; }` allows reading outside but writing only inside the class."
            }),
            Summary = "Properties C# data modeling ka standard aur safe tareeqa hain — clean auto-properties se validation-backed accessors tak.",
            StarterPlaygroundCode = """
using System;

class Box
{
    public int Width { get; set; }
    public int Height { get; set; }
    public int Area => Width * Height;
}

class Program
{
    static void Main()
    {
        var b = new Box { Width = 4, Height = 5 };
        Console.WriteLine(b.Area);
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Auto-Property With Default Value", "Config", "Sensible default property initialization.", """
using System;

class Settings
{
    public string Theme { get; set; } = "Light";
    public int PageSize { get; set; } = 10;
}

class Program
{
    static void Main()
    {
        var s = new Settings();
        Console.WriteLine($"{s.Theme}, {s.PageSize}");
    }
}
""", "Light, 10", 1, true),
                Example("Read-Only Computed Property", "E-commerce", "Quantity × UnitPrice auto-calculated.", """
using System;
using System.Globalization;

class CartLine
{
    public int Qty { get; set; }
    public decimal Price { get; set; }
    public decimal Subtotal => Qty * Price;
}

class Program
{
    static void Main()
    {
        var line = new CartLine { Qty = 3, Price = 199.50m };
        Console.WriteLine(line.Subtotal.ToString("F2", CultureInfo.InvariantCulture));
    }
}
""", "598.50", 2),
                Example("Private Setter Protection", "Security", "Outside read allowed, outside overwrite blocked.", """
using System;

class Ticket
{
    public string Status { get; private set; } = "Open";
    public void Close() => Status = "Closed";
}

class Program
{
    static void Main()
    {
        var t = new Ticket();
        Console.WriteLine(t.Status);
        t.Close();
        Console.WriteLine(t.Status);
    }
}
""", "Open\nClosed", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Rectangle With Computed Area",
                    "`Rectangle` class mein `Width`, `Height` auto-properties (`int`) aur computed `Area => Width * Height;` banayein. `Width=6, Height=7` ka area print karein.",
                    """
using System;

class Rectangle
{
    // Width, Height aur Area property add karein
}

class Program
{
    static void Main()
    {
        var r = new Rectangle { Width = 6, Height = 7 };
        Console.WriteLine(r.Area);
    }
}
""",
                    """
using System;

class Rectangle
{
    public int Width { get; set; }
    public int Height { get; set; }
    public int Area => Width * Height;
}

class Program
{
    static void Main()
    {
        var r = new Rectangle { Width = 6, Height = 7 };
        Console.WriteLine(r.Area);
    }
}
""",
                    "42",
                    "`public int Area => Width * Height;` expression-bodied property use karein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("ASP.NET Core JSON binding aur EF Core entities ke liye fields ke bajay kya use karna standard hai?",
                    "Public properties (`{ get; set; }`) serialization aur change tracking ke liye standard hain.",
                    3,
                    ("Public fields", false),
                    ("Private constants", false),
                    ("Public properties (`{ get; set; }`)", true),
                    ("Static structs", false)),
                Question("`public string Status { get; private set; }` ka kya matlab hai?",
                    "Property bahar se read ho sakti hai par sirf class ke andar se modify ki ja sakti hai.",
                    4,
                    ("Bahar se read bhi nahi ho sakti", false),
                    ("Har koi modify kar sakta hai", false),
                    ("Sirf static methods read kar sakti hain", false),
                    ("Bahar se read-only, andar se writable", true)),
                Question("Compiled IL level par C# properties kya ban jaate hain?",
                    "Har property `get_` aur `set_` accessor methods mein compile hoti hai.",
                    1,
                    ("`get_` aur `set_` methods", true),
                    ("Global variables", false),
                    ("Enums", false),
                    ("Preprocessor macros", false))
            }
        },

        // ============================================================
        // 4. Methods Inside Classes
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 4,
            Title = "Methods Inside Classes",
            Slug = "csharp-methods-inside-classes",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Object ke apna state par kaam karne wale instance methods — domain behavior encapsulate karna.",
            LearningObjectivesJson = Json(new[]
            {
                "Instance methods ke andar class properties/fields directly access karna.",
                "State-changing methods (`Deposit`, `Withdraw`) mein guard validation lagana.",
                "Formatting/display methods (`GetSummary`, `Display`) likhna."
            }),
            WhatIsConcept = "Class sirf data bag nahi hoti — **instance methods** object ko smart behavior dete hain jo usi object ke apne data par operate karta hai (`account.Deposit(500)`).",
            WhyWeNeedIt = "Business rules (jaise `Withdraw` balance se zyada na ho sake) agar class method mein hon, to har caller ko woh rule dobara yaad nahi rakhna padta.",
            HinglishExplanation = "**Rich Object Design:**\n- Data: `Balance`\n- Behavior: `Deposit(amount)`, `Withdraw(amount)`, `ShowBalance()`\nSab rules ek hi jagah (`BankAccount` class) ke andar safely rehte hain!",
            EnglishTechnicalDefinition = "Instance methods defined inside a class encapsulate object behavior and directly read or mutate that specific instance's fields and properties.",
            SyntaxCode = """
class BankAccount
{
    public decimal Balance { get; private set; }
    public void Deposit(decimal amount) { if (amount > 0) Balance += amount; }
}
""",
            BasicExampleCode = """
using System;
using System.Globalization;

class BankAccount
{
    public string Owner { get; set; } = "";
    public decimal Balance { get; private set; }

    public void Deposit(decimal amount)
    {
        if (amount > 0) Balance += amount;
    }

    public bool Withdraw(decimal amount)
    {
        if (amount <= 0 || amount > Balance) return false;
        Balance -= amount;
        return true;
    }

    public void PrintBalance()
        => Console.WriteLine($"{Owner}: {Balance.ToString("F2", CultureInfo.InvariantCulture)}");
}

class Program
{
    static void Main()
    {
        var acc = new BankAccount { Owner = "Neha" };
        acc.Deposit(1000m);
        Console.WriteLine($"Withdraw 400: {acc.Withdraw(400m)}");
        Console.WriteLine($"Withdraw 900: {acc.Withdraw(900m)}");
        acc.PrintBalance();
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("if (amount <= 0 || amount > Balance) return false;", "Invalid ya insufficient withdrawal safely reject karta hai."),
                Line("acc.PrintBalance();", "Object apna state khud format karke dikhata hai.")
            }),
            ExpectedOutput = "Withdraw 400: True\nWithdraw 900: False\nNeha: 600.00",
            HowItWorksInternally = "Compiler passes the target object reference as hidden `this` argument so methods mutate the exact object called upon.",
            AspNetCoreUsage = "Rich domain entities (`order.Cancel()`, `invoice.MarkPaid()`) keep invariants consistent across services.",
            AspNetCoreCodeExample = """
order.AddItem(product, quantity);
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Class method ke andar validation bhool kar raw balance ghatana", "public void Withdraw(decimal a) => Balance -= a;", "if (a > 0 && a <= Balance) Balance -= a;", "Domain invariants hamesha method ke andar enforce karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Methods ko clear domain verbs dein: `Deposit`, `Approve`, `Promote`."
            }),
            QuickNotesJson = Json(new[]
            {
                "Instance methods bundle business rules right next to the data they protect.",
                "Use `private set` + domain methods for safe state transitions."
            }),
            Summary = "Methods inside classes passive data structures ko safe, self-validating domain objects mein badal dete hain.",
            StarterPlaygroundCode = """
using System;

class Lamp
{
    public bool IsOn { get; private set; }
    public void Toggle() => IsOn = !IsOn;
}

class Program
{
    static void Main() { var l = new Lamp(); l.Toggle(); Console.WriteLine(l.IsOn); }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Student Pass/Fail Method", "Education", "Marks ke basis par object khud pass status batata hai.", """
using System;

class Student
{
    public string Name { get; set; } = "";
    public int Marks { get; set; }
    public bool HasPassed() => Marks >= 40;
}

class Program
{
    static void Main()
    {
        var s = new Student { Name = "Kabir", Marks = 68 };
        Console.WriteLine($"{s.Name} passed: {s.HasPassed()}");
    }
}
""", "Kabir passed: True", 1, true),
                Example("Employee Annual Salary", "HR", "Monthly salary se annual calculation method.", """
using System;
using System.Globalization;

class Worker
{
    public decimal MonthlySalary { get; set; }
    public decimal AnnualSalary() => MonthlySalary * 12m;
}

class Program
{
    static void Main()
    {
        var w = new Worker { MonthlySalary = 45000m };
        Console.WriteLine(w.AnnualSalary().ToString("F2", CultureInfo.InvariantCulture));
    }
}
""", "540000.00", 2),
                Example("Shopping Cart Item Counter", "E-commerce", "State increment aur summary formatting.", """
using System;

class Cart
{
    public int ItemCount { get; private set; }
    public void AddItems(int qty) { if (qty > 0) ItemCount += qty; }
}

class Program
{
    static void Main()
    {
        var c = new Cart();
        c.AddItems(2);
        c.AddItems(3);
        Console.WriteLine($"Items: {c.ItemCount}");
    }
}
""", "Items: 5", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Add Deposit Method to Wallet",
                    "`Wallet` class mein `public int Balance { get; private set; }`, `Deposit(int amt)` (sirf `amt > 0` par add kare), aur test output `150` print karein.",
                    """
using System;

class Wallet
{
    public int Balance { get; private set; }
    // Deposit method add karein
}

class Program
{
    static void Main()
    {
        var w = new Wallet();
        w.Deposit(150);
        w.Deposit(-20);
        Console.WriteLine(w.Balance);
    }
}
""",
                    """
using System;

class Wallet
{
    public int Balance { get; private set; }
    public void Deposit(int amt)
    {
        if (amt > 0) Balance += amt;
    }
}

class Program
{
    static void Main()
    {
        var w = new Wallet();
        w.Deposit(150);
        w.Deposit(-20);
        Console.WriteLine(w.Balance);
    }
}
""",
                    "150",
                    "`if (amt > 0) Balance += amt;` check lagayein taaki `-20` ignore ho.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`BankAccount` class mein `Withdraw` validation logic kahan rakhna sabse safe hai?",
                    "Encapsulated class method mein rakhne se har caller automatically rule follow karta hai.",
                    2,
                    ("Har call site par alag-alag", false),
                    ("`BankAccount.Withdraw` method ke andar", true),
                    ("Comments mein", false),
                    ("Global variable mein", false)),
                Question("Instance method `acc.Deposit(500)` call karne par class ka `Balance` kiska update hota hai?",
                    "Sirf usi `acc` object instance ka jisse method call hua.",
                    3,
                    ("Saare objects ka", false),
                    ("Static class ka", false),
                    ("Sirf `acc` object instance ka", true),
                    ("Kisi ka nahi", false)),
                Question("`public decimal Balance { get; private set; }` ke saath `Deposit` method combine karne ka fayda kya hai?",
                    "Bahar se accidental negative overwrite block hota hai aur sirf validated methods state badalti hain.",
                    4,
                    ("Code compile nahi hota", false),
                    ("Memory double ho jaati hai", false),
                    ("JSON disable ho jaata hai", false),
                    ("State safe rehta hai aur sirf valid methods modify karti hain", true))
            }
        },

        // ============================================================
        // 5. Constructors
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 5,
            Title = "Constructors",
            Slug = "csharp-constructors",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Object birth par automatic initialization — default vs parameterized constructors.",
            LearningObjectivesJson = Json(new[]
            {
                "Constructors ke 3 strict rules (same name as class, no return type, auto-called on `new`) jaanna.",
                "Default aur parameterized constructors likhna.",
                "Samajhna ki custom constructor likhne ke baad implicit default constructor vanish ho jaata hai."
            }),
            WhatIsConcept = "**Constructor** ek special method hai jiska naam **exact class name** hota hai, **koi return type nahi** (na `void` bhi nahi!), aur jo `new ClassName()` par **automatically run** hota hai.",
            WhyWeNeedIt = "Constructors guarantee karte hain ki koi bhi object half-initialized ya invalid state (`Name = \"\"`, `Id = 0`) mein create na ho!",
            HinglishExplanation = "**3 Golden Rules:**\n1. Naam = exact class name (`public Student(...)`)\n2. Return type = **NONE** (likhna syntax error hai!)\n3. **Gotcha:** Jaise hi aap ek parameterized constructor likhte ho, C# automatic empty `new Student()` band kar deta hai (agar chahiye to khud likho)!",
            EnglishTechnicalDefinition = "A constructor is a special member invoked automatically upon object instantiation to initialize its state. Defining any explicit constructor suppresses the compiler-generated parameterless constructor.",
            SyntaxCode = """
class Student
{
    public string Name { get; }
    public Student(string name)
    {
        Name = name;
    }
}
""",
            BasicExampleCode = """
using System;

class Student
{
    public string Name { get; }
    public int RollNo { get; }

    public Student(string name, int rollNo)
    {
        Name = name;
        RollNo = rollNo;
    }
}

class Program
{
    static void Main()
    {
        var s = new Student("Meera", 12);
        Console.WriteLine($"#{s.RollNo} {s.Name}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("public Student(string name, int rollNo)", "Return type nahi hai; exact class name `Student`."),
                Line("public string Name { get; }", "Read-only auto-property sirf constructor ke andar assign ho sakti hai!")
            }),
            ExpectedOutput = "#12 Meera",
            HowItWorksInternally = "Memory allocation ke turant baad CLR `.ctor` method call karta hai before returning the object reference.",
            AspNetCoreUsage = "Constructor Dependency Injection (`public OrdersController(IOrderService service)`) poora ASP.NET Core architecture power karta hai!",
            AspNetCoreCodeExample = """
public class EmployeeService(AppDbContext db) { }
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Constructor mein `void` return type likhna", "public void Student() { } // normal method, NOT a constructor!", "public Student() { }", "Constructor mein kabhi `void` ya koi return type nahi likhte.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Required dependencies aur mandatory fields ko constructor parameters mein enforce karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Constructors have NO return type (not even `void`).",
                "Adding a parameterized constructor removes the implicit parameterless constructor."
            }),
            Summary = "Constructors har object ko creation moment par hi valid, complete aur consistent state dete hain.",
            StarterPlaygroundCode = """
using System;

class User
{
    public string Name { get; }
    public User(string name) => Name = name;
}

class Program
{
    static void Main() => Console.WriteLine(new User("Raj").Name);
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Default Constructor Message", "Lifecycle", "Parameterless constructor `new` par auto-run hota hai.", """
using System;

class Logger
{
    public Logger() => Console.WriteLine("Logger ready");
}

class Program
{
    static void Main()
    {
        var log = new Logger();
    }
}
""", "Logger ready", 1, true),
                Example("Constructor Validation", "Safety", "Negative price pass karne par safe fallback/guard.", """
using System;
using System.Globalization;

class Item
{
    public decimal Price { get; }
    public Item(decimal price) => Price = price < 0 ? 0 : price;
}

class Program
{
    static void Main()
    {
        var i = new Item(-50m);
        Console.WriteLine(i.Price.ToString("F2", CultureInfo.InvariantCulture));
    }
}
""", "0.00", 2),
                Example("Keep Both Default and Parameterized", "Flexibility", "Explicit empty ctor + parameterized ctor dono provide karna.", """
using System;

class Tag
{
    public string Text { get; }
    public Tag() => Text = "Default";
    public Tag(string text) => Text = text;
}

class Program
{
    static void Main()
    {
        Console.WriteLine(new Tag().Text);
        Console.WriteLine(new Tag("Beta").Text);
    }
}
""", "Default\nBeta", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Create Book Parameterized Constructor",
                    "`Book` class banayein read-only `Title` aur `Pages` properties ke saath, constructor se initialize karein aur `Clean Code (464p)` print karein.",
                    """
using System;

class Book
{
    public string Title { get; }
    public int Pages { get; }
    // Constructor yahan likhein
}

class Program
{
    static void Main()
    {
        var b = new Book("Clean Code", 464);
        Console.WriteLine($"{b.Title} ({b.Pages}p)");
    }
}
""",
                    """
using System;

class Book
{
    public string Title { get; }
    public int Pages { get; }

    public Book(string title, int pages)
    {
        Title = title;
        Pages = pages;
    }
}

class Program
{
    static void Main()
    {
        var b = new Book("Clean Code", 464);
        Console.WriteLine($"{b.Title} ({b.Pages}p)");
    }
}
""",
                    "Clean Code (464p)",
                    "`public Book(string title, int pages)` likhein.",
                    1,
                    15,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Constructor ke return type ke baare mein sahi statement kaunsa hai?",
                    "Constructors ka koi return type nahi hota — `void` bhi nahi.",
                    1,
                    ("Constructor ka koi return type nahi hota", true),
                    ("Hamesha `void` likhna padta hai", false),
                    ("Hamesha `bool` return karta hai", false),
                    ("Hamesha `string` return karta hai", false)),
                Question("Jab aap ek parameterized constructor likh dete hain, implicit empty constructor ke saath kya hota hai?",
                    "Compiler auto-generated parameterless constructor banana band kar deta hai.",
                    2,
                    ("Automatic duplicate banta hai", false),
                    ("Compiler implicit default constructor nahi banata", true),
                    ("Class abstract ban jaati hai", false),
                    ("Static ban jaata hai", false)),
                Question("ASP.NET Core mein controllers apni services (e.g., `IOrderService`) kahan receive karte hain?",
                    "Constructor Dependency Injection standard .NET pattern hai.",
                    3,
                    ("Destructor mein", false),
                    ("Global array mein", false),
                    ("Constructor parameters mein", true),
                    ("`try-catch` block mein", false))
            }
        }
    };
}
