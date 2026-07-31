using System;
using RPG_game.character; // mengakses class pada direktori character

namespace RPG_game.item
{
    public interface IItem
    {
        string NamaItem { get; set; }
        void effect(Karakter karakter);
    }
}