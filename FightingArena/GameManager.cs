
using System;

namespace FightingArena
{
    public class GameManager
    {
        // MENYIMPAN OBJECT KARAKTER
        private Character player;
        private Character enemy;

        // JUMLAH POTION YANG DIMILIKI PLAYER
        private int potionsRemaining = 3;

        // METHOD UNTUK MEMULAI GAME
        public void StartGame()
        {
            // MEMBUAT OBJECT PLAYER DAN ENEMY
            player = new Character("Arka", 100, 20);
            enemy = new Character("Goblin", 80, 15);

            Console.WriteLine("================================");
            Console.WriteLine("       FIGHTING ARENA");
            Console.WriteLine("================================");

            // GAME LOOP
            while (!CheckGameOver())
            {
                ShowStatus();

                PlayerTurn();

                // CEK APAKAH ENEMY SUDAH KALAH
                if (CheckGameOver())
                {
                    break;
                }

                EnemyTurn();
            }

            ShowStatus();
            ShowResult();
        }

        // METHOD UNTUK MENAMPILKAN STATUS
        private void ShowStatus()
        {
            Console.WriteLine();
            Console.WriteLine("================================");
            Console.WriteLine("PLAYER : " + player.Name);
            Console.WriteLine("HP     : " + player.HP);
            Console.WriteLine("--------------------------------");
            Console.WriteLine("ENEMY  : " + enemy.Name);
            Console.WriteLine("HP     : " + enemy.HP);
            Console.WriteLine("================================");
        }

        // METHOD UNTUK GILIRAN PLAYER
        private void PlayerTurn()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Pilih tindakan:");
                Console.WriteLine("1. Attack");
                Console.WriteLine("2. Heal");
                Console.WriteLine("Potion tersisa: " + potionsRemaining);
                Console.Write("Pilihan: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        player.Attack(enemy);
                        return;

                    case "2":
                        if (potionsRemaining > 0)
                        {
                            player.Heal(25);
                            potionsRemaining--;
                            Console.WriteLine("Potion tersisa: " + potionsRemaining);
                            return;
                        }
                        else
                        {
                            Console.WriteLine("Potion sudah habis!");
                            break;
                        }

                    default:
                        Console.WriteLine("Pilihan tidak valid!");
                        break;
                }
            }
        }

        // METHOD UNTUK GILIRAN ENEMY
        private void EnemyTurn()
        {
            Console.WriteLine();
            Console.WriteLine("Giliran Enemy!");

            enemy.Attack(player);
        }

        // METHOD UNTUK MEMERIKSA APAKAH GAME SELESAI
        private bool CheckGameOver()
        {
            return player.HP <= 0 || enemy.HP <= 0;
        }

        // METHOD UNTUK MENAMPILKAN HASIL GAME
        private void ShowResult()
        {
            Console.WriteLine();
            Console.WriteLine("================================");
            Console.WriteLine("         GAME OVER");
            Console.WriteLine("================================");

            if (player.HP <= 0)
            {
                Console.WriteLine("Kamu kalah!");
                Console.WriteLine("Goblin berhasil mengalahkan Arka.");
            }
            else if (enemy.HP <= 0)
            {
                Console.WriteLine("Kamu menang!");
                Console.WriteLine("Arka berhasil mengalahkan Goblin.");
            }
        }
    }
}
