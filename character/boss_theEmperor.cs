using System;

namespace RPG_game.character
{
    public class BossTheEmperor : Karakter
    {
        public int Power { get; set; }
        public int Minions { get; set; }

        public BossTheEmperor(string nama, int hp, int power, int minions) : base(nama, hp)
        {
            Power = power;
            Minions = minions;
        }

        public override void attack()
        {
            Console.WriteLine($"{Nama} meluncurkan serangan ilmu hitam! (Power: {Power})");
        }

        public override void movement()
        {
            Console.WriteLine($"{Nama} melayang di udara.");
        }

        public void SummonMinion()
        {
            if (Minions > 0)
            {
                Minions--;
                Console.WriteLine($"{Nama} memanggil para pengikutnya! (Minions remaining: {Minions})");
            }
            else
            {
                Console.WriteLine($"{Nama} para pengikutnya sudah habis!");
            }
        }

        public void DarkPulse()
        {
            Console.WriteLine($"{Nama} melepaskan serangan gelombang kegelapan! (Power: {Power})");
        }

        public void EmperorWrath()
        {
            Console.WriteLine($"ENTERING PHASE 2\nmengalirkan seluruh kekuatan the Emperor! (Power: {Power * 2})");
        }
    }
}