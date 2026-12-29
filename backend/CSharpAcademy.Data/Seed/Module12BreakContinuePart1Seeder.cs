using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

/// <summary>
/// Module 12: C# Break and Continue — Part 1 (Lessons 1–5).
/// Covers Introduction to Break and Continue, Break in While Loop, Break in For Loop,
/// Continue in While Loop, and Continue in For Loop.
/// Part 1 answer distribution: Pos1=4, Pos2=4, Pos3=4, Pos4=3 (total 15).
/// </summary>
public static class Module12BreakContinuePart1Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // 1. Introduction to Break and Continue
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 1,
            Title = "Introduction to Break and Continue",
            Slug = "csharp-break-continue-introduction",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Loops ka flow beech mein control karne wale do essential jump statements: `break` (poora loop roko) aur `continue` (sirf current turn skip karo).",
            LearningObjectivesJson = Json(new[]
            {
                "Samajhna ki `break` aur `continue` loop execution ko kaise alter karte hain.",
                "Pehchaanna ki kab loop ko turant band karna chahiye aur kab sirf ek item skip karna chahiye.",
                "Simple real-world search aur filtering logic mein dono statements use karna."
            }),
            WhatIsConcept = "**`break`** aur **`continue`** C# ke loop-control jump statements hain:\n- **`break;`** → current innermost loop ko **immediately exit** kar deta hai.\n- **`continue;`** → current iteration ke baaqi code ko **skip** karke next iteration par chala jaata hai.",
            WhyWeNeedIt = "Real applications mein har baar poora loop end tak chalana zaroori ya safe nahi hota. Agar search item mil gaya to aage scan karna time waste hai (`break`), aur agar koi record inactive/invalid ho to use skip karke baaki records process karne hote hain (`continue`).",
            HinglishExplanation = "Simple daily-life analogy:\n- **`break`** = \"Kaam mil gaya, shop band karo aur bahar niklo!\" (poora loop stop)\n- **`continue`** = \"Is customer ko skip karo, agle customer ko bulao!\" (sirf current round skip)\n\nDono hamesha usually kisi `if` condition ke andar likhe jaate hain taaki normal loop flow sirf zaroorat par badle.",
            EnglishTechnicalDefinition = "In C#, break terminates the closest enclosing iteration or switch statement immediately, while continue skips the remaining body of the current iteration and jumps to the next loop evaluation.",
            SyntaxCode = """
for (int i = 1; i <= 5; i++)
{
    if (i == 2) continue; // skip only 2
    if (i == 4) break;    // stop loop at 4
    Console.WriteLine(i);
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        for (int i = 1; i <= 5; i++)
        {
            if (i == 2)
            {
                continue;
            }
            if (i == 4)
            {
                break;
            }
            Console.WriteLine($"Step {i}");
        }
        Console.WriteLine("Loop ended");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("if (i == 2) continue;", "`i = 2` par print skip karke seedha `i++` aur next round par jaata hai."),
                Line("if (i == 4) break;", "`i = 4` par poora `for` loop turant exit ho jaata hai (`4` aur `5` nahi chalenge)."),
                Line("Console.WriteLine(\"Loop ended\");", "`break` ke baad execution loop ke turant baad wali line se resume hoti hai.")
            }),
            ExpectedOutput = "Step 1\nStep 3\nLoop ended",
            HowItWorksInternally = "Compiler `break` ko loop-end label ke unconditional jump (`br`) aur `continue` ko loop-update/condition check label ke jump mein compile karta hai.",
            AspNetCoreUsage = "Batch jobs, import parsers aur API search routines mein `continue` invalid rows skip karne aur `break` threshold hit hone ya match milne par early stop karne ke liye use hota hai.",
            AspNetCoreCodeExample = """
foreach (var row in importedRows)
{
    if (string.IsNullOrWhiteSpace(row.Email))
        continue;

    if (processed >= maxBatchSize)
        break;

    results.Add(row);
    processed++;
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Loop ke bahar `break`/`continue` likhna", "if (isValid) continue; // CS0139 outside loop!", "if (!isValid) return; // use return outside loops", "`break` sirf loop ya `switch` ke andar aur `continue` sirf loop ke andar valid hota hai."),
                Mistake("`break` ke turant baad unreachable code likhna", "break;\nConsole.WriteLine(\"Done\"); // CS0162 warning", "Console.WriteLine(\"Done\");\nbreak;", "Log ya message hamesha `break`/`continue` se pehle print karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Hamesha meaningful `if` guard condition ke saath `break` aur `continue` use karein.",
                "Loop-exit ya skip hone par zaroorat ho to clear reason log karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`break` exits the entire innermost loop immediately.",
                "`continue` skips only the rest of the current iteration.",
                "Code after `break;` in the same block is unreachable."
            }),
            Summary = "`break` loop ko early terminate karta hai jabki `continue` sirf current iteration ko skip karta hai — dono clean, fast aur readable loop control dete hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        for (int i = 1; i <= 5; i++)
        {
            if (i == 3) continue;
            Console.WriteLine($"Value: {i}");
        }
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Skip Maintenance Hour, Stop on Shutdown", "Server Ops", "Ek monitoring loop mein hour 2 skip karke hour 5 par stop karna.", """
using System;

