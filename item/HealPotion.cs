using System;
using RPG_game.character; // mengakses class pada direktori character

namespace RPG_game.item
{
    public class HealPotion : IItem
    {
        public string NamaItem { get; set; }
        public int HealAmount { get; set; }

        public HealPotion(int healAmount)
        {
            NamaItem = "Heal Potion";
            HealAmount = healAmount;
        }

        public void effect(Karakter karakter)
        {
            int oldHP = karakter.HP;
            karakter.HP += HealAmount;
            int healedAmount = karakter.HP - oldHP;
            Console.WriteLine($"{karakter.Nama} uses {NamaItem} and heals {healedAmount} HP! (Current HP: {karakter.HP})");
        }
    }
}