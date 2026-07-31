using System;

namespace RPG_game.character
{
    public class Mage : Karakter
    {
        public int MagicPower { get; set; }
        public int Mana { get; set; }

        public Mage(string nama, int hp, int magicPower, int mana) : base(nama, hp)
        {
            MagicPower = magicPower;
            Mana = mana;
        }

        public override void attack()
        {
            Console.WriteLine($"{Nama} melepaskan serangan sihir! (MagicPower: {MagicPower})");
        }

        public override void movement()
        {
            Random random = new Random();
            bool isFloating = random.Next(100) < 50; // 50% chance to float
            if (Mana > 0)
            {
                Mana--;
                if (isFloating)
                {
                    Console.WriteLine($"{Nama} terbang dengan kecepatan tinggi.");
                }
                else
                {
                    Console.WriteLine($"{Nama} berjalan dan berlari layaknya manusia biasa.");
                }
            }
            else
            {
                Console.WriteLine($"{Nama} kehabisan mana dan tidak bisa terbang!");
            }
        }

        public void Fireball()
        {
            Console.WriteLine($"{Nama} melemparkan bola api! (MagicPower: {MagicPower})");
        }

        public void IceShield()
        {
            Console.WriteLine($"{Nama} menciptakan perisain es! (Mana: {Mana})");
        }
    }
}