class Program
{
    static void Main()
    {
        for (int hour = 1; hour <= 6; hour++)
        {
            if (hour == 2)
            {
                Console.WriteLine("Hour 2: Maintenance skipped");
                continue;
            }
            if (hour == 5)
            {
                Console.WriteLine("Hour 5: Shutdown triggered");
                break;
            }
            Console.WriteLine($"Hour {hour}: Healthy");
        }
    }
}
""", "Hour 1: Healthy\nHour 2: Maintenance skipped\nHour 3: Healthy\nHour 4: Healthy\nHour 5: Shutdown triggered", 1, true),
                Example("Find First In-Stock Product", "E-commerce", "Out-of-stock skip karke pehla available SKU select karna.", """
using System;

class Program
{
    static void Main()
    {
        string[] skus = { "SKU-1", "SKU-2", "SKU-3", "SKU-4" };
        int[] stock = { 0, 0, 5, 12 };

        for (int i = 0; i < skus.Length; i++)
        {
            if (stock[i] == 0)
            {
                continue;
            }
            Console.WriteLine($"Selected: {skus[i]} (Qty {stock[i]})");
            break;
        }
    }
}
""", "Selected: SKU-3 (Qty 5)", 2),
                Example("Code After Loop Still Runs", "General", "Demonstrate karna ki `break` poora program band nahi karta — sirf loop exit karta hai.", """
using System;

class Program
{
    static void Main()
    {
        for (int i = 1; i <= 5; i++)
        {
            if (i == 3) break;
            Console.WriteLine($"Inside: {i}");
        }
        Console.WriteLine("After loop continues normally");
    }
}
""", "Inside: 1\nInside: 2\nAfter loop continues normally", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Skip 2 and Stop at 5",
                    "1 se 6 tak `for` loop chalayein. `i == 2` ko `continue` se skip karein, `i == 5` par `break` se loop stop karein, aur baaki numbers print karein.",
                    """
using System;

class Program
{
    static void Main()
    {
        for (int i = 1; i <= 6; i++)
        {
            // i == 2 par continue aur i == 5 par break karein
            Console.WriteLine(i);
        }
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        for (int i = 1; i <= 6; i++)
        {
            if (i == 2) continue;
            if (i == 5) break;
            Console.WriteLine(i);
        }
    }
}
""",
                    "1\n3\n4",
                    "Print statement se pehle `if (i == 2) continue;` aur `if (i == 5) break;` likhein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 1
                Question("`break` statement ka exact kaam kya hota hai?",
                    "`break` turant closest enclosing loop (ya `switch`) se bahar nikal jaata hai.",
                    1,
                    ("Current loop ko immediately terminate karna", true),
                    ("Poora C# program turant band karna", false),
                    ("Sirf current iteration ko skip karna", false),
                    ("Loop ko shuru se restart karna", false)),
                // Pos 2
                Question("`continue` statement execute hone par control kaha jaata hai?",
                    "`continue` current body ka remaining code skip karke next iteration par chala jaata hai.",
                    2,
                    ("Main method ke end par", false),
                    ("Loop ke next iteration par", true),
                    ("Loop ke turant baad wali line par", false),
                    ("Previous iteration par wapas", false)),
                // Pos 3
                QuestionWithCode("Is code ka exact output kya hoga?",
                    "for (int i = 1; i <= 4; i++) { if (i == 2) continue; if (i == 4) break; Console.Write(i + \" \"); }",
                    "`i = 1` prints, `i = 2` skipped, `i = 3` prints, `i = 4` breaks.",
                    3,
                    ("1 2 3", false),
                    ("1 2 3 4", false),
                    ("1 3 ", true),
                    ("2 4 ", false))
            }
        },

        // ============================================================
        // 2. Break Statement in While Loop
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 2,
            Title = "Break Statement in While Loop",
            Slug = "csharp-break-while-loop",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "`while` aur `while (true)` loops mein sentinel value, max retries aur early-exit safety patterns.",
            LearningObjectivesJson = Json(new[]
            {
                "`while` loop mein `break` ke saath safe early termination likhna.",
                "`while (true)` sentinel/menu pattern ko guaranteed `break` condition se safe banana.",
                "Max retry limits (ATM PIN, API retry) implement karna."
            }),
            WhatIsConcept = "`while` loop tab tak chalta hai jab tak condition true ho — lekin **`break`** ke zariye aap loop ko **beech mein hi exit** kar sakte hain jab target mil jaaye, error threshold hit ho, ya sentinel value aa jaaye.",
            WhyWeNeedIt = "Kai baar loop exit hone ka trigger **body ke beech mein** calculate hota hai (jaise queue dequeue null return kare, PIN match ho jaaye, ya user `\"exit\"` type kare). Aise cases mein `break` condition duplication khatam karta hai.",
            HinglishExplanation = "**Safe `while (true)` golden rule:**\nJab `while (true)` likho, to uske andar **at least ek reachable `break;`** hona mandatory hai — warna infinite loop hang kar dega!\n\nCommon triggers:\n- PIN match mil gaya → `break;`\n- Max 3 attempts khatam → `break;`\n- Budget limit cross hui → `break;`",
            EnglishTechnicalDefinition = "Using break inside a while loop allows mid-body termination based on runtime events such as sentinel values, successful matches, or retry caps.",
            SyntaxCode = """
