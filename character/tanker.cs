using System;

namespace RPG_game.character
{
    public class Tanker : Karakter
    {
        public int Shield { get; set; }
        public int Armor { get; set; }

        public Tanker(string nama, int hp, int shield, int armor) : base(nama, hp)
        {
            Shield = shield;
            Armor = armor;
        }

        public override void attack()
        {
            Console.WriteLine($"{Nama} menyerang musuh dengan perisainya! (Shield: {Shield})");
        }

        public override void movement()
        {
            Console.WriteLine($"{Nama} bergerak perlahan tetapi tetap stabil, melindungi rekan-rekan.");
        }

        public void ShieldBash()
        {
            Console.WriteLine($"{Nama} mendobrak musuh dengan sangat kuat menggunakan perisai! (Shield: {Shield})");
        }

        public void Defend()
        {
            Console.WriteLine($"{Nama} mengangkat perisainya untuk bertahan! (Armor: {Armor})");
        }

        public void TakeDamage(int damage)
        {
            int reducedDamage = damage - Armor;
            if (reducedDamage < 0) reducedDamage = 0;

            if (Shield > 0)
            {
                if (Shield >= reducedDamage)
                {
                    Shield -= reducedDamage;
                    Console.WriteLine($"{Nama} menyerap semua serangan menggunakan perisai! (Shield remaining: {Shield})");
                }
                else
                {
                    int remainingDamage = reducedDamage - Shield;
                    Shield = 0;
                    HP -= remainingDamage;
                    Console.WriteLine($"{Nama}'s perisai hancur! menerima {remainingDamage} kerusakan. (HP: {HP})");
                }
            }
            else
            {
                HP -= reducedDamage;
                Console.WriteLine($"{Nama} menerima {reducedDamage} damage. (HP: {HP})");
            }
        }
    }
}