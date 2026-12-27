using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

/// <summary>
/// Module 05: C# Operators (11 complete Hinglish lessons).
/// Idempotence is enforced by DatabaseInitializer using unique Lesson.Slug values.
/// Each lesson has 3 runnable examples (33 total), 1 graded exercise (11 total),
/// and 3 quiz questions with 4 options each and balanced correct answers (33 Q / 132 options).
/// </summary>
public static class Module05OperatorsSeeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // 1. Introduction to C# Operators
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 1,
            Title = "Introduction to C# Operators",
            Slug = "csharp-operators-introduction",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 14,
            ShortSummary = "Operators values aur variables par calculations, comparisons aur logical decisions perform karte hain.",
            LearningObjectivesJson = Json(new[]
            {
                "Samajhna ki operator aur operand mein kya difference hai.",
                "C# ke main operator categories (arithmetic, assignment, comparison, logical, bitwise, ternary, null) pehchanna.",
                "Simple expressions likhkar actual console output verify karna."
            }),
            WhatIsConcept = "**Operator** ek symbol ya keyword hai jo **operands** (values/variables) par koi operation perform karta hai. Jaise `a + b` mein `+` operator hai aur `a`, `b` operands hain.",
            WhyWeNeedIt = "Real apps mein bill totals calculate karna, user age check karna, stock update karna aur access permissions combine karna sab operators ke through hota hai.",
            HinglishExplanation = "Sochiye calculator ke buttons (`+`, `-`, `*`, `/`) — woh buttons **operators** hain aur jo numbers aap daalte ho woh **operands** hain!\n\nC# mein operators ke **main groups**:\n- **Arithmetic**: `+`, `-`, `*`, `/`, `%`\n- **Assignment**: `=`, `+=`, `-=`, `*=`, `/=`, `%=`\n- **Comparison**: `==`, `!=`, `>`, `<`, `>=`, `<=`\n- **Logical**: `&&`, `||`, `!`\n- **Increment/Decrement**: `++`, `--`\n- **Bitwise**: `&`, `|`, `^`, `~`, `<<`, `>>`\n- **Ternary & Null**: `?:`, `??`, `??=`, `?.`",
            EnglishTechnicalDefinition = "An operator in C# is a language symbol or keyword that performs an operation on one or more operands and produces a typed result value according to operator overload and numeric promotion rules.",
            SyntaxCode = """
int total = price + tax;
bool isAdult = age >= 18;
bool canLogin = isActive && hasPassword;
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int price = 500;
        int tax = 50;
        int total = price + tax;
        Console.WriteLine(total);
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int price = 500; int tax = 50;", "Do integer operands declared hain."),
                Line("int total = price + tax;", "`+` operator dono operands ko add karke `550` produce karta hai."),
                Line("Console.WriteLine(total);", "Calculated total console par print hota hai.")
            }),
            ExpectedOutput = "550",
            HowItWorksInternally = "Compiler operands ke types check karta hai, applicable operator overload ya numeric promotion choose karta hai, aur expression ka exact result type compile-time par fix karta hai.",
            AspNetCoreUsage = "Business rules, invoice totals, LINQ filters aur authorization checks har ASP.NET Core service mein operators se likhe jaate hain.",
            AspNetCoreCodeExample = """
bool canAccess = employee.IsActive && employee.Role == "Admin";
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Comparison ki jagah assignment (`=`)", "if (role = \"Admin\") { }", "if (role == \"Admin\") { }", "`=` value assign karta hai; equality check karne ke liye `==` use karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Complex expressions ko named variables aur parentheses se readable banayein.",
                "Har expression ka result type aur boundary values check karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Operator = action symbol; Operands = input values.",
                "Arithmetic returns numbers; Comparison/Logical return `bool`."
            }),
            Summary = "Operators expressions aur business logic ke building blocks hain jo calculations, comparisons aur decisions drive karte hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int price = 500;
        int tax = 50;
        int total = price + tax;
        Console.WriteLine(total);
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Addition Basics", "E-commerce", "Two values ko `+` operator se add karna.", """
using System;

class Program
{
    static void Main()
    {
        int total = 10 + 5;
        Console.WriteLine(total);
    }
}
""", "15", 1),
                Example("Comparison Basics", "Employee Management", "Age eligibility `>=` comparison se check karna.", """
using System;

class Program
{
    static void Main()
    {
        int age = 20;
        Console.WriteLine(age >= 18);
    }
}
""", "True", 2, true),
                Example("Logical Basics", "Authentication", "Active aur verified flags ko `&&` se combine karna.", """
using System;

class Program
{
    static void Main()
    {
        bool active = true;
        bool verified = false;
        Console.WriteLine(active && verified);
    }
}
""", "False", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Calculate Order Total", "Price `750` aur delivery charge `50` add karke final amount print karein.", """
using System;

class Program
{
    static void Main()
    {
        int price = 750;
        int delivery = 50;
        // total calculate aur print karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        int price = 750;
        int delivery = 50;
        int total = price + delivery;
        Console.WriteLine(total);
    }
}
""", "800", "Addition operator `+` use karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Operator kya karta hai?", "Operator operands par calculation, comparison ya logical operation perform karta hai.", 1,
                    ("Variable declare karta hai", false), ("Operation perform karta hai", true), ("Class create karta hai", false), ("Loop repeat karta hai", false)),
                Question("`a + b` mein operands kaun hain?", "`a` aur `b` values operands hain; `+` operator hai.", 2,
                    ("+ only", false), ("a only", false), ("a aur b", true), ("b only", false)),
                Question("Boolean comparison ka result type kya hota hai?", "Comparison hamesha `bool` (`true` ya `false`) return karta hai.", 3,
                    ("int", false), ("string", false), ("decimal", false), ("bool", true))
            }
        },

        // ============================================================
        // 2. Arithmetic Operators
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 2,
            Title = "Arithmetic Operators",
            Slug = "csharp-arithmetic-operators",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Addition (`+`), subtraction (`-`), multiplication (`*`), division (`/`) aur remainder (`%`) calculations.",
            LearningObjectivesJson = Json(new[]
            {
                "5 arithmetic operators (`+`, `-`, `*`, `/`, `%`) accurately use karna.",
                "Integer division truncation (`9 / 2 == 4`) aur decimal math samajhna.",
                "Remainder operator `%` ko even/odd aur batch checks mein apply karna."
            }),
            WhatIsConcept = "**Arithmetic operators** numeric operands par basic mathematical operations perform karte hain: `+`, `-`, `*`, `/`, aur `%` (modulo/remainder).",
            WhyWeNeedIt = "Shopping cart total, salary calculation, GST tax, discount aur remaining stock batches sab arithmetic operators se compute hote hain.",
            HinglishExplanation = "**5 Arithmetic Operators:**\n- `+` Addition (`10 + 3 = 13`)\n- `-` Subtraction (`10 - 3 = 7`)\n- `*` Multiplication (`10 * 3 = 30`)\n- `/` Division (`9 / 2 = 4` for `int`, `9.0 / 2 = 4.5` for `double`!)\n- `%` Remainder/Modulo (`10 % 3 = 1` — even/odd check: `n % 2 == 0`!)\n\n**Golden Warning:** Financial calculations (price/salary/tax) mein **`decimal`** use karein aur divide karne se pehle denominator `0` check karein taaki `DivideByZeroException` na aaye!",
            EnglishTechnicalDefinition = "Arithmetic operators (`+`, `-`, `*`, `/`, `%`) execute numeric math. When both operands of `/` are integral, C# performs truncating integer division. `%` returns the division remainder.",
            SyntaxCode = """
