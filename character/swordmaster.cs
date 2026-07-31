using System;

namespace RPG_game.character
{
    public class Swordmaster : Karakter
    {
        public int SwordSkill { get; set; }
        public int Defense { get; set; }

        public Swordmaster(string nama, int hp, int swordSkill, int defense) : base(nama, hp)
        {
            SwordSkill = swordSkill;
            Defense = defense;
        }

        public override void attack()
        {
            Console.WriteLine($"{Nama} menyerang dengan tebasan yang kuat! (Skill Level: {SwordSkill})");
        }

        public override void movement()
        {
            Console.WriteLine($"{Nama} maju dengan langkah yang terukur dan disiplin.");
        }

        public void Block()
        {
            Console.WriteLine($"{Nama} menangkis serangan dengan pedangnya! (Defense: {Defense})");
        }

        public void SpecialAttack()
        {
            Console.WriteLine($"{Nama} melepaskan kombo serangan pedang yang berantai! (Skill Level: {SwordSkill})");
        }
    }
}
