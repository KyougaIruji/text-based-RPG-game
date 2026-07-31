using System;

namespace RPG_game.character
{
    public class Assassin : Karakter
    {
        public int StealthLevel { get; set; }
        public int CriticalChance { get; set; }

        public Assassin(string nama, int hp, int stealthLevel, int criticalChance) : base(nama, hp)
        {
            StealthLevel = stealthLevel;
            CriticalChance = criticalChance;
        }

        public override void attack()
        {
            Random random = new Random();
            bool isCritical = random.Next(100) < CriticalChance;

            if (isCritical)
            {
                Console.WriteLine($"{Nama} melakukan serangan kritikal dari belakang! (Stealth Level: {StealthLevel})");
            }
            else
            {
                Console.WriteLine($"{Nama} menyerang dengan dua pedang pendek! (Stealth Level: {StealthLevel})");
            }
        }

        public override void movement()
        {
            Console.WriteLine($"{Nama} menghilang melalui bayangan dan datang dengan kejutan dari belakang.");
        }

        public void Stealth()
        {
            Console.WriteLine($"{Nama} memasuki mode stealth. (Stealth Level: {StealthLevel})");
        }
    }
}