+  -  *  /  %
int remainder = 10 % 3; // 1
decimal payable = price - discount;
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        decimal price = 1200m;
        decimal discount = 200m;
        decimal payable = price - discount;
        Console.WriteLine(payable);
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("decimal price = 1200m; decimal discount = 200m;", "Money values exact `decimal` type mein rakhi hain."),
                Line("decimal payable = price - discount;", "`-` operator final bill `1000` compute karta hai."),
                Line("Console.WriteLine(payable);", "`1000` print hota hai.")
            }),
            ExpectedOutput = "1000",
            HowItWorksInternally = "Compiler numeric promotions apply karta hai. Integral division mein quotient truncate toward zero hota hai; integer division by `0` `DivideByZeroException` throw karta hai.",
            AspNetCoreUsage = "Invoice totals, tax, discounts aur pagination formulas (`(total + pageSize - 1) / pageSize`) mein arithmetic operators standard hain.",
            AspNetCoreCodeExample = """
decimal payable = order.Subtotal + order.Tax - order.Discount;
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Integer division ko decimal result samajhna", "double result = 9 / 2; // 4.0!", "double result = 9.0 / 2; // 4.5", "Dono operands `int` hone par C# decimal part kaat deta hai (`4`).")
            }),
            BestPracticesJson = Json(new[]
            {
                "Money calculations ke liye hamesha `decimal` use karein.",
                "Divide karne se pehle denominator zero (`!= 0`) check karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`9 / 2` = `4` (integer division).",
                "`17 % 5` = `2` (remainder)."
            }),
            Summary = "Arithmetic operators numeric business logic compute karte hain — integer division aur money precision ka hamesha dhyan rakhein.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        decimal price = 1200m;
        decimal discount = 200m;
        Console.WriteLine(price - discount);
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Integer Division", "Student Management", "Dono `int` operands hone par fractional part truncate hota hai.", """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(9 / 2);
    }
}
""", "4", 1),
                Example("Remainder Check", "Inventory", "`%` operator se remaining loose items nikalna.", """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(17 % 5);
    }
}
""", "2", 2, true),
                Example("Order Amount Calculation", "E-commerce", "Exact `decimal` subtotal + tax computation.", """
using System;

class Program
{
    static void Main()
    {
        decimal total = 100m + 18m * 2;
        Console.WriteLine(total);
    }
}
""", "136", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Shopping Discount Calculator", "Original price `2500` aur discount `350` hai. Final price calculate aur print karein.", """
using System;

class Program
{
    static void Main()
    {
        decimal price = 2500m;
        decimal discount = 350m;
        // final price calculate karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        decimal price = 2500m;
        decimal discount = 350m;
        decimal finalPrice = price - discount;
        Console.WriteLine(finalPrice);
    }
}
""", "2150", "Subtraction operator `-` use karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Remainder operator ka symbol kya hai?", "`%` (modulo) division ka remainder return karta hai.", 1,
                    ("/", false), ("*", false), ("%", true), ("&", false)),
                Question("`int result = 9 / 2;` ka result kya hoga?", "Dono operands `int` hain, isliye integer division `4` deta hai.", 2,
                    ("4", true), ("4.5", false), ("5", false), ("Error", false)),
                Question("Money calculations ke liye kaunsa type prefer karna chahiye?", "`decimal` financial values ke liye exact base-10 precision deta hai.", 3,
                    ("bool", false), ("char", false), ("byte", false), ("decimal", true))
            }
        },

        // ============================================================
        // 3. Assignment Operators
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 3,
            Title = "Assignment Operators",
            Slug = "csharp-assignment-operators",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 12,
            ShortSummary = "Simple `=` aur compound assignment (`+=`, `-=`, `*=`, `/=`, `%=`) se clean variable updates.",
            LearningObjectivesJson = Json(new[]
            {
                "`=` assignment aur `==` comparison ko clearly distinguish karna.",
                "Compound operators (`+=`, `-=`, `*=`, `/=`, `%=`) use karke concise updates likhna.",
                "Inventory stock, wallet balance aur score updates apply karna."
            }),
            WhatIsConcept = "**Assignment operator (`=`)** right-side value ko left-side variable mein store karta hai. **Compound operators** (`+=`, `-=`, `*=`, `/=`, `%=`) calculation aur assignment ek step mein karte hain.",
            WhyWeNeedIt = "Cart quantity, wallet balance, retry counters aur running totals baar-baar update hote hain — `stock -= qty;` `stock = stock - qty;` se zyada concise aur readable hai.",
            HinglishExplanation = "**Shortcut Table:**\n- `x += 5;` → `x = x + 5;`\n- `x -= 3;` → `x = x - 3;`\n- `x *= 4;` → `x = x * 4;`\n- `x /= 2;` → `x = x / 2;`\n- `x %= 3;` → `x = x % 3;`\n\n**Common Confusion:** `=` value **assign** karta hai; `==` do values ko **compare** karta hai!",
            EnglishTechnicalDefinition = "Assignment (`=`) stores a value into a variable. Compound assignment operators (`+=`, `-=`, `*=`, `/=`, `%=`) combine a binary operation and assignment back into the left operand.",
            SyntaxCode = """
=  +=  -=  *=  /=  %=
int score = 10;
score += 5; // 15
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int stock = 20;
        stock -= 3;
        Console.WriteLine(stock);
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int stock = 20;", "Initial inventory count `20` assign hua."),
                Line("stock -= 3;", "3 units deduct hue (`20 - 3 = 17`) aur wapas `stock` mein store hue."),
                Line("Console.WriteLine(stock);", "`17` print hota hai.")
            }),
            ExpectedOutput = "17",
            HowItWorksInternally = "Compound assignment left operand ko **sirf ek baar** evaluate karta hai, binary operation apply karta hai, aur implicitly back-cast karke same variable mein store karta hai.",
            AspNetCoreUsage = "Inventory quantity deduction, retry counters aur running order totals update karne mein compound assignment har backend API mein milta hai.",
            AspNetCoreCodeExample = """
availableStock -= order.Quantity;
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("`=` aur `==` confuse karna", "if (count = 5) { }", "if (count == 5) { }", "Condition mein equality check ke liye hamesha `==` use karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Assignment se pehle variable initialize karein.",
                "Compound updates simple rakhein taaki side-effects clear rahein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`+=` adds and reassigns.",
                "`=` assigns; `==` compares."
            }),
            Summary = "Compound assignment operators variable updates ko concise, clean aur error-resistant banate hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int stock = 20;
        stock -= 3;
        Console.WriteLine(stock);
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Add Reward Points", "E-commerce", "`+=` se loyalty points increment karna.", """
using System;

class Program
{
    static void Main()
    {
        int points = 10;
        points += 5;
        Console.WriteLine(points);
    }
}
""", "15", 1),
                Example("Reduce Stock", "Inventory", "`-=` se shipped units stock se deduct karna.", """
using System;

class Program
{
    static void Main()
    {
        int stock = 12;
        stock -= 4;
        Console.WriteLine(stock);
    }
}
""", "8", 2, true),
                Example("Multiply Box Quantity", "Inventory", "`*=` se total pack count multiply karna.", """
