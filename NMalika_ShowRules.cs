using System;

class Rules : Game
{
    public void ShowRules(bool battleMode = false)
    {
        Console.Clear();

        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine(new string('-', Console.WindowWidth));
        Console.ResetColor();

        PrintCentered("RULES");

        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine(new string('-', Console.WindowWidth));
        Console.ResetColor();

        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Yellow;
        PrintCenteredBlock("[PARTY]");
        Console.ResetColor();
        Console.WriteLine();

        PrintCenteredBlock(@"- Maximum party size: 4 characters.
- You start with 1 character. Each new round allows you to add 1 more (4 max).
- Each character has individual max HP (650–900), max SP (80–150), a weapon and special skills.");

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Yellow;
        PrintCenteredBlock("[ITEMS]");
        Console.ResetColor();
        Console.WriteLine();

        PrintCenteredBlock(@"  Your inventory is shared across all 5 rounds:
- Heartfruit x15: restores 300 HP to one character.
- Moonberry x5: restores 45 SP to one character.
- Dawnseed x5: revives one fallen character.
- Items are not replenished between rounds.
- HP and SP cannot exceed their max values and are not automatically restored between rounds.");

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Yellow;
        PrintCenteredBlock("[SKILLS]");
        Console.ResetColor();
        Console.WriteLine();

        PrintCenteredBlock(@"- Special skills consume SP.
- Skill costs range from 5 to 15 SP, depending on the skill.");

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Yellow;
        PrintCenteredBlock("[ENEMIES]");
        Console.ResetColor();
        Console.WriteLine();

        PrintCenteredBlock(@"- Every enemy has a shield that reduces incoming damage by 30 %.
- Attacking an enemy with an attack matching its weakness reduces enemy's shield points by 1.
- At 0 shield points, the enemy gains 'Broken' status effect and can't act for the current and following turns.");

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Yellow;
        PrintCenteredBlock("[VICTORY & DEFEAT]");
        Console.ResetColor();
        Console.WriteLine();

        PrintCenteredBlock(@"- Victory: all enemies are defeated while at least one party member is alive.
- Defeat: all party members are defeated.");

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Yellow;
        PrintCenteredBlock("[BATTLE]");
        Console.ResetColor();
        Console.WriteLine();

        PrintCenteredBlock(@"Each turn:
1. View the current round, party, turn order, HP, SP, enemy shields and weaknesses.
2. Choose an action:
1 - Basic Attack
2 - Special Skill
3 - Items
4 - Defend
5 - Flee");

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Yellow;
        PrintCenteredBlock("[BETWEEN ROUNDS]");
        Console.ResetColor();
        Console.WriteLine();

        PrintCenteredBlock(@"- There are 5 rounds in total.
- A 30s rest between rounds.
- During rest, you can use items to restore HP, SP or revive fallen characters.");

        Console.WriteLine();
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.DarkGray;

        if (battleMode)
            PrintCenteredBlock("Press F1 to return...");
        else
            PrintCenteredBlock("Press Q to return...");

        Console.ResetColor();

        while (true)
        {
            ConsoleKey key = Console.ReadKey(true).Key;

            if (battleMode && key == ConsoleKey.F1)
                break;

            if (!battleMode && key == ConsoleKey.Q)
                break;
        }
    }
}