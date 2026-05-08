using System;
using System.Collections.Generic;
using System.Media;
using System.IO;
using System.Threading;

namespace GeneralKnowledgeGame
{
    class Program
    {
        static void Main(string[] args)
        {
            // Dictionary: Question -> Correct Answer (one word)
            Dictionary<string, string> questions = new Dictionary<string, string>
            {
                { "What is the capital of South Africa?", "Pretoria" },
                { "What is the largest planet in our solar system?", "Jupiter" },
                { "Who painted the Mona Lisa?", "DaVinci" },
                { "What is the chemical symbol for Gold?", "Au" },
                { "How many continents are there?", "7" },
                { "What is the tallest mountain in the world?", "Everest" },
                { "What is the currency of Japan?", "Yen" },
                { "Who wrote Romeo and Juliet?", "Shakespeare" },
                { "What is the square root of 144?", "12" },
                { "What year did South Africa host the FIFA World Cup?", "2010" }
            };

            int score = 0;
            int totalQuestions = questions.Count;

            // Welcome
            Console.WriteLine("==================================================");
            Console.WriteLine("     GENERAL KNOWLEDGE QUIZ GAME");
            Console.WriteLine("==================================================\n");
            Console.WriteLine("Welcome! Answer each question with one word.\n");

            PlaySound("welcome.wav"); // Optional: you can add welcome sound

            foreach (var q in questions)
            {
                Console.WriteLine("Q: " + q.Key);
                Console.Write("Your Answer: ");
                string userAnswer = Console.ReadLine()?.Trim();

                if (string.Equals(userAnswer, q.Value, StringComparison.OrdinalIgnoreCase))
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("✅ Correct!\n");
                    PlaySound("correct.wav");
                    score++;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"❌ Incorrect! The correct answer was: {q.Value}\n");
                    PlaySound("wrong.wav");
                }

                Console.ResetColor();
                Thread.Sleep(800); // Small pause
            }

            // End of Game
            Console.WriteLine("==================================================");
            Console.WriteLine("                  END OF GAME");
            Console.WriteLine("==================================================");
            Console.WriteLine($"Your Final Score: {score} out of {totalQuestions}");

            if (score == totalQuestions)
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("🎉 PERFECT SCORE! Outstanding!");
                PlaySound("end.wav");
            }
            else if (score >= totalQuestions * 0.7)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Well Done!");
                PlaySound("end.wav");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Better luck next time!");
                PlaySound("end.wav");
            }

            Console.ResetColor();
            Console.WriteLine("\nThank you for playing!");

            Console.ReadKey();
        }

        // Method to play sound
        static void PlaySound(string fileName)
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
                if (File.Exists(path))
                {
                    SoundPlayer player = new SoundPlayer(path);
                    player.PlaySync();   // Use Play() if you don't want to wait
                }
            }
            catch
            {
                // Silent fail if sound file missing
            }
        }
    }
}