using System;

class Program
{
    static void Main()
    {
        int boxes = 3;
        boxes *= 4;
        Console.WriteLine(boxes);
    }
}
""", "12", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Wallet Balance Update", "Wallet balance `1200` hai. `250` add karke updated balance print karein.", """
using System;

class Program
{
    static void Main()
    {
        int balance = 1200;
        // 250 add karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        int balance = 1200;
        balance += 250;
        Console.WriteLine(balance);
    }
}
""", "1450", "`balance += 250;` compound assignment use karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`x += 3;` kis ke equivalent hai?", "Compound addition existing value mein 3 add karke assign karta hai.", 1,
                    ("x = 3;", false), ("x = x + 3;", true), ("x == x + 3;", false), ("x + 3 = x;", false)),
                Question("Assignment operator ka symbol kya hai?", "`=` right value ko left variable mein assign karta hai.", 2,
                    ("==", false), (">=", false), ("=", true), ("&&", false)),
                Question("`stock -= 2;` ka kya meaning hai?", "`-=` current value se 2 subtract karke wapas assign karta hai.", 3,
                    ("stock = 2;", false), ("stock == stock - 2;", false), ("stock + 2;", false), ("stock = stock - 2;", true))
            }
        },

        // ============================================================
        // 4. Comparison Operators
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 4,
            Title = "Comparison Operators",
            Slug = "csharp-comparison-operators",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 13,
            ShortSummary = "Values compare karke `bool` (`true`/`false`) result produce karein (`==`, `!=`, `>`, `<`, `>=`, `<=`).",
            LearningObjectivesJson = Json(new[]
            {
                "Saare 6 comparison operators (`==`, `!=`, `>`, `<`, `>=`, `<=`) use karna.",
                "Boundary values (`>= 18`, `<= 10`) accurately test karna.",
                "Floating-point exact equality ka risk samajhna."
            }),
            WhatIsConcept = "**Comparison (Relational) operators** do values compare karte hain aur hamesha **`bool`** (`true` ya `false`) return karte hain.",
            WhyWeNeedIt = "Age eligibility, price filters, minimum stock checks aur login validation sab comparisons par depend karte hain.",
            HinglishExplanation = "**6 Comparison Operators:**\n- `==` Equal to (`8 == 8` → `True`)\n- `!=` Not equal to (`5 != 3` → `True`)\n- `>` Greater than\n- `<` Less than\n- `>=` Greater than or equal to (`age >= 18`)\n- `<=` Less than or equal to (`stock <= 10`)\n\n**Tip:** Boundary values hamesha check karo (`17`, `18`, `19`) — off-by-one bugs yahin pakde jaate hain!",
            EnglishTechnicalDefinition = "Comparison operators evaluate equality (`==`, `!=`) or ordering (`<`, `>`, `<=`, `>=`) between operands and return a `System.Boolean` value.",
            SyntaxCode = """
==  !=  >  <  >=  <=
bool eligible = age >= 18;
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int age = 21;
        Console.WriteLine(age >= 18);
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int age = 21;", "Applicant ki age variable mein store hai."),
                Line("Console.WriteLine(age >= 18);", "`21 >= 18` `True` evaluate hokar print hota hai.")
            }),
            ExpectedOutput = "True",
            HowItWorksInternally = "Compatible operand types par CLR comparison opcodes (`ceq`, `cgt`, `clt`) execute karke boolean result (`1`/`0`) stack par push karta hai.",
            AspNetCoreUsage = "API stock validation, age filters aur LINQ `Where` predicates comparison operators par chalte hain.",
            AspNetCoreCodeExample = """
if (request.Quantity > product.AvailableStock)
    return BadRequest("Insufficient stock.");
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("`=>` (lambda) ko `>=` samajhna", "if (age => 18) { }", "if (age >= 18) { }", "Greater-than-or-equal hamesha `>=` hota hai; `=>` lambda operator hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Boundary values test karein: minimum, equal-to-limit aur just-outside-limit.",
                "Floating-point exact `==` ke bajay tolerance (`Math.Abs(a - b) < epsilon`) use karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Every comparison returns `bool`.",
                "`>=` (comparison) vs `=>` (lambda)."
            }),
            Summary = "Comparison operators conditions, validation guards aur filters ke liye reliable `bool` results dete hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int age = 21;
        Console.WriteLine(age >= 18);
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Not Equal Check", "Authentication", "`!=` se mismatch verify karna.", """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(5 != 3);
    }
}
""", "True", 1),
                Example("Boundary Stock Check", "Inventory", "Exact boundary value `<= 10` reorder check.", """
using System;

class Program
{
    static void Main()
    {
        int stock = 10;
        Console.WriteLine(stock <= 10);
    }
}
""", "True", 2, true),
                Example("Equality Check", "Student Management", "Exact equality `==` test.", """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(8 == 8);
    }
}
""", "True", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Minimum Age Check", "Age `17` hai. Check karein ki applicant `18` ya usse zyada hai ya nahi.", """
using System;

class Program
{
    static void Main()
    {
        int age = 17;
        // comparison karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        int age = 17;
        bool eligible = age >= 18;
        Console.WriteLine(eligible);
    }
}
""", "False", "Greater-than-or-equal operator `>=` use karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Comparison operators ka return type kya hota hai?", "Comparison hamesha `bool` (`true` ya `false`) return karta hai.", 1,
                    ("bool", true), ("int", false), ("string", false), ("void", false)),
                Question("Greater than or equal ka sahi C# symbol kaunsa hai?", "`>=` greater-than-or-equal hai; `=>` lambda arrow hai.", 2,
                    ("=>", false), (">=", true), ("><", false), ("==", false)),
                Question("`!=` operator ka matlab kya hai?", "`!=` inequality check karta hai.", 3,
                    ("Assignment", false), ("Greater than", false), ("Not equal", true), ("Logical AND", false))
            }
        },

        // ============================================================
        // 5. Logical Operators
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 5,
            Title = "Logical Operators",
            Slug = "csharp-logical-operators",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 14,
            ShortSummary = "Multiple Boolean conditions ko `&&` (AND), `||` (OR) aur `!` (NOT) aur short-circuit evaluation se combine karein.",
            LearningObjectivesJson = Json(new[]
            {
                "`&&`, `||`, aur `!` operators combine karna.",
                "Short-circuit evaluation (`&&` stops on `false`, `||` stops on `true`) samajhna.",
                "Role-based access rules safely write karna."
            }),
            WhatIsConcept = "**Logical operators** (`&&`, `||`, `!`) multiple `bool` conditions ko combine ya invert karke ek final boolean decision banate hain.",
            WhyWeNeedIt = "Login access, permissions, checkout validation aur eligibility checks aksar 2–3 conditions ek saath verify karte hain.",
            HinglishExplanation = "**3 Logical Operators:**\n- **`&&` (AND):** `True` sirf jab **DONO** conditions `true` hon.\n- **`||` (OR):** `True` jab **kam se kam EK** condition `true` ho.\n- **`!` (NOT):** Result ulta kar deta hai (`!true` → `False`).\n\n**Short-Circuit Magic:**\n`user != null && user.IsActive` safe hai — agar `user` `null` hua to `&&` right side run hi nahi karta, isliye `NullReferenceException` bach jaata hai!",
            EnglishTechnicalDefinition = "Conditional logical operators `&&` (AND) and `||` (OR) combine boolean operands with short-circuit evaluation, while `!` (NOT) negates a boolean operand.",
            SyntaxCode = """