while (condition)
{
    if (stopTriggered)
    {
        break;
    }
    // continue normal work
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int attempt = 0;
        while (true)
        {
            attempt++;
            Console.WriteLine($"Attempt {attempt}");
            if (attempt == 3)
            {
                Console.WriteLine("Max attempts reached");
                break;
            }
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("while (true)", "Loop tab tak chalega jab tak andar se `break` na mile."),
                Line("attempt++;", "Har iteration par counter increment ho raha hai — progress guaranteed."),
                Line("if (attempt == 3) { ... break; }", "3rd attempt par clean exit; infinite loop nahi banega.")
            }),
            ExpectedOutput = "Attempt 1\nAttempt 2\nAttempt 3\nMax attempts reached",
            HowItWorksInternally = "Runtime `break` hit hote hi loop ki top condition dobara evaluate kiye bina seedha closing brace ke baad jump kar jaata hai.",
            AspNetCoreUsage = "Background workers, HTTP retry policies (Polly-style), aur queue consumers mein `break` cancellation ya fatal error par loop ko safely rokte hain.",
            AspNetCoreCodeExample = """
while (attempts < maxRetries)
{
    attempts++;
    if (await TrySendEmailAsync(message))
        break;
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("`while (true)` mein `break` tak na pahunch pana", "int x = 1;\nwhile (true) { if (x == 5) break; } // infinite!", "int x = 1;\nwhile (true) { if (x == 5) break; x++; }", "Exit trigger se juda state variable har pass mein update hona chahiye.")
            }),
            BestPracticesJson = Json(new[]
            {
                "`while (true)` tabhi use karein jab mid-loop exit zyada readable ho, aur safety cap (max iterations) rakhein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`break` skips the remaining body AND skips re-checking the `while` condition.",
                "Always pair `while (true)` with a guaranteed reachable `break`."
            }),
            Summary = "`while` loop mein `break` runtime events — sentinel input, success match ya max retries — par clean aur instant exit deta hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int n = 1;
        while (n <= 10)
        {
            if (n == 4) break;
            Console.WriteLine($"Count: {n}");
            n++;
        }
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("ATM PIN Login Early Exit", "Banking", "Sahi PIN milte hi remaining attempts skip karke access grant karna.", """
using System;

class Program
{
    static void Main()
    {
        string[] inputs = { "1111", "4321", "9999" };
        string correctPin = "4321";
        int i = 0;

        while (i < inputs.Length)
        {
            Console.WriteLine($"Trying PIN #{i + 1}");
            if (inputs[i] == correctPin)
            {
                Console.WriteLine("Access Granted");
                break;
            }
            i++;
        }
    }
}
""", "Trying PIN #1\nTrying PIN #2\nAccess Granted", 1, true),
                Example("Sentinel Exit on Zero", "Inventory", "Simulated input stream mein `0` aate hi reading stop karna.", """
using System;

class Program
{
    static void Main()
    {
        int[] readings = { 25, 40, 0, 60 };
        int index = 0;
        int total = 0;

        while (index < readings.Length)
        {
            if (readings[index] == 0)
            {
                Console.WriteLine("Stop signal received");
                break;
            }
            total += readings[index];
            index++;
        }
        Console.WriteLine($"Total: {total}");
    }
}
""", "Stop signal received\nTotal: 65", 2),
                Example("Daily Spend Cap Guard", "Finance", "Budget limit exceed hone se pehle `while` loop ko `break` se rokna.", """
using System;

class Program
{
    static void Main()
    {
        int[] expenses = { 300, 400, 500, 200 };
        int budget = 800;
        int spent = 0;
        int i = 0;

        while (i < expenses.Length)
        {
            if (spent + expenses[i] > budget)
            {
                Console.WriteLine("Budget limit reached");
                break;
            }
            spent += expenses[i];
            i++;
        }
        Console.WriteLine($"Approved Spend: {spent}");
    }
}
""", "Budget limit reached\nApproved Spend: 700", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Stop When Total Reaches 10",
                    "`while` loop use karke 1, 2, 3... add karein jab tak `sum >= 10` na ho jaaye; jaise hi `sum >= 10` ho `break` karke final `sum` print karein.",
                    """
using System;

