using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

public static class Module02VariablesPart2Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // LESSON 5: Identifiers
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 5,
            Title = "Identifiers",
            Slug = "csharp-identifiers",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 12,
            ShortSummary = "Variables, classes aur methods ke valid naam rakhne ke C# rules, reserved keywords aur naming conventions.",
            LearningObjectivesJson = Json(new[]
            {
                "Valid vs invalid C# identifiers ke saare syntax rules jaanna.",
                "Reserved keywords (`class`, `int`, `return`) aur `@` verbatim identifier samajhna.",
                "Industry standard naming conventions (`camelCase`, `PascalCase`, `_field`) apply karna."
            }),
            WhatIsConcept = "**Identifier** woh unique naam hota hai jo hum kisi variable, class, method, property ya namespace ko dete hain (e.g., `customerEmail`, `OrderService`, `CalculateTax`).",
            WhyWeNeedIt = "Self-documenting identifiers (`minutesPerHour` instead of `m`) padhkar koi bhi developer bina extra comment ke code samajh sakta hai — aur compiler naming collisions se bachta hai.",
            HinglishExplanation = "Identifier rules ko **5 golden bullets** mein yaad rakhein:\n1. Letters (`a-z`, `A-Z`), digits (`0-9`), aur underscore (`_`) allowed hain.\n2. Naam **letter ya `_` se start** hona chahiye — number se kabhi nahi (`1name` ❌).\n3. **Spaces aur special symbols** (`@`, `-`, `$`, `#`) allowed nahi hain (`user-name` ❌).\n4. **Case-sensitive** hai (`age` aur `Age` alag hain).\n5. C# **reserved keywords** (`class`, `int`, `string`, `namespace`) directly naam nahi ban sakte!\n\n**Naming Conventions (Pro Level):**\n- Local variables & parameters → **`camelCase`** (`unitPrice`)\n- Private class fields → **`_camelCase`** (`_dbContext`)\n- Classes, Methods, Properties, Constants → **`PascalCase`** (`TotalAmount`)",
            EnglishTechnicalDefinition = "An identifier is a user-defined name for a type, member, variable, or namespace in C#. Identifiers must start with a letter or underscore, contain only letters, digits, or underscores, are case-sensitive, and cannot match reserved keywords unless escaped with `@`.",
            SyntaxCode = """
// Valid & clean identifiers
int minutesPerHour = 60;
string _privateToken = "";
decimal totalAmount = 1999.50m;

// Invalid examples (DO NOT USE):
// int 2fast = 10;        // Starts with digit
// string first name = ""; // Contains space
// int class = 5;         // Reserved keyword
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        // Good (descriptive!)
        int minutesPerHour = 60;

        // Works, but unclear!
        int m = 60;

        Console.WriteLine($"Descriptive: {minutesPerHour} mins/hr");
        Console.WriteLine($"Unclear: {m} mins/hr");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int minutesPerHour = 60;", "Descriptive camelCase name — turant samajh aata hai kya store hai."),
                Line("int m = 60;", "Compile hota hai par business meaning hidden rehta hai.")
            }),
            ExpectedOutput = "Descriptive: 60 mins/hr\nUnclear: 60 mins/hr",
            HowItWorksInternally = "Roslyn lexer identifiers ko Unicode Identifier Standard (UAX #31) ke basis par tokenize karta hai. Reserved keyword clash avoid karne ke liye `@class` jaisa verbatim prefix allow hota hai (e.g., external JSON/API fields ke liye), par normal code mein meaningful alternative prefer karein.",
            AspNetCoreUsage = "Real ASP.NET Core controllers aur services mein `_logger`, `_db`, `cancellationToken`, `requestDto`, `GetEmployeeByIdAsync` jaise clean conventions har file mein dikhte hain.",
            AspNetCoreCodeExample = """
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService; // _camelCase field
    public EmployeesController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Identifier number se start karna", "int 1stStudent = 10;", "int firstStudent = 10;", "Identifier kabhi digit se start nahi ho sakta (CS1003/CS1520)."),
                Mistake("Hyphen (`-`) use karna", "decimal unit-price = 100m;", "decimal unitPrice = 100m;", "C# hyphen `-` ko subtraction operator samajhta hai."),
                Mistake("Single-letter cryptic names", "decimal a = 1000m, b = 0.18m;", "decimal basePrice = 1000m, gstRate = 0.18m;", "Business code mein clear names debugging time half kar dete hain.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Booleans ko question form mein naam dein: `isActive`, `hasDiscount`, `canWithdraw`.",
                "Consistent `_camelCase` private fields aur `camelCase` locals use karein.",
                "Abbreviations (`amt`, `qty`, `emp`) avoid ya team-wide standardize karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Start with letter or `_` (never digit).",
                "No spaces or hyphens (`-`).",
                "Booleans: `isActive`, `hasError`, `canRetry`."
            }),
            Summary = "Sahi identifiers compiler errors rokte hain aur aapke codebase ko padhne wale har developer ke liye self-documenting banate hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        string employeeName = "Arjun";
        bool isPayrollActive = true;
        int yearsOfService = 3;
        Console.WriteLine($"{employeeName} | Active: {isPayrollActive} | Exp: {yearsOfService} yrs");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Banking Clear Boolean Identifiers", "Banking", "Question-style boolean names se condition English jaisi readable lagti hai.", """