conditionA && conditionB
conditionA || conditionB
!conditionA
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        bool active = true;
        bool verified = false;
        Console.WriteLine(active && verified);
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("bool active = true; bool verified = false;", "Do independent account flags."),
                Line("Console.WriteLine(active && verified);", "`&&` ke liye dono true chahiye, isliye `False` print hua.")
            }),
            ExpectedOutput = "False",
            HowItWorksInternally = "`&&` left operand `false` hone par right operand skip karta hai; `||` left operand `true` hone par right operand skip karta hai (short-circuit evaluation).",
            AspNetCoreUsage = "Authorization checks aur guard clauses mein multiple flags safely combine hote hain.",
            AspNetCoreCodeExample = """
bool canEdit = user.IsActive && user.Permissions.Contains("Edit");
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Short-circuit `&&` ki jagah `&` use karna", "if (user != null & user.IsActive)", "if (user != null && user.IsActive)", "Single `&` dono sides evaluate karta hai aur `null` par crash ho sakta hai!")
            }),
            BestPracticesJson = Json(new[]
            {
                "Boolean logic ke liye `&&` / `||` use karein (short-circuit safe).",
                "Complex rules ko named variables aur parentheses se todo."
            }),
            QuickNotesJson = Json(new[]
            {
                "`&&` stops on first `false`.",
                "`||` stops on first `true`.",
                "`!` inverts `bool`."
            }),
            Summary = "Logical operators real authorization aur validation rules ko concise, short-circuit-safe aur readable banate hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        bool active = true;
        bool verified = false;
        Console.WriteLine($"AND: {active && verified} | OR: {active || verified}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("OR Verification", "Authentication", "Email OR phone verified hone par login allow.", """
using System;

class Program
{
    static void Main()
    {
        bool email = false, phone = true;
        Console.WriteLine(email || phone);
    }
}
""", "True", 1),
                Example("NOT Blocked Check", "Banking", "`!` se negated `blocked` flag check.", """
using System;

class Program
{
    static void Main()
    {
        bool blocked = false;
        Console.WriteLine(!blocked);
    }
}
""", "True", 2, true),
                Example("AND True Case", "E-commerce", "Dono flags true hone par AND `True` deta hai.", """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(true && true);
    }
}
""", "True", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Employee Access Rule", "Employee `active` hai aur `approvedDepartment` true ho tabhi access `True` hona chahiye.", """
using System;

class Program
{
    static void Main()
    {
        bool active = true;
        bool approvedDepartment = false;
        // rule check karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        bool active = true;
        bool approvedDepartment = false;
        bool canAccess = active && approvedDepartment;
        Console.WriteLine(canAccess);
    }
}
""", "False", "Dono conditions required hain, isliye `&&` use karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Logical AND ka symbol kya hai?", "`&&` short-circuit logical AND hai.", 1,
                    ("||", false), ("&&", true), ("!", false), ("&=", false)),
                Question("`true || false` ka result kya hota hai?", "OR mein ek bhi operand true ho to result `True` hota hai.", 2,
                    ("False", false), ("0", false), ("True", true), ("Compile error", false)),
                Question("`!true` ka result kya hota hai?", "`!` boolean value ko invert karta hai.", 3,
                    ("True", false), ("1", false), ("Null", false), ("False", true))
            }
        },

        // ============================================================
        // 6. Increment and Decrement
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 6,
            Title = "Increment and Decrement",
            Slug = "csharp-increment-decrement",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 12,
            ShortSummary = "`++` aur `--` operators, aur Prefix (`++x`) vs Postfix (`x++`) evaluation order ka clear difference.",
            LearningObjectivesJson = Json(new[]
            {
                "`++` aur `--` se variable ko 1 step adjust karna.",
                "Prefix (`++x` — pehle change, phir use) vs Postfix (`x++` — pehle use, phir change) predict karna.",
                "Readable counter code likhna."
            }),
            WhatIsConcept = "`++` variable ko **1 se badhata** hai aur `--` **1 se ghatata** hai. Prefix (`++x`) aur Postfix (`x++`) ka farak expression return value mein dikhta hai.",
            WhyWeNeedIt = "Loop counters, login retry attempts, sequence numbers aur stock decrements mein bahut common hai.",
            HinglishExplanation = "**Prefix vs Postfix Secret:**\n- **`int y = ++x;`** (Prefix) → Pehle `x` badha (`5 → 6`), phir `y` ko `6` mila! Result: `x=6, y=6`.\n- **`int y = x++;`** (Postfix) → Pehle `y` ko old `x` (`5`) mila, phir `x` badha (`5 → 6`)! Result: `x=6, y=5`.\n\nStandalone line (`count++;`) mein dono ka final result bilkul same hota hai!",
            EnglishTechnicalDefinition = "The unary `++` and `--` operators increment or decrement a numeric variable by 1. Prefix forms evaluate to the updated value; postfix forms evaluate to the original value prior to mutation.",
            SyntaxCode = """
count++;
++count;
count--;
--count;
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int attempts = 2;
        attempts++;
        Console.WriteLine(attempts);
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int attempts = 2;", "Starting retry count."),
                Line("attempts++;", "Value 1 se increase hokar `3` hui."),
                Line("Console.WriteLine(attempts);", "`3` print hota hai.")
            }),
            ExpectedOutput = "3",
            HowItWorksInternally = "Compiler prefix mein increment-then-load emit karta hai, jabki postfix mein load-original-then-increment-and-store emit hota hai.",
            AspNetCoreUsage = "Retry loops, pagination counters aur request attempt trackers mein `retryCount++;` widely used hai.",
            AspNetCoreCodeExample = """
retryCount++;
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("`Console.WriteLine(count++)` se incremented value expect karna", "int c = 5;\nConsole.WriteLine(c++); // prints 5!", "int c = 5;\nc++;\nConsole.WriteLine(c); // prints 6", "Postfix purani value return karta hai; clear readability ke liye separate line use karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Ek hi complex expression mein multiple `++`/`--` avoid karein.",
                "Separate statement (`count++;`) bugs aur confusion zero karta hai."
            }),
            QuickNotesJson = Json(new[]
            {
                "Prefix `++x`: returns NEW value.",
                "Postfix `x++`: returns OLD value."
            }),
            Summary = "Increment aur decrement counters ko clean banate hain — prefix vs postfix difference output-based interview questions mein zaroor poocha jaata hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int a = 5;
        Console.WriteLine($"++a returns {++a}, a is now {a}");
        int b = 5;
        Console.WriteLine($"b++ returns {b++}, b is now {b}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Prefix Increment", "Student Management", "`++x` pehle increment karke `6,6` print karta hai.", """
using System;

class Program
{
    static void Main()
    {
        int x = 5;
        int y = ++x;
        Console.WriteLine($"{x},{y}");
    }
}
""", "6,6", 1),
                Example("Postfix Increment", "Authentication", "`x++` old value `y` ko dekar `6,5` print karta hai.", """
using System;