class Program
{
    static void Main()
    {
        int n = 1;
        int sum = 0;
        while (true)
        {
            sum += n;
            // sum >= 10 hone par break karein
            n++;
        }
        Console.WriteLine($"Final Sum: {sum}");
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int n = 1;
        int sum = 0;
        while (true)
        {
            sum += n;
            if (sum >= 10) break;
            n++;
        }
        Console.WriteLine($"Final Sum: {sum}");
    }
}
""",
                    "Final Sum: 10",
                    "`sum += n;` ke turant baad `if (sum >= 10) break;` likhein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 4
                Question("`while (true)` loop ko infinite banne se bachane ke liye kya mandatory hai?",
                    "At least ek reachable `break` (ya `return`/`throw`) hona chahiye.",
                    4,
                    ("Sirf `Console.WriteLine` likhna", false),
                    ("Loop ke baad `else` lagana", false),
                    ("Variable ka naam `i` rakhna", false),
                    ("Andar ek reachable `break` exit condition hona", true)),
                // Pos 1
                Question("Jab `while` loop mein `break` chalta hai, kya `while` condition dobara check hoti hai?",
                    "Nahi — `break` seedha loop ke bahar jump karta hai bina condition re-check kiye.",
                    1,
                    ("Nahi, loop turant exit ho jaata hai", true),
                    ("Haan, ek extra baar check hoti hai", false),
                    ("Sirf tab jab counter 0 ho", false),
                    ("Sirf nested loops mein", false)),
                // Pos 2
                QuestionWithCode("Is code ka exact output kya hoga?",
                    "int i = 1; while (i <= 5) { if (i == 3) break; Console.Write(i); i++; }",
                    "`i=1` aur `i=2` print hota hai, phir `i=3` par loop exit ho jaata hai.",
                    2,
                    ("123", false),
                    ("12", true),
                    ("1245", false),
                    ("12345", false))
            }
        },

        // ============================================================
        // 3. Break Statement in For Loop
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 3,
            Title = "Break Statement in For Loop",
            Slug = "csharp-break-for-loop",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Linear search, first-match lookup, aur iterator skip hone ka subtle fact `for` loop mein.",
            LearningObjectivesJson = Json(new[]
            {
                "Fixed-range `for` loop mein target milte hi `break` se search optimize karna.",
                "Boolean flag (`found`) aur index variable track karke \"Not Found\" case handle karna.",
                "Samajhna ki `break` par iterator (`i++`) execute NAHI hota."
            }),
            WhatIsConcept = "`for` loop mein **`break`** ka sabse classic use **early-exit linear search** hai: jaise hi item mil jaaye, baaki array/range scan kiye bina loop khatam kar do.",
            WhyWeNeedIt = "Agar 10,000 employees mein se target employee index 5 par mil gaya, to `break` ke bina baaki 9,994 useless checks chalenge. `break` aapke search ko turant stop karta hai.",
            HinglishExplanation = "**Important fact:** `for (int i = 0; i < 5; i++)` mein agar `i == 2` par `break` chala, to **`i++` execute nahi hota**! Loop bahar `foundIndex` ki value exact **`2`** hi rahegi.\n\n**Standard search pattern:**\n```csharp\nint foundIndex = -1;\nfor (int i = 0; i < items.Length; i++)\n{\n    if (items[i] == target) { foundIndex = i; break; }\n}\n```",
            EnglishTechnicalDefinition = "In a for loop, break immediately transfers control outside the loop without executing the remaining body or the iterator expression.",
            SyntaxCode = """
int foundIndex = -1;
for (int i = 0; i < items.Length; i++)
{
    if (items[i] == target)
    {
        foundIndex = i;
        break;
    }
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int[] ids = { 101, 104, 109, 115 };
        int target = 109;
        int foundAt = -1;

        for (int i = 0; i < ids.Length; i++)
        {
            if (ids[i] == target)
            {
                foundAt = i;
                break;
            }
        }
        Console.WriteLine($"Found Index: {foundAt}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int foundAt = -1;", "`-1` standard sentinel hai matlab \"abhi tak nahi mila\"."),
                Line("if (ids[i] == target)", "Match milte hi index store hota hai."),
                Line("break;", "Baaki ID `115` ko check karne ki zaroorat nahi — loop stop.")
            }),
            ExpectedOutput = "Found Index: 2",
            HowItWorksInternally = "IL branch jumps straight past the loop's iterator (`i++`) block directly to the post-loop instruction.",
            AspNetCoreUsage = "In-memory rule matching (first matching discount tier, first valid route handler, duplicate validation) `for` + `break` pattern use karta hai.",
            AspNetCoreCodeExample = """
string assignedTier = "Standard";
for (int i = 0; i < rules.Count; i++)
{
    if (orderTotal >= rules[i].MinAmount)
    {
        assignedTier = rules[i].TierName;
        break;
    }
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Har mismatch par `Not Found` print karna", "for (int i = 0; i < ids.Length; i++) {\n    if (ids[i] == target) break;\n    else Console.WriteLine(\"Not Found\");\n}", "if (foundAt == -1) Console.WriteLine(\"Not Found\");", "\"Not Found\" message hamesha poora loop khatam hone ke BAAD print karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "`foundIndex = -1` ya `bool found = false` initialize karke loop ke baad result report karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "On `break`, the `for` iterator (`i++`) does NOT run.",
                "Report 'Not Found' AFTER the loop finishes, not inside the `else` branch."
            }),
            Summary = "`for` loop mein `break` linear search ko fast aur clean banata hai — iterator skip hone se exact matching index preserved rehta hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        string[] names = { "Aarav", "Diya", "Kabir", "Meera" };
        for (int i = 0; i < names.Length; i++)
        {
            if (names[i] == "Kabir")
            {
                Console.WriteLine($"Found at {i}");
                break;
            }
        }
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Employee ID Lookup", "HR System", "Array mein specific employee code search karke early exit karna.", """
using System;

