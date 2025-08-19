namespace ExamSystem
{
    internal class Program
    {

        static Exam exam = new Exam();
        static void Main(string[] args)
        {
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n===== Exam System Menu =====");
                Console.WriteLine("1. Enter Exam Mode (Instructor)");
                Console.WriteLine("2. Take Exam (Student)");
                Console.WriteLine("3. Exit");
                Console.Write("Choose an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        EnterExamMode();
                        break;
                    case "2":
                        TakeExam();
                        break;
                    case "3":
                        exit = true;
                        Console.WriteLine("Exiting... Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please enter 1, 2, or 3.");
                        break;
                }
            }
        }

        static void EnterExamMode()
        {
            Console.WriteLine("\nInstructor: Enter Exam Name:");
            exam.ExamName = Console.ReadLine();

            Console.WriteLine("Instructor: How many questions do you want to enter?");
            int qCount;
            int.TryParse(Console.ReadLine(), out qCount);

            for (int i = 1; i <= qCount; i++)
            {
                Console.WriteLine($"\nEntering Question {i}:");
                Console.WriteLine("Enter Question Type (1=True/False, 2=Single Choice, 3=Multiple Choice):");
                int type;
                int.TryParse(Console.ReadLine(), out type);

                Console.WriteLine("Enter Question Text:");
                string text = Console.ReadLine();

                Console.WriteLine("Enter Marks for this Question:");
                int marks;
                int.TryParse(Console.ReadLine(), out marks);

                Question q = null;

                if (type == 1)
                {
                    Console.WriteLine("Enter Correct Answer (true/false):");
                    bool ans = Console.ReadLine().ToLower() == "true";
                    q = new TrueFalseQuestion { ID = i, Text = text, Marks = marks, CorrectAnswer = ans };
                }
                else if (type == 2)
                {
                    Console.WriteLine("Enter number of options:");
                    int optCount;
                    int.TryParse(Console.ReadLine(), out optCount);
                    string[] options = new string[optCount];
                    for (int j = 0; j < optCount; j++)
                    {
                        Console.WriteLine($"Option {j + 1}:");
                        options[j] = Console.ReadLine();
                    }
                    Console.WriteLine("Enter correct option number:");
                    int correct;
                    int.TryParse(Console.ReadLine(), out correct);
                    q = new SingleChoiceQuestion
                    {
                        ID = i,
                        Text = text,
                        Marks = marks,
                        Options = options,
                        CorrectOptionIndex = correct - 1
                    };
                }
                else if (type == 3)
                {
                    Console.WriteLine("Enter number of options:");
                    int optCount;
                    int.TryParse(Console.ReadLine(), out optCount);
                    string[] options = new string[optCount];
                    for (int j = 0; j < optCount; j++)
                    {
                        Console.WriteLine($"Option {j + 1}:");
                        options[j] = Console.ReadLine();
                    }
                    Console.WriteLine("Enter correct option numbers separated by space:");
                    string[] correctStr = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    int[] correct = new int[correctStr.Length];
                    for (int k = 0; k < correctStr.Length; k++)
                    {
                        correct[k] = int.Parse(correctStr[k]) - 1;
                    }
                    q = new MultipleChoiceQuestion
                    {
                        ID = i,
                        Text = text,
                        Marks = marks,
                        Options = options,
                        CorrectOptionIndexes = correct
                    };
                }

                if (q != null)
                    exam.Questions.Add(q);
            }

            Console.WriteLine("\nExam setup completed!");
        }

        static void TakeExam()
        {
            if (exam.Questions.Count == 0)
            {
                Console.WriteLine("No exam available. Please contact the instructor.");
                return;
            }

            Console.WriteLine("\nEnter Student Name:");
            Student student = new Student { Name = Console.ReadLine() };

            Console.WriteLine($"\nStudent {student.Name}, your exam starts now!\n");

            Random rnd = new Random();
            List<Question> shuffledQuestions = exam.Questions.OrderBy(x => rnd.Next()).ToList();

            int score = 0;
            for (int i = 0; i < shuffledQuestions.Count; i++)
            {
                Question q = shuffledQuestions[i];
                q.Display();
                Console.WriteLine("Enter your answer(s):");

                string input = Console.ReadLine();
                string[] answers = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (q.CheckAnswer(answers))
                {
                    score += q.Marks;
                }
            }

            Console.WriteLine($"\nExam Finished! Total Score: {score} / {exam.CalculateTotalMarks()}");
        }
    }
}
    

