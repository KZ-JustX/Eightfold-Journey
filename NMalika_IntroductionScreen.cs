using System;

class IntroductionScreen : Game
{
    public void ShowIntroduction()
    {
        Console.Clear();

        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine(new string('-', Console.WindowWidth));
        Console.ResetColor();

        PrintCentered("INTRODUCTION");

        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine(new string('-', Console.WindowWidth));
        Console.ResetColor();

        Console.WriteLine();

        int left = (Console.WindowWidth - 90) / 2;

        Console.SetCursorPosition(left, Console.CursorTop);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("[STORY]");
        Console.ResetColor();
        Console.WriteLine();

        PrintCenteredBlock(@"A mysterious challenge awaits those brave enough to enter.
Travelers from different paths in life have gathered to face a series of dangerous trials.
Only those who endure every battle will earn the right to claim victory.");

        Console.WriteLine();
        Console.WriteLine();

        Console.SetCursorPosition(left, Console.CursorTop);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("[OBJECTIVE]");
        Console.ResetColor();
        Console.WriteLine();

        PrintCenteredBlock(@"Your goal is to survive all five rounds, defeat every enemy and prove your strength.
Choose your actions wisely, exploit enemy weaknesses and protect your party.");

        Console.WriteLine();
        Console.WriteLine();

        Console.SetCursorPosition(left, Console.CursorTop);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("[IMPORTANT]");
        Console.ResetColor();
        Console.WriteLine();

        PrintCenteredBlock(@"- Your party can have up to four characters.
- HP and SP are not automatically restored between rounds.
- Your inventory is shared across the entire journey.
- Every decision can affect your chances of victory.");

        Console.WriteLine();
        Console.WriteLine();

        Console.SetCursorPosition(left, Console.CursorTop);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("[REMINDER]");
        Console.ResetColor();
        Console.WriteLine();

        PrintCenteredBlock("Press F1 to check the Rules, and press TAB to check the Battle UI Guide during the battle.");

        Console.WriteLine();
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.DarkGray;
        PrintCenteredBlock("Press E to begin...");
        Console.ResetColor();

        while (Console.ReadKey(true).Key != ConsoleKey.E)
        {
        }
    }
}