class Program
{
    static void Main()
    {
        string[] empCodes = { "E10", "E20", "E30", "E40" };
        string search = "E20";
        int checks = 0;

        for (int i = 0; i < empCodes.Length; i++)
        {
            checks++;
            if (empCodes[i] == search)
            {
                Console.WriteLine($"Found {search} at index {i}");
                break;
            }
        }
        Console.WriteLine($"Total checks: {checks}");
    }
}
""", "Found E20 at index 1\nTotal checks: 2", 1, true),
                Example("Prime Number Checker", "Math", "Pehla divisor milte hi `isPrime = false` set karke loop exit karna.", """
using System;

class Program
{
    static void Main()
    {
        int number = 21;
        bool isPrime = number > 1;

        for (int d = 2; d * d <= number; d++)
        {
            if (number % d == 0)
            {
                isPrime = false;
                Console.WriteLine($"Divisible by {d}");
                break;
            }
        }
        Console.WriteLine($"Is Prime: {isPrime}");
    }
}
""", "Divisible by 3\nIs Prime: False", 2),
                Example("First Failing Score Detection", "Student Results", "Pehla subject `< 35` milte hi alert karke stop karna.", """
using System;

class Program
{
    static void Main()
    {
        int[] marks = { 78, 82, 28, 91 };
        int failIndex = -1;

        for (int i = 0; i < marks.Length; i++)
        {
            if (marks[i] < 35)
            {
                failIndex = i;
                break;
            }
        }
        Console.WriteLine(failIndex >= 0 ? $"Failed at subject #{failIndex + 1}" : "All passed");
    }
}
""", "Failed at subject #3", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Find First Number Greater Than 50",
                    "`int[] nums = { 12, 34, 67, 89, 25 };` mein pehla number `> 50` milte hi `First: {val}` print karein aur `break` karein.",
                    """
using System;

class Program
{
    static void Main()
    {
        int[] nums = { 12, 34, 67, 89, 25 };
        for (int i = 0; i < nums.Length; i++)
        {
            // pehla > 50 milte hi print + break
        }
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int[] nums = { 12, 34, 67, 89, 25 };
        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] > 50)
            {
                Console.WriteLine($"First: {nums[i]}");
                break;
            }
        }
    }
}
""",
                    "First: 67",
                    "`if (nums[i] > 50)` ke andar `Console.WriteLine($\"First: {nums[i]}\");` aur `break;` likhein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 3
                Question("`for (int i = 0; i < 5; i++)` mein agar `i == 2` par `break;` chalta hai, to kya `i++` execute hota hai?",
                    "`break` loop ke iterator (`i++`) ko bypass karke seedha loop ke bahar nikal jaata hai.",
                    3,
                    ("Haan, hamesha execute hota hai", false),
                    ("Haan, double increment hota hai", false),
                    ("Nahi, iterator skip ho jaata hai", true),
                    ("Compile error aata hai", false)),
                // Pos 4
                Question("Search loop mein `\"Not Found\"` message kahan print karna sahi hai?",
                    "Poora loop complete hone ke baad `if (foundIndex == -1)` check karke print karna chahiye.",
                    4,
                    ("Har `if` ke `else` branch mein", false),
                    ("Loop ke bilkul upar", false),
                    ("`break` line ke neeche", false),
                    ("Loop khatam hone ke baad flag/index check karke", true)),
                // Pos 1
                QuestionWithCode("Is search code mein `checks` ki final value kya hogi?",
                    "int[] a = { 5, 10, 15, 20 }; int checks = 0; for (int i = 0; i < a.Length; i++) { checks++; if (a[i] == 10) break; }",
                    "`i=0` (5) check #1, `i=1` (10) check #2 → match milte hi `break`.",
                    1,
                    ("2", true),
                    ("1", false),
                    ("3", false),
                    ("4", false))
            }
        },

        // ============================================================
        // 4. Continue Statement in While Loop
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 4,
            Title = "Continue Statement in While Loop",
            Slug = "csharp-continue-while-loop",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "`while` loop mein `continue` se pehle counter update karna kyun zaroori hai (infinite loop ka #1 trap!).",
            LearningObjectivesJson = Json(new[]
            {
                "`while` loop ke andar `continue` ka exact execution flow trace karna.",
                "Sabse common infinite-loop bug (skip se pehle `i++` bhool jaana) pehchaanna aur fix karna.",
                "Invalid entries ko skip karke valid records process karna."
            }),
            WhatIsConcept = "`while` loop mein **`continue;`** body ki baaki lines skip karke **seedha `while (condition)` re-check** par jump karta hai.",
            WhyWeNeedIt = "Valid data ko process karte waqt unwanted values (empty lines, negative amounts, inactive accounts) ko cleanly skip karne ke liye `continue` nested `if` clutter kam karta hai.",
            HinglishExplanation = "**#1 Infinite Loop Trap!**\n```csharp\n// WRONG — hangs forever when i == 3!\nint i = 0;\nwhile (i < 5)\n{\n    if (i == 3) continue; // i++ skipped!\n    Console.WriteLine(i);\n    i++;\n}\n```\n**FIX:** Counter `i++` hamesha `continue` se **PEHLE** likhein (ya loop ke top par increment karein)!",
            EnglishTechnicalDefinition = "Inside a while loop, continue jumps directly back to condition evaluation; forgetting to update the loop control variable before continue causes an infinite loop.",
            SyntaxCode = """