using System;

class Program
{
    static void Main()
    {
        bool isKycVerified = true;
        bool hasSufficientBalance = false;
        Console.WriteLine($"KYC: {isKycVerified} | Can Transfer: {isKycVerified && hasSufficientBalance}");
    }
}
""", "KYC: True | Can Transfer: False", 1),
                Example("Inventory Naming Conventions", "Inventory", "Descriptive domain names (`reorderThreshold`, `availableStock`).", """
using System;

class Program
{
    static void Main()
    {
        string productSku = "MON-27-4K";
        int availableStock = 4;
        int reorderThreshold = 5;
        Console.WriteLine($"{productSku} needs reorder? {availableStock <= reorderThreshold}");
    }
}
""", "MON-27-4K needs reorder? True", 2),
                Example("Verbatim Identifier (@event) (Production Style)", "E-commerce", "Reserved keyword API field ke saath `@` escape ka safe use.", """
using System;

class Program
{
    static void Main()
    {
        string @event = "ORDER_PLACED";
        Console.WriteLine($"Webhook Event: {@event}");
    }
}
""", "Webhook Event: ORDER_PLACED", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Fix Invalid Identifiers", "Neeche diye invalid variable names fix karein taaki exact print ho:\n`Student 1 Fee: 5000`", """
using System;

class Program
{
    static void Main()
    {
        string 1stStudent = "Student 1";
        int course-fee = 5000;
        Console.WriteLine($"{1stStudent} Fee: {course-fee}");
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        string firstStudent = "Student 1";
        int courseFee = 5000;
        Console.WriteLine($"{firstStudent} Fee: {courseFee}");
    }
}
""", "Student 1 Fee: 5000", "`1stStudent` ko `firstStudent` aur `course-fee` ko `courseFee` rename karein.", 1, 10)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Inme se kaunsa C# identifier VALID hai?", "Identifier letter ya `_` se start ho sakta hai aur digits beech/end mein rakh sakta hai.", 1,
                    ("2ndOrder", false), ("order-id", false), ("_orderCount2", true), ("first name", false)),
                Question("Boolean variable ke liye sabse achha identifier name kaunsa hai?", "Boolean names `is`/`has`/`can` prefix se self-documenting ban jaate hain.", 2,
                    ("flag", false), ("isAccountLocked", true), ("x", false), ("lock123", false)),
                Question("Private class field ke liye standard .NET naming convention kya hai?", "ASP.NET Core aur Microsoft guidelines `_camelCase` prefer karti hain.", 3,
                    ("ALL_CAPS", false), ("_camelCase", true), ("kebab-case", false), ("Spaces", false))
            }
        },

        // ============================================================
        // LESSON 6: Real-Life Examples
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 6,
            Title = "Real-Life Examples",
            Slug = "variables-real-life-examples",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 16,
            ShortSummary = "Variables aur Constants ko combine karke Student, Employee, E-commerce, Banking aur Inventory real-world mini-programs banayein.",
            LearningObjectivesJson = Json(new[]
            {
                "Ek real scenario ke liye sahi data types aur constants choose karna.",
                "Multiple variables combine karke calculations aur formatted reports banana.",
                "Beginner scripts vs structured production-style models mein difference dekhna."
            }),
            WhatIsConcept = "Is lesson mein hum ab tak seekhe saare concepts — **Variables**, **Constants**, **Display formatting**, **Multiple variables**, aur **Identifiers** — ko real business mini-apps mein combine karenge!",
            WhyWeNeedIt = "Theory tabhi pakki hoti hai jab aap real domain problems (payroll, billing, banking interest, stock alert, student GPA) solve karte hain.",
            HinglishExplanation = "Real software engineering mein ek feature aksar **chhote variables aur constants ke clean combination** se banta hai.\n\nHar domain problem solve karne se pehle **3 sawaal** poochein:\n1. **Kaunsi values fixed hain?** → `const` (e.g., `GstRate`, `PassingMarks`, `InterestRate`).\n2. **Kaunsi values dynamic hain?** → descriptive `camelCase` variables.\n3. **User ko kya format chahiye?** → `$\"...\"` interpolation with `:N2` / `:P0`!",
            EnglishTechnicalDefinition = "Real-world C# modeling combines appropriately typed mutable variables, immutable business-rule constants, descriptive identifiers, and formatted output templates to compute and present accurate domain information.",
            SyntaxCode = """
