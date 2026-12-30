using System;
using System.Collections.Generic;
using System.Threading;

partial class Game
{
    public void StartBattle(Character player)
    {
        Enemy enemy = EnemyData.Enemies[0];

        ResetEnemy(enemy);

        fledSuccessfully = false;
        skipPartyTurnsThisRound = false;
        exitBattle = false;

        Party.Clear();
        Enemies.Clear();

        Party.Add(player);
        Enemies.Add(enemy);

        previousTurnUnit = null;

        GenerateTurnOrder();

        DrawBattleScreen();

        BattleLoop();
    }

    void DrawBattleScreen()
    {
        Enemy enemy = Enemies[0];

        Console.Clear();

        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine(new string('-', Console.WindowWidth));
        Console.ResetColor();
        PrintCentered("ROUND I");
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine(new string('-', Console.WindowWidth));
        Console.ResetColor();
        Console.WriteLine();
        Console.WriteLine();

        DrawTurnOrders();

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        enemyNameY = Console.CursorTop;
        ShowEnemyName(enemy);

        Console.WriteLine();
        Console.WriteLine();
        PrintCentered($"Shield Points: {enemy.ShieldPoints}");

        string weaknesses = "";

        foreach (Weakness weakness in enemy.Weaknesses)
        {
            if (enemy.RevealedWeaknesses.Contains(weakness))
                weaknesses += weakness + "   ";
            else
                weaknesses += "?   ";
        }

        PrintCentered($"Weaknesses: {weaknesses}");

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        currentTurnY = Console.CursorTop;
    }
}