class Program
{
    static void Main()
    {
        int x = 5;
        int y = x++;
        Console.WriteLine($"{x},{y}");
    }
}
""", "6,5", 2, true),
                Example("Stock Decrement", "Inventory", "`stock--` ek item dispatch ke baad count ghatata hai.", """
using System;

class Program
{
    static void Main()
    {
        int stock = 3;
        stock--;
        Console.WriteLine(stock);
    }
}
""", "2", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Retry Counter", "Attempts `4` hain. Ek attempt increment karke print karein.", """
using System;

class Program
{
    static void Main()
    {
        int attempts = 4;
        // increment karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        int attempts = 4;
        attempts++;
        Console.WriteLine(attempts);
    }
}
""", "5", "Postfix ya prefix `++` use karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`++` operator kya karta hai?", "Increment operator value ko 1 se increase karta hai.", 1,
                    ("Value ko 1 se increase", true), ("Value ko 1 se decrease", false), ("Value ko 2 se multiply", false), ("Value reset", false)),
                Question("`int x = 5; int y = x++;` mein `y` ki value kya hogi?", "Postfix expression purani value (`5`) return karta hai.", 2,
                    ("6", false), ("5", true), ("4", false), ("0", false)),
                Question("`int x = 5; int y = ++x;` mein `y` ki value kya hogi?", "Prefix pehle increment karta hai phir updated value (`6`) return karta hai.", 3,
                    ("5", false), ("4", false), ("6", true), ("0", false))
            }
        },

        // ============================================================
        // 7. Bitwise Operators
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 7,
            Title = "Bitwise Operators",
            Slug = "csharp-bitwise-operators",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 16,
            ShortSummary = "Integers ke binary bits par `&`, `|`, `^`, `~`, `<<`, `>>` operations aur permission flags!",
            LearningObjectivesJson = Json(new[]
            {
                "Binary bit-level operations (`&`, `|`, `^`, `~`, `<<`, `>>`) evaluate karna.",
                "Permission flag masks combine (`|`) aur test (`&`) karna.",
                "Logical `&&`/`||` vs bitwise `&`/`|` confuse na karna."
            }),
            WhatIsConcept = "**Bitwise operators** integers ke individual **binary bits (`0`/`1`)** par directly operations perform karte hain: `&` (AND), `|` (OR), `^` (XOR), `~` (NOT), `<<` (left shift), `>>` (right shift).",
            WhyWeNeedIt = "Compact permission flags (`Read | Write | Delete`), `[Flags]` enums, binary protocols aur high-performance masks mein bitwise operators use hote hain.",
            HinglishExplanation = "**Binary Quick Example (`5 = 0101`, `3 = 0011`):**\n- **`5 & 3`** = `0001` = **`1`** (dono bit `1` hon to `1`)\n- **`5 | 3`** = `0111` = **`7`** (koi bhi bit `1` ho to `1` — flags **combine** karne ke liye!)\n- **`5 ^ 3`** = `0110` = **`6`** (different bits hon to `1`)\n- **`1 << 3`** = `1000` = **`8`** (3 positions left shift = `1 * 2³`!)\n\n**Real Tip:** Permission check `bool canRead = (perms & Read) == Read;` `[Flags]` enums mein bahut clean hai!",
            EnglishTechnicalDefinition = "Bitwise operators manipulate the individual binary bits of integral operands: `&` (AND), `|` (OR), `^` (XOR), `~` (complement), `<<` (left shift), and `>>` (right shift).",
            SyntaxCode = """
&  |  ^  ~  <<  >>
int flags = read | write;
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int read = 1;
        int write = 2;
        int permissions = read | write;
        Console.WriteLine(permissions);
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int read = 1; int write = 2;", "Power-of-2 bit flags (`01` aur `10`)."),
                Line("int permissions = read | write;", "Bitwise OR dono bits set karke `11` (`3`) banata hai."),
                Line("Console.WriteLine(permissions);", "`3` print hota hai.")
            }),
            ExpectedOutput = "3",
            HowItWorksInternally = "CPU ALU direct single-cycle bitwise instructions (`AND`, `OR`, `XOR`, `SHL`, `SHR`) execute karta hai.",
            AspNetCoreUsage = "Role/Permission `[Flags]` enums, feature toggles aur `FileAccess.Read | FileAccess.Write` jaise .NET BCL flags bitwise OR/AND use karte hain.",
            AspNetCoreCodeExample = """
bool canRead = (permissions & readPermission) == readPermission;
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Logical `||` aur bitwise `|` mix karna", "int p = read || write;", "int p = read | write;", "Numbers ke flags combine karne ke liye single `|` lagta hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Raw magic numbers (`1`, `2`, `4`) ke bajay `[Flags]` enum ya named constants use karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`|` combines flags; `&` tests flags.",
                "`1 << n` equals `2^n`."
            }),
            Summary = "Bitwise operators permissions masks aur compact binary flags ko ultra-fast aur clean banate hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int read = 1, write = 2;
        int perms = read | write;
        Console.WriteLine($"Perms: {perms} | HasWrite: {(perms & write) == write}");
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Bitwise AND", "Authentication", "`6 (110) & 3 (011)` common bit check.", """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(6 & 3);
    }
}
""", "2", 1),
                Example("Bitwise XOR", "C# Fundamentals", "`5 (0101) ^ 3 (0011)` = `6 (0110)`.", """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(5 ^ 3);
    }
}
""", "6", 2, true),
                Example("Left Shift", "Inventory", "`1 << 3` shifts bit 3 positions left (`8`).", """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(1 << 3);
    }
}
""", "8", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Permission Flags", "`read = 1` aur `write = 2` flags ko bitwise OR se combine karke print karein.", """
using System;

class Program
{
    static void Main()
    {
        int read = 1;
        int write = 2;
        // combine flags
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        int read = 1;
        int write = 2;
        int permissions = read | write;
        Console.WriteLine(permissions);
    }
}
""", "3", "Bitwise OR `|` se flags combine karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Bitwise OR ka symbol kya hai?", "`|` bitwise OR hai; `||` logical OR hai.", 1,
                    ("||", false), ("|", true), ("&&", false), ("^", false)),
                Question("`5 & 3` ka result kya hota hai?", "`0101 AND 0011 = 0001` (`1`).", 2,
                    ("7", false), ("6", false), ("1", true), ("0", false)),
                Question("`1 << 3` ka result kya hota hai?", "Left shift `1` ko 3 positions shift karke `8` banata hai.", 3,
                    ("3", false), ("4", false), ("6", false), ("8", true))
            }
        },

        // ============================================================
        // 8. Ternary Operator
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 8,
            Title = "Ternary Operator",
            Slug = "csharp-ternary-operator",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 12,
            ShortSummary = "Concise two-way conditional expression `condition ? valueIfTrue : valueIfFalse`.",
            LearningObjectivesJson = Json(new[]
            {
                "Simple `if/else` value selection ko clean `?:` ternary se likhna.",
                "Dono branches ke compatible types rule samajhna.",
                "Nested ternary over-use avoid karna."
            }),
            WhatIsConcept = "**Ternary conditional operator (`?:`)** ek 3-part inline expression hai: `condition ? valueIfTrue : valueIfFalse`.",
            WhyWeNeedIt = "Status labels (`\"Active\"` / `\"Inactive\"`), eligibility flags aur simple discounts ek clean line mein express karne ke liye.",
            HinglishExplanation = "**Syntax:** `string status = age >= 18 ? \"Adult\" : \"Minor\";`\n- `?` ke pehle = **Condition** (`bool`)\n- `?` aur `:` ke beech = **`true` hone par value**\n- `:` ke baad = **`false` hone par value**\n\n**Tip:** Sirf simple two-way choice ke liye ternary use karo! Agar 2 se zyada nested ternaries aa jaayein, to readable `if / else if / else` ya `switch` expression use karo.",
            EnglishTechnicalDefinition = "The conditional operator `?:` evaluates a boolean condition and returns one of two compatible branch expressions, evaluating only the selected branch.",
            SyntaxCode = """