int i = 0;
while (i < 5)
{
    i++; // ALWAYS update before continue!
    if (i == 3) continue;
    Console.WriteLine(i);
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int i = 0;
        while (i < 5)
        {
            i++;
            if (i == 3)
            {
                continue;
            }
            Console.WriteLine($"Processed: {i}");
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int i = 0;", "0 se start karte hain taaki top par `i++` pehli value `1` bana de."),
                Line("i++;", "`continue` se pehle update — infinite loop 100% prevented."),
                Line("if (i == 3) continue;", "`3` skip ho jaata hai; `1, 2, 4, 5` print hote hain.")
            }),
            ExpectedOutput = "Processed: 1\nProcessed: 2\nProcessed: 4\nProcessed: 5",
            HowItWorksInternally = "Unlike `for` (jiska iterator header mein rehta hai), `while` ke paas separate iterator block nahi hota — so `continue` skips everything below it including manual `i++`.",
            AspNetCoreUsage = "Queue/stream processing loops mein corrupt payloads ko skip karke logging karne ke liye guard-clause `continue` pattern clean readability deta hai.",
            AspNetCoreCodeExample = """
while (reader.Read())
{
    var amount = reader.GetDecimal(1);
    if (amount <= 0)
        continue;

    validTotal += amount;
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("`continue` ke baad `i++` rakhna", "while (i < 5) {\n    if (i == 2) continue;\n    i++; // skipped forever when i == 2!\n}", "while (i < 5) {\n    i++;\n    if (i == 2) continue;\n}", "`while` loop mein counter update hamesha `continue` se pehle hona chahiye.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Top-of-loop `i++` (0-based start ke saath) ya skip branch ke andar explicit `i++` rakhein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`continue` in `while` skips every statement below it — including manual `i++`.",
                "Updating the counter at the top of the loop is the cleanest safeguard."
            }),
            Summary = "`while` loop mein `continue` powerful hai, bas hamesha ensure karein ki loop variable `continue` se pehle update ho.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int i = 0;
        while (i < 6)
        {
            i++;
            if (i % 2 == 0) continue;
            Console.WriteLine(i);
        }
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Skip Negative Refunds in Ledger", "Banking", "Negative entries ko ignore karke sirf positive deposits sum karna.", """
using System;

class Program
{
    static void Main()
    {
        int[] txns = { 500, -100, 300, -50, 200 };
        int i = 0;
        int deposits = 0;

        while (i < txns.Length)
        {
            int amount = txns[i];
            i++;
            if (amount <= 0)
            {
                continue;
            }
            deposits += amount;
        }
        Console.WriteLine($"Total Deposits: {deposits}");
    }
}
""", "Total Deposits: 1000", 1, true),
                Example("Print Only Odd Numbers", "Math", "`continue` se even numbers skip karke odd values print karna.", """
using System;

class Program
{
    static void Main()
    {
        int n = 0;
        while (n < 7)
        {
            n++;
            if (n % 2 == 0)
            {
                continue;
            }
            Console.WriteLine($"Odd: {n}");
        }
    }
}
""", "Odd: 1\nOdd: 3\nOdd: 5\nOdd: 7", 2),
                Example("Skip Blank Customer Names", "CRM", "Empty/whitespace entries ko filter karke valid rows count karna.", """
using System;

class Program
{
    static void Main()
    {
        string[] names = { "Asha", "", "   ", "Rohan" };
        int i = 0;
        int valid = 0;

        while (i < names.Length)
        {
            string name = names[i];
            i++;
            if (string.IsNullOrWhiteSpace(name))
            {
                continue;
            }
            valid++;
            Console.WriteLine($"Valid: {name}");
        }
        Console.WriteLine($"Count: {valid}");
    }
}
""", "Valid: Asha\nValid: Rohan\nCount: 2", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Skip Multiples of 3 (While Loop)",
                    "`while` loop se 1 se 7 tak numbers check karein; jo 3 se divisible ho use `continue` se skip karke baaki numbers print karein.",
                    """
