using System;

namespace RPG_game.character
{
    public class Orc : Karakter
    {
        public int Strength { get; set; }
        public int Rage { get; set; }

        public Orc(string nama, int hp, int strength, int rage) : base(nama, hp)
        {
            Strength = strength;
            Rage = rage;
        }

        public override void attack()
        {
            Console.WriteLine($"{Nama} mengayunkan serangan kuat dengan Gada! (Strength: {Strength})");
        }

        public override void movement()
        {
            Console.WriteLine($"{Nama} maju dengan langkah-langkah yang berat.");
        }

        public void Enrage()
        {
            Rage += 10;
            Console.WriteLine($"{Nama} memasuki fase marah! (Rage: {Rage})");
        }

        public void Smash()
        {
            Console.WriteLine($"{Nama} melompat dan melakukan pukulan keras ke tanah! (Strength: {Strength})");
        }
    }
}