string status = age >= 18 ? "Adult" : "Minor";
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int age = 16;
        string category = age >= 18 ? "Adult" : "Minor";
        Console.WriteLine(category);
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int age = 16;", "Test age value."),
                Line("age >= 18 ? \"Adult\" : \"Minor\"", "`16 >= 18` `false` hai, isliye `\"Minor\"` select hota hai."),
                Line("Console.WriteLine(category);", "`Minor` print hota hai.")
            }),
            ExpectedOutput = "Minor",
            HowItWorksInternally = "Short-circuit selection hota hai — sirf chosen branch evaluate hoti hai.",
            AspNetCoreUsage = "DTO status labels (`\"Active\"` vs `\"Inactive\"`) aur API response summaries mein clean inline mapping.",
            AspNetCoreCodeExample = """
var label = employee.IsActive ? "Active" : "Inactive";
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Deeply nested unreadable ternary", "var s = a ? (b ? \"X\" : \"Y\") : (c ? \"Z\" : \"W\");", "if (a && b) s = \"X\";\nelse s = \"Other\";", "Complex branching ke liye `if/else` ya `switch` expression zyada readable hota hai.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Simple two-way value selections tak ternary ko limit rakhein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`condition ? whenTrue : whenFalse`.",
                "3 operands; only selected branch runs."
            }),
            Summary = "Ternary `?:` crisp two-way value selection ke liye ideal hai — readability maintain karne ke liye nesting avoid karein.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int age = 16;
        string category = age >= 18 ? "Adult" : "Minor";
        Console.WriteLine(category);
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Discount Eligibility Label", "E-commerce", "Minimum order amount check karke label choose karna.", """
using System;

class Program
{
    static void Main()
    {
        int amount = 1200;
        string label = amount >= 1000 ? "Eligible" : "Not eligible";
        Console.WriteLine(label);
    }
}
""", "Eligible", 1),
                Example("Number Sign Label", "Banking", "Transaction amount non-negative ya negative flag.", """
using System;

class Program
{
    static void Main()
    {
        int n = -2;
        string sign = n >= 0 ? "Non-negative" : "Negative";
        Console.WriteLine(sign);
    }
}
""", "Negative", 2, true),
                Example("Stock Status Label", "Inventory", "Zero stock par `Out of stock` return karna.", """
using System;

class Program
{
    static void Main()
    {
        int stock = 0;
        string status = stock > 0 ? "Available" : "Out of stock";
        Console.WriteLine(status);
    }
}
""", "Out of stock", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Pass or Fail Label", "Marks `40` hain. `35` ya usse zyada par `Pass`, otherwise `Fail` print karein.", """
using System;

class Program
{
    static void Main()
    {
        int marks = 40;
        // ternary use karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        int marks = 40;
        string result = marks >= 35 ? "Pass" : "Fail";
        Console.WriteLine(result);
    }
}
""", "Pass", "`condition ? \"Pass\" : \"Fail\"` format use karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Ternary operator ka symbol kya hai?", "Ternary conditional operator `?:` use karta hai.", 1,
                    ("??", false), ("=>", false), ("?:", true), ("::", false)),
                Question("Ternary expression mein kitne operands/parts hote hain?", "Condition + true expression + false expression = 3 parts.", 2,
                    ("3", true), ("2", false), ("1", false), ("4", false)),
                Question("Condition `false` ho to kaunsa branch select hota hai?", "Colon (`:`) ke baad wala false expression evaluate hota hai.", 3,
                    ("True expression", false), ("False expression", true), ("Dono", false), ("Koi nahi", false))
            }
        },

        // ============================================================
        // 9. Operator Precedence and Associativity
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 9,
            Title = "Operator Precedence and Associativity",
            Slug = "csharp-operator-precedence",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 14,
            ShortSummary = "Expressions evaluation priority (`*` before `+`), left/right associativity aur explicit parentheses `()`.",
            LearningObjectivesJson = Json(new[]
            {
                "Predict why `2 + 3 * 4` equals `14` while `(2 + 3) * 4` equals `20`.",
                "Left-to-right (`20 / 5 * 2 = 8`) vs right-to-left (`a = b = 5`) associativity samajhna.",
                "Financial aur eligibility formulas mein parentheses se ambiguity eliminate karna."
            }),
            WhatIsConcept = "**Precedence** batati hai ki kaunsa operator **pehle** evaluate hoga (priority). **Associativity** batati hai ki *equal precedence* wale operators **left-to-right** ya **right-to-left** group honge.",
            WhyWeNeedIt = "Parentheses ke bina tax, discount aur authorization expressions silently galat result de sakte hain!",
            HinglishExplanation = "**Core Priority Order (High → Low):**\n1. `()` Parentheses\n2. `++`, `--`, `!`\n3. `*`, `/`, `%` (Left-to-Right)\n4. `+`, `-` (Left-to-Right)\n5. `<`, `<=`, `>`, `>=`, `==`, `!=`\n6. `&&`, `||`\n7. `?:`, `??`\n8. `=`, `+=`, `-=` (Right-to-Left!)\n\n**Golden Rule:** Business formulas mein hamesha explicit `()` lagao — jaise `subtotal + (subtotal * taxRate) - discount;`!",
            EnglishTechnicalDefinition = "Operator precedence determines binding priority in compound expressions, while associativity determines grouping order among equal-precedence operators. Parentheses explicitly override default precedence.",
            SyntaxCode = """
int result = (2 + 3) * 4; // 20
// Without parentheses: 2 + 3 * 4 == 14
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int result = 2 + 3 * 4;
        Console.WriteLine(result);
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("2 + 3 * 4", "`*` ki priority `+` se zyada hai: `3 * 4 = 12`, phir `2 + 12 = 14`."),
                Line("Console.WriteLine(result);", "`14` print hota hai (NOT `20`!).")
            }),
            ExpectedOutput = "14",
            HowItWorksInternally = "Parser precedence table ke basis par Abstract Syntax Tree (AST) build karta hai — parentheses sub-tree ko highest priority dete hain.",
            AspNetCoreUsage = "Tax, discount aur invoice formulas mein parentheses review errors aur subtle financial bugs rokte hain.",
            AspNetCoreCodeExample = """
decimal payable = subtotal + (subtotal * taxRate) - discount;
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Left-to-right universal assume karna", "int r = 2 + 3 * 4; // expects 20, gets 14!", "int r = (2 + 3) * 4; // 20", "Evaluation order precedence rules follow karta hai, sirf reading direction nahi.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Critical business formulas mein parentheses explicitly add karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`2 + 3 * 4 = 14`; `(2 + 3) * 4 = 20`.",
                "`20 / 5 * 2 = 8` (left-to-right)."
            }),
            Summary = "Precedence aur associativity expression evaluation predict karne ke rules hain — explicit parentheses har code review ko clear banate hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(2 + 3 * 4);
        Console.WriteLine((2 + 3) * 4);
        Console.WriteLine(20 / 5 * 2);
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Default Precedence", "E-commerce", "Multiplication addition se pehle evaluate hoti hai.", """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(2 + 3 * 4);
    }
}
""", "14", 1),
                Example("Parentheses Override", "E-commerce", "Parentheses addition ko pehle force karte hain.", """
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine((2 + 3) * 4);
    }
}
""", "20", 2, true),
                Example("Left-to-Right Associativity", "Student Management", "`/` aur `*` same precedence par left-to-right evaluate hote hain.", """
