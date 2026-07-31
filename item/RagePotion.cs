using System;
using RPG_game.character; // mengakses class pada direktori character

namespace RPG_game.item
{
    public class RagePotion : IItem
    {
        public string NamaItem { get; set; }
        public int AttackBoost { get; set; }
        public int Duration { get; set; }

        public RagePotion(int attackBoost, int duration)
        {
            NamaItem = "Rage Potion";
            AttackBoost = attackBoost;
            Duration = duration;
        }

        public void effect(Karakter karakter)
        {
            Console.WriteLine($"{karakter.Nama} uses {NamaItem}!");
            Console.WriteLine($"{karakter.Nama}'s attack power increases by {AttackBoost} for {Duration} turns!");
        }
    }
}