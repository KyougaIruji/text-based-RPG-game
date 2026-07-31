using System;
using RPG_game.character; // mengakses class pada direktori character

namespace RPG_game.item
{
    public class BlueElixir : IItem
    {
        public string NamaItem { get; set; }
        public int ManaRestore { get; set; }

        public BlueElixir(int manaRestore)
        {
            NamaItem = "Blue Elixir";
            ManaRestore = manaRestore;
        }

        public void effect(Karakter karakter)
        {
            Console.WriteLine($"{karakter.Nama} uses {NamaItem} and restores {ManaRestore} mana!");
        }
    }
}