// 1. Constants (business rules)
const decimal TaxRate = 0.18m;

// 2. Dynamic variables (domain data)
string product = "Laptop";
int qty = 2;
decimal unitPrice = 55000m;

// 3. Computed result & clean display
decimal total = (qty * unitPrice) * (1 + TaxRate);
Console.WriteLine($"{product} x{qty} -> Rs. {total:N2}");
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        // Student Management Mini-App
        const int MaxMarksPerSubject = 100;
        string studentName = "Divya Nair";
        int studentId = 202601;
        int math = 88, english = 79, csharp = 95;

        int obtained = math + english + csharp;
        int maxTotal = MaxMarksPerSubject * 3;
        double percentage = (double)obtained / maxTotal * 100;

        Console.WriteLine("=== Student Report Card ===");
        Console.WriteLine($"ID: {studentId} | Name: {studentName}");
        Console.WriteLine($"Score: {obtained}/{maxTotal} ({percentage:F2}%)");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("const int MaxMarksPerSubject = 100;", "Rule fixed hai, isliye constant use hui."),
                Line("int math = 88, english = 79, csharp = 95;", "Multiple same-type subject scores ek line par."),
                Line("(double)obtained / maxTotal * 100", "Integer division truncation bachane ke liye `(double)` cast use hua!"),
                Line("{percentage:F2}%", "Exactly 2 decimal places print karta hai.")
            }),
            ExpectedOutput = "=== Student Report Card ===\nID: 202601 | Name: Divya Nair\nScore: 262/300 (87.33%)",
            HowItWorksInternally = "Notice `(double)obtained / maxTotal`: agar aap integer / integer karte (`262 / 300`), to C# **`0`** return karta (fractional part cut jaata!). Explicit `(double)` cast floating-point division trigger karta hai.",
            AspNetCoreUsage = "Real Web APIs mein exact yahi calculation logic Service layer methods mein rehta hai jo DTOs return karte hain — jaise `InvoiceSummaryDto` ya `PayrollSlipDto`.",
            AspNetCoreCodeExample = """
public InvoiceSummaryDto CalculateInvoice(decimal unitPrice, int qty)
{
    const decimal GstRate = 0.18m;
    var subtotal = unitPrice * qty;
    var tax = subtotal * GstRate;
    return new InvoiceSummaryDto(subtotal, tax, subtotal + tax);
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Integer division truncation", "double pct = 262 / 300 * 100;", "double pct = (double)262 / 300 * 100;", "`262 / 300` integer division mein `0` ban jaata hai!"),
                Mistake("Currency ke liye `float` use karna", "float bill = 19.99f * 3;", "decimal bill = 19.99m * 3;", "Financial math mein hamesha `decimal` use karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Business rules (`const`) ko calculation ke top par clearly group karein.",
                "Derived values (`subtotal`, `tax`, `netSalary`) ko alag named variables mein rakhein taaki debug karna easy ho.",
                "Har output number ko unit (`Rs.`, `%`, `hrs`) aur precision (`:N2`) ke saath display karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Watch out for integer division (`262 / 300 == 0`).",
                "Use `const` for rules, `decimal` for money.",
                "Break formulas into readable intermediate variables."
            }),
            Summary = "Variables aur constants ka right combination real business workflows — payroll, banking, billing, inventory aur student reports — ko accurate aur maintainable banata hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        const decimal GstRate = 0.18m;
        string item = "Mechanical Keyboard";
        int qty = 2;
        decimal unitPrice = 3000m;

        decimal subtotal = qty * unitPrice;
        decimal gst = subtotal * GstRate;
        Console.WriteLine($"{item} | Subtotal: Rs. {subtotal:N2} | Total: Rs. {subtotal + gst:N2}");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Employee Monthly Net Salary", "Employee Management", "Basic salary, HRA, bonus aur PF deduction compute karna.", """
