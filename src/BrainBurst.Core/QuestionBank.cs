namespace BrainBurst.Core;

/// <summary>
/// All Brain Burst questions, grouped by level.
/// </summary>
public static class QuestionBank
{
    // Declared first: static fields are initialised top to bottom, and the question lists below use it.
    private static readonly string[] Letters = ["a", "b", "c", "d"];

    public static IReadOnlyList<Question> For(Level level) => level switch
    {
        Level.Easy => Easy,
        Level.Moderate => Moderate,
        Level.Hard => Hard,
        _ => throw new ArgumentOutOfRangeException(nameof(level))
    };

    public static string Instructions(Level level) => level switch
    {
        Level.Easy => "Multiple Choice. Choose the right letter.",
        Level.Moderate => "Identification. Input the right answer.",
        Level.Hard => "Word Problem. Input the right answer.",
        _ => throw new ArgumentOutOfRangeException(nameof(level))
    };

    // ---------------------------------------------------------------
    // Easy level: multiple choice
    // ---------------------------------------------------------------
    public static readonly IReadOnlyList<Question> Easy =
    [
        MultipleChoice("What does PEMDAS stand for?",
            ["Parenthesis, Equal, Multiplication, Division, Addition, Subtraction",
             "Parenthesis, Equation, Mathematics, Derivatives, Ask, Solve",
             "Parenthesis, Exponents, Multiplication, Division, Addition, and Subtraction"], "c"),
        MultipleChoice("What is 5 multiplied by 3?", ["10", "15", "20"], "b"),
        MultipleChoice("What is the square root of 25?", ["3", "5", "7"], "b"),
        MultipleChoice("What is the first operation in the PEMDAS order of operations?",
            ["Multiplication", "Division", "Parentheses"], "c"),
        MultipleChoice("In the expression 3 + 5 × 2, what operation should be performed first?",
            ["Addition", "Multiplication", "Division"], "b"),
        MultipleChoice("What is the result of (4 + 2) × 3?", ["18", "24", "36"], "a"),
        MultipleChoice("Which operation comes after addition in the PEMDAS order?",
            ["Subtraction", "Multiplication", "Division"], "a"),
        // The addition is the operation inside the parentheses, so both b and c are accepted.
        MultipleChoice("If you have the expression 8 ÷ (2 + 1), what should you do first?",
            ["Division", "Addition", "Parenthesis"], "b", alsoCorrect: "c"),
        MultipleChoice("What is the value of 5 × (2 + 3) - 4 ÷ 2?", ["23", "27", "29"], "a"),
        MultipleChoice("In the expression 6 × (4 - 2), what operation should be done first?",
            ["Multiplication", "Subtraction", "Division"], "b"),
        MultipleChoice("If you have the expression 2 × (3 + 7) ÷ 5, what is the result?", ["4", "6", "8"], "a"),
        MultipleChoice("What does the letter 'E' represent in PEMDAS?",
            ["Exponents", "Equality", "Extrapolation"], "a"),
        MultipleChoice("Solve 8 + 2 × (6 - 3) ÷ 2.", ["11", "12", "13"], "a"),
        // Fixed: 15 ÷ 5 is done before × 2, so the multiplication is last (the old key said b).
        MultipleChoice("In the expression 15 ÷ (3 + 2) × 2, what operation should be performed last?",
            ["Multiplication", "Division", "Addition"], "a"),
        MultipleChoice("What is the result of 10 ÷ (2 + 3) + 1?", ["1", "2", "3"], "c"),
        MultipleChoice("What is the result of (18 + 15) - 8?", ["25", "26", "27"], "a"),
        MultipleChoice("What is the value of 4² - 3² + 5?", ["6", "12", "22"], "b"),
        MultipleChoice("Calculate: (9 + 3) × 2 − 5.", ["19", "24", "29"], "a"),
        MultipleChoice("Evaluate: 4 × 3 + 5 − 7", ["9", "10", "11"], "b"),
        MultipleChoice("Solve: 10 − 2 × (3 + 1)", ["2", "25", "5"], "a"),
        MultipleChoice("Calculate: (16 ÷ 4) + 3 × 2.", ["8", "9", "10"], "c"),
        MultipleChoice("Calculate: 18 + 2 - 3.", ["17", "16", "19"], "a"),
        MultipleChoice("Calculate: 20 - 4 × 2.", ["32", "30", "12"], "c"),
        MultipleChoice("Calculate: 3 + 6 ÷ 2.", ["6", "4", "7"], "a"),
        MultipleChoice("Calculate: 9 + 1 + 5.", ["15", "13", "14"], "a"),
        MultipleChoice("Calculate: 10 ÷ 2 × 8.", ["70", "40", "50"], "b"),
        MultipleChoice("Calculate: 6 × 7 ÷ 2.", ["84", "21", "82"], "b"),
        MultipleChoice("Calculate: 7 - 5 × 2.", ["-3", "4", "5"], "a"),
        MultipleChoice("Calculate: 4 + 4 - 3.", ["8", "5", "6"], "b"),
        MultipleChoice("Calculate: 22 + 2 ÷ 2.", ["23", "22", "12"], "a"),
    ];

