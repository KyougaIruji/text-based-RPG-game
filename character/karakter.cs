using System;

namespace RPG_game.character
{
    public abstract class Karakter 
    {
        // variabel hp private agar tidak bisa diubah sembarangan
        private int _hp;

        public string Nama { get; set; }

        // Properti HP mengontrol bagaimana _hp diakses dan diubah (Setter & Getter)
        public int HP
        {
            get { return _hp; }
            set 
            {
                // Mencegah HP menjadi minus
                if (value < 0) _hp = 0;
                else _hp = value;
            }
        }

        // Constructor
        public Karakter(string nama, int hp)
        {
            Nama = nama;
            HP = hp;
        }

        public abstract void attack();
        public abstract void movement();
    }
}