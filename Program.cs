using System;
using RPG_game.character; // mengakses class pada direktori character
using RPG_game.item; // mengakses class pada direktori item

namespace RPG_game
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== RPG GAME - BATTLE ARENA ===\n");

            // Create player character
            Karakter player = CreateCharacter();
            Console.WriteLine($"\nYou have chosen: {player.Nama} (HP: {player.HP})\n");

            // Create enemies
            Karakter[] enemies = new Karakter[]
            {
                // (nama, hp, statistik 1, statistik 2)
                new Goblin("Goblin Scout", 50, 15, 10),
                new Orc("Orc Warrior", 80, 20, 5),
                new Slime("Giant Slime", 60, 10, 3),
                new BossTheEmperor("The Emperor", 200, 50, 5)
            };

            // Create items
            IItem[] items = new IItem[]
            {
                new HealPotion(30),
                new BlueElixir(50),
                new RagePotion(20, 3)
            };

            // Game loop
            int currentEnemyIndex = 0;
            int currentItemIndex = 0;

            while (currentEnemyIndex < enemies.Length && player.HP > 0)
            {
                Karakter enemy = enemies[currentEnemyIndex];
                Console.WriteLine($"=== BATTLE {currentEnemyIndex + 1}: {enemy.Nama} (HP: {enemy.HP}) ===\n");

                while (enemy.HP > 0 && player.HP > 0)
                {
                    Console.WriteLine($"Your HP: {player.HP} | Enemy HP: {enemy.HP}");
                    Console.WriteLine($"Current Item: {items[currentItemIndex].NamaItem}");
                    Console.WriteLine("\nChoose action:");
                    Console.WriteLine("1. Attack");
                    Console.WriteLine("2. Special Ability");
                    Console.WriteLine("3. Move");
                    Console.WriteLine("4. Use Item");
                    Console.WriteLine("5. Switch Item");
                    Console.Write("Your choice: ");

                    string? choice = Console.ReadLine();

                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            player.attack();
                            enemy.HP -= 15;
                            Console.WriteLine($"{enemy.Nama} takes 15 damage!");
                            break;
                        case "2":
                            UseSpecialAbility(player);
                            enemy.HP -= 25;
                            Console.WriteLine($"{enemy.Nama} takes 25 damage!");
                            break;
                        case "3":
                            player.movement();
                            break;
                        case "4":
                            items[currentItemIndex].effect(player);
                            currentItemIndex = (currentItemIndex + 1) % items.Length;
                            break;
                        case "5":
                            currentItemIndex = (currentItemIndex + 1) % items.Length;
                            Console.WriteLine($"Switched to: {items[currentItemIndex].NamaItem}");
                            break;
                        default:
                            Console.WriteLine("Invalid choice!");
                            continue;
                    }

                    Console.WriteLine();

                    // Enemy turn
                    if (enemy.HP > 0)
                    {
                        EnemyAttack(enemy);
                        player.HP -= 10;
                        Console.WriteLine($"{player.Nama} takes 10 damage!");
                    }

                    Console.WriteLine();
                }

                if (player.HP <= 0)
                {
                    Console.WriteLine("You have been defeated! Game Over.");
                    break;
                }
                else
                {
                    Console.WriteLine($"{enemy.Nama} has been defeated!\n");
                    currentEnemyIndex++;
                }
            }

            if (currentEnemyIndex == enemies.Length)
            {
                Console.WriteLine("Congratulations! You have defeated all enemies and won the game!");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static Karakter CreateCharacter()
        {
            Console.WriteLine("Choose your character class:");
            Console.WriteLine("1. Swordmaster (Melee combat, high defense)");
            Console.WriteLine("2. Assassin (Stealth, critical attacks)");
            Console.WriteLine("3. Archer (Ranged attacks, high agility)");
            Console.WriteLine("4. Tanker (High defense, shield abilities)");
            Console.WriteLine("5. Mage (Magic attacks, mana-based)");
            Console.Write("Your choice: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    return new Swordmaster("Swordmaster", 120, 25, 20);
                case "2":
                    return new Assassin("Assassin", 80, 15, 30);
                case "3":
                    return new Archer("Archer", 100, 20, 50);
                case "4":
                    return new Tanker("Tanker", 150, 50, 15);
                case "5":
                    return new Mage("Mage", 90, 30, 100);
                default:
                    Console.WriteLine("Invalid choice. Defaulting to Swordmaster.");
                    return new Swordmaster("Swordmaster", 120, 25, 20);
            }
        }

        static void UseSpecialAbility(Karakter character)
        {
            if (character is Archer archer)
            {
                archer.Reload(5);
            }
            else if (character is Assassin assassin)
            {
                assassin.Stealth();
            }
            else if (character is Swordmaster swordmaster)
            {
                swordmaster.SpecialAttack();
            }
            else if (character is Tanker tanker)
            {
                tanker.ShieldBash();
            }
        }

        static void EnemyAttack(Karakter enemy)
        {
            if (enemy is Goblin goblin)
            {
                goblin.Steal();
            }
            else if (enemy is Orc orc)
            {
                orc.Enrage();
            }
            else if (enemy is Slime slime)
            {
                slime.Absorb();
            }
            else if (enemy is BossTheEmperor emperor)
            {
                emperor.DarkPulse();
            }

            enemy.attack();
        }
    }
}