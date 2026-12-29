using CSharpAcademy.Models.Entities;
using CSharpAcademy.Models.Enums;
using static CSharpAcademy.Data.Seed.SeedHelpers;

namespace CSharpAcademy.Data.Seed;

/// <summary>
/// Module 10: C# While Loop — Part 2 (Lessons 6–10).
/// Covers While Loop with User Input, Counters &amp; Accumulators, Nested While Loops,
/// Real-World While Loop Examples, and the Number Guessing Game Challenge.
/// Part 2 answer distribution: Pos1=4, Pos2=4, Pos3=3, Pos4=4 (total 15).
/// Combined M10 answer distribution: Pos1=8, Pos2=8, Pos3=7, Pos4=7 (total 30).
/// </summary>
public static class Module10WhileLoopPart2Seeder
{
    public static List<Lesson> GetLessons(int moduleId) => new()
    {
        // ============================================================
        // 6. While Loop with User Input
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 6,
            Title = "While Loop with User Input",
            Slug = "csharp-while-loop-user-input",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 16,
            ShortSummary = "Invalid user input ko safely retry aur validate karne ke liye `while` + `TryParse` pattern.",
            LearningObjectivesJson = Json(new[]
            {
                "Sentinel value (e.g. `\"exit\"`, `0`, `-1`) ke saath `while` loop control karna.",
                "`int.TryParse` ke saath user input validation loop likhna.",
                "`Console.ReadLine()` `null` returning edge-case safely handle karna."
            }),
            WhatIsConcept = "Jab tak user valid value ya exit command (sentinel) na de, `while` loop prompt ko repeat karta rehta hai — yeh interactive CLI apps aur validation ka classic use case hai.",
            WhyWeNeedIt = "Users kabhi galat text (`abc`), blank input, ya out-of-range age (`-5`) de dete hain. Crash karne ke bajay `while` loop politely valid input milne tak retry karta hai.",
            HinglishExplanation = "User input ke saath 2 common patterns hote hain:\n1. **Validation Loop:** Jab tak `int.TryParse` fail ho ya range invalid ho, dubara poochho.\n2. **Sentinel Loop:** Jab tak user `\"exit\"` ya `0` type na kare, entries accept karte raho.\n\n*Tip:* Interactive terminal mein `Console.ReadLine()` use hota hai; automated tests/runners mein hum simulated `string[] inputs` queue use karke har input scenario reliably verify kar sakte hain!",
            EnglishTechnicalDefinition = "Input-validation while loops repeat prompts until parsed input satisfies type and domain constraints or matches a sentinel termination value.",
            SyntaxCode = """
// Real interactive terminal pattern:
string? input = Console.ReadLine();
while (input != null && input != "exit")
{
    // Process input
    input = Console.ReadLine();
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        // Simulated user inputs (interactive apps read from Console.ReadLine())
        string[] inputs = { "abc", "-5", "24" };
        int index = 0;
        int age = 0;
        bool isValid = false;

        while (!isValid && index < inputs.Length)
        {
            string raw = inputs[index++];
            if (int.TryParse(raw, out age) && age >= 1 && age <= 120)
            {
                isValid = true;
                Console.WriteLine($"Accepted age: {age}");
            }
            else
            {
                Console.WriteLine($"Invalid input '{raw}', please retry.");
            }
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("string[] inputs = { \"abc\", \"-5\", \"24\" };", "3 simulated user entries: text, negative number, aur valid age."),
                Line("int.TryParse(raw, out age)", "Crash-safe parsing — invalid text par `false` return karta hai."),
                Line("age >= 1 && age <= 120", "Domain range check ensures logical age value."),
                Line("isValid = true;", "Valid input milte hi loop next check par terminate ho jaata hai.")
            }),
            ExpectedOutput = "Invalid input 'abc', please retry.\nInvalid input '-5', please retry.\nAccepted age: 24",
            HowItWorksInternally = "`Console.ReadLine()` stream EOF hone par `null` return karta hai. Agar loop sirf `while (input != \"exit\")` check kare aur `null` check na ho, to redirected stdin par infinite loop ban sakta hai.",
            AspNetCoreUsage = "Web APIs mein same validation philosophy request retries, CSV import row validation aur interactive CLI migration tools mein use hoti hai.",
            AspNetCoreCodeExample = """
string? line;
while ((line = await reader.ReadLineAsync()) != null)
{
    if (string.IsNullOrWhiteSpace(line)) continue;
    ProcessCsvRow(line);
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Console.ReadLine() ko null check bina use karna", "while (input != \"exit\")\n{\n    input = Console.ReadLine();\n}", "while (input != null && input != \"exit\")\n{\n    input = Console.ReadLine();\n}", "EOF milne par `ReadLine()` `null` deta hai — `null != \"exit\"` hamesha `true` rehkar infinite loop ban jaata hai!"),
                Mistake("int.Parse se invalid input par crash", "int num = int.Parse(raw);", "bool ok = int.TryParse(raw, out int num);", "`TryParse` invalid text par exception throw nahi karta.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Hamesha `int.TryParse` / `decimal.TryParse` use karein user input parsing ke liye.",
                "EOF/null handling ke saath sentinel check lagayein (`input != null`)."
            }),
            QuickNotesJson = Json(new[]
            {
                "Sentinel value = special value (like `\"exit\"`, `0`, `-1`) that stops input.",
                "Always guard `Console.ReadLine()` loops against `null`."
            }),
            Summary = "User input ke saath `while` loop validation aur sentinel-based repetition cleanly handle karta hai jab `TryParse` aur `null` guard use kiye jayein.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        string[] inputs = { "0", "hello", "15" };
        int i = 0;
        while (i < inputs.Length)
        {
            if (int.TryParse(inputs[i], out int n) && n > 0)
                Console.WriteLine($"Valid: {n}");
            else
                Console.WriteLine($"Skipped: {inputs[i]}");
            i++;
        }
    }
}
""",
            IsPublished = true,
            Examples =
            {
                Example(
                    "Sentinel Command Loop",
                    "Beginner",
                    "`\"exit\"` milte hi command loop ruk jaata hai.",
                    """
