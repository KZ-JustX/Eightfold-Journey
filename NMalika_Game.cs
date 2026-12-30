using System;
using System.Collections.Generic;

partial class Game
{
    public void StartGame()
    {
        bool authenticated = false;

        while (!authenticated)
        {
            int accountChoice = ShowAccountMenu();

            if (accountChoice == 0)
                return;

            if (accountChoice == 1)
                authenticated = ShowSignIn();
            else if (accountChoice == 2)
                authenticated = ShowSignUp();
        }

        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(new string('-', Console.WindowWidth));
            Console.ResetColor();
            PrintCentered("EIGHTFOLD JOURNEY");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(new string('-', Console.WindowWidth));
            Console.ResetColor();
            Console.WriteLine();
            PrintCentered("[1] Play");
            Console.WriteLine("\n");
            Console.WriteLine("                                                                                                                                         [2] Rules");
            Console.WriteLine("\n");
            PrintCentered("[3] Quit");

        
            ConsoleKey key = Console.ReadKey(true).Key;

            if (key != ConsoleKey.D1 &&
                key != ConsoleKey.NumPad1 &&
                key != ConsoleKey.D2 &&
                key != ConsoleKey.NumPad2 &&
                key != ConsoleKey.D3 &&
                key != ConsoleKey.NumPad3)
            {
                continue;
            }

            switch (key)
            {
                case ConsoleKey.D1:
                case ConsoleKey.NumPad1:

                    PartyScreen partyScreen = new PartyScreen();
                    Character? chosenCharacter = partyScreen.Play();

                    if (chosenCharacter != null)
                    {
                        IntroductionScreen intro = new IntroductionScreen();
                        intro.ShowIntroduction();

                        do
                        {
                            retryBattle = false;

                            StartBattle(chosenCharacter);

                            if (retryBattle)
                            {
                                chosenCharacter.HP = chosenCharacter.MaxHP;
                                chosenCharacter.SP = chosenCharacter.MaxSP;
                                chosenCharacter.IsDefending = false;
                            }

                        } while (retryBattle);
                    }

                    break;

                case ConsoleKey.D2:
                case ConsoleKey.NumPad2:
                Rules rules = new Rules();
                rules.ShowRules();
                break;

                case ConsoleKey.D3:
                case ConsoleKey.NumPad3:
                running = false;
                break;
            }
        }
    }
    int ShowAccountMenu()
    {
        while (true)
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(new string('-', Console.WindowWidth));
            Console.ResetColor();

            PrintCentered("EIGHTFOLD JOURNEY");

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(new string('-', Console.WindowWidth));
            Console.ResetColor();

            Console.WriteLine();
            PrintCentered("[1] Sign in");
            Console.WriteLine();
            PrintCentered("[2] Sign up");
            Console.WriteLine();
            PrintCentered("[3] Quit    ");

            ConsoleKey key = Console.ReadKey(true).Key;

            switch (key)
            {
                case ConsoleKey.D1:
                case ConsoleKey.NumPad1:
                    return 1;

                case ConsoleKey.D2:
                case ConsoleKey.NumPad2:
                    return 2;

                case ConsoleKey.D3:
                case ConsoleKey.NumPad3:
                    return 0;
            }
        }
    }

    bool ShowSignIn()
    {
        Console.Clear();

        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine(new string('-', Console.WindowWidth));
        Console.ResetColor();

        PrintCentered("SIGN IN");

        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine(new string('-', Console.WindowWidth));
        Console.ResetColor();

        Console.WriteLine();
        Console.WriteLine();

        int inputX = (Console.WindowWidth - 30) / 2 - 8;

        Console.SetCursorPosition(inputX, Console.CursorTop);
        Console.Write("Username: ");
        string username = Console.ReadLine() ?? "";

        Console.SetCursorPosition(inputX, Console.CursorTop);
        Console.Write("Password: ");
        string password = ReadPassword(30);

        if (Database.Login(username, password))
        {
            PrintCentered("Login successful!");
            Console.ReadKey(true);
            return true;
        }
        else
        {
            PrintCentered("Invalid username or password!");
            Console.ReadKey(true);
            return false;
        }
    }

    bool ShowSignUp()
    {
        while (true)
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(new string('-', Console.WindowWidth));
            Console.ResetColor();

            PrintCentered("SIGN UP");

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(new string('-', Console.WindowWidth));
            Console.ResetColor();

            Console.WriteLine();
            Console.WriteLine();

            int inputX = (Console.WindowWidth - 30) / 2 - 8;

            Console.SetCursorPosition(inputX, Console.CursorTop);
            Console.Write("Create username: ");
            string username = Console.ReadLine() ?? "";

            Console.SetCursorPosition(inputX, Console.CursorTop);
            Console.Write("Create password: ");
            string password = ReadPassword(30);

            Console.SetCursorPosition(inputX, Console.CursorTop);
            Console.Write("Repeat password: ");
            string repeatPassword = ReadPassword(30);

            if (password != repeatPassword)
            {
                PrintCentered("Passwords do not match!");
                Console.ReadKey(true);
                continue;
            }

            if (Database.Register(username, password))
            {
                PrintCentered("Registration successful!");
                Console.ReadKey(true);
                return true;
            }
            else
            {
                PrintCentered("Username already exists!");
                Console.ReadKey(true);
            }
        }
    }

    string ReadPassword(int maxLength)
{
    string password = "";

    while (true)
    {
        ConsoleKeyInfo key = Console.ReadKey(true);

        if (key.Key == ConsoleKey.Enter)
        {
            Console.WriteLine();
            return password;
        }

        if (key.Key == ConsoleKey.Backspace)
        {
            if (password.Length > 0)
            {
                password = password.Substring(0, password.Length - 1);
                Console.Write("\b \b");
            }
        }
        else if (!char.IsControl(key.KeyChar) &&
                 password.Length < maxLength)
        {
            password += key.KeyChar;
            Console.Write("*");
        }
    }
}
}