using System;

class Program
{
    static void Main()
    {
        int value = 20 / 5 * 2;
        Console.WriteLine(value);
    }
}
""", "8", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Order Total Formula", "Subtotal `1000`, tax `18%` (`0.18m`) aur discount `100` hai. Parentheses use karke payable print karein (`:F2`).", """
using System;

class Program
{
    static void Main()
    {
        decimal subtotal = 1000m;
        decimal taxRate = 0.18m;
        decimal discount = 100m;
        // payable calculate aur :F2 format mein print karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        decimal subtotal = 1000m;
        decimal taxRate = 0.18m;
        decimal discount = 100m;
        decimal payable = subtotal + (subtotal * taxRate) - discount;
        Console.WriteLine(payable.ToString("F2"));
    }
}
""", "1080.00", "Tax calculate karke subtotal mein add karein, discount subtract karein, aur `:F2` format use karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Precedence kya decide karti hai?", "Precedence operators ki evaluation priority define karti hai.", 1,
                    ("Variable scope", false), ("Operator evaluation priority", true), ("Class inheritance", false), ("Loop count", false)),
                Question("`2 + 3 * 4` ka result kya hoga?", "Multiplication addition se pehle hoti hai: `2 + 12 = 14`.", 2,
                    ("20", false), ("24", false), ("14", true), ("11", false)),
                Question("Evaluation grouping explicitly change karne ke liye kya use karein?", "Parentheses `()` default precedence override karte hain.", 3,
                    ("Braces {}", false), ("Square brackets []", false), ("Semicolon ;", false), ("Parentheses ()", true))
            }
        },

        // ============================================================
        // 10. Null-Coalescing and Null-Conditional Operators
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 10,
            Title = "Null-Coalescing and Null-Conditional Operators",
            Slug = "csharp-null-operators",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Nullable values ko crash-free handle karne ke liye `??`, `??=` aur `?.` operators.",
            LearningObjectivesJson = Json(new[]
            {
                "`??` (fallback value), `??=` (null-coalescing assignment) aur `?.` (null-conditional access) master karna.",
                "Samajhna ki `??` sirf `null` check karta hai — empty string `\"\"` nahi!",
                "`NullReferenceException` prevent karna optional DTO fields par."
            }),
            WhatIsConcept = "- **`??`** — Left value `null` ho to right fallback value return karta hai.\n- **`??=`** — Variable `null` ho tabhi fallback assign karta hai.\n- **`?.`** — Receiver `null` ho to member access skip karke `null` return karta hai (no crash!).",
            WhyWeNeedIt = "Optional user profiles, nullable config settings aur API responses mein `null` values common hoti hain — ye operators `NullReferenceException` rokte hain.",
            HinglishExplanation = "**3 Super Clean Null Operators:**\n- `string display = userName ?? \"Guest\";` → `null` hua to `\"Guest\"`.\n- `theme ??= \"Light\";` → `theme` `null` hua tabhi `\"Light\"` assign hoga.\n- `int? len = name?.Length;` → `name` `null` hua to crash nahi hoga, `null` return hoga!\n\n**Watch Out:** `\"\" ?? \"Guest\"` **`\"\"`** return karta hai (kyunki empty string `null` nahi hai!). Empty check ke liye `string.IsNullOrWhiteSpace(...)` use karo!",
            EnglishTechnicalDefinition = "`??` returns the right operand when the left operand is `null`. `??=` assigns the right operand only if the left operand is `null`. `?.` short-circuits member access when the receiver is `null`, returning `null`.",
            SyntaxCode = """
string name = input ?? "Unknown";
settings.Theme ??= "Light";
string? city = customer?.Address?.City;
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        string? input = null;
        string display = input ?? "Guest";
        Console.WriteLine(display);
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("string? input = null;", "Nullable string input missing (`null`)."),
                Line("string display = input ?? \"Guest\";", "`input` `null` hai, isliye fallback `\"Guest\"` return hua."),
                Line("Console.WriteLine(display);", "`Guest` print hota hai.")
            }),
            ExpectedOutput = "Guest",
            HowItWorksInternally = "`??` aur `?.` short-circuit evaluation karte hain: right side ya member access tabhi execute hota hai jab required ho.",
            AspNetCoreUsage = "Optional DTO properties, default query params aur configuration values read karte waqt `??` har ASP.NET Core repo mein standard hai.",
            AspNetCoreCodeExample = """
var displayName = request.Name ?? "Anonymous";
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Empty string par `??` se fallback expect karna", "string s = \"\";\nConsole.WriteLine(s ?? \"Guest\"); // prints empty!", "string s = \"\";\nConsole.WriteLine(string.IsNullOrWhiteSpace(s) ? \"Guest\" : s);", "`??` sirf `null` check karta hai, `\"\"` nahi.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Null vs empty string requirements clearly distinguish karein.",
                "Project mein `<Nullable>enable</Nullable>` on rakhein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`??` = fallback; `??=` = assign if null; `?.` = safe access.",
                "`\"\" ?? \"Guest\"` returns `\"\"`."
            }),
            Summary = "Null-coalescing aur null-conditional operators `NullReferenceException` eliminate karke optional data handling ko clean banate hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        string? name = null;
        Console.WriteLine(name ?? "Guest");
        name ??= "Default Learner";
        Console.WriteLine(name);
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Null-Conditional Safe Access", "Authentication", "`name` null hone par `?.Length` crash nahi karta.", """
using System;

class Program
{
    static void Main()
    {
        string? name = null;
        Console.WriteLine(name?.Length ?? 0);
    }
}
""", "0", 1),
                Example("Null-Coalescing Assignment", "Employee Management", "`??=` sirf `null` variable ko default theme assign karta hai.", """
using System;

class Program
{
    static void Main()
    {
        string? theme = null;
        theme ??= "Light";
        Console.WriteLine(theme);
    }
}
""", "Light", 2, true),
                Example("Non-Null Keeps Original", "E-commerce", "Value present hone par right fallback ignore hota hai.", """
using System;

class Program
{
    static void Main()
    {
        string? city = "Bhopal";
        Console.WriteLine(city ?? "Unknown");
    }
}
""", "Bhopal", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Default Display Name", "`string? name = null;` ho to fallback `\"Guest\"` print karein.", """
using System;