using System;

class Program
{
    static void Main()
    {
        string[] commands = { "start", "status", "exit", "ignored" };
        int i = 0;

        while (i < commands.Length && commands[i] != "exit")
        {
            Console.WriteLine($"Running command: {commands[i]}");
            i++;
        }
        Console.WriteLine("Session ended.");
    }
}
""",
                    "Running command: start\nRunning command: status\nSession ended.",
                    1
                ),
                Example(
                    "ATM PIN Retry Validation",
                    "Real-World",
                    "Max 3 tries ke andar sahi PIN enter hone par access grant karna.",
                    """
using System;

class Program
{
    static void Main()
    {
        string[] pinEntries = { "1111", "4321" };
        const string correctPin = "4321";
        int idx = 0;
        bool unlocked = false;

        while (!unlocked && idx < pinEntries.Length && idx < 3)
        {
            string entry = pinEntries[idx++];
            if (entry == correctPin)
            {
                unlocked = true;
                Console.WriteLine($"Attempt {idx}: PIN accepted");
            }
            else
            {
                Console.WriteLine($"Attempt {idx}: Wrong PIN");
            }
        }
    }
}
""",
                    "Attempt 1: Wrong PIN\nAttempt 2: PIN accepted",
                    2,
                    true
                ),
                Example(
                    "Reading Valid Prices with CultureInfo",
                    "Enterprise",
                    "`TryParse` ke saath decimal prices validate karke sum karna.",
                    """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        string[] rawPrices = { "19.50", "N/A", "30.25" };
        int idx = 0;
        decimal total = 0m;

        while (idx < rawPrices.Length)
        {
            if (decimal.TryParse(rawPrices[idx], NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price))
            {
                total += price;
            }
            else
            {
                Console.WriteLine($"Ignored bad price: {rawPrices[idx]}");
            }
            idx++;
        }
        Console.WriteLine("Total: " + total.ToString("F2", CultureInfo.InvariantCulture));
    }
}
""",
                    "Ignored bad price: N/A\nTotal: 49.75",
                    3,
                    true
                )
            },
            Exercises =
            {
                Exercise(
                    "Validate Simulated PIN Attempts",
                    "Simulated inputs `{ \"0000\", \"9999\", \"2580\" }` par `while` loop chalao aur correct PIN `\"2580\"` milne tak `Wrong` print karo, aur match par `Access Granted` print karke loop roko.",
                    """
using System;

class Program
{
    static void Main()
    {
        string[] entries = { "0000", "9999", "2580" };
        int i = 0;
        bool granted = false;
        // TODO: while loop se PIN check karein

    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        string[] entries = { "0000", "9999", "2580" };
        int i = 0;
        bool granted = false;
        while (!granted && i < entries.Length)
        {
            if (entries[i] == "2580")
            {
                Console.WriteLine("Access Granted");
                granted = true;
            }
            else
            {
                Console.WriteLine("Wrong");
            }
            i++;
        }
    }
}
""",
                    "Wrong\nWrong\nAccess Granted",
                    "Condition `!granted && i < entries.Length` use karein aur match par `granted = true;` set karein.",
                    1,
                    15,
                    DifficultyLevel.Beginner
                )
            },
            QuizQuestions =
            {
                Question(
                    "`while` loop mein `Console.ReadLine()` ke saath `null` check kyun zaroori hai?",
                    "Input stream EOF (End Of File) par `null` return karti hai; bina null check ke sentinel comparison hamesha `true` reh sakta hai.",
                    1,
                    ("Sirf memory free karne ke liye", false),
                    ("Colors enable karne ke liye", false),
                    ("Kyunki `ReadLine()` sirf integers deta hai", false),
                    ("EOF par `null` return hone se infinite loop banne se rokne ke liye", true)
                ),
                Question(
                    "User text ko integer mein safely validate karne ke liye best method kaunsa hai?",
                    "`int.TryParse` invalid text par exception throw karne ke bajay `false` return karta hai.",
                    2,
                    ("`int.TryParse`", true),
                    ("`int.Parse`", false),
                    ("`Convert.ToInt32`", false),
                    ("`(int)input` cast", false)
                ),
                Question(
                    "Sentinel value ka kya matlab hota hai?",
                    "Sentinel ek special stop value (jaise `\"exit\"`, `0`, ya `-1`) hoti hai jo loop ko batati hai ki input khatam ho gaya.",
                    3,
                    ("Sabse bada integer value", false),
                    ("Ek special input value jo loop terminate karti hai", true),
                    ("Ek compiler warning code", false),
                    ("Sirf negative decimal number", false)
                )
            }
        },

        // ============================================================
        // 7. While Loop with Counters and Accumulators
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 7,
            Title = "While Loop with Counters and Accumulators",
            Slug = "csharp-while-loop-counters-accumulators",
            DifficultyLevel = DifficultyLevel.Beginner,
            EstimatedMinutes = 15,
            ShortSummary = "Running totals, averages, digit counts aur pass/fail tallies track karne ke liye counter aur accumulator variables.",
            LearningObjectivesJson = Json(new[]
            {
                "Counter (`count++`) aur Accumulator (`total += value`) ka exact difference samajhna.",
                "Numbers ka sum, average aur digit sum `while` loop se calculate karna.",
                "Accumulator variables ko loop ke BAHAR initialize karna."
            }),
            WhatIsConcept = "**Counter** batata hai koi event **kitni baar** hua (`count++`). **Accumulator** har iteration ki values ko ek saath **jodta/combine** karta hai (`sum += value`, `product *= value`).",
            WhyWeNeedIt = "Billing totals, quiz averages, passed student count, bank statement balances — lagbhag har business calculation counter + accumulator pattern par banti hai.",
            HinglishExplanation = "- **Counter** (`count = 0` → `count++`): gintī karta hai (*'kitne items?'*).\n- **Accumulator** (`sum = 0` → `sum += price`): total ikattha karta hai (*'kul kitna hua?'*).\n- **Golden Rule:** Dono variables ko hamesha `while` loop ke **BAHAR** initialize karein! Agar loop ke andar `int sum = 0;` likh diya to har round mein reset hokar `0` ho jayega.",
            EnglishTechnicalDefinition = "A counter increments by a constant step to tally occurrences, whereas an accumulator aggregates iteration values into a running total, product, or summary metric.",
            SyntaxCode = """