using System;

class Program
{
    static void Main()
    {
        int i = 0;
        while (i < 7)
        {
            i++;
            // multiple of 3 skip karein
            Console.WriteLine(i);
        }
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int i = 0;
        while (i < 7)
        {
            i++;
            if (i % 3 == 0) continue;
            Console.WriteLine(i);
        }
    }
}
""",
                    "1\n2\n4\n5\n7",
                    "`if (i % 3 == 0) continue;` ko `i++;` ke baad aur `Console.WriteLine` se pehle rakhein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 2
                Question("`while` loop mein `continue` ke baad `i++` likhne par kya risk hota hai?",
                    "`i++` skip ho jaata hai aur condition hamesha true rehkar infinite loop ban jaata hai.",
                    2,
                    ("Compile-time error aata hai", false),
                    ("Infinite loop lag sakta hai", true),
                    ("Loop sirf 1 baar chalta hai", false),
                    ("`i` automatic double ho jaata hai", false)),
                // Pos 3
                Question("`while` loop mein infinite loop prevent karne ke liye `i++` kahan rakhna chahiye?",
                    "Counter update hamesha `continue` check se pehle (top of loop) hona chahiye.",
                    3,
                    ("Loop ke bahar", false),
                    ("`continue;` ke turant baad", false),
                    ("`continue` statement se pehle", true),
                    ("Sirf `else` block ke andar", false)),
                // Pos 4
                QuestionWithCode("Is code ka exact output kya hoga?",
                    "int n = 0; while (n < 4) { n++; if (n == 2) continue; Console.Write(n); }",
                    "`n = 1, 3, 4` print hoga; `n = 2` skip hoga.",
                    4,
                    ("1234", false),
                    ("0134", false),
                    ("123", false),
                    ("134", true))
            }
        },

        // ============================================================
        // 5. Continue Statement in For Loop
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 5,
            Title = "Continue Statement in For Loop",
            Slug = "csharp-continue-for-loop",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "`for` loop mein `continue` safe kyun hai — iterator (`i++`) automatically run hota hai!",
            LearningObjectivesJson = Json(new[]
            {
                "Compare karna ki `for` loop mein `continue` `while` loop se safer kyun hai.",
                "Guard-clause style se deeply nested `if` blocks flatten karna.",
                "Even/odd filtering, holiday skipping aur invalid data ignore karna."
            }),
            WhatIsConcept = "`for` loop mein **`continue;`** body ki baaki lines skip karta hai, lekin **iterator (`i++`) phir bhi automatically execute hota hai** — uske baad condition re-check hoti hai.",
            WhyWeNeedIt = "Filtering logic jab multiple checks ho (skip null, skip inactive, skip expired), tab guard-clause `continue` code ko flat, readable aur bug-free banata hai.",
            HinglishExplanation = "**`for` vs `while` on `continue`:**\n- **`while`** → `continue` manually likhe `i++` ko skip kar sakta hai (danger!).\n- **`for`** → `continue` seedha **`i++` (iterator)** par jump karta hai — infinite loop ka koi dar nahi!\n\nCode dekhiye — nested pyramids khatam:\n```csharp\nif (!isActive) continue;\nif (balance <= 0) continue;\nSendReminder(account);\n```",
            EnglishTechnicalDefinition = "In a for loop, executing continue skips the remaining loop body and transfers control directly to the iterator expression before re-evaluating the condition.",
            SyntaxCode = """
