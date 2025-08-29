using System;
using System.Collections.Generic;

namespace MiniQuizGame
{
    class Question
    {
        public string Text { get; set; }
        public string[] Options { get; set; }
        public int Answer { get; set; }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("Mini Quiz Game - Answer the questions!");
            List<Question> questions = new List<Question>
            {
                new Question { Text="What is 2+2?", Options=new string[]{"3","4","5"}, Answer=1 },
                new Question { Text="Capital of France?", Options=new string[]{"Paris","London","Rome"}, Answer=0 },
                new Question { Text="C# is developed by?", Options=new string[]{"Microsoft","Google","Apple"}, Answer=0 }
            };

            int score = 0;

            foreach (var q in questions)
            {
                Console.WriteLine($"\n{q.Text}");
                for (int i = 0; i < q.Options.Length; i++)
                    Console.WriteLine($"{i + 1}. {q.Options[i]}");

                Console.Write("Your answer (1-3): ");
                int choice;
                bool valid = int.TryParse(Console.ReadLine(), out choice);
                if (!valid || choice < 1 || choice > q.Options.Length)
                {
                    Console.WriteLine("Invalid input! Skipping question.");
                    continue;
                }

                if (choice - 1 == q.Answer)
                {
                    Console.WriteLine("Correct!");
                    score++;
                }
                else
                    Console.WriteLine($"Wrong! Correct answer: {q.Options[q.Answer]}");
            }

            Console.WriteLine($"\nYour total score: {score}/{questions.Count}");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}