int count = 0;      // Counter initialized OUTSIDE loop
int sum = 0;        // Accumulator initialized OUTSIDE loop

while (condition)
{
    sum += value;   // Accumulate
    count++;        // Count
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int n = 1;
        int sum = 0;
        int count = 0;

        while (n <= 5)
        {
            sum += n;
            count++;
            n++;
        }

        Console.WriteLine($"Count: {count}, Sum: {sum}");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int sum = 0;", "Addition ka identity element `0` hai (multiplication ke liye `1`!)."),
                Line("sum += n;", "Running total: 0 → 1 → 3 → 6 → 10 → 15."),
                Line("count++;", "Total 5 numbers processed.")
            }),
            ExpectedOutput = "Count: 5, Sum: 15",
            HowItWorksInternally = "Counters/accumulators local stack variables (CPU registers) mein rehte hain — extra memory allocation zero hota hai, isliye lakhs of numbers bhi microseconds mein aggregate ho jaate hain.",
            AspNetCoreUsage = "Order checkout total calculation, dashboard analytics, batch upload error counters (`successCount`, `failedCount`) yehi pattern use karte hain.",
            AspNetCoreCodeExample = """
decimal subtotal = 0m;
int itemCount = 0;
foreach (var item in cart.Items)
{
    subtotal += item.Price * item.Quantity;
    itemCount += item.Quantity;
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Accumulator ko loop ke andar declare karna", "while (n <= 5)\n{\n    int sum = 0;\n    sum += n;\n    n++;\n}", "int sum = 0;\nwhile (n <= 5)\n{\n    sum += n;\n    n++;\n}", "Har iteration par `sum` phir se `0` ban jaata hai aur final total galat milta hai!"),
                Mistake("Factorial/product accumulator 0 se start karna", "int product = 0;\nproduct *= n;", "int product = 1;\nproduct *= n;", "0 se multiply karne par result hamesha 0 rahega — multiplication accumulator `1` se initialize karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Sum accumulator = `0` (`0m`), Product accumulator = `1`.",
                "Descriptive names use karein: `passedCount`, `totalAmount`."
            }),
            QuickNotesJson = Json(new[]
            {
                "Counter counts events; Accumulator sums/combines values.",
                "Always initialize both OUTSIDE the loop."
            }),
            Summary = "Counters occurrences track karte hain aur accumulators running totals banate hain — dono ko loop ke bahar initialize karna zaroori hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int[] marks = { 70, 45, 88, 32, 91 };
        int i = 0, passed = 0, total = 0;
        while (i < marks.Length)
        {
            total += marks[i];
            if (marks[i] >= 40) passed++;
            i++;
        }
        Console.WriteLine($"Total={total}, Passed={passed}");
    }
}
""",
            IsPublished = true,
            Examples =
            {
                Example(
                    "Sum of Digits Using While",
                    "Beginner",
                    "`% 10` aur `/ 10` se kisi number ke digits ka sum aur count nikalna.",
                    """
using System;

class Program
{
    static void Main()
    {
        int num = 472;
        int digitSum = 0;
        int digitCount = 0;

        while (num > 0)
        {
            digitSum += num % 10;
            digitCount++;
            num /= 10;
        }

        Console.WriteLine($"Digits: {digitCount}, Sum: {digitSum}");
    }
}
""",
                    "Digits: 3, Sum: 13",
                    1
                ),
                Example(
                    "Factorial Using Multiplication Accumulator",
                    "Real-World",
                    "`product = 1` initialize karke `5!` calculate karna.",
                    """
using System;

class Program
{
    static void Main()
    {
        int n = 5;
        int product = 1;

        while (n > 1)
        {
            product *= n;
            n--;
        }

        Console.WriteLine($"5! = {product}");
    }
}
""",
                    "5! = 120",
                    2
                ),
                Example(
                    "Shopping Cart Invoice Totals",
                    "Enterprise",
                    "`CultureInfo.InvariantCulture` ke saath exact currency total aur item count.",
                    """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal[] prices = { 149.50m, 299.00m, 51.50m };
        int i = 0;
        int count = 0;
        decimal total = 0m;

        while (i < prices.Length)
        {
            total += prices[i];
            count++;
            i++;
        }

        decimal avg = total / count;
        Console.WriteLine($"Items: {count}, Total: {total.ToString("F2", CultureInfo.InvariantCulture)}, Avg: {avg.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
""",
                    "Items: 3, Total: 500.00, Avg: 166.67",
                    3,
                    true
                )
            },
            Exercises =
            {
                Exercise(
                    "Calculate Sum of Even Numbers (1 to 10)",
                    "Ek `while` loop likho jo `1` se `10` tak saare even numbers count kare aur unka sum nikale. Exact output: `Even Count: 5, Sum: 30`.",
                    """
using System;

class Program
{
    static void Main()
    {
        int n = 1;
        int count = 0;
        int sum = 0;
        // TODO: while loop se even count aur sum calculate karein

        Console.WriteLine($"Even Count: {count}, Sum: {sum}");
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
        int count = 0;
        int sum = 0;
        while (n <= 10)
        {
            if (n % 2 == 0)
            {
                count++;
                sum += n;
            }
            n++;
        }
        Console.WriteLine($"Even Count: {count}, Sum: {sum}");
    }
}
""",
                    "Even Count: 5, Sum: 30",
                    "`if (n % 2 == 0)` ke andar `count++;` aur `sum += n;` likhein; `n++;` har round mein chalao.",
                    1,
                    10,
                    DifficultyLevel.Beginner
                )
            },
            QuizQuestions =
            {
                Question(
                    "Agar `sum` accumulator ko `while` loop ke andar `int sum = 0;` declare karein to kya hoga?",
                    "Har iteration mein naya `sum = 0` ban jaata hai, isliye previous total lost ho jaata hai.",
                    1,
                    ("Total double ho jayega", false),
                    ("Compile error aayega", false),
                    ("Har iteration par `sum` reset hokar `0` ho jayega", true),
                    ("Loop infinite chalega", false)
                ),
                Question(
                    "Product/Factorial calculate karne ke liye accumulator variable kis initial value se start hona chahiye?",
                    "Multiplication ka identity element `1` hota hai; `0` se start karne par result hamesha `0` rahega.",
                    2,
                    ("`0`", false),
                    ("`-1`", false),
                    ("`null`", false),
                    ("`1`", true)
                ),
                Question(
                    "Counter aur Accumulator mein main difference kya hai?",
                    "Counter occurrences count karta hai (`count++`), jabki accumulator values ko combine/sum karta hai (`sum += val`).",
                    3,
                    ("Counter events count karta hai; accumulator values ka running total banata hai", true),
                    ("Dono bilkul same hote hain", false),
                    ("Accumulator sirf `string` ke liye hota hai", false),
                    ("Counter sirf `for` loop mein chalta hai", false)
                )
            }
        },

        // ============================================================
        // 8. Nested While Loops
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 8,
            Title = "Nested While Loops",
            Slug = "csharp-nested-while-loops",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 17,
            ShortSummary = "Ek `while` loop ke andar dusra `while` loop — rows/columns, mini tables aur inner variable reset rule.",
            LearningObjectivesJson = Json(new[]
            {
                "Outer vs inner loop execution multiplication (`rows × cols`) samajhna.",
                "Inner control variable ko har outer iteration mein reset karna.",
                "Grid coordinates aur mini multiplication tables nested `while` se banana."
            }),
            WhatIsConcept = "**Nested `while` loop** ka matlab hai ek outer `while` loop ke body ke andar ek ya zyada inner `while` loops hona.",
            WhyWeNeedIt = "2D grids (rows × columns), cinema seat maps, multiplication charts aur batch-within-batch processing ke liye nested loops use hote hain.",
            HinglishExplanation = "**Non-nested vs Nested loop:**\n- **Non-nested loop:** Ek line mein chalta hai (e.g., 5 iterations → **O(n)**).\n- **Nested loop:** Clock ke hours (outer) aur minutes (inner) ki tarah! Outer `1` baar badhta hai, tab inner **poora cycle** complete karta hai (`3 × 4 = 12` total steps → **O(n × m)**).\n\n**Most Important Rule:** Inner loop variable (`int col = 1;`) ko hamesha **outer loop ke andar** (inner loop se just pehle) reset karein — warna second row par inner loop 0 baar chalega!",
            EnglishTechnicalDefinition = "A nested while loop places one while loop inside another; the inner loop executes its full range of iterations for every single iteration of the outer loop.",
            SyntaxCode = """
int row = 1;
while (row <= 3)
{
    int col = 1; // MUST reset inside outer loop!
    while (col <= 3)
    {
        Console.Write($"{row},{col} ");
        col++;
    }
    Console.WriteLine();
    row++;
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        int row = 1;
        while (row <= 3)
        {
            int col = 1;
            while (col <= 3)
            {
                Console.Write($"({row},{col}) ");
                col++;
            }
            Console.WriteLine();
            row++;
        }
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("int row = 1;", "Outer loop 3 rows handle karta hai."),
                Line("int col = 1;", "Har nayi row par `col` dubara `1` se reset hota hai!"),
                Line("while (col <= 3)", "Har row ke liye 3 columns print hoti hain (total `3 × 3 = 9` prints)."),
                Line("Console.WriteLine();", "Har row ke end mein new line.")
            }),
            ExpectedOutput = "(1,1) (1,2) (1,3) \n(2,1) (2,2) (2,3) \n(3,1) (3,2) (3,3)",
            HowItWorksInternally = "Outer `n` baar aur inner `m` baar chale to total work `n × m` hota hai. Large inputs (e.g. `10,000 × 10,000 = 100M`) par nested loops slow ho sakte hain — isliye Dictionary/HashSet alternatives seekhna aage helpful hota hai.",
            AspNetCoreUsage = "Matrix report exports, calendar week/day grids, seat allocation layouts aur multi-tenant batch jobs nested loops use karte hain.",
            AspNetCoreCodeExample = """
