using System;
using System.Collections.Generic;
using System.Threading;

partial class Game
{
    const int BaseAccuracy = 90;

    int menuStartY;
    int menuStartX;

    int partyStatusX = 5;
    int partyStatusY = 20;

    int characterNameY;
    int enemyNameY;

    int currentTurnY;
    object? previousTurnUnit;

    int currentOrderY;
    int nextOrderY;

    int descriptionY;

    bool exitBattle = false;
    bool skipPartyTurnsThisRound = false;
    bool fledSuccessfully = false;
    bool retryBattle = false;

    List<Character> Party = new List<Character>();
    List<Enemy> Enemies = new List<Enemy>();

    List<Item> Inventory = Item.Items;

    List<object> CurrentTurn = new List<object>();
    List<object> NextTurn = new List<object>();
    Random random = new Random();





    public void PrintCentered(string text) // для окна
    {
        int left = (Console.WindowWidth - text.Length) / 2;
        Console.SetCursorPosition(left, Console.CursorTop);
        Console.WriteLine(text);
    }

    public void PrintAtCenter(string text, int columnStart, int columnWidth, int y) // для конкретных координат
    {
        int x = columnStart + (columnWidth - text.Length) / 2;
        Console.SetCursorPosition(x, y);
        Console.Write(text);
    }

    public void PrintCenteredBlock(string text)
    {
        string[] lines = text.Split('\n');

        int left = (Console.WindowWidth - 90) / 2;

        foreach (string line in lines)
        {
            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine(line.TrimEnd('\r'));
        }
    }

