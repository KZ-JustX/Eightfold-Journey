using System;

class BattleGuide : Game
{
    public void ShowGuide()
    {
        Console.Clear();

        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine(new string('-', Console.WindowWidth));
        Console.ResetColor();

        PrintCentered("BATTLE UI GUIDE");

        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine(new string('-', Console.WindowWidth));
        Console.ResetColor();

        Console.WriteLine();

        int left = (Console.WindowWidth - 90) / 2;

        Console.SetCursorPosition(left, Console.CursorTop);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("[TURN ORDER]");
        Console.ResetColor();
        Console.WriteLine();

        PrintCenteredBlock(@"On the top left there are two sequences of moves (turns): current and next. Each battle participant should act once in a turn.
A gray transition indicates the end of the current turn and the start of the next turn.");
        Console.WriteLine();
        Console.WriteLine();

        Console.SetCursorPosition(left, Console.CursorTop);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("[PARTY STATUS]");
        Console.ResetColor();
        Console.WriteLine();

        PrintCenteredBlock(@"Individual HP (Health Points) and SP (Skill Points) are shown under each party member's name.");

        Console.WriteLine();
        Console.WriteLine();

        Console.SetCursorPosition(left, Console.CursorTop);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("[ENEMY STATUS]");
        Console.ResetColor();
        Console.WriteLine();

        PrintCenteredBlock(@"- HP: enemies don't show their max and remaining HP, but their name color changes (see in [COLORS]).
- Shield Points: indicates how many hits it will take to break the shield of the enemy, that reduces the incoming damage by 30%.
  A Broken enemy can't act in the Current Turn and the Next Turn, then regains their Shield Points and the ability to act.
- Weaknesses: Shield Points can only be reduced, if the enemy gets hit by one of its weaknesses.
  Weaknesses are initially hidden, until the player reveals them by managing to hit the enemy with its weakness.");

        Console.WriteLine();
        Console.WriteLine();

        Console.SetCursorPosition(left, Console.CursorTop);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("[COLORS]");
        Console.ResetColor();
        Console.WriteLine();

        PrintCenteredBlock(@"- CYAN (with arrows): indicates who you are choosing between party members/enemies.
- CYAN (without arrows): indicates who is currently taking their turn (in the battlefield).
- BLUE: indicates who is currently taking their turn (in the Turns list).
- GREEN: indicates how much HP a party member healed (under a party member's name).
- RED: indicates how much damage a party member/enemy took (under their names).
- ENEMY HP: WHITE - >50% HP,
            YELLOW - <50% HP,
            RED - <25% HP.");

        Console.WriteLine();
        Console.WriteLine();

        Console.SetCursorPosition(left, Console.CursorTop);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("[DESCRIPTIONS]");
        Console.ResetColor();
        Console.WriteLine();

        PrintCenteredBlock("Each act's or item's desciptions are shown if the player clicks on them. Press E to confirm the act/item.");

        Console.WriteLine();
        Console.WriteLine();

        Console.SetCursorPosition(left, Console.CursorTop);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("[KEYBINDS]");
        Console.ResetColor();
        Console.WriteLine();

        PrintCenteredBlock(@"- ACTS: [1-5].
- LEFT/RIGHT: A/D.
- CONFIRM: E.
- RETURN: Q.");

        Console.WriteLine();
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.DarkGray;
        PrintCenteredBlock("Press TAB to return...");
        Console.ResetColor();

        while (true)
        {
            ConsoleKey key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.Tab)
                break;
        }
    }
}