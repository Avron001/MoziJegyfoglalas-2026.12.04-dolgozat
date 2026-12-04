using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoziJegyfoglalas
{
    internal class Program
    {
        // Az ülőhelyek egyszerű számozott listát alkotnak: 1, 2, ..., 20.
        // Egyetlen, EGYDIMENZIÓS tömb: false = szabad, true = foglalt.
        private static bool[] Foglalt = new bool[20];

        private static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("========== MOZI – HELYFOGLALÁS ==========");
                Console.WriteLine("1. Helyek megjelenítése");
                Console.WriteLine("2. Helyfoglalás");
                Console.WriteLine("3. Foglalás lemondása");
                Console.WriteLine("4. Statisztika");
                Console.WriteLine("5. Első szabad hely");
                Console.WriteLine("0. Kilépés");

                int valasztas = SzamBekeres("Választás: ");
                Console.WriteLine();

                switch (valasztas)
                {
                    case 1: 
                        { 
                            Console.Clear();
                            HelyekKiirasa(); 
                            Vissza();
                            break; 
                        }
                    case 2:
                        {
                            Console.Clear();
                            Foglalas();
                            Vissza();
                            break;
                        }
                    case 3: 
                        {
                            Console.Clear();
                            Lemondas();
                            Vissza();
                            break; 
                        }

                    case 4:
                        {
                            Console.Clear();
                            Statisztika();
                            Vissza();
                            break;
                        }
                    case 5:
                        {
                            Console.Clear();
                            ElsoSzabadHely();
                            Vissza();
                            break;
                        }
                    case 0: return;
                    default:
                        {
                            Console.WriteLine("Nincs ilyen menüpont.");
                            break;
                        }
                }
            }
        }

        private static void Vissza()
        {
            Console.WriteLine("Vissza a menübe (enter)");
            string vissza = Console.ReadLine();
            Console.Clear();
        }

        // KÉSZ: biztonságos egészszám-beolvasás.
        private static int SzamBekeres(string kerdes)
        {
            int szam;
            while (true)
            {
                Console.Write(kerdes);
                if (int.TryParse(Console.ReadLine(), out szam))
                {
                    return szam;
                }
                Console.WriteLine("Egész számot adj meg!");
            }
        }

        // KÉSZ: a helyszám alapján meghatározza a jegy árát.
        // Csak az 1–20 közötti helyszámokra használjuk.
        private static int HelyAra(int helyszam)
        {
            if (helyszam <= 5) return 3000;
            if (helyszam <= 15) return 2500;
            return 2000;
        }

        // 1. FELADAT – 15 pont
        private static void HelyekKiirasa()
        {
            //Console.WriteLine("TODO: mind a 20 hely száma, O/X állapota és jegyára.");
            for (int i = 0; i < Foglalt.Length; i++)
            {
                string allapot;
                if (Foglalt[i])
                {
                    allapot = "X";
                }
                else
                {
                    allapot = "O";
                }

                Console.WriteLine($"{i + 1}. {allapot}, hely ára: {HelyAra(i+1)}");
            }



        }

        // 2. FELADAT – 25 pont
        private static void Foglalas()
        {
            //Console.WriteLine("TODO: helyszám bekérése, ellenőrzése, foglalás.");

            Console.WriteLine("Kérem adja meg, melyik helyet szeretné lefoglalni!");
            int valasztas = SzamBekeres("Helyszám: ");

            if (valasztas < 1 || valasztas > 20) 
            {
                Console.WriteLine("Nincs ilyen számú hely!");
                return;
            }

            if (Foglalt[valasztas - 1])
            {
                Console.WriteLine($"A(z) {valasztas}. hely már foglalt!");
            }
            else
            {
                Foglalt[valasztas - 1] = true;
                Console.WriteLine($"Sikeres foglalás a(z) {valasztas}. helyre. A hely ára: {HelyAra(valasztas)}");
            }

        }

        // 3. FELADAT – 20 pont
        private static void Lemondas()
        {
            //Console.WriteLine("TODO: egy meglévő foglalás lemondása.");

            Console.WriteLine("Kérem adja meg, melyik helyet szeretné lemondani!");
            int valasztas = SzamBekeres("Helyszám: ");

            if (valasztas < 1 || valasztas > 20)
            {
                Console.WriteLine("Nincs ilyen számú hely!");
                return;
            }

            if (!Foglalt[valasztas - 1])
            {
                Console.WriteLine($"A(z) {valasztas}. hely szabad!");
            }
            else
            {
                Foglalt[valasztas - 1] = false;
                Console.WriteLine($"Sikeres lemondás a(z) {valasztas}. helyre.");
            }
        }

        // 4. FELADAT – 25 pont
        private static void Statisztika()
        {
            //Console.WriteLine("TODO: foglalt/szabad helyek, bevétel és kihasználtság.");

            int foglalt = 0;
            int szabad = 0;
            int bevetel = 0;
            for (int i = 0; i < Foglalt.Length; i++)
            {
                if (Foglalt[i])
                {
                    foglalt++;
                    bevetel += HelyAra(i+1);
                }
                else
                {
                    szabad++;
                }
            }
            Console.WriteLine($"foglalt helyek: {foglalt}");
            Console.WriteLine($"szabad helyek: {szabad}");
            Console.WriteLine($"bevétel a jelenlegi foglalásokból: {bevetel}");
            double kihasznaltsag = (double)foglalt / 20 * 100;
            Console.WriteLine($"Kihasználtság: {kihasznaltsag}%");
        }

        // 5. FELADAT – 15 pont
        private static void ElsoSzabadHely()
        {
            //Console.WriteLine("TODO: a legkisebb számú szabad hely megkeresése.");

            for (int i = 0; i < Foglalt.Length; i++)
            {
                if (!Foglalt[i])
                {
                    Console.WriteLine($"A(z) {i+1}. hely szabad.");
                    return;
                }
            }
            Console.WriteLine("Nincsen szabad hely.");
        }
    }
}