class Program
{
    static void Main()
    {
        string? name = null;
        // fallback apply karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        string? name = null;
        string display = name ?? "Guest";
        Console.WriteLine(display);
    }
}
""", "Guest", "Null-coalescing operator `??` use karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("`??` operator kab fallback return karta hai?", "Null-coalescing sirf `null` ko check karta hai (`0`, `false`, `\"\"` nahi).", 1,
                    ("Left operand zero ho", false), ("Left operand null ho", true), ("Left operand false ho", false), ("Har baar", false)),
                Question("`??=` operator kya karta hai?", "`??=` value sirf tab assign karta hai jab left variable `null` ho.", 2,
                    ("Variable ko always overwrite", false), ("Null throw", false), ("Null variable ko fallback assign", true), ("String compare", false)),
                Question("`?.` operator ka purpose kya hai?", "`?.` receiver `null` hone par member access skip karke `null` return karta hai.", 3,
                    ("Arithmetic division", false), ("Bit shifting", false), ("Assignment", false), ("Null-safe member access", true))
            }
        },

        // ============================================================
        // 11. Real-Life Operators Code Challenge – Employee Payroll
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 11,
            Title = "Real-Life Operators Code Challenge: Employee Payroll",
            Slug = "csharp-operators-code-challenge",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 25,
            ShortSummary = "Module 05 Capstone: Arithmetic, comparison, logical aur ternary operators combine karke Employee Payroll aur eligibility calculate karein!",
            LearningObjectivesJson = Json(new[]
            {
                "Arithmetic (`+`, `-`) se exact `decimal` gross & net salary nikalna.",
                "Comparison (`>=`) + Logical (`&&`) se bonus eligibility evaluate karna.",
                "Ternary (`?:`) se concise status label display karna."
            }),
            WhatIsConcept = "Real business systems ek feature mein **multiple operator groups** combine karte hain: Payroll mein **arithmetic**, eligibility rules mein **comparison + logical**, aur display label mein **ternary**!",
            WhyWeNeedIt = "Theory ko real-world backend business logic mein convert karna interviews aur daily software development ka core skill hai.",
            HinglishExplanation = "**Challenge Breakdown:**\n1. `gross = basic + allowance + bonus`\n2. `net = gross - deductions`\n3. `eligible = active && rating >= 4`\n4. `status = eligible ? \"Eligible\" : \"Not eligible\"`\n\nExact decimal accuracy ke liye `m` suffix use karo aur neeche Practice Exercise solve karke real `.NET 8` runner se verify karo!",
            EnglishTechnicalDefinition = "A Module 05 capstone challenge integrating decimal arithmetic, relational comparison, short-circuit logical AND, and conditional ternary operators into a cohesive employee payroll rule engine.",
            SyntaxCode = """
decimal gross = basic + allowance + bonus;
decimal net = gross - deductions;
bool eligible = isActive && rating >= 4;
string status = eligible ? "Eligible" : "Not eligible";
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        decimal basic = 30000m;
        decimal allowance = 5000m;
        decimal bonus = 2000m;
        decimal deductions = 1500m;
        decimal net = basic + allowance + bonus - deductions;
        Console.WriteLine(net);
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("decimal basic = 30000m; ...", "All payroll amounts strictly in `decimal`."),
                Line("decimal net = basic + allowance + bonus - deductions;", "`30000 + 5000 + 2000 - 1500 = 35500`."),
                Line("Console.WriteLine(net);", "`35500` print hota hai.")
            }),
            ExpectedOutput = "35500",
            HowItWorksInternally = "Har sub-expression apne operand types aur operator precedence ke hisaab se evaluate hokar clean typed results (`decimal`, `bool`, `string`) banata hai.",
            AspNetCoreUsage = "Payroll microservices yahi rules calculate karke EF Core se `PayrollRecords` table mein persist karti hain.",
            AspNetCoreCodeExample = """
decimal netSalary = employee.BasicSalary + employee.Allowance + bonus - deductions;
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Payroll money mein `double` use karna", "double net = 30000 + 5000 + 2000 - 1500;", "decimal net = 30000m + 5000m + 2000m - 1500m;", "Financial calculations mein hamesha `decimal` use karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Complex business rules ko intermediate named variables (`gross`, `net`, `eligible`) mein tod kar likhein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Combines Arithmetic + Comparison + Logical + Ternary.",
                "Module 05 complete!"
            }),
            Summary = "Congratulations! Module 05 complete — aapne C# ke saare essential operators real-world Employee Payroll workflow mein master kar liye!",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        decimal basic = 30000m;
        decimal allowance = 5000m;
        decimal bonus = 2000m;
        decimal deductions = 1500m;
        bool active = true;
        int rating = 4;

        decimal net = basic + allowance + bonus - deductions;
        bool eligible = active && rating >= 4;
        string status = eligible ? "Eligible" : "Not eligible";

        Console.WriteLine($"Net Salary: {net}");
        Console.WriteLine(status);
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Net Salary Formula", "Employee Management", "Gross aur deductions se net pay nikalna.", """
using System;

class Program
{
    static void Main()
    {
        decimal net = 30000m + 5000m + 2000m - 1500m;
        Console.WriteLine(net);
    }
}
""", "35500", 1),
                Example("Bonus Eligibility Rule", "Employee Management", "Active aur performance rating check `&&` ke saath.", """
using System;

class Program
{
    static void Main()
    {
        bool active = true;
        int rating = 4;
        Console.WriteLine(active && rating >= 4);
    }
}
""", "True", 2, true),
                Example("Eligibility Status Label", "Banking", "Ternary operator se clear display string.", """
using System;

class Program
{
    static void Main()
    {
        bool eligible = false;
        Console.WriteLine(eligible ? "Eligible" : "Not eligible");
    }
}
""", "Not eligible", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Employee Payroll Calculator", "Basic salary `30000`, allowance `5000`, bonus `2000`, deductions `1500`, `active = true`, `rating = 4`. Exact print karein:\n`Net Salary: 35500`\n`Eligible`", """
using System;

class Program
{
    static void Main()
    {
        decimal basic = 30000m;
        decimal allowance = 5000m;
        decimal bonus = 2000m;
        decimal deductions = 1500m;
        bool active = true;
        int rating = 4;
        // net salary aur eligibility print karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        decimal basic = 30000m;
        decimal allowance = 5000m;
        decimal bonus = 2000m;
        decimal deductions = 1500m;
        bool active = true;
        int rating = 4;

        decimal net = basic + allowance + bonus - deductions;
        bool eligible = active && rating >= 4;
        string status = eligible ? "Eligible" : "Not eligible";

        Console.WriteLine($"Net Salary: {net}");
        Console.WriteLine(status);
    }
}
""", "Net Salary: 35500\nEligible", "Arithmetic se `net`, `&&` se `eligible`, aur `?:` se label banayein.", 1, 25)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Payroll money calculations ke liye recommended C# type kaunsa hai?", "`decimal` financial decimal calculations ke liye best precision deta hai.", 1,
                    ("double", false), ("bool", false), ("decimal", true), ("char", false)),
                Question("`active && rating >= 4` kab `true` hoga?", "AND ke dono conditions (`active == true` AND `rating >= 4`) true hone chahiye.", 2,
                    ("Active true aur rating at least 4", true), ("Active false", false), ("Rating 0", false), ("Always true", false)),
                Question("Eligibility label choose karne ke liye concise operator kaunsa hai?", "Ternary `?:` condition ke basis par one of two values select karta hai.", 3,
                    ("Bitwise ^", false), ("Modulo %", false), ("Shift <<", false), ("Ternary ?:", true))
            }
        }
    };
}
