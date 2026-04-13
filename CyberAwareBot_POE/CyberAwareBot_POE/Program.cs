using System;
using System.Threading;

namespace CyberAwareBot_POE
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CyberBot myBot = new CyberBot("CyberBot");

            myBot.DisplayLogo();

            myBot.ElectronicVoice("System Initialized. Welcome to your cybersecurity assistant Chatbot, My name is CyberBot.");

            myBot.Speak("Before we begin, what is your name, user?");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("User: ");
            Console.ResetColor();
            myBot.UserName = Console.ReadLine();

            myBot.ElectronicVoice($"Great to meet you, {myBot.UserName}!");

            myBot.Speak("You can ask me about 'passwords', 'phishing', or 'malware'. Type 'exit' to quit.");

            bool keepRunning = true;
            while (keepRunning)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("");
                Console.ResetColor();

                Console.Write($"[{myBot.UserName}]: ");
                string input = Console.ReadLine();

                if (input != null && input.ToLower().Trim() == "exit")
                {
                    myBot.Speak("Thank you, Stay safe and keep your data encrypted! Goodbye.");
                    keepRunning = false;
                }
                else
                {
                    myBot.ProcessInput(input);
                }
            }

            Console.WriteLine("\nProgram execution finished. Press any key to exit...");
            Console.ReadKey();
        }
    }
}