    // ---------------------------------------------------------------
    // Moderate level: identification (whole-number answers)
    // ---------------------------------------------------------------
    public static readonly IReadOnlyList<Question> Moderate =
    [
        Numeric("Evaluate: 27x + 7 when x = 2", 61),
        Numeric("Evaluate: 110 - 2(30)", 50),
        Numeric("Evaluate: 7x + 5(2) when x = 54", 388),          // fixed (was 379)
        Numeric("Evaluate: 85(3) + 50", 305),
        Numeric("Evaluate: (x + 2)(56) when x = 54", 3136),
        Numeric("Evaluate: 15^2", 225),
        Numeric("Evaluate: 5^2 * (4)", 100),
        Numeric("Evaluate: 408 + 50", 458),
        Numeric("Evaluate: 54x * 5x(24) when x = 7", 317520),     // fixed (was 5292)
        Numeric("Evaluate: 34x + 5(35) when x = 9", 481),         // fixed (was 404)
        Numeric("What is the value of 7! (factorial)?", 5040),
        Numeric("What is the square root of 144?", 12),
        Numeric("What is the next number in the sequence: 2, 6, 12, 20, ...?", 30),
        Numeric("What is the value of 2 to the power of 10?", 1024),
        Numeric("If the area of a circle is 64π square units, what is its radius?", 8),
        Numeric("What is the value of 5² + 3³ - 2⁴?", 36),
        Numeric("In a triangle, if two angles are 45 degrees each, what is the measure of the third angle?", 90),
        Numeric("What is the value of 2⁶ - 2⁴ + 2²?", 52),
        Numeric("What is the value of 3⁴ + 4³ - 5²?", 120),
        Numeric("What is the value of 2³ × 5²?", 200),
        Numeric("If a = 5 and b = 3, what is the value of a² + 2ab + b²?", 64),
        Numeric("Evaluate: 3! (factorial)", 6),
        Numeric("What is the value of log₂(16)?", 4),
        Numeric("What is the value of log₁₀(1000)?", 3),
        Numeric("Evaluate: 4² ÷ 2³", 2),
        Numeric("In a town, there are 500 cars. If each car has 4 tires, how many tires are there in total?", 2000),
        Numeric("Simplify: 7^2 - 6^2 + 5^2", 38),
        Numeric("Find the value of 4 times 3^2 - 2 times 3^2", 18),
        Numeric("Evaluate: (8 + 2)^2 - 5^2", 75),
        Numeric("Simplify: 6^3 - 4^3 + 2^3", 160),
        Numeric("Find the result of (10 - 3) times 4^2", 112),
        Numeric("Calculate: 9^2 - 7 times 4 + 3^2", 62),
        Numeric("Determine the value of 2 times (5^2) + 3 times (5 - 2)", 59),
        Numeric("Evaluate: (6 + 2)^2 - 2^3", 56),
        Numeric("Find the result of 12 times 3 - 5^2 + 2", 13),
    ];