int week = 1;
while (week <= 4)
{
    int day = 1;
    while (day <= 7)
    {
        schedule.Add($"W{week}-D{day}");
        day++;
    }
    week++;
}
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Inner counter ko reset karna bhoolna", "int col = 1;\nwhile (row <= 3)\n{\n    while (col <= 3) { col++; }\n    row++;\n}", "while (row <= 3)\n{\n    int col = 1;\n    while (col <= 3) { col++; }\n    row++;\n}", "Row 1 ke baad `col` `4` reh jaata hai, isliye Row 2 aur Row 3 skip ho jaati hain!")
            }),
            BestPracticesJson = Json(new[]
            {
                "Nesting depth 2–3 levels tak limited rakhein; usse zyada hone par inner loop ko alag method mein extract karein.",
                "Inner variable ko outer loop ke andar hi declare aur initialize karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "Total inner executions = outer count × inner count.",
                "Always reset the inner loop counter inside the outer loop."
            }),
            Summary = "Nested `while` loops 2D grids aur grouped cycles execute karte hain — inner variable ko har outer round mein reset karna zaroori hai.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int r = 1;
        while (r <= 2)
        {
            int c = 1;
            while (c <= 3)
            {
                Console.Write($"R{r}C{c} ");
                c++;
            }
            Console.WriteLine();
            r++;
        }
    }
}
""",
            IsPublished = true,
            Examples =
            {
                Example(
                    "Seat Grid Generator",
                    "Beginner",
                    "Cinema hall rows A/B (1..2) aur seats 1..4 ka layout print karna.",
                    """
using System;

