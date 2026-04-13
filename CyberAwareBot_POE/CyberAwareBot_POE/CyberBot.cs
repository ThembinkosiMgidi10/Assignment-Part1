using System;
using System.Threading;
using System.Speech.Synthesis;

namespace CyberAwareBot_POE
{
    public class CyberBot
    {
        public string? BotName { get; set; }
        public string? UserName { get; set; }

        public CyberBot(string botName)
        {
            BotName = botName;
        }

        public void ElectronicVoice(string text)
        {
            try
            {
                using (SpeechSynthesizer synth = new SpeechSynthesizer())
                {
                    synth.Rate = 1;
                    synth.Volume = 100;
                    synth.Speak(text);
                }
            }
            catch { /* Fallback */ }
        }

        public void DisplayLogo()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("");
            Console.WriteLine(@"
    ____      _               ____        _   
   / ___|   _| |__   ___ _ __| __ )  ___ | |_ 
  | |  | | | | '_ \ / _ \ '__|  _ \ / _ \| __|
  | |__| |_| | |_) |  __/ |  | |_) | (_) | |_ 
   \____\__, |_.__/ \___|_|  |____/ \___/ \__|
        |___/                                 ");
            Console.WriteLine("Secure Your Digital World The CyberBot Way.");
            Console.WriteLine("");
            Console.ResetColor();
        }

        public void Speak(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"[{BotName}]: ");
            Console.ResetColor();

            new Thread(() => ElectronicVoice(message)).Start();

            foreach (char c in message)
            {
                Console.Write(c);
                Thread.Sleep(25);
            }
            Console.WriteLine();
        }

        public void ProcessInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                Speak("I didn't hear you clearly. Please type a security question.");
                return;
            }

            string check = input.ToLower();

            if (check.Contains("password"))
            {
                Speak("Use 12+ characters with symbols. Avoid common words like 'password123'! to prevent potential hackers to see your password");
            }
            else if (check.Contains("phishing"))
            {
                Speak("Phishing is a scam used to steal your login info. Always check the sender's email address and details for safety.");
            }
            else if (check.Contains("malware") || check.Contains("virus"))
            {
                Speak("Malware is malicious software. Keep your antivirus updated and avoid suspicious downloads to prevent dangerous viruses to access your computer.");
            }
            else if (check.Contains("browsing") || check.Contains("safe"))
            {
    
            }
            else
            {
 
                Speak("I'm not sure about that yet. Please ask me about 'passwords', 'phishing', or 'malware'.");
            }
        }
    }
}