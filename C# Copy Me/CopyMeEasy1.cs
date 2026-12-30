using System;
using System.Collections.Generic;
using System.Text;

namespace C__Copy_Me
{
    public class CopyMeEasy1
    {
        public static void Start()
        {
            // Ask the player if they already know how to play.
            Console.WriteLine("Do you know how the game works?");

            // Read their answer, remove extra spaces, and convert it to lowercase.
            string tutorial = Console.ReadLine().Trim().ToLower();

            // Check whether the player answered "yes" or "y".
            bool knowsGame = tutorial == "yes" || tutorial == "y";

            // If knowsGame is true, run this section.
            if (knowsGame)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Great! Let's get started.");

                // Start the actual game.
                Game();
            }

            // Otherwise, check whether the player answered "no" or "n".
            else if (tutorial == "no" || tutorial == "n")
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("No worries! Let's go through the tutorial.");
            }

            // If neither condition is true, neither section runs.
            // You can add input validation later!
        }

        public static void Game()
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            int score = 0;
            Dictionary<int, string> copyMeEasy1terms = new Dictionary<int, string>()
            {
                { 1, "The cat is sleeping on the sofa." },
                { 2, "I like eating chocolate ice cream." },
                { 3, "The sun is shining today." },
                { 4, "What is your favorite food?" },
                { 5, "My dog likes playing outside." },
                { 6, "There are three apples on the table." },
                { 7, "How old are you?" },
                { 8, "The little bird can fly." },
                { 9, "I went to school this morning." },
                { 10, "My favorite color is blue." },
                { 11, "What is two plus two?" },
                { 12, "The pizza is still hot." },
                { 13, "Please close the window." },
                { 14, "I have a new pencil." },
                { 15, "Where do you live?" },
                { 16, "The rabbit jumped over the fence." },
                { 17, "Today is a wonderful day." },
                { 18, "My computer is very fast." },
                { 19, "Can you tell me your name?" },
                { 20, "The flowers are growing in the garden." },
                { 21, "I enjoy playing video games." },
                { 22, "What time is it right now?" },
                { 23, "The elephant has a very long trunk." }
            };
            Random rng = new Random();
            while (true)
            {

                Console.Clear();

                int nextQuestion = rng.Next(1, 24);
                string nextSentence = copyMeEasy1terms[nextQuestion];
                Console.WriteLine(nextSentence);
                string userInput = Console.ReadLine().Trim();
                if (userInput == nextSentence)
                {
                    score += 1;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Incorrect. The correct sentence was: " + nextSentence);
                    Console.WriteLine("Your total score is: " + score);
                    break;
                }
           }
        }
    }
}