using System;

namespace RPG_game.character
{
    public class Slime : Karakter
    {
        public int Viscosity { get; set; }
        public int SplitCount { get; set; }

        public Slime(string nama, int hp, int viscosity, int splitCount) : base(nama, hp)
        {
            Viscosity = viscosity;
            SplitCount = splitCount;
        }

        public override void attack()
        {
            Console.WriteLine($"{Nama} meluncur ke arah tergetnya! (Viscosity: {Viscosity})");
        }

        public override void movement()
        {
            Console.WriteLine($"{Nama} mengalir perlahan di permukaan tanah.");
        }

        public void Absorb()
        {
            Console.WriteLine($"{Nama} berusaha menyerap target! (Viscosity: {Viscosity})");
        }

        public void Split()
        {
            if (SplitCount > 0)
            {
                SplitCount--;
                Console.WriteLine($"{Nama} memecah diri menjadi lebih kecil! (Splits remaining: {SplitCount})");
            }
            else
            {
                Console.WriteLine($"{Nama} terlalu kecil untuk memecah diri lagi!");
            }
        }
    }
}