using System;

class Program
{
    static void Main()
    {
        const decimal PfRate = 0.12m;
        string empName = "Siddharth Rao";
        decimal basic = 40000m;
        decimal hra = 12000m;
        decimal pfDeduction = basic * PfRate;
        decimal netSalary = basic + hra - pfDeduction;

        Console.WriteLine($"Employee: {empName}");
        Console.WriteLine($"PF Deduction: Rs. {pfDeduction:N2}");
        Console.WriteLine($"Net Salary: Rs. {netSalary:N2}");
    }
}
""", "Employee: Siddharth Rao\nPF Deduction: Rs. 4,800.00\nNet Salary: Rs. 47,200.00", 1),
                Example("Banking Fixed Deposit Simple Interest", "Banking", "Fixed interest rate constant se 1-year maturity amount nikalna.", """
using System;

class Program
{
    static void Main()
    {
        const decimal AnnualRate = 0.075m; // 7.5%
        string holder = "Meera Joshi";
        decimal principal = 100000m;
        int years = 2;
        decimal interest = principal * AnnualRate * years;

        Console.WriteLine($"Holder: {holder}");
        Console.WriteLine($"Interest Earned: Rs. {interest:N2}");
        Console.WriteLine($"Maturity Amount: Rs. {principal + interest:N2}");
    }
}
""", "Holder: Meera Joshi\nInterest Earned: Rs. 15,000.00\nMaturity Amount: Rs. 1,15,000.00", 2),
                Example("Inventory Valuation Report (Production Style)", "Inventory", "Structured calculation showing total value aur reorder flag.", """
using System;

class Program
{
    static void Main()
    {
        const int ReorderLevel = 15;
        string sku = "LAP-PRO-14";
        int unitsInStock = 10;
        decimal unitCost = 62000m;
        decimal inventoryValue = unitsInStock * unitCost;
        bool lowStockAlert = unitsInStock < ReorderLevel;

        Console.WriteLine($"SKU: {sku} | Value: Rs. {inventoryValue:N2} | Low Stock: {lowStockAlert}");
    }
}
""", "SKU: LAP-PRO-14 | Value: Rs. 6,20,000.00 | Low Stock: True", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Calculate Net E-Commerce Bill", "`const decimal DiscountRate = 0.10m;`, `decimal price = 2000m;` aur `int qty = 3;` use karke net payable amount print karein exact format mein:\n`Net Payable: Rs. 5,400.00`", """
using System;

class Program
{
    static void Main()
    {
        // Subtotal, discount aur net payable calculate karein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        const decimal DiscountRate = 0.10m;
        decimal price = 2000m;
        int qty = 3;
        decimal subtotal = price * qty;
        decimal net = subtotal - (subtotal * DiscountRate);
        Console.WriteLine($"Net Payable: Rs. {net:N2}");
    }
}
""", "Net Payable: Rs. 5,400.00", "`subtotal = price * qty;` -> `net = subtotal - (subtotal * DiscountRate);` -> `Console.WriteLine($\"Net Payable: Rs. {net:N2}\");`.", 1, 15)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                QuestionWithCode("Is line ka output kya hoga?", "double pct = 150 / 200 * 100;\nConsole.WriteLine(pct);", "`150 / 200` integer division mein `0` evaluate hota hai!", 1,
                    ("75", false), ("0", true), ("75.0", false), ("Compile error", false)),
                Question("E-commerce tax calculation mein `TaxRate` ko `const` kyun banana chahiye?", "Fixed business rule accidental reassignment se safe rehta hai aur readable hota hai.", 2,
                    ("Code slow karne ke liye", false), ("Accidental edits rokne aur clarity ke liye", true), ("Mandatory rule hai", false), ("Memory double karne ke liye", false)),
                Question("Banking maturity interest formula mein kaunsa type use hona chahiye?", "Financial amounts ke liye hamesha `decimal` use karte hain.", 3,
                    ("decimal", true), ("bool", false), ("char", false), ("int", false))
            }
        },

        // ============================================================
        // LESSON 7: Code Challenge
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 7,
            Title = "Code Challenge",
            Slug = "variables-code-challenge",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 20,
            ShortSummary = "Module 02 Capstone Challenge: Variables, Constants, Formatting aur Identifiers ko combine karke Employee Payroll Summary build karein!",
            LearningObjectivesJson = Json(new[]
            {
                "Module 02 ke saare concepts ek complete runnable C# app mein combine karna.",
                "Real-world formula breakdown aur exact output formatting verify karna.",
                "Clean identifiers, `const` rules aur zero magic numbers demonstrate karna."
            }),
            WhatIsConcept = "Ye **Module 02 Code Challenge** aapki Variables & Constants mastery test karta hai — yahan aapko ek clean **Employee Payroll Summary** banana hai jo real isolated `.NET 8` runner par check hoga!",
            WhyWeNeedIt = "Interviews aur real jobs mein concepts dekhkar samajhna kaafi nahi hota — khud zero se clean runnable code likhna confidence build karta hai.",
            HinglishExplanation = "Aapka mission simple hai! **3 clear steps:**\n1. Fixed tax rule ko **`const`** mein rakhein.\n2. Employee details (name, dept, basic salary, bonus) ko **descriptive `camelCase` variables** mein declare karein.\n3. Tax aur Net Salary calculate karke **exact formatted output** print karein!\n\nNeeche diye **Practice Exercise** box mein apna solution likho aur **Check Solution** click karke real C# runner se test karo!",
            EnglishTechnicalDefinition = "A capstone coding challenge integrating strongly-typed variables, compile-time constants, descriptive identifiers, intermediate computed expressions, and formatted string interpolation verified against exact expected stdout.",
            SyntaxCode = """