    void Shuffle(List<object> units)
    {
        for (int i = units.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);

            object temp = units[i];
            units[i] = units[j];
            units[j] = temp;
        }
    }

    void GenerateTurnOrder()
    {
        List<object> allUnits = new List<object>();

        allUnits.AddRange(Party);
        allUnits.AddRange(Enemies);

        CurrentTurn = new List<object>(allUnits);
        NextTurn = new List<object>(allUnits);

        Shuffle(CurrentTurn);

        // Только в самом первом раунде
        // гарантируем первого персонажа.
        EnsurePartyStarts(CurrentTurn);

        // Следующий раунд — полностью случайный.
        Shuffle(NextTurn);
    }

    void PrintUnitName(object unit)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(GetUnitName(unit));
        Console.ResetColor();
    }

    void EnsurePartyStarts(List<object> units)
    {
        int partyIndex = units.FindIndex(unit =>
            unit is Character character && character.HP > 0);

        if (partyIndex > 0)
        {
            object temp = units[0];
            units[0] = units[partyIndex];
            units[partyIndex] = temp;
        }
    }

    void ShowEnemyName(Enemy enemy)
    {
        Console.SetCursorPosition(0, enemyNameY);
        Console.Write(new string(' ', Console.WindowWidth));

        string name = enemy.Name.ToUpper();

        int x = (Console.WindowWidth - name.Length) / 2;

        Console.SetCursorPosition(x, enemyNameY);
        Console.ForegroundColor = GetEnemyNameColor(enemy);
        Console.Write(name);
        Console.ResetColor();
    }

    ConsoleColor GetEnemyNameColor(Enemy enemy)
    {
        if (enemy.HP * 4 < enemy.MaxHP)
            return ConsoleColor.Red;

        if (enemy.HP * 2 < enemy.MaxHP)
            return ConsoleColor.Yellow;

        return ConsoleColor.White;
    }

    void ClearEnemyDisplay()
    {
        for (int i = 0; i < 4; i++)
        {
            Console.SetCursorPosition(0, enemyNameY + i);
            Console.Write(new string(' ', Console.WindowWidth));
        }
    }

    bool ShowVictory()
    {
        Console.Clear();
        Thread.Sleep(600);

        string title = "Battle won!";
        string subtitle = "More rounds coming soon. . .";
        string retry = "[1] Retry";
        string menu = "[2] Return to menu";

        int centerY = Console.WindowHeight / 2 - 2;
        int optionsX = (Console.WindowWidth - Math.Max(retry.Length, menu.Length)) / 2;

        Console.SetCursorPosition(
            (Console.WindowWidth - title.Length) / 2,
            centerY
        );
        Console.Write(title);

        Console.SetCursorPosition(
            (Console.WindowWidth - subtitle.Length) / 2,
            centerY + 1
        );
        Console.Write(subtitle);

        Console.SetCursorPosition(optionsX, centerY + 3);
        Console.Write(retry);

        Console.SetCursorPosition(optionsX, centerY + 4);
        Console.Write(menu);

        while (true)
        {
            ConsoleKey key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.D1 || key == ConsoleKey.NumPad1)
            {
                Console.Clear();
                Thread.Sleep(800);
                return true;
            }

            if (key == ConsoleKey.D2 || key == ConsoleKey.NumPad2)
            {
                Console.Clear();
                Thread.Sleep(800);
                return false;
            }
        }
    }

    bool ShowGameOver()
    {
        Console.Clear();
        Thread.Sleep(600);

        string title = "GAME OVER";
        string retry = "[1] Retry";
        string menu = "[2] Return to menu";

        int centerY = Console.WindowHeight / 2 - 2;
        int optionsX = (Console.WindowWidth - Math.Max(retry.Length, menu.Length)) / 2;

        Console.SetCursorPosition(
            (Console.WindowWidth - title.Length) / 2,
            centerY
        );

        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write(title);
        Console.ResetColor();

        Console.SetCursorPosition(optionsX, centerY + 1);
        Console.Write(retry);

        Console.SetCursorPosition(optionsX, centerY + 2);
        Console.Write(menu);

        while (true)
        {
            ConsoleKey key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.D1 || key == ConsoleKey.NumPad1)
            {
                Console.Clear();
                Thread.Sleep(800);
                return true;
            }

            if (key == ConsoleKey.D2 || key == ConsoleKey.NumPad2)
            {
                Console.Clear();
                Thread.Sleep(800);
                return false;
            }
        }
    }

    Weakness? GetAttackWeakness(Skill skill)
    {
        switch (skill.Name)
        {
            case "Attack (sword)":
            case "Tenretsuzan":
            case "Aggressive Thrust":
                return Weakness.Sword;

            case "Attack (bow)":
            case "Arrow of Fortune":
                return Weakness.Bow;

            case "Attack (staff)":
                return Weakness.Staff;

            case "Attack (dagger)":
                return Weakness.Dagger;

            case "Attack (axe)":
                return Weakness.Axe;

            case "Attack (polearm)":
                return Weakness.Polearm;

            case "Holy Light":
            case "Luminescence":
                return Weakness.Light;

            case "Darkest Night":
                return Weakness.Dark;

            case "Fireball":
                return Weakness.Fire;

            case "Icewind":
                return Weakness.Ice;

            default:
                return null;
        }
    }

    void ProcessWeakness(Enemy enemy, Skill skill)
    {
        if (enemy.IsBroken)
            return;

        // Provoke всегда снимает один щит
        if (skill.Name == "Provoke")
        {
            if (enemy.ShieldPoints > 0)
                enemy.ShieldPoints--;
        }
        else
        {
            Weakness? attackType = GetAttackWeakness(skill);

            if (attackType == null)
                return;

            if (!enemy.Weaknesses.Contains(attackType.Value))
                return;

            if (!enemy.RevealedWeaknesses.Contains(attackType.Value))
                enemy.RevealedWeaknesses.Add(attackType.Value);

            if (enemy.ShieldPoints > 0)
                enemy.ShieldPoints--;
        }

        // BROKEN длится до конца текущего
        // и следующего полного раунда
        if (enemy.ShieldPoints == 0)
        {
            enemy.IsBroken = true;
            enemy.BrokenRoundsRemaining = 2;
        }

        RefreshEnemyInfo(enemy);

        if (enemy.IsBroken)
            RefreshTurnOrders();
    }

    void RefreshEnemyInfo(Enemy enemy)
    {
        ClearEnemyDisplay();

        // Имя
        ShowEnemyName(enemy);

        // Щиты
        string shieldText = enemy.IsBroken
            ? "Shield Points: BROKEN"
            : $"Shield Points: {enemy.ShieldPoints}"; PrintAtCenter(shieldText, 0, Console.WindowWidth, enemyNameY + 2);

        // Слабости
        string weaknesses = "";

        foreach (Weakness weakness in enemy.Weaknesses)
        {
            if (enemy.RevealedWeaknesses.Contains(weakness))
                weaknesses += weakness + "   ";
            else
                weaknesses += "?   ";
        }

        PrintAtCenter(
            $"Weaknesses: {weaknesses}",
            0,
            Console.WindowWidth,
            enemyNameY + 3
        );
    }

    void ResetEnemy(Enemy enemy)
    {
        enemy.HP = enemy.MaxHP;

        enemy.ShieldPoints = enemy.MaxShieldPoints;

        enemy.IsBroken = false;
        enemy.BrokenTurnsRemaining = 0;
        enemy.BrokenRoundsRemaining = 0;
        enemy.HasActedBeforeBroken = false;
    }

    void ShowPartyStatus(Character character)
    {
        Console.SetCursorPosition(partyStatusX, partyStatusY);
        Console.WriteLine($"HP: {character.HP}/{character.MaxHP}");
        Console.SetCursorPosition(partyStatusX, partyStatusY);

        Console.WriteLine($"SP: {character.SP}/{character.MaxSP}");
    }

    void RefreshCharacterStatus(Character character)
    {
        int statusX = (Console.WindowWidth - 30) / 2 + 7;

        Console.SetCursorPosition(statusX, currentTurnY + 2);
        Console.Write(new string(' ', 30));
        Console.SetCursorPosition(statusX, currentTurnY + 2);
        Console.Write($"HP: {character.HP}/{character.MaxHP}");

        Console.SetCursorPosition(statusX, currentTurnY + 3);
        Console.Write(new string(' ', 30));
        Console.SetCursorPosition(statusX, currentTurnY + 3);
        Console.Write($"SP: {character.SP}/{character.MaxSP}");
    }

    void ShowActions(Character character)
    {
        Console.SetCursorPosition(menuStartX, menuStartY);

        Console.WriteLine($"[1] {character.Skills[0].Name}");
        Console.SetCursorPosition(menuStartX, Console.CursorTop);

        Console.WriteLine("[2] Skills");
        Console.SetCursorPosition(menuStartX, Console.CursorTop);

        Console.WriteLine("[3] Items");
        Console.SetCursorPosition(menuStartX, Console.CursorTop);

        Console.WriteLine("[4] Defend");
        Console.SetCursorPosition(menuStartX, Console.CursorTop);

        Console.WriteLine("[5] Flee");
    }

    void ShowSkills(Character character)
    {
        Console.SetCursorPosition(menuStartX, menuStartY);

        for (int i = 1; i < character.Skills.Count; i++)
        {
            Skill skill = character.Skills[i];

            if (character.SP < skill.SPCost)
                Console.ForegroundColor = ConsoleColor.DarkGray;
            else
                Console.ResetColor();

            Console.WriteLine($"[{i}] {skill.Name}  ({skill.SPCost} SP)");

            Console.ResetColor();

            Console.SetCursorPosition(menuStartX, Console.CursorTop);
        }
    }

    void ShowActionDescription(string description)
    {
        descriptionY = menuStartY + 8;

        int x = (Console.WindowWidth - description.Length) / 2;

        Console.SetCursorPosition(x, descriptionY);
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write(description);
        Console.ResetColor();
    }

    void ClearActionDescription()
    {
        for (int i = 0; i < 2; i++)
        {
            Console.SetCursorPosition(0, descriptionY + i);
            Console.Write(new string(' ', Console.WindowWidth));
        }
    }

    void ShowInventory()
    {
        Console.SetCursorPosition(menuStartX, menuStartY);

        for (int i = 0; i < Inventory.Count; i++)
        {
            Item item = Inventory[i];

            Console.WriteLine($"[{i + 1}] {item.Name} x{item.Amount}");
            Console.SetCursorPosition(menuStartX, Console.CursorTop);
        }
    }

    void InitializeInventory()
    {
        Inventory.Clear();

        foreach (Item item in Item.Items)
        {
            Inventory.Add(new Item(
                item.Name,
                item.Desc,
                item.Amount,
                item.Restore
            ));
        }
    }

    Character? ChooseItemTarget(Character user, Item item)
    {
        List<Character> availableTargets = new List<Character>();

        foreach (Character character in Party)
        {
            if (item.Name == "Dawnseed")
            {
                if (character.HP <= 0)
                    availableTargets.Add(character);
            }
            else if (character.HP > 0)
            {
                if (item.Name == "Heartfruit" && character.HP < character.MaxHP)
                    availableTargets.Add(character);

                else if (item.Name == "Moonberry" && character.SP < character.MaxSP)
                    availableTargets.Add(character);
            }
        }

        if (availableTargets.Count == 0)
            return null;

        int index = 0;

        while (true)
        {
            string text = $"> {availableTargets[index].Name} <";
            int x = (Console.WindowWidth - text.Length) / 2;

            Console.SetCursorPosition(0, currentTurnY);
            Console.Write(new string(' ', Console.WindowWidth));

            Console.SetCursorPosition(x, currentTurnY);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write(text);
            Console.ResetColor();

            ConsoleKey key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.A)
                index = (index - 1 + availableTargets.Count) % availableTargets.Count;

            else if (key == ConsoleKey.D)
                index = (index + 1) % availableTargets.Count;

            else if (key == ConsoleKey.E)
                return availableTargets[index];

            else if (key == ConsoleKey.Q)
            {
                DrawCurrentTurn(user);
                RefreshCharacterStatus(user);
                return null;
            }
        }
    }

    bool HasAvailableItemTarget(Item item)
    {
        foreach (Character character in Party)
        {
            if (item.Name == "Dawnseed" && character.HP <= 0)
                return true;

            if (item.Name == "Heartfruit" &&
                character.HP > 0 &&
                character.HP < character.MaxHP)
                return true;

            if (item.Name == "Moonberry" &&
                character.HP > 0 &&
                character.SP < character.MaxSP)
                return true;
        }

        return false;
    }

    void ShowItemMessage(string message)
    {
        int x = (Console.WindowWidth - message.Length) / 2;

        Console.SetCursorPosition(x, menuStartY + 8);
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write(message);
        Console.ResetColor();
    }

    bool UseItem(Character user, Item item)
    {
        Character? target = ChooseItemTarget(user, item);

        if (target == null)
        {
            DrawCurrentTurn(user);
            RefreshCharacterStatus(user);
            return false;
        }

        int restored = 0;

        if (item.Name == "Heartfruit")
        {
            int oldHP = target.HP;

            target.HP = Math.Min(target.HP + item.Restore, target.MaxHP);

            restored = target.HP - oldHP;
        }

        else if (item.Name == "Moonberry")
        {
            target.SP = Math.Min(target.SP + item.Restore, target.MaxSP);
        }

        else if (item.Name == "Dawnseed")
        {
            target.HP = Math.Min(item.Restore, target.MaxHP);

            restored = target.HP;
        }

        RefreshCharacterStatus(target);

        item.Amount--;

        if (item.Amount <= 0)
            Inventory.Remove(item);

        ClearMenuArea();

        // Показываем восстановленное HP
        if (item.Name == "Heartfruit" || item.Name == "Dawnseed")
        {
            DrawHealTargets(
                new List<Character> { target },
                new List<int> { restored },
                ConsoleColor.Green
            );

            Thread.Sleep(1000);

            Console.SetCursorPosition(0, currentTurnY);
            Console.Write(new string(' ', Console.WindowWidth));

            Console.SetCursorPosition(0, currentTurnY + 1);
            Console.Write(new string(' ', Console.WindowWidth));
        }

        DrawCurrentTurn(user);
        RefreshCharacterStatus(user);

        return true;
    }

    void ShowBattleMenu(Character character)
    {
        bool inMenu = true;

        Console.WriteLine();

        int statusX = (Console.WindowWidth - 30) / 2 + 7;

        characterNameY = currentTurnY;

        Console.SetCursorPosition(statusX, characterNameY + 2);
        Console.WriteLine($"HP: {character.HP}/{character.MaxHP}");

        Console.SetCursorPosition(statusX, characterNameY + 3);
        Console.WriteLine($"SP: {character.SP}/{character.MaxSP}");

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        menuStartY = Console.CursorTop;
        menuStartX = (Console.WindowWidth - 30) / 2 + 7;

        ShowActions(character);

        while (inMenu)
        {
            ConsoleKey key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.F1)
            {
                Rules rules = new Rules();
                rules.ShowRules(true);

                RestoreMainBattleMenu(character);
                continue;
            }

            if (key == ConsoleKey.Tab)
            {
                BattleGuide guide = new BattleGuide();
                guide.ShowGuide();

                RestoreMainBattleMenu(character);
                continue;
            }

            switch (key)
            {
                case ConsoleKey.Escape:
                    exitBattle = true;
                    Console.Clear();
                    return;

                case ConsoleKey.D1:
                case ConsoleKey.NumPad1:
                    if (BaseAttack(character, character.Skills[0]))
                        inMenu = false;
                    break;

                case ConsoleKey.D2:
                case ConsoleKey.NumPad2:
                    ClearMenuArea();

                    if (ShowSubMenu(character, "skills"))
                        inMenu = false;
                    else
                    {
                        ClearMenuArea();
                        ShowActions(character);
                    }

                    break;

                case ConsoleKey.D3:
                case ConsoleKey.NumPad3:
                    ClearMenuArea();

                    if (ShowSubMenu(character, "items"))
                        inMenu = false;

                    else
                        ShowActions(character);

                    break;

                case ConsoleKey.D4:
                case ConsoleKey.NumPad4:
                    {
                        Console.SetCursorPosition(menuStartX, menuStartY + 3);
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("[4] Defend");
                        Console.ResetColor();

                        string description = "Reduce incoming damage by 30% until your next turn";
                        int x = (Console.WindowWidth - description.Length) / 2;
                        int y = menuStartY + 8;

                        Console.SetCursorPosition(x, y);
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write(description);
                        Console.ResetColor();

                        while (true)
                        {
                            ConsoleKey confirm = Console.ReadKey(true).Key;

                            if (confirm == ConsoleKey.E)
                            {
                                character.IsDefending = true;
                                ClearMenuArea();

                                Console.SetCursorPosition(0, currentTurnY);
                                Console.Write(new string(' ', Console.WindowWidth));

                                string name = character.Name;
                                int nameX = (Console.WindowWidth - name.Length) / 2;

                                Console.SetCursorPosition(nameX, currentTurnY);
                                Console.ForegroundColor = ConsoleColor.DarkGray;
                                Console.Write(name);
                                Console.ResetColor();

                                inMenu = false;
                                break;
                            }
                            if (confirm == ConsoleKey.Q)
                            {
                                Console.SetCursorPosition(0, y);
                                Console.Write(new string(' ', Console.WindowWidth));

                                ShowActions(character);
                                break;
                            }
                        }

                        break;
                    }

                case ConsoleKey.D5:
                case ConsoleKey.NumPad5:
                    {
                        Console.SetCursorPosition(menuStartX, menuStartY + 4);
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("[5] Flee");
                        Console.ResetColor();

                        string description = "Attempt to flee the battle. It will count as a win";
                        int x = (Console.WindowWidth - description.Length) / 2;
                        int y = menuStartY + 8;

                        Console.SetCursorPosition(x, y);
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write(description);
                        Console.ResetColor();

                        bool confirmed = false;

                        while (true)
                        {
                            ConsoleKey confirm = Console.ReadKey(true).Key;

                            if (confirm == ConsoleKey.E)
                            {
                                confirmed = true;
                                break;
                            }

                            if (confirm == ConsoleKey.Q)
                            {
                                break;
                            }
                        }

                        Console.SetCursorPosition(0, y);
                        Console.Write(new string(' ', Console.WindowWidth));

                        if (confirmed)
                        {
                            TryFlee();

                            if (skipPartyTurnsThisRound)
                            {
                                int currentIndex = CurrentTurn.IndexOf(character);

                                if (currentIndex >= 0)
                                {
                                    CurrentTurn.RemoveAll(unit =>
                                        unit is Character &&
                                        CurrentTurn.IndexOf(unit) > currentIndex);
                                }

                                RefreshTurnOrders();
                            }

                            inMenu = false;
                        }
                        else
                        {
                            ShowActions(character);
                        }

                        break;
                    }
            }
        }
    }

    void RestoreMainBattleMenu(Character character)
    {
        DrawBattleScreen();

        DrawCurrentTurn(character);

        Console.WriteLine();

        int statusX = (Console.WindowWidth - 30) / 2 + 7;

        characterNameY = currentTurnY;

        Console.SetCursorPosition(statusX, characterNameY + 2);
        Console.WriteLine($"HP: {character.HP}/{character.MaxHP}");

        Console.SetCursorPosition(statusX, characterNameY + 3);
        Console.WriteLine($"SP: {character.SP}/{character.MaxSP}");

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        menuStartY = Console.CursorTop;
        menuStartX = (Console.WindowWidth - 30) / 2 + 7;

        ShowActions(character);
    }

    bool ShowSubMenu(Character character, string menu)
    {
        bool selecting = true;

        if (menu == "skills")
            ShowSkills(character);

        else if (menu == "items")
            ShowInventory();

        while (selecting)
        {
            ConsoleKey key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.Q)
            {
                selecting = false;

                ClearMenuArea();
                ShowActions(character);
            }

            else if (menu == "skills" &&
                     key >= ConsoleKey.D1 &&
                     key <= ConsoleKey.D3)
            {
                int index = key - ConsoleKey.D0;

                if (index < character.Skills.Count)
                {
                    Skill selectedSkill = character.Skills[index];

                    if (character.SP >= selectedSkill.SPCost)
                    {
                        Console.SetCursorPosition(menuStartX, menuStartY + index - 1);
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine($"[{index}] {selectedSkill.Name}  ({selectedSkill.SPCost} SP)");
                        Console.ResetColor();

                        bool used = UseSkill(character, selectedSkill);

                        if (used)
                            return true;

                        ClearMenuArea();
                        ShowSkills(character);
                    }
                }
            }
            else if (menu == "items" &&
                     key >= ConsoleKey.D1 &&
                     key <= ConsoleKey.D9)
            {
                int index = key - ConsoleKey.D0 - 1;

                if (index >= 0 && index < Inventory.Count)
                {
                    Item selectedItem = Inventory[index];

                    Console.SetCursorPosition(menuStartX, menuStartY + index);
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"[{index + 1}] {selectedItem.Name} x{selectedItem.Amount}");
                    Console.ResetColor();

                    if (!HasAvailableItemTarget(selectedItem))
                    {
                        if (selectedItem.Name == "Heartfruit")
                            ShowItemMessage("Everyone's HP is full!");

                        else if (selectedItem.Name == "Moonberry")
                            ShowItemMessage("Everyone's SP is full!");

                        else if (selectedItem.Name == "Dawnseed")
                            ShowItemMessage("Everyone's alive!");

                        continue;
                    }

                    bool used = UseItem(character, selectedItem);

                    if (used)
                        return true;

                    // Отмена выбора цели — возвращаемся к списку предметов
                    ClearMenuArea();
                    ShowInventory();
                    continue;
                }
            }
        }
        return false;
    }

    bool TryFlee()
    {
        ClearMenuArea();

        int messageY = enemyNameY + 5;

        Console.SetCursorPosition(0, messageY);
        Console.Write(new string(' ', Console.WindowWidth));

        if (random.Next(100) < 15)
        {
            // Очищаем только отображение персонажа
            for (int i = 0; i < 4; i++)
            {
                Console.SetCursorPosition(0, currentTurnY + i);
                Console.Write(new string(' ', Console.WindowWidth));
            }

            string message = "Successfully escaped!";
            int x = (Console.WindowWidth - message.Length) / 2;

            Console.SetCursorPosition(x, messageY);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(message);
            Console.ResetColor();

            fledSuccessfully = true;
            return true;
        }
        else
        {
            string message = "Failed to escape!";
            int x = (Console.WindowWidth - message.Length) / 2;

            Console.SetCursorPosition(x, messageY);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(message);
            Console.ResetColor();

            Thread.Sleep(1200);

            Console.SetCursorPosition(0, messageY);
            Console.Write(new string(' ', Console.WindowWidth));

            skipPartyTurnsThisRound = true;

            return false;
        }
    }

    void DrawTurnOrders(bool transition = false)
    {
        Console.ForegroundColor = transition
            ? ConsoleColor.DarkGray
            : ConsoleColor.Yellow;

        Console.SetCursorPosition(90, Console.CursorTop);
        Console.Write("CURRENT TURN: ");
        Console.ResetColor();

        foreach (object unit in CurrentTurn)
        {
            PrintTurnOrderUnit(unit, false, transition);
        }

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        Console.ForegroundColor = transition
            ? ConsoleColor.DarkGray
            : ConsoleColor.Yellow;

        Console.SetCursorPosition(90, Console.CursorTop);
        Console.Write("NEXT TURN: ");
        Console.ResetColor();

        foreach (object unit in NextTurn)
        {
            PrintTurnOrderUnit(unit, true, transition);
        }
    }

    void ShowTurnOrdersTransition()
    {
        Console.SetCursorPosition(0, 5);

        // Показываем ТУ ЖЕ очередь, только серым цветом
        DrawTurnOrders(true);

        Thread.Sleep(700);
    }

    void RefreshTurnOrders()
    {
        for (int i = 0; i < 5; i++)
        {
            Console.SetCursorPosition(0, 5 + i);
            Console.Write(new string(' ', Console.WindowWidth));
        }

        Console.SetCursorPosition(0, 5);
        DrawTurnOrders();
    }

    void PrintTurnOrderUnit(
    object unit,
    bool isNextTurn = false,
    bool transition = false)
    {
        if (unit is Enemy enemy &&
            enemy.IsBroken &&
            (!isNextTurn || enemy.BrokenRoundsRemaining == 2))
        {
            return;
        }

        if (transition)
            Console.ForegroundColor = ConsoleColor.DarkGray;

        else if (!isNextTurn && unit == previousTurnUnit)
            Console.ForegroundColor = ConsoleColor.Blue;

        else
            Console.ForegroundColor = ConsoleColor.White;

        Console.Write(GetUnitName(unit));
        Console.ResetColor();
        Console.Write("   ");
    }

    void ShowCurrentTurn(object unit)
    {
        if (unit is Character character)
        {
            DrawCurrentTurn(character);
        }
        else if (unit is Enemy enemy)
        {
            if (previousTurnUnit is Character previousCharacter)
                ShowTurnWithoutIndicator(previousCharacter);

            ClearMenuArea();
            ShowEnemyTurn(enemy);
        }

        previousTurnUnit = unit;

        RefreshTurnOrders();
    }

    void DrawCurrentTurn(object unit)
    {
        string text = GetUnitName(unit);
        int x = (Console.WindowWidth - text.Length) / 2;

        Console.SetCursorPosition(0, currentTurnY);
        Console.Write(new string(' ', Console.WindowWidth));

        Console.SetCursorPosition(x, currentTurnY);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write(text);
        Console.ResetColor();
    }

    string GetUnitName(object unit)
    {
        if (unit is Character character)
            return character.Name;

        if (unit is Enemy enemy)
            return enemy.Name;

        return "Unknown";
    }

    void ShowTurnWithoutIndicator(object unit)
    {
        string name = GetUnitName(unit);

        int x = (Console.WindowWidth - name.Length) / 2;

        Console.SetCursorPosition(0, currentTurnY);
        Console.Write(new string(' ', Console.WindowWidth));

        Console.SetCursorPosition(x, currentTurnY);
        if (unit is Character character && character.IsDefending)
            Console.ForegroundColor = ConsoleColor.DarkGray;
        else
            Console.ForegroundColor = ConsoleColor.White;

        Console.Write(name);
        Console.ResetColor();
    }

    void ShowEnemyTurn(Enemy enemy)
    {
        string text = enemy.Name.ToUpper();
        int x = (Console.WindowWidth - text.Length) / 2;

        Console.SetCursorPosition(0, enemyNameY);
        Console.Write(new string(' ', Console.WindowWidth));

        Console.SetCursorPosition(x, enemyNameY);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write(text);
        Console.ResetColor();
    }

    void RestoreEnemyName(Enemy enemy)
    {
        ShowEnemyName(enemy);
    }

    void ShowHitTarget(Character target, Enemy attacker, int damage)
    {
        // Имя персонажа — красным
        Console.SetCursorPosition(0, currentTurnY);
        Console.ForegroundColor = ConsoleColor.Red;
        PrintCentered(target.Name);
        Console.ResetColor();

        // Полученный урон — красным строкой ниже
        Console.SetCursorPosition(0, currentTurnY + 1);
        Console.ForegroundColor = ConsoleColor.Red;
        PrintCentered(damage.ToString());
        Console.ResetColor();

        // Оба элемента остаются на экране одинаковое время
        Thread.Sleep(1000);

        // Одновременно очищаем обе строки
        Console.SetCursorPosition(0, currentTurnY);
        Console.Write(new string(' ', Console.WindowWidth));

        Console.SetCursorPosition(0, currentTurnY + 1);
        Console.Write(new string(' ', Console.WindowWidth));

        // Возвращаем обычное отображение текущего персонажа
        ShowEnemyTurn(attacker);
        ShowTurnWithoutIndicator(target);
    }

    void ClearMenuArea()
    {
        for (int i = 0; i < 15; i++)
        {
            Console.SetCursorPosition(0, menuStartY + i);
            Console.Write(new string(' ', Console.WindowWidth));
        }

        Console.SetCursorPosition(0, menuStartY);
    }

    bool BrokenInCurrentTurn(Enemy enemy)
    {
        int enemyIndex = CurrentTurn.IndexOf(enemy);
        int actorIndex = CurrentTurn.IndexOf(previousTurnUnit);

        return enemyIndex >= 0 &&
               actorIndex >= 0 &&
               enemyIndex < actorIndex;
    }

    Enemy? ChoosePartysTarget(Skill selectedSkill, Character attacker)
    {
        List<Enemy> aliveEnemies = Enemies.FindAll(e => e.HP > 0);

        if (aliveEnemies.Count == 0)
            return null;

        ShowTurnWithoutIndicator(attacker);

        int index = 0;

        ShowEnemySelection(aliveEnemies[index]);

        while (true)
        {
            ConsoleKey key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.A)
            {
                index = (index - 1 + aliveEnemies.Count) % aliveEnemies.Count;
                ShowEnemySelection(aliveEnemies[index]);
            }

            else if (key == ConsoleKey.D)
            {
                index = (index + 1) % aliveEnemies.Count;
                ShowEnemySelection(aliveEnemies[index]);
            }

            else if (key == ConsoleKey.E)
            {
                return aliveEnemies[index];
            }

            else if (key == ConsoleKey.Q)
            {
                ShowEnemyName(aliveEnemies[0]);
                DrawCurrentTurn(attacker);
                return null;
            }
        }
    }

    void ShowDamageDealt(Enemy target, int damage)
    {
        string name = target.Name.ToUpper();
        string text = damage.ToString();

        int nameX = (Console.WindowWidth - name.Length) / 2;
        int damageX = (Console.WindowWidth - text.Length) / 2;

        Console.SetCursorPosition(nameX, enemyNameY);
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write(name);
        Console.ResetColor();

        Console.SetCursorPosition(damageX, enemyNameY + 1);
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write(text);
        Console.ResetColor();

        Thread.Sleep(1000);

        // Если сейчас ход врага — возвращаем Cyan.
        // Иначе возвращаем цвет по HP.
        if (previousTurnUnit is Enemy activeEnemy && activeEnemy == target)
            ShowEnemyTurn(target);
        else
            ShowEnemyName(target);

        Console.SetCursorPosition(0, enemyNameY + 1);
        Console.Write(new string(' ', Console.WindowWidth));
    }

    void ShowAggressiveThrustResult(Enemy target, string result)
    {
        string name = target.Name.ToUpper();

        int nameX = (Console.WindowWidth - name.Length) / 2;
        int resultX = (Console.WindowWidth - result.Length) / 2;

        // Имя врага красным
        Console.SetCursorPosition(nameX, enemyNameY);
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write(name);
        Console.ResetColor();

        // Урон красным, MISS белым
        Console.SetCursorPosition(resultX, enemyNameY + 1);

        if (result == "MISS")
            Console.ForegroundColor = ConsoleColor.White;
        else
            Console.ForegroundColor = ConsoleColor.Red;

        Console.Write(result);
        Console.ResetColor();

        Thread.Sleep(200);

        // Возвращаем имя к белому цвету
        ShowEnemyName(target);

        // Убираем урон / MISS
        Console.SetCursorPosition(0, enemyNameY + 1);
        Console.Write(new string(' ', Console.WindowWidth));
    }

    void ShowDamageReceived(int damage)
    {
        string text = damage.ToString();
        int x = (Console.WindowWidth - text.Length) / 2;
        int y = currentTurnY + 1;

        Console.SetCursorPosition(x, y);
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write(text);
        Console.ResetColor();

        Thread.Sleep(2000);

        Console.SetCursorPosition(x, y);
        Console.Write(new string(' ', text.Length));
    }

    void ShowEnemySelection(Enemy enemy)
    {
        string text = $"> {enemy.Name.ToUpper()} <";

        int x = (Console.WindowWidth - text.Length) / 2;

        Console.SetCursorPosition(0, enemyNameY);
        Console.Write(new string(' ', Console.WindowWidth));

        Console.SetCursorPosition(x, enemyNameY);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write(text);
        Console.ResetColor();
    }

    void ShowAllEnemiesSelection()
    {
        Enemy? enemy = Enemies.Find(e => e.HP > 0);

        if (enemy == null)
            return;

        string text = $"> {enemy.Name.ToUpper()} <";
        int x = (Console.WindowWidth - text.Length) / 2;

        Console.SetCursorPosition(0, enemyNameY);
        Console.Write(new string(' ', Console.WindowWidth));

        Console.SetCursorPosition(x, enemyNameY);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write(text);
        Console.ResetColor();
    }

    bool ConfirmAoETarget()
    {
        ShowAllEnemiesSelection();

        while (true)
        {
            ConsoleKey key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.E)
            {
                foreach (Enemy enemy in Enemies)
                {
                    if (enemy.HP > 0)
                        ShowEnemyName(enemy);
                }

                return true;
            }

            else if (key == ConsoleKey.Q)
            {
                foreach (Enemy enemy in Enemies)
                {
                    if (enemy.HP > 0)
                        ShowEnemyName(enemy);
                }

                return false;
            }
        }
    }


    //                                                                                 CALCULATIONS!
    void ProcessTurn(object unit)
    {
        if (unit is Character character)
        {
            character.IsDefending = false;

            ShowCurrentTurn(character);
            ShowBattleMenu(character);
            if (exitBattle)
                return;
        }
        else if (unit is Enemy enemy)
        {
            ShowCurrentTurn(enemy);
            EnemyAttack(enemy);
            RestoreEnemyName(enemy);
        }
    }

    void BattleLoop()
    {
        while (true)
        {
            List<object> turnOrder = new List<object>(CurrentTurn);

            foreach (object unit in turnOrder)
            {
                // После неудачного побега персонажи пропускают ход
                if (unit is Character && skipPartyTurnsThisRound)
                    continue;

                // Пропускаем побеждённых
                if (unit is Character character && character.HP <= 0)
                    continue;

                if (unit is Enemy enemy && enemy.HP <= 0)
                    continue;

                // BROKEN враг пропускает свой ход
                if (unit is Enemy brokenEnemy && brokenEnemy.IsBroken)
                {
                    RefreshTurnOrders();
                    continue;
                }

                // Выполняем действие
                ProcessTurn(unit);

                if (fledSuccessfully)
                {
                    retryBattle = ShowVictory();
                    return;
                }

                if (exitBattle)
                    return;

                Thread.Sleep(1500);

                // Проверяем окончание боя
                if (Enemies.TrueForAll(e => e.HP <= 0))
                {
                    retryBattle = ShowVictory();
                    return;
                }

                if (Party.TrueForAll(c => c.HP <= 0))
                {
                    retryBattle = ShowGameOver();
                    return;
                }
            }

            skipPartyTurnsThisRound = false;

            // Убираем сообщение о неудачном побеге
            Console.SetCursorPosition(0, enemyNameY + 5);
            Console.Write(new string(' ', Console.WindowWidth));

            // Сначала показываем старую очередь серым
            ShowTurnOrdersTransition();

            // Уменьшаем оставшееся количество раундов BROKEN
            foreach (Enemy enemy in Enemies)
            {
                if (!enemy.IsBroken)
                    continue;

                enemy.BrokenRoundsRemaining--;

                if (enemy.BrokenRoundsRemaining <= 0)
                {
                    enemy.IsBroken = false;
                    enemy.ShieldPoints = enemy.MaxShieldPoints;
                    enemy.BrokenRoundsRemaining = 0;
                    enemy.HasActedBeforeBroken = false;

                    RefreshEnemyInfo(enemy);
                }
            }

            // Переносим показанную NEXT TURN в CURRENT TURN
            CurrentTurn = new List<object>(NextTurn);

            // Генерируем новую очередь будущего хода
            NextTurn = new List<object>(Party);
            NextTurn.AddRange(Enemies);

            Shuffle(NextTurn);

            // Сбрасываем предыдущего участника,
            // чтобы до начала нового хода все имена были белыми
            previousTurnUnit = null;

            // Теперь отображаем обновлённые очереди
            RefreshTurnOrders();

            Thread.Sleep(800);
        }
    }

    int CalculateDamage(Enemy target, int baseDamage, bool breakingShield = false)
    {
        // Удар, снимающий последний щит, тоже наносит уменьшенный урон
        if (target.ShieldPoints > 0 || breakingShield)
            return (int)(baseDamage * 0.70);

        return baseDamage;
    }


    bool BaseAttack(Character attacker, Skill skill)
    {
        Console.SetCursorPosition(menuStartX, menuStartY);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"[1] {skill.Name}");
        Console.ResetColor();

        ShowActionDescription(skill.Desc);
        Enemy? target = ChoosePartysTarget(skill, attacker);

        if (target == null)
        {
            ClearActionDescription();
            ShowActions(attacker);
            return false;
        }

        ClearActionDescription();
        ClearMenuArea();

        ShowEnemyName(target);

        // Accuracy
        if (!CheckAccuracy(skill))
        {
            ShowPlayerMiss(target);
            return true;
        }

        bool breakingShield = !target.IsBroken &&
                      target.ShieldPoints == 1 &&
                      (skill.Name == "Provoke" ||
                       (GetAttackWeakness(skill) is Weakness attackType &&
                        target.Weaknesses.Contains(attackType)));

        int damage = CalculateDamage(target, skill.Dmg, breakingShield);

        ProcessWeakness(target, skill);

        target.HP -= damage;
        if (target.HP < 0)
            target.HP = 0;
        ShowDamageDealt(target, damage);

        if (target.HP <= 0)
        {
            ClearEnemyDisplay();
        }

        return true;
    }

    bool UseSkill(Character attacker, Skill skill)
    {
        if (skill.Name == "Aggressive Thrust")
            return AggressiveThrust(attacker, skill);

        if (skill.Effect == EffectType.Damage)
        {
            ShowActionDescription(skill.Desc);
            Enemy? target = ChoosePartysTarget(skill, attacker);

            if (target == null)
            {
                ClearActionDescription();
                return false;
            }

            ClearActionDescription();
            ClearMenuArea();

            attacker.SP -= skill.SPCost;
            RefreshCharacterStatus(attacker);

            ShowEnemyName(target);

            if(!CheckAccuracy(skill))
{
                ShowPlayerMiss(target);
                return true;
            }

            bool breakingShield = !target.IsBroken &&
                      target.ShieldPoints == 1 &&
                      (skill.Name == "Provoke" ||
                       (GetAttackWeakness(skill) is Weakness attackType &&
                        target.Weaknesses.Contains(attackType)));

            int damage = CalculateDamage(target, skill.Dmg, breakingShield);

            ProcessWeakness(target, skill);

            target.HP -= damage;

            if (target.HP < 0)
                target.HP = 0;

            ShowDamageDealt(target, damage);

            if (target.HP <= 0)
                ClearEnemyDisplay();
        }

        else if (skill.Effect == EffectType.AoEDamage)
        {
            ShowActionDescription(skill.Desc);

            bool confirmed = ConfirmAoETarget();

            if (!confirmed)
            {
                ClearActionDescription();
                return false;
            }

            ClearActionDescription();

            attacker.SP -= skill.SPCost;
            RefreshCharacterStatus(attacker);

            ClearMenuArea();

            foreach (Enemy enemy in Enemies)
            {
                if (enemy.HP <= 0)
                    continue;

                bool breakingShield = !enemy.IsBroken &&
                      enemy.ShieldPoints == 1 &&
                      (skill.Name == "Provoke" ||
                       (GetAttackWeakness(skill) is Weakness attackType &&
                        enemy.Weaknesses.Contains(attackType)));

                int damage = CalculateDamage(enemy, skill.Dmg, breakingShield);

                ProcessWeakness(enemy, skill);

                enemy.HP -= damage;

                if (enemy.HP < 0)
                    enemy.HP = 0;

                // Показываем имя красным и урон под ним
                ShowDamageDealt(enemy, damage);

                if (enemy.HP <= 0)
                    ClearEnemyDisplay();
            }
        }

        else if (skill.Effect == EffectType.Heal)
        {
            List<Character> targets = Party.FindAll(c => c.HP > 0);

            if (targets.Count == 0)
                return false;

            // Подтверждение лечения
            if (!ConfirmHealTargets(attacker, skill, targets))
                return false;

            attacker.SP -= skill.SPCost;
            RefreshCharacterStatus(attacker);

            List<int> restored = new List<int>();

            // Восстанавливаем HP и запоминаем фактическое лечение
            foreach (Character character in targets)
            {
                int oldHP = character.HP;

                character.HP = Math.Min(
                    character.HP + skill.Dmg,
                    character.MaxHP
                );

                restored.Add(character.HP - oldHP);
            }

            // Убираем список скиллов
            ClearMenuArea();

            // Показываем результат лечения
            DrawHealTargets(targets, restored, ConsoleColor.Green);

            Thread.Sleep(1000);

            // Очищаем результат
            Console.SetCursorPosition(0, currentTurnY);
            Console.Write(new string(' ', Console.WindowWidth));

            Console.SetCursorPosition(0, currentTurnY + 1);
            Console.Write(new string(' ', Console.WindowWidth));

            Console.SetCursorPosition(0, currentTurnY + 2);
            Console.Write(new string(' ', Console.WindowWidth));

            // Возвращаем обычный индикатор хода и обновляем статус
            DrawCurrentTurn(attacker);
            RefreshCharacterStatus(attacker);
        }

        else
        {
            return false;
        }

        return true;
    }

    bool AggressiveThrust(Character attacker, Skill skill)
    {
        ShowActionDescription(skill.Desc);

        // Подсвечиваем всех живых врагов
        bool confirmed = ConfirmAoETarget();

        if (!confirmed)
        {
            ClearActionDescription();
            return false;
        }

        ClearActionDescription();

        attacker.SP -= skill.SPCost;
        RefreshCharacterStatus(attacker);

        ClearMenuArea();

        for (int i = 0; i < 3; i++)
        {
            List<Enemy> aliveEnemies = Enemies.FindAll(e => e.HP > 0);

            if (aliveEnemies.Count == 0)
                break;

            Enemy target = aliveEnemies[random.Next(aliveEnemies.Count)];

            ShowEnemyName(target);

            if (!CheckAccuracy(skill))
            {
                ShowAggressiveThrustResult(target, "MISS");
            }
            else
            {
                bool breakingShield = !target.IsBroken &&
                                      target.ShieldPoints == 1 &&
                                      GetAttackWeakness(skill) is Weakness attackType &&
                                      target.Weaknesses.Contains(attackType);

                int damage = CalculateDamage(target, skill.Dmg, breakingShield);

                ProcessWeakness(target, skill);

                target.HP -= damage;

                if (target.HP < 0)
                    target.HP = 0;

                ShowAggressiveThrustResult(target, damage.ToString());

                if (target.HP <= 0)
                    ClearEnemyDisplay();
            }

            if (i < 2)
                Thread.Sleep(300);
        }
        return true;
    }

    void DrawHealTargets(List<Character> targets, List<int>? restored, ConsoleColor color)
    {
        int totalWidth = 0;
        List<int> widths = new List<int>();

        for (int i = 0; i < targets.Count; i++)
        {
            string name = color == ConsoleColor.Blue
                    ? $"> {targets[i].Name} <"
                    : targets[i].Name;
            string amount = restored == null ? "" : "300";

            int width = Math.Max(name.Length, amount.Length);
            widths.Add(width);
            totalWidth += width;

            if (i < targets.Count - 1)
                totalWidth += 4;
        }

        int x = (Console.WindowWidth - totalWidth) / 2;

        Console.SetCursorPosition(0, currentTurnY);
        Console.Write(new string(' ', Console.WindowWidth));

        Console.SetCursorPosition(0, currentTurnY + 1);
        Console.Write(new string(' ', Console.WindowWidth));

        for (int i = 0; i < targets.Count; i++)
        {
            string name = targets[i].Name;
            string amount = restored == null ? "" : "300";

            Console.ForegroundColor = color;

            Console.SetCursorPosition(
                x + (widths[i] - name.Length) / 2,
                currentTurnY
            );
            Console.Write(name);

            if (restored != null)
            {
                Console.SetCursorPosition(
                    x + (widths[i] - amount.Length) / 2,
                    currentTurnY + 1
                );
                Console.Write(amount);
            }

            x += widths[i] + 4;
        }

        Console.ResetColor();
    }

    bool ConfirmHealTargets(Character attacker, Skill skill, List<Character> targets)
    {
        // Подсвечиваем всех живых персонажей
        DrawHealTargets(targets, null, ConsoleColor.Cyan);

        // Показываем описание навыка
        ShowActionDescription(skill.Desc);

        while (true)
        {
            ConsoleKey key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.E)
            {
                ClearActionDescription();
                return true;
            }

            else if (key == ConsoleKey.Q)
            {
                ClearActionDescription();
                DrawCurrentTurn(attacker);
                RefreshCharacterStatus(attacker);
                return false;
            }
        }
    }


    bool IsElementalAttack(Skill skill)
    {
        string[] elementalSkills =
        {
        "Holy Light",
        "Luminescence",
        "Fireball",
        "Icewind",
        "Darkest Night"
        };

        return Array.Exists(elementalSkills,
            name => name == skill.Name);
    }

    bool CheckAccuracy(Skill skill)
    {
        if (IsElementalAttack(skill))
            return true;

        return random.Next(100) < BaseAccuracy;
    }

    EnemySkill ChooseEnemySkill(Enemy enemy)
    {
        int roll = random.Next(100);
        int chanceSum = 0;

        foreach (EnemySkill skill in enemy.Skills)
        {
            chanceSum += skill.Chance;

            if (roll < chanceSum)
                return skill;
        }

        return enemy.Skills[enemy.Skills.Count - 1];
    }

    Character? ChooseEnemysTarget()
    {
        List<Character> aliveCharacters = Party.FindAll(c => c.HP > 0);

        if (aliveCharacters.Count == 0)
            return null;

        int index = random.Next(aliveCharacters.Count);

        return aliveCharacters[index];
    }

    void EnemyAttack(Enemy enemy)
    {
        EnemySkill skill = ChooseEnemySkill(enemy);

        Character? target = ChooseEnemysTarget();

        if (target == null)
            return;

        Thread.Sleep(1000);

        int damage = target.IsDefending
                    ? (int)(skill.Dmg * 0.7)
                    : skill.Dmg;

        target.HP -= damage;

        if (target.HP < 0)
            target.HP = 0;

        RefreshCharacterStatus(target);

        ShowHitTarget(target, enemy, damage);

        Thread.Sleep(1000);
    }

    void ShowEnemyMiss(Character target)
    {
        string text = "MISS";
        int x = (Console.WindowWidth - text.Length) / 2;

        int y = partyStatusY - 1;

        Console.SetCursorPosition(x, y);
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.Write(text);
        Console.ResetColor();

        Thread.Sleep(1000);

        Console.SetCursorPosition(x, y);
        Console.Write(new string(' ', text.Length));
    }

    void ShowPlayerMiss(Enemy target)
    {
        string text = "MISS";
        int x = (Console.WindowWidth - text.Length) / 2;
        int y = enemyNameY + 1;

        Console.SetCursorPosition(x, y);
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.Write(text);
        Console.ResetColor();

        Thread.Sleep(1000);

        Console.SetCursorPosition(x, y);
        Console.Write(new string(' ', text.Length));
    }
}