class Program
{
    static void Main()
    {
        int row = 1;
        while (row <= 2)
        {
            int seat = 1;
            while (seat <= 4)
            {
                Console.Write($"R{row}S{seat} ");
                seat++;
            }
            Console.WriteLine();
            row++;
        }
    }
}
""",
                    "R1S1 R1S2 R1S3 R1S4 \nR2S1 R2S2 R2S3 R2S4",
                    1
                ),
                Example(
                    "Mini Multiplication Grid (1 to 3)",
                    "Real-World",
                    "Nested `while` se 1..3 ka compact multiplication chart.",
                    """
using System;

class Program
{
    static void Main()
    {
        int i = 1;
        while (i <= 3)
        {
            int j = 1;
            while (j <= 3)
            {
                Console.Write($"{i * j} ");
                j++;
            }
            Console.WriteLine();
            i++;
        }
    }
}
""",
                    "1 2 3 \n2 4 6 \n3 6 9",
                    2
                ),
                Example(
                    "Department Batch Processing",
                    "Enterprise",
                    "Har department batch ke andar subtasks process karna.",
                    """
using System;

class Program
{
    static void Main()
    {
        int batch = 1;
        int totalTasks = 0;

        while (batch <= 2)
        {
            int task = 1;
            while (task <= 3)
            {
                totalTasks++;
                Console.WriteLine($"Batch {batch} - Task {task}");
                task++;
            }
            batch++;
        }
        Console.WriteLine($"Total tasks processed: {totalTasks}");
    }
}
""",
                    "Batch 1 - Task 1\nBatch 1 - Task 2\nBatch 1 - Task 3\nBatch 2 - Task 1\nBatch 2 - Task 2\nBatch 2 - Task 3\nTotal tasks processed: 6",
                    3,
                    true
                )
            },
            Exercises =
            {
                Exercise(
                    "Print 3×2 Number Grid",
                    "Nested `while` loop se 3 rows × 2 columns print karo (`1 2`, `1 2`, `1 2` — har line space-separated with trailing space ok).",
                    """
using System;

class Program
{
    static void Main()
    {
        int row = 1;
        // TODO: nested while loop se 3 rows of "1 2" print karein

    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int row = 1;
        while (row <= 3)
        {
            int col = 1;
            while (col <= 2)
            {
                Console.Write(col == 1 ? "1 " : "2");
                col++;
            }
            Console.WriteLine();
            row++;
        }
    }
}
""",
                    "1 2\n1 2\n1 2",
                    "Outer loop `row <= 3`, andar `int col = 1;` reset karke `col <= 2` chalayein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate
                )
            },
            QuizQuestions =
            {
                QuestionWithCode(
                    "Inner `Console.WriteLine` total kitni baar execute hoga?",
                    """
int r = 1;
while (r <= 4)
{
    int c = 1;
    while (c <= 3)
    {
        Console.WriteLine($"{r}-{c}");
        c++;
    }
    r++;
}
""",
                    "Outer 4 baar × Inner 3 baar = 12 total executions.",
                    1,
                    ("7 baar", false),
                    ("12 baar", true),
                    ("4 baar", false),
                    ("3 baar", false)
                ),
                Question(
                    "Agar nested `while` loop mein inner counter `col = 1` ko outer loop ke BAHAR initialize karein aur reset na karein, to kya hoga?",
                    "Pehli row complete hone par `col` condition tod chuka hota hai, isliye agli rows par inner loop 0 baar chalta hai.",
                    2,
                    ("Compile error aayega", false),
                    ("Output exact same rahega", false),
                    ("Row 1 ke baad inner loop agli rows par dubara nahi chalega", true),
                    ("Outer loop skip ho jayega", false)
                ),
                Question(
                    "Non-nested loop aur nested loop mein performance ka kya difference hai?",
                    "Single loop O(n) steps leta hai, jabki 2-level nested loop O(n × m) steps leta hai.",
                    3,
                    ("Nested loop hamesha faster hota hai", false),
                    ("Dono hamesha same steps lete hain", false),
                    ("Single loop memory allocate karta hai", false),
                    ("Single loop linear (n) hota hai; nested loop multiplicative (n × m) hota hai", true)
                )
            }
        },

        // ============================================================
        // 9. Real-World While Loop Examples
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 9,
            Title = "Real-World While Loop Examples",
            Slug = "csharp-while-loop-real-world",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 16,
            ShortSummary = "Pagination, compound interest savings, API retry backoff aur wallet dispensing jaise real-world `while` workflows.",
            LearningObjectivesJson = Json(new[]
            {
                "Real business scenarios mein `while` loop ko `for` loop ke upar kab choose karein.",
                "Compound savings growth target, queue draining aur ATM note dispensing build karna.",
                "Decimals (`decimal` + `CultureInfo.InvariantCulture`) ke saath clean financial output dena."
            }),
            WhatIsConcept = "Real software mein exact iteration count pehle se unknown hota hai — *'kab tak savings goal hit hoga?'*, *'kab tak queue empty hogi?'*, *'kab tak retries chalenge?'*. Yehi `while` loop ka asli superpower hai.",
            WhyWeNeedIt = "Production code mein loops textbook counting se zyada business termination rules (`balance >= target`, `queueRemaining > 0`) express karte hain.",
            HinglishExplanation = "Jab aapko **'kitni baar?'** pata ho to `for` loop lo; jab aapko **'kab tak?'** pata ho to `while` loop lo!\n\nReal-world examples:\n- **Savings Goal:** *'Jab tak savings ₹10,000 na pahunche, monthly deposit aur interest add karte raho.'*\n- **Job Queue:** *'Jab tak pending jobs > 0 hain, next job process karo.'*\n- **ATM Cash Dispenser:** *'Jab tak remaining amount >= ₹500 hai, ₹500 ka note do.'*",
            EnglishTechnicalDefinition = "Real-world while loops model convergence, resource draining, retry policies, and threshold-driven business workflows whose iteration count is determined dynamically at runtime.",
            SyntaxCode = """