for (int i = 1; i <= 5; i++)
{
    if (shouldSkip)
        continue; // jumps to i++!

    Process(i);
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        for (int day = 1; day <= 7; day++)
        {
            if (day == 6 || day == 7)
            {
                continue; // skip weekend
            }
            Console.WriteLine($"Workday {day}");
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("if (day == 6 || day == 7) continue;", "Saturday/Sunday skip ho jaate hain aur `day++` normally chalta hai."),
                Line("Console.WriteLine($\"Workday {day}\");", "Sirf Monday–Friday (1–5) print hote hain.")
            }),
            ExpectedOutput = "Workday 1\nWorkday 2\nWorkday 3\nWorkday 4\nWorkday 5",
            HowItWorksInternally = "IL jumps straight to the loop's iterator label (`day++`), then branches to the condition test — guaranteeing normal loop progression.",
            AspNetCoreUsage = "Payroll calculations, notification dispatchers aur CSV importers mein multiple guard `if (...) continue;` clauses shallow, clean methods banate hain.",
            AspNetCoreCodeExample = """
for (int i = 0; i < employees.Count; i++)
{
    var emp = employees[i];
    if (!emp.IsActive) continue;
    if (emp.OnUnpaidLeave) continue;

    payslips.Add(CalculatePayslip(emp));
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Zaroorat na hone par deep nested `if` likhna", "if (a) { if (b) { if (c) { Work(); } } }", "if (!a) continue;\nif (!b) continue;\nif (!c) continue;\nWork();", "Inverted guard clauses with `continue` readability improve karte hain.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Multi-rule filtering mein guard-clause `continue` use karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "In a `for` loop, `continue` ALWAYS runs the iterator expression (`i++`).",
                "Guard clauses flatten nested `if` pyramids."
            }),
            Summary = "`for` loop ke saath `continue` safe, automatic iterator progression aur flat guard-clause filtering deta hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        for (int i = 1; i <= 5; i++)
        {
            if (i == 3) continue;
            Console.WriteLine($"Ticket {i}");
        }
    }
}
""",
            IsPublished = true,
            Examples = new List<LessonExample>
            {
                Example("Skip Inactive Employees", "HR Payroll", "Inactive flag wale employees ko skip karke active count nikalna.", """
using System;

class Program
{
    static void Main()
    {
        string[] names = { "Neha", "Raj", "Simran", "Vikram" };
        bool[] active = { true, false, true, false };
        int paid = 0;

        for (int i = 0; i < names.Length; i++)
        {
            if (!active[i])
            {
                continue;
            }
            paid++;
            Console.WriteLine($"Paid: {names[i]}");
        }
        Console.WriteLine($"Total Paid: {paid}");
    }
}
""", "Paid: Neha\nPaid: Simran\nTotal Paid: 2", 1, true),
                Example("Filter Positive Temperatures", "Weather App", "Zero ya below-freezing readings skip karke warm days print karna.", """
using System;

class Program
{
    static void Main()
    {
        int[] temps = { -2, 18, 0, 24, 30 };
        for (int i = 0; i < temps.Length; i++)
        {
            if (temps[i] <= 0)
            {
                continue;
            }
            Console.WriteLine($"Warm: {temps[i]}C");
        }
    }
}
""", "Warm: 18C\nWarm: 24C\nWarm: 30C", 2),
                Example("Multiple Guard Clauses", "E-commerce", "Cancelled ya zero-amount orders skip karke net revenue nikalna.", """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal[] totals = { 100.50m, 0m, 250.00m, -20m };
        bool[] cancelled = { false, false, true, false };
        decimal revenue = 0m;

        for (int i = 0; i < totals.Length; i++)
        {
            if (cancelled[i]) continue;
            if (totals[i] <= 0m) continue;
            revenue += totals[i];
        }
        Console.WriteLine($"Revenue: {revenue.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""", "Revenue: 100.50", 3)
            },
            Exercises = new List<PracticeExercise>
            {
                Exercise(
                    "Sum Only Even Numbers (1 to 8)",
                    "`for` loop se 1 se 8 tak iterate karein; odd numbers ko `continue` se skip karke even numbers ka total `Even Sum: {sum}` print karein.",
                    """
using System;

class Program
{
    static void Main()
    {
        int sum = 0;
        for (int i = 1; i <= 8; i++)
        {
            // odd skip karein
            sum += i;
        }
        Console.WriteLine($"Even Sum: {sum}");
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int sum = 0;
        for (int i = 1; i <= 8; i++)
        {
            if (i % 2 != 0) continue;
            sum += i;
        }
        Console.WriteLine($"Even Sum: {sum}");
    }
}
""",
                    "Even Sum: 20",
                    "`if (i % 2 != 0) continue;` add karein.",
                    1,
                    10,
                    DifficultyLevel.Beginner)
            },
            QuizQuestions = new List<QuizQuestion>
            {
                // Pos 1
                Question("`for` loop mein `continue` chalne par `i++` (iterator) ke saath kya hota hai?",
                    "`for` loop mein `continue` seedha iterator expression execute karta hai, phir condition check karta hai.",
                    1,
                    ("`i++` normally execute hota hai", true),
                    ("`i++` skip hokar infinite loop ban jaata hai", false),
                    ("`i` reset hokar 0 ho jaata hai", false),
                    ("Compiler warning deta hai", false)),
                // Pos 2
                Question("Deeply nested `if` blocks ko flatten karne ka clean loop pattern kaunsa hai?",
                    "Inverted condition ke saath `if (!valid) continue;` guard clause readability improve karta hai.",
                    2,
                    ("Har condition ke liye `goto` likhna", false),
                    ("Guard-clause `if (!valid) continue;` use karna", true),
                    ("`break` lagakar loop restart karna", false),
                    ("Extra `while (true)` wrap karna", false)),
                // Pos 3
                QuestionWithCode("Is code ka exact output kya hoga?",
                    "for (int i = 1; i <= 5; i++) { if (i == 2 || i == 4) continue; Console.Write(i); }",
                    "`2` aur `4` skip hone ke baad `135` print hota hai.",
                    3,
                    ("12345", false),
                    ("24", false),
                    ("135", true),
                    ("1", false))
            }
        }
    };
}
