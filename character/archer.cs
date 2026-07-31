using System;

namespace RPG_game.character
{
    public class Archer : Karakter
    {
        public int ArrowCount { get; set; }
        public int Range { get; set; }

        public Archer(string nama, int hp, int arrowCount, int range) : base(nama, hp)
        {
            ArrowCount = arrowCount;
            Range = range;
        }

        public override void attack()
        {
            if (ArrowCount > 0)
            {
                Console.WriteLine($"{Nama} menembakkan anak panah! (Range: {Range}, Arrows left: {ArrowCount - 1})");
                ArrowCount--;
            }
            else
            {
                Console.WriteLine($"{Nama} amunisi habis!");
            }
        }

        public override void movement()
        {
            Console.WriteLine($"{Nama} bergerak secara diam-diam dan sangat cepat untuk mencari posisi yang bagus.");
        }

        public void Reload(int arrows)
        {
            ArrowCount += arrows;
            Console.WriteLine($"{Nama} isi ulang {arrows} anak panah. Total anak panah: {ArrowCount}");
        }
    }
}