while (hasPendingWork && withinBudget)
{
    ProcessNextUnit();
    UpdateState();
}
""",
            BasicExampleCode = """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal balance = 1000m;
        decimal target = 1500m;
        decimal monthlyDeposit = 200m;
        int months = 0;

        while (balance < target)
        {
            months++;
            balance += monthlyDeposit;
            Console.WriteLine($"Month {months}: Balance = {balance.ToString("F2", CultureInfo.InvariantCulture)}");
        }

        Console.WriteLine($"Goal reached in {months} months!");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("while (balance < target)", "Humein pehle se exact months calculate nahi karne — goal hit hote hi loop rukta hai."),
                Line("balance += monthlyDeposit;", "Har month `200m` add hota hai (`1200`, `1400`, `1600`).")
            }),
            ExpectedOutput = "Month 1: Balance = 1200.00\nMonth 2: Balance = 1400.00\nMonth 3: Balance = 1600.00\nGoal reached in 3 months!",
            HowItWorksInternally = "Convergence loops mein floating-point rounding drift se bachne ke liye monetary values hamesha `decimal` mein store karein (`m` suffix).",
            AspNetCoreUsage = "Background email queues, cloud blob pagination (`continuationToken != null`), aur retry handlers ASP.NET Core mein isi structure se likhe jaate hain.",
            AspNetCoreCodeExample = """
string? token = null;
do
{
    var page = await _storage.ListBlobsAsync(token, ct);
    token = page.ContinuationToken;
} while (token != null);
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Currency math ke liye double use karna", "double total = 0.1 + 0.2;", "decimal total = 0.1m + 0.2m;", "`double` binary precision error (`0.30000000000000004`) de sakta hai; money ke liye `decimal` use karein.")
            }),
            BestPracticesJson = Json(new[]
            {
                "Financial accumulation mein `decimal` aur `CultureInfo.InvariantCulture` use karein.",
                "Har dynamic loop ke saath ek upper-bound safety limit (`maxMonths`, `maxRetries`) consider karein."
            }),
            QuickNotesJson = Json(new[]
            {
                "`while` shines when answering 'UNTIL WHEN?' rather than 'HOW MANY TIMES?'",
                "Use `decimal` for financial loops."
            }),
            Summary = "Savings targets, ATM note dispensing, aur queue workers sab condition-driven `while` loops ke real-world examples hain.",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        int amount = 1700;
        int notes500 = 0;
        while (amount >= 500)
        {
            amount -= 500;
            notes500++;
        }
        Console.WriteLine($"500 notes: {notes500}, Remaining: {amount}");
    }
}
""",
            IsPublished = true,
            Examples =
            {
                Example(
                    "ATM ₹500 Note Dispenser",
                    "Beginner",
                    "Jab tak amount >= 500 hai, ₹500 notes dispense karke remaining amount nikalna.",
                    """
using System;

class Program
{
    static void Main()
    {
        int amount = 2300;
        int count500 = 0;

        while (amount >= 500)
        {
            amount -= 500;
            count500++;
        }
        Console.WriteLine($"500-notes: {count500}, Balance left: {amount}");
    }
}
""",
                    "500-notes: 4, Balance left: 300",
                    1,
                    true
                ),
                Example(
                    "Download Progress Simulator",
                    "Real-World",
                    "Har chunk (35MB) download hone par percentage progress update karna.",
                    """
using System;

class Program
{
    static void Main()
    {
        int totalMb = 100;
        int downloaded = 0;
        int chunk = 35;

        while (downloaded < totalMb)
        {
            downloaded += chunk;
            if (downloaded > totalMb) downloaded = totalMb;
            Console.WriteLine($"Downloaded: {downloaded}%");
        }
    }
}
""",
                    "Downloaded: 35%\nDownloaded: 70%\nDownloaded: 100%",
                    2,
                    true
                ),
                Example(
                    "Compound Savings Tracker",
                    "Enterprise",
                    "Monthly 10% simulated growth ke saath target hit hone tak months track karna.",
                    """
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        decimal balance = 1000m;
        decimal goal = 1300m;
        int month = 0;

        while (balance < goal && month < 12)
        {
            month++;
            balance = Math.Round(balance * 1.10m, 2);
            Console.WriteLine($"Month {month}: {balance.ToString("F2", CultureInfo.InvariantCulture)}");
        }
    }
}
""",
                    "Month 1: 1100.00\nMonth 2: 1210.00\nMonth 3: 1331.00",
                    3,
                    true
                )
            },
            Exercises =
            {
                Exercise(
                    "ATM Cash Note Counter",
                    "`amount = 1800` se `while` loop use karke pehle `500` ke notes aur phir `100` ke notes count karo. Exact output: `500s: 3, 100s: 3`.",
                    """
using System;

class Program
{
    static void Main()
    {
        int amount = 1800;
        int n500 = 0, n100 = 0;
        // TODO: do while loops se 500 aur 100 notes count karein

        Console.WriteLine($"500s: {n500}, 100s: {n100}");
    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        int amount = 1800;
        int n500 = 0, n100 = 0;
        while (amount >= 500)
        {
            amount -= 500;
            n500++;
        }
        while (amount >= 100)
        {
            amount -= 100;
            n100++;
        }
        Console.WriteLine($"500s: {n500}, 100s: {n100}");
    }
}
""",
                    "500s: 3, 100s: 3",
                    "Pehle `while (amount >= 500)` se `n500++` aur `amount -= 500`, phir same `100` ke liye karein.",
                    1,
                    15,
                    DifficultyLevel.Intermediate
                )
            },
            QuizQuestions =
            {
                Question(
                    "Real-world scenario mein `while` loop kab `for` loop se better choice hota hai?",
                    "`while` tab best hai jab loop kisi dynamic condition/state (like `balance < goal` ya `token != null`) par rukna ho.",
                    1,
                    ("Jab condition dynamically runtime par resolve ho (e.g. balance >= goal)", true),
                    ("Sirf jab `int` variables print karne hon", false),
                    ("Jab exact iteration count 10 fixed ho", false),
                    ("Jab class declare karni ho", false)
                ),
                Question(
                    "Savings ya billing accumulator loops mein `double` ki jagah `decimal` kyun use karna chahiye?",
                    "`decimal` base-10 precision maintain karta hai, jisse paisa/currency rounding bugs avoid hote hain.",
                    2,
                    ("`double` loops mein compile error deta hai", false),
                    ("`decimal` financial rounding/precision errors avoid karta hai", true),
                    ("`decimal` sirf positive values store karta hai", false),
                    ("`double` integer division karta hai", false)
                ),
                Question(
                    "API pagination mein `while (continuationToken != null)` ke saath kya safety practice acchi hai?",
                    "Corrupted/buggy server response se infinite paging rokne ke liye `maxPages` cap lagana best practice hai.",
                    3,
                    ("`try` block hata dena", false),
                    ("Token ko uppercase karna", false),
                    ("Maximum page limit (`maxPages`) safety guard lagana", true),
                    ("`goto` statement use karna", false)
                )
            }
        },

        // ============================================================
        // 10. Practical Challenge – Number Guessing Game
        // ============================================================
        new Lesson
        {
            ModuleId = moduleId,
            OrderIndex = 10,
            Title = "Practical Challenge – Number Guessing Game",
            Slug = "csharp-while-loop-number-guessing-game",
            DifficultyLevel = DifficultyLevel.Intermediate,
            EstimatedMinutes = 20,
            ShortSummary = "Module 10 Capstone: Validation, attempt cap, high/low feedback aur win/lose state ke saath Number Guessing Game.",
            LearningObjectivesJson = Json(new[]
            {
                "`while` loop, counters, conditionals aur input validation ko ek real mini-game mein combine karna.",
                "Too High / Too Low / Invalid / Correct feedback loop design karna.",
                "Max-attempts safety limit ke saath win aur game-over dono paths handle karna."
            }),
            WhatIsConcept = "Is capstone challenge mein aap **M10 ke saare concepts** ek saath use karoge: `while` condition, attempt counter, `TryParse` validation, high/low hints aur safe exit.",
            WhyWeNeedIt = "Real programming tab samajh aati hai jab multiple concepts milkar ek complete interactive program banate hain — yeh challenge exact wahi bridge hai.",
            HinglishExplanation = "**Game Rules:**\n- Secret number fixed (e.g. `42`) rakha gaya hai taaki output deterministic test ho sake (real terminal app mein aap `Random.Shared.Next(1, 101)` use kar sakte hain!).\n- Player ke paas max **5 attempts** hain.\n- Invalid text (`\"xyz\"`) par friendly message do.\n- Valid guess par batao: **`Too low!`**, **`Too high!`**, ya **`Correct!`**\n- Win hone par attempts print karo; max attempts exhaust hone par **`Game Over!`** print karo.",
            EnglishTechnicalDefinition = "The Number Guessing Game integrates condition-controlled iteration, attempt tracking, input parsing validation, and directional feedback into a complete console workflow.",
            SyntaxCode = """
while (!won && attempts < maxAttempts && index < guesses.Length)
{
    // 1. Parse & validate guess
    // 2. Compare guess vs secret (Low / High / Exact)
    // 3. Track attempts and terminate on win or limit
}
""",
            BasicExampleCode = """
using System;

class Program
{
    static void Main()
    {
        const int secret = 42;
        const int maxAttempts = 5;
        string[] guesses = { "abc", "20", "60", "42" };

        int index = 0;
        int attempts = 0;
        bool won = false;

        while (!won && attempts < maxAttempts && index < guesses.Length)
        {
            string raw = guesses[index++];
            if (!int.TryParse(raw, out int guess))
            {
                Console.WriteLine($"Invalid guess: {raw}");
                continue;
            }

            attempts++;
            if (guess < secret)
                Console.WriteLine($"Attempt {attempts}: {guess} -> Too low!");
            else if (guess > secret)
                Console.WriteLine($"Attempt {attempts}: {guess} -> Too high!");
            else
            {
                won = true;
                Console.WriteLine($"Attempt {attempts}: {guess} -> Correct! You won in {attempts} attempts.");
            }
        }

        if (!won)
            Console.WriteLine($"Game Over! Secret was {secret}.");
    }
}
""",
            LineByLineExplanationJson = Json(new[]
            {
                Line("const int secret = 42;", "Deterministic target number; interactive version mein `Random.Shared.Next(1, 101)` use hota hai."),
                Line("if (!int.TryParse(raw, out int guess))", "Invalid input attempt waste nahi karta — friendly message print karta hai."),
                Line("attempts++;", "Sirf valid integer guesses attempts count karte hain."),
                Line("if (!won)", "Loop exit ke baad final loss state print hota hai.")
            }),
            ExpectedOutput = "Invalid guess: abc\nAttempt 1: 20 -> Too low!\nAttempt 2: 60 -> Too high!\nAttempt 3: 42 -> Correct! You won in 3 attempts.",
            HowItWorksInternally = "Notice ki is example mein `won` flag, `attempts < maxAttempts`, aur `index < guesses.Length` milkar 3-layer termination guarantee dete hain — kisi bhi edge case mein game hang nahi ho sakta.",
            AspNetCoreUsage = "Same state-machine loop pattern multiplayer game servers, quiz engines, OTP verification workflows aur CLI wizards mein use hota hai.",
            AspNetCoreCodeExample = """
if (attempt.Guess == session.SecretNumber)
    return Ok(new { Status = "Won", Attempts = session.Attempts });
return Ok(new { Status = attempt.Guess < session.SecretNumber ? "TooLow" : "TooHigh" });
""",
            CommonMistakesJson = Json(new[]
            {
                Mistake("Invalid input par loop variable na badhana", "string raw = guesses[index];\nif (!int.TryParse(raw, out int g)) continue;", "string raw = guesses[index++];\nif (!int.TryParse(raw, out int g)) continue;", "`index++` ko skip se pehle execute karein, warna invalid entry par infinite loop lag jayega!")
            }),
            BestPracticesJson = Json(new[]
            {
                "Hamesha invalid input ko attempt counter se alag handle karein.",
                "Real terminal apps mein `Random.Shared.Next(min, maxExclusive)` use karein (upper bound exclusive hota hai)."
            }),
            QuickNotesJson = Json(new[]
            {
                "Three safe exits: win flag, max attempts, or input exhaustion.",
                "M10 complete! Next module (M11): `for` loop for known iteration counts."
            }),
            Summary = "Aapne M10 Capstone successfully complete kar liya — `while` loop validation, counters, accumulators, hints aur safe exit handling ke saath!",
            StarterPlaygroundCode = """
using System;

class Program
{
    static void Main()
    {
        const int secret = 7;
        int[] guesses = { 3, 9, 7 };
        int i = 0;
        bool won = false;
        while (!won && i < guesses.Length)
        {
            int g = guesses[i++];
            if (g == secret) { won = true; Console.WriteLine("You won!"); }
            else Console.WriteLine(g < secret ? "Too low" : "Too high");
        }
    }
}
""",
            IsPublished = true,
            Examples =
            {
                Example(
                    "Winning Game Run (3 Valid Attempts)",
                    "Beginner",
                    "Low, High aur exact match feedback sequence.",
                    """
using System;

class Program
{
    static void Main()
    {
        const int secret = 15;
        int[] guesses = { 10, 20, 15 };
        int i = 0;
        bool won = false;

        while (!won && i < guesses.Length)
        {
            int g = guesses[i++];
            if (g < secret) Console.WriteLine($"{g}: Low");
            else if (g > secret) Console.WriteLine($"{g}: High");
            else { won = true; Console.WriteLine($"{g}: Won in {i}"); }
        }
    }
}
""",
                    "10: Low\n20: High\n15: Won in 3",
                    1
                ),
                Example(
                    "Game Over When Attempts Exhausted",
                    "Real-World",
                    "Max 3 tries miss hone par clean loss message.",
                    """
using System;

class Program
{
    static void Main()
    {
        const int secret = 50;
        const int maxTries = 3;
        int[] guesses = { 10, 25, 40, 50 };
        int tries = 0;
        bool won = false;

        while (!won && tries < maxTries)
        {
            int g = guesses[tries++];
            if (g == secret) won = true;
            else Console.WriteLine($"Try {tries}: {g} (miss)");
        }
        if (!won) Console.WriteLine("Game Over");
    }
}
""",
                    "Try 1: 10 (miss)\nTry 2: 25 (miss)\nTry 3: 40 (miss)\nGame Over",
                    2,
                    true
                ),
                Example(
                    "Score Calculation on Win",
                    "Enterprise",
                    "Fewer attempts = higher score formula (`100 - (attempts - 1) * 20`).",
                    """
using System;

class Program
{
    static void Main()
    {
        const int secret = 27;
        int[] guesses = { 10, 27 };
        int attempts = 0;
        bool won = false;

        while (!won && attempts < guesses.Length)
        {
            int g = guesses[attempts++];
            if (g == secret) won = true;
        }

        int score = won ? Math.Max(20, 100 - (attempts - 1) * 20) : 0;
        Console.WriteLine($"Won: {won}, Attempts: {attempts}, Score: {score}");
    }
}
""",
                    "Won: True, Attempts: 2, Score: 80",
                    3,
                    true
                )
            },
            Exercises =
            {
                Exercise(
                    "Build Number Guessing Game Loop",
                    "`secret = 25` aur `guesses = { 10, 30, 25 }` ke saath `while` loop likho. Har guess par print karo: `Too low`, `Too high`, ya `Correct in {attempts}`.",
                    """
using System;

class Program
{
    static void Main()
    {
        const int secret = 25;
        int[] guesses = { 10, 30, 25 };
        int attempts = 0;
        bool won = false;
        // TODO: while loop se Too low / Too high / Correct in N print karein

    }
}
""",
                    """
using System;

class Program
{
    static void Main()
    {
        const int secret = 25;
        int[] guesses = { 10, 30, 25 };
        int attempts = 0;
        bool won = false;
        while (!won && attempts < guesses.Length)
        {
            int g = guesses[attempts++];
            if (g < secret)
                Console.WriteLine("Too low");
            else if (g > secret)
                Console.WriteLine("Too high");
            else
            {
                won = true;
                Console.WriteLine($"Correct in {attempts}");
            }
        }
    }
}
""",
                    "Too low\nToo high\nCorrect in 3",
                    "`int g = guesses[attempts++];` lein aur `if / else if / else` se `secret` compare karein.",
                    1,
                    20,
                    DifficultyLevel.Intermediate
                )
            },
            QuizQuestions =
            {
                Question(
                    "Number Guessing Game mein `while (!won && attempts < maxAttempts)` condition ka kya faayda hai?",
                    "Dono win state aur attempt limit safely handle hote hain — koi infinite loop risk nahi rehta.",
                    1,
                    ("Sirf odd guesses allow karta hai", false),
                    ("Secret number randomly badal deta hai", false),
                    ("Loop kabhi run hi nahi hota", false),
                    ("Jeetne par ya max attempts hit hone par loop safely exit karta hai", true)
                ),
                Question(
                    "`Random.Shared.Next(1, 101)` kis range ka integer generate karta hai?",
                    "`.Next(minInclusive, maxExclusive)` mein upper bound exclusive hota hai, isliye `1` se `100` tak.",
                    2,
                    ("1 se 100 (inclusive)", true),
                    ("1 se 101 (inclusive)", false),
                    ("0 se 100 (inclusive)", false),
                    ("2 se 100 (inclusive)", false)
                ),
                Question(
                    "Agar user invalid text enter kare aur hum `index++` karne se pehle loop skip kar dein, to kya hoga?",
                    "Same invalid input baar-baar read hoga aur program infinite loop mein atak jayega.",
                    3,
                    ("Code auto-fix ho jayega", false),
                    ("Same invalid input repeat hokar infinite loop ban jayega", true),
                    ("Score double ho jayega", false),
                    ("Compile error aayega", false)
                )
            }
        }
    };
}
