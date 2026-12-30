using System;

class Program
{
    static void Main(string[] args)
    {
        bool connected = Database.TestConnection();

        Console.WriteLine(connected
            ? "MySQL connection successful!"
            : "MySQL connection failed!");

        Console.ReadKey();

        Game game = new Game();
        game.StartGame();
    }
}
