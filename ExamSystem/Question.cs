using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem
{
    public abstract class Question
    {

            public int ID { get; set; }
            public string Text { get; set; }
            public int Marks { get; set; }

            public abstract void Display();
            public abstract bool CheckAnswer(string[] answers);

    }



  
        public class TrueFalseQuestion : Question
        {
            public bool CorrectAnswer { get; set; }

            public override void Display()
            {
                Console.WriteLine($"Q{ID}: {Text} ({Marks} marks) [True/False]");
            }

            public override bool CheckAnswer(string[] answers)
            {
                if (answers.Length == 0) return false;
                bool studentAnswer;
                if (bool.TryParse(answers[0], out studentAnswer))
                {
                    return studentAnswer == CorrectAnswer;
                }
                return false;
            }
        }


    public class SingleChoiceQuestion : Question
    {
        public string[] Options { get; set; }
        public int CorrectOptionIndex { get; set; } // 0-based

        public override void Display()
        {
            Console.WriteLine($"Q{ID}: {Text} ({Marks} marks)");
            for (int i = 0; i < Options.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {Options[i]}");
            }
        }

        public override bool CheckAnswer(string[] answers)
        {
            if (answers.Length == 0) return false;
            int choice;
            if (int.TryParse(answers[0], out choice))
            {
                return (choice - 1) == CorrectOptionIndex;
            }
            return false;
        }
    }



    public class MultipleChoiceQuestion : Question
    {
        public string[] Options { get; set; }
        public int[] CorrectOptionIndexes { get; set; } 

        public override void Display()
        {
            Console.WriteLine($"Q{ID}: {Text} ({Marks} marks) [Multiple Choice]");
            for (int i = 0; i < Options.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {Options[i]}");
            }
        }

        public override bool CheckAnswer(string[] answers)
        {
            if (answers.Length == 0) return false;
            int[] studentChoices = new int[answers.Length];
            int index = 0;
            for (int i = 0; i < answers.Length; i++)
            {
                int val;
                if (int.TryParse(answers[i], out val))
                {
                    studentChoices[index] = val - 1;
                    index++;
                }
            }
            if (index == 0) return false;

            int[] finalChoices = new int[index];
            for (int i = 0; i < index; i++) finalChoices[i] = studentChoices[i];

            Array.Sort(finalChoices);
            Array.Sort(CorrectOptionIndexes);

            return finalChoices.SequenceEqual(CorrectOptionIndexes);
        }
    }



}


