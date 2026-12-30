using System;

class PartyScreen : Game
{
    public Character? Play()
    {
        return ShowParty();
    }


    public Character? ShowParty()
    {
        int left = (Console.WindowWidth - 90) / 2;

        int selectedIndex = 0;

        bool selecting = true;

        while (selecting)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(new string('-', Console.WindowWidth));
            Console.ResetColor();
            PrintCentered("CHARACTER SELECTION");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(new string('-', Console.WindowWidth));
            Console.ResetColor();
            Console.WriteLine();

            Console.Write("      ");

            Console.SetCursorPosition(left -5, Console.CursorTop);

            for (int i = 0; i < CharData.Chars.Count; i++)
            {
                if (i == selectedIndex)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write($" > {CharData.Chars[i].Name} < ");
                    Console.ResetColor();
                }
                else
                {
                    Console.Write($"   {CharData.Chars[i].Name}   ");
                }
            }

            Console.WriteLine("\n\n\n\n");

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Character role in battle: ");
            Console.ResetColor();
            Console.WriteLine(CharData.Chars[selectedIndex].Role);

            Console.WriteLine("\n\n");

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Character lore:");
            Console.ResetColor();

            Console.WriteLine();

            string[] descLines = CharData.Chars[selectedIndex].Desc.Split('\n');

            foreach (string line in descLines)
            {
                Console.SetCursorPosition(left, Console.CursorTop);
                Console.WriteLine(line.TrimEnd('\r'));
            }

            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();

            Console.SetCursorPosition(left, Console.CursorTop);
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("Press A/D to navigate, E to select, Q to return...");
            Console.ResetColor();


            ConsoleKey key = Console.ReadKey(true).Key;

            switch (key)
            {
                case ConsoleKey.A:
                    selectedIndex--;
                    break;

                case ConsoleKey.D:
                    selectedIndex++;
                    break;

                case ConsoleKey.E:
                    return CharData.Chars[selectedIndex];

                case ConsoleKey.Q:
                    return null;
            }

            if (selectedIndex < 0)
                selectedIndex = CharData.Chars.Count - 1;

            if (selectedIndex >= CharData.Chars.Count)
                selectedIndex = 0;
        }
        return null;
    }
}