    // ---------------------------------------------------------------
    // Hard level: word problems (free-text answers)
    // ---------------------------------------------------------------
    public static readonly IReadOnlyList<Question> Hard =
    [
        Text("Jeremy helped his mom for 1 hour. For how many minutes was he helping her?",
            "60 minutes", "60", "60 mins", "60 min"),
        // Fixed: twenty to seven (6:40 PM) + 40 minutes = 7:20 PM (the old key said 6:20 PM).
        Text("Rebecca left her dad’s store to go home at twenty to seven in the evening. Forty minutes later, she was home. What time was it when she arrived home?",
            "7:20 PM", "7:20", "7:20pm"),
        Text("If you wake up at 7:00 a.m. and it takes you 1 hour and 30 minutes to get ready and walk to school, at what time will you get to school?",
            "8:30 AM", "8:30", "8:30am"),
        Text("Thomas and Matthew are saving up money to buy a video game together. Thomas has saved $30. Matthew has saved $35. How much money have they saved up together in total?",
            "$65", "65", "65.00"),
        // Fixed: 5.50 - (1.25 + 1.15 + 0.50) = 2.60 (the old key said $2.55).
        Text("You went to the store with $5.50. You bought gum for $1.25, a chocolate bar for $1.15 and a sucker for $0.50. How much money do you have left?",
            "$2.60", "2.60", "2.6"),
        Text("You went to the store and bought gum for $1.25 and a sucker for $0.50. How much was your total?",
            "$1.75", "1.75"),
        Text("Robert spent $184.59 to buy 3 hockey sticks. If each hockey stick was the same price, how much did 1 cost?",
            "$61.53", "61.53"),
        Text("Tim gets $5 for delivering the paper. How much money will he have after delivering the paper 3 times?",
            "$15", "15", "15.00"),
        Text("Micha’s dad wants to try to save money on gas, so he has been tracking how much he uses. Over the past two years, Micha’s dad used 200 litres of gas. This year, he used 100 litres of gas. How much gas did he use last year?",
            "100 L", "100", "100 litres", "100 liters"),
        Text("Cassandra’s ruler is 22 centimetres long. April’s ruler is 30 centimetres long. How many centimetres longer is April’s ruler?",
            "8 cm", "8", "8 centimetres", "8 centimeters"),
        Text("Kiera wants to make sure she has strong bones, so she drinks 2 litres of milk every week. After 3 weeks, how many litres of milk will Kiera drink?",
            "6 L", "6", "6 litres", "6 liters"),
        // Fixed: 10 S + 5 S - 15 N cancels out, leaving 10 km west, so the bus goes 10 km east (the old key said North).
        Text("A bus leaves the school to take students on a field trip. The bus travels 10 kilometres south, 10 kilometres west, another 5 kilometres south and 15 kilometres north. To return to the school, in which direction does the bus have to travel? How many kilometres must it travel in that direction?",
            "East, 10 km", "east 10 km", "east,10", "east 10", "10 km east", "10km east", "east"),
        Text("Stacy and Milda are comparing their heights. Stacy is 1.5 meters tall. Milda is 10 centimetres taller than Stacy. What is Milda’s height in centimetres?",
            "160 cm", "160", "160 centimetres", "160 centimeters"),
        Text("The ratio of Jenny’s trophies to Meredith’s trophies is 7:4. Jenny has 28 trophies. How many does Meredith have?",
            "16 trophies", "16"),
        // Fixed: junior band 20:10 = 2.0, senior band 29:18 ≈ 1.61, so the junior band is higher (the old key said Senior).
        Text("The school’s junior band has 10 saxophone players and 20 trumpet players. The school’s senior band has 18 saxophone players and 29 trumpet players. Which band has the higher ratio of trumpet to saxophone players?",
            "Junior band", "junior", "the junior band"),
        Text("Mary surveyed students in her school to find out what their favourite sports were. Out of 1,200 students, 455 said hockey was their favourite sport. What percentage of students said hockey was their favourite sport?",
            "37.92%", "37.92", "37.9%", "37.9", "38%"),
        // Fixed: Felice's mean must be 3, so her 4 scores total 12 and the 4th test is 3 (the old key said 2).
        Text("Maurita and Felice each take 4 tests. Here are the results of Maurita’s 4 tests: 4, 4, 4, 4. Here are the results for 3 of Felice’s 4 tests: 3, 3, 3. If Maurita’s mean for the 4 tests is 1 point higher than Felice’s, what’s the score of Felice’s 4th test?",
            "3"),
        Text("The numbers 1 to 50 are in a hat. If the probability of drawing an even number is 25/50, what is the probability of NOT drawing an even number? Express this probability as a fraction.",
            "1/2", "25/50"),
        Text("John wants to know his class’s favourite TV show, so he surveys all of the boys. Will the sample be representative or biased?",
            "Biased"),
        Text("Skylar lives on a farm, where his dad keeps a circular corn maze. The corn maze has a diameter of 2 kilometres. What is the maze’s radius?",
            "1 km", "1", "1 kilometre", "1 kilometer"),
        Text("A right triangle has one non-hypotenuse side length of 3 inches and the hypotenuse measures 5 inches. What is the length of the other non-hypotenuse side?",
            "4 inches", "4", "4 in"),
        Text("What is the area of a triangle with a base of 2 units and a height of 3 units?",
            "3 square units", "3", "3 sq units", "3 units²", "3 units^2"),
        Text("What is the smallest prime number?", "2"),
        Text("John is 4 years older than twice the age of Mary. If Mary is 10 years old, how old is John?",
            "24", "24 years old", "24 years"),
        Text("The average of five numbers is 18. If four of the numbers are 15, 20, 22, and 17, what is the fifth number?",
            "16"),
        // Fixed: √(10² + 12²) = √244 ≈ 15.62 cm (the old key said 14 cm).
        Text("A right-angled triangle has a base of 10 cm and a height of 12 cm. What is the length of the hypotenuse? Round to two decimal places.",
            "15.62 cm", "15.62", "15.6", "15.6 cm", "√244", "sqrt(244)"),
        Text("The sum of three consecutive integers is 72. What are the integers?",
            "23, 24, 25", "23 24 25", "23,24,and25"),
        Text("The ratio of the number of boys to girls in a class is 3:5. If there are 24 students in the class, how many are boys?",
            "9", "9 boys"),
        Text("A car travels at a speed of 60 km/h. How long does it take to travel 120 km?",
            "2 hours", "2", "2 hrs", "2 hr", "2h"),
        Text("The sum of two consecutive odd numbers is 44. What are the numbers?",
            "21, 23", "21 23", "21and23"),
        Text("If a shirt originally costs $40 and is now on sale for 20% off, what is the sale price?",
            "$32", "32", "32.00"),
        Text("The product of two consecutive even numbers is 168. What are the numbers?",
            "12, 14", "12 14", "12and14"),
        Text("The perimeter of a square is 36 cm. What is the length of one side?",
            "9 cm", "9", "9 centimetres", "9 centimeters"),
        Text("The sum of three consecutive odd numbers is 75. What are the three numbers?",
            "23, 25, 27", "23 25 27", "23,25,and27"),
        Text("A box contains 3 red balls, 4 green balls, and 5 blue balls. If one ball is drawn at random, what is the probability of getting a green ball?",
            "1/3", "4/12"),
    ];

    private static Question MultipleChoice(string prompt, string[] choices, string correctLetter, string? alsoCorrect = null)
    {
        var accepted = new List<string> { correctLetter, choices[Array.IndexOf(Letters, correctLetter)] };
        if (alsoCorrect is not null)
        {
            accepted.Add(alsoCorrect);
            accepted.Add(choices[Array.IndexOf(Letters, alsoCorrect)]);
        }

        string display = $"{correctLetter}) {choices[Array.IndexOf(Letters, correctLetter)]}";
        return new Question(Level.Easy, QuestionType.MultipleChoice, prompt, choices, display, accepted);
    }

    private static Question Numeric(string prompt, int answer) =>
        new(Level.Moderate, QuestionType.Numeric, prompt, [], answer.ToString(), [answer.ToString()]);

    private static Question Text(string prompt, string displayAnswer, params string[] alsoAccepted) =>
        new(Level.Hard, QuestionType.Text, prompt, [], displayAnswer, [displayAnswer, .. alsoAccepted]);
}
