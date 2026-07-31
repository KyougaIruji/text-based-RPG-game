using System;

namespace RPG_game.character
{
    public class Goblin : Karakter
    {
        public int Agility { get; set; }
        public int Thievery { get; set; }

        public Goblin(string nama, int hp, int agility, int thievery) : base(nama, hp)
        {
            Agility = agility;
            Thievery = thievery;
        }

        public override void attack()
        {
            Console.WriteLine($"{Nama} menyerang dengan pisau berkarat! (Agility: {Agility})");
        }

        public override void movement()
        {
            Console.WriteLine($"{Nama} bergerak dengan cepat dan tak terduga.");
        }

        public void Steal()
        {
            Console.WriteLine($"{Nama} mencoba untuk mencuri sesuatu! (Thievery: {Thievery})");
        }

        public void Flee()
        {
            Console.WriteLine($"{Nama} berusaha untuk melarikan diri! (Agility: {Agility})");
        }
    }
}