// Challenge Blueprint:
const decimal TaxRate = 0.10m;
string employeeName = "...";
decimal basicSalary = 0m;
decimal bonus = 0m;
decimal gross = basicSalary + bonus;
decimal tax = gross * TaxRate;
decimal net = gross - tax;
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        const decimal DiscountRate = 0.05m;
        string item = "Tablet";
        decimal price = 20000m;
        decimal discount = price * DiscountRate;
        decimal finalPrice = price - discount;

        Console.WriteLine($"Item: {item}");
        Console.WriteLine($"Discount: Rs. {discount:N2}");
        Console.WriteLine($"Final: Rs. {finalPrice:N2}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("const decimal DiscountRate = 0.05m;", "Rule constant — zero magic numbers."),
                Line("decimal discount = price * DiscountRate;", "Intermediate variable calculation ko clear banata hai."),
                Line("Console.WriteLine($\"Final: Rs. {finalPrice:N2}\");", "Exact currency formatted output.")
            }),
            ExpectedOutput = "Item: Tablet\nDiscount: Rs. 1,000.00\nFinal: Rs. 19,000.00",
            HowItWorksInternally = "Jab aap **Check Solution** click karte hain, Angular aapka code ASP.NET Core API ko bhejta hai → API usse isolated `CSharpAcademy.Runner` par compile aur execute karta hai → runner actual `stdout` ko expected output se exact match karke score & feedback return karta hai.",
            AspNetCoreUsage = "Real backend coding interviews aur take-home assessments mein clean naming, exact output specs, `decimal` currency precision aur zero compiler warnings immediately stand out karte hain!",
            AspNetCoreCodeExample = """
public sealed record PayrollSummary(string Name, decimal Gross, decimal Tax, decimal Net);
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Decimal suffix `m` bhoolna", "const decimal TaxRate = 0.10;", "const decimal TaxRate = 0.10m;", "Suffix `m` zaroor lagayein warna compile error aata hai."),
                Mistake("Output formatting mismatch", "Console.WriteLine($\"Net: {net}\");", "Console.WriteLine($\"Net: Rs. {net:N2}\");", "Expected output ke exact labels, spacing aur decimal format (`:N2`) match karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Pehle output line-by-line verify karein, phir Run/Check Solution dabayein.",
                "Code ko clean indentation aur meaningful names ke saath likhein.",
                "Challenge pass hone ke baad khud values change karke Playground mein experiment karein!"
            }),
            QuickNotesJson = Json(new[]
            {
                "Combine `const` + `decimal` + `camelCase` + `$\"{x:N2}\"`.",
                "Check exact capitalization and decimal places.",
                "Module 02 complete!"
            }),
            Summary = "Congratulations! Is challenge ko solve karke aapne C# Variables, Constants, Formatting, Multiple Variables, aur Identifiers ko real-world code mein master kar liya!",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        const decimal TaxRate = 0.10m;
        string employeeName = "Amit Verma";
        decimal basicSalary = 50000m;
        decimal bonus = 10000m;

        decimal gross = basicSalary + bonus;
        decimal tax = gross * TaxRate;
        decimal net = gross - tax;

        Console.WriteLine($"Employee: {employeeName}");
        Console.WriteLine($"Gross: Rs. {gross:N2}");
        Console.WriteLine($"Tax: Rs. {tax:N2}");
        Console.WriteLine($"Net: Rs. {net:N2}");
    }
}
""",
            Examples = new List<LessonExample>
            {
                Example("Banking Loan EMI Preview", "Banking", "Variables se simple total payable aur monthly installment preview.", """
using System;

class Program
{
    static void Main()
    {
        const int Months = 12;
        decimal loanAmount = 120000m;
        decimal monthlyPayment = loanAmount / Months;
        Console.WriteLine($"Loan: Rs. {loanAmount:N2} | Monthly: Rs. {monthlyPayment:N2}");
    }
}
""", "Loan: Rs. 1,20,000.00 | Monthly: Rs. 10,000.00", 1),
                Example("Inventory Profit Margin Check", "Inventory", "Cost price aur selling price variables se profit calculate karna.", """
using System;

class Program
{
    static void Main()
    {
        string item = "Webcam HD";
        decimal cost = 1800m, selling = 2500m;
        decimal profit = selling - cost;
        Console.WriteLine($"{item} Profit: Rs. {profit:N2}");
    }
}
""", "Webcam HD Profit: Rs. 700.00", 2),
                Example("Student Scholarship Eligibility (Production Style)", "Student Management", "Constant threshold ke against student CGPA verify karna.", """
using System;

class Program
{
    static void Main()
    {
        const double MinCgpa = 8.5;
        string student = "Ishaan";
        double cgpa = 8.9;
        bool eligible = cgpa >= MinCgpa;
        Console.WriteLine($"{student} ({cgpa:F1}) Scholarship Eligible: {eligible}");
    }
}
""", "Ishaan (8.9) Scholarship Eligible: True", 3, isProd: true)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise("Build Employee Payroll Summary", "`const decimal TaxRate = 0.10m;`, `employeeName = \"Amit Verma\"`, `basicSalary = 50000m`, aur `bonus = 10000m` use karke exact 4 lines print karein:\n`Employee: Amit Verma`\n`Gross: Rs. 60,000.00`\n`Tax: Rs. 6,000.00`\n`Net: Rs. 54,000.00`", """
using System;

class Program
{
    static void Main()
    {
        // Yahan Employee Payroll Summary solution likhein
    }
}
""", """
using System;

class Program
{
    static void Main()
    {
        const decimal TaxRate = 0.10m;
        string employeeName = "Amit Verma";
        decimal basicSalary = 50000m;
        decimal bonus = 10000m;

        decimal gross = basicSalary + bonus;
        decimal tax = gross * TaxRate;
        decimal net = gross - tax;

        Console.WriteLine($"Employee: {employeeName}");
        Console.WriteLine($"Gross: Rs. {gross:N2}");
        Console.WriteLine($"Tax: Rs. {tax:N2}");
        Console.WriteLine($"Net: Rs. {net:N2}");
    }
}
""", "Employee: Amit Verma\nGross: Rs. 60,000.00\nTax: Rs. 6,000.00\nNet: Rs. 54,000.00", "`gross = basicSalary + bonus;`, `tax = gross * TaxRate;`, `net = gross - tax;` aur `:N2` formatting use karein.", 1, 25, DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                Question("Is Payroll challenge mein `TaxRate` ko `const` rakhne ka sabse bada benefit kya hai?", "Constant runtime accidental modification ko compile-time par block karta hai aur magic number eliminate karta hai.", 1,
                    ("Memory allocate nahi karta aur accidental edit rokta hai", true), ("Tax automatically pay ho jaata hai", false), ("Decimal ko int bana deta hai", false), ("Koi benefit nahi", false)),
                Question("`Console.WriteLine($\"Rs. {54000m:N2}\");` ka output format kaisa hoga?", "`:N2` thousands comma aur 2 decimal places (`54,000.00`) output karta hai.", 2,
                    ("Rs. 54000", false), ("Rs. 54,000.00", true), ("Rs. 54.00", false), ("Rs. 54000.0", false)),
                Question("Module 02 mein kaunsa identifier best practice follow karta hai?", "Local variables ke liye descriptive camelCase standard hai.", 3,
                    ("1stSal", false), ("basic-salary", false), ("basicSalary", true), ("x", false))
            }
        }
    };
}
