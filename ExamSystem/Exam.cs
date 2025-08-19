using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem
{
    public class Exam
    {
        public string ExamName { get; set; }
        public List<Question> Questions { get; set; } = new List<Question>();

        public void DisplayExam()
        {
            Console.WriteLine($"Exam: {ExamName}");
            for (int i = 0; i < Questions.Count; i++)
            {
                Questions[i].Display();
            }
        }

        public int CalculateTotalMarks()
        {
            int total = 0;
            for (int i = 0; i < Questions.Count; i++)
            {
                total += Questions[i].Marks;
            }
            return total;
        }
    }
}
