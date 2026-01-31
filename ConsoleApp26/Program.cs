using ConsoleApp26;
using static System.Formats.Asn1.AsnWriter;

List<Question> questions = new List<Question>
{
    new Question(
        "Qarabag FK necenci ilde yaranib",
        new string[]
        {
            "1937",
            "1987",
            "1951",
            "2009"
        },
        'C'
    ),

    new Question(
        "Which language is used for .NET development?",
        new string[]
        {
            "Java",
            "Python",
            "C#",
            "PHP"
        },
        'C'
    ),

    new Question(
        "Qarabagin nece cempionlugu var?",
        new string[]
        {
            "2",
            "4",
            "8",
            "12"
        },
        'D'
    ),

    new Question(
        "Qarabag Fk ilk defe necenci ilde CL da oynayib?",
        new string[]
        {
            "1998",
            "1923",
            "2017",
            "2025"
        },
        'C'
    ),

    new Question(
        "Imaret Azarkes Qrupu necenci ilde yaranib?",
        new string[]
        {
            "2005",
            "2004",
            "2009",
            "2016"
        },
        'C' 
    )
};

int score = 0;

foreach (var q in questions)
{
    Console.WriteLine();
    Console.WriteLine(q.Text);

    Console.WriteLine($"A) {q.Options[0]}");
    Console.WriteLine($"B) {q.Options[1]}");
    Console.WriteLine($"C) {q.Options[2]}");
    Console.WriteLine($"D) {q.Options[3]}");

    char answer;

  
    while (true)
    {
        Console.Write("Your answer (A/B/C/D): ");
        string input = Console.ReadLine() ?? "";

        input = input.Trim().ToUpper();

        if (input.Length == 0)
        {
            Console.WriteLine("Enter a value.");
            continue;
        }

        answer = input[0];

        if (answer == 'A' || answer == 'B' || answer == 'C' || answer == 'D')
            break;

        Console.WriteLine("Invalid choice. Enter A, B, C or D.");
    }

    if (answer == q.Correct)
    {
        Console.WriteLine("Correct!");
        score++;
    }
    else
    {
        Console.WriteLine($"Wrong. Correct answer: {q.Correct}");
    }
}

Console.WriteLine();
Console.WriteLine($"Your score: {score} / {questions.Count}");

