using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Text_Based_RPG_PlayableMap
{
    internal class Program
    {
        static int playerHealth = 3;
        static int enemyHealth = 2;
        static char[,] map;
        static int mapWidth;
        static int mapHeight;
        static int mapPositionX = 40;
        static int mapPositionY = 0;
        static int playerPosX = 1;
        static int playerPosY = 1;
        static int enemyPosX = 12;
        static int enemyPosY = 9;
        static string playerAvatar = "@";
        static string enemyAvatar = "&";
        static void Main(string[] args)
        {
            Console.CursorVisible = false;
            Console.WriteLine("Playable Map!");
            Console.WriteLine("_____________________");
            Console.WriteLine();


            Console.WriteLine("Read Map File...");
            Console.WriteLine("_____________________");
            Console.WriteLine();
            // array of strings of map
            string[] mapdata;
            mapdata = File.ReadAllLines("Map.txt");
            mapHeight = mapdata.Length;
            mapWidth = mapdata[0].Length;

            map = new char[mapWidth, mapHeight];

            for (int row = 0; row < mapHeight; row++)
            {
                string currentRow = mapdata[row];

                for (int col = 0; col < mapWidth; col++)
                {
                    char currentTile = currentRow[col];
                    map[col, row] = currentTile;
                }
            }

            //foreach (string row in mapdata)
            //{
            //    // [0][0] is the top right conner of row
            //    Console.WriteLine(row); // display a single string of map

            //}

            bool gameover = false;
            while (gameover == false)
            {

                Console.Clear();
                DrawMap();
                DrawPlayer();
                DrawEnemy();
                
                PlayerUpdate();
                EnemyUpdate();
                MapUpdate();
                              
            }

            Console.Clear();
            DrawMap();
            Console.WriteLine("_____________________");
            Console.WriteLine();
            Console.WriteLine("Press a Key To End Program...");
            Console.ReadKey(true);
            Console.Clear();
        }
        static void DrawMap()//int offset_x, int offset_y
        {
            for (int y = 0; y < mapHeight; y++)
            {
                
                for (int x = 0; x < mapWidth; x++)
                {
                    MapColor(x, y);
                    Console.Write(map[x, y]);
                    Console.ResetColor();
                    //Console.WriteLine(x + ' ' + y );
                }
                Console.WriteLine();
            }
        }
        static void MapColor(int x, int y)
        {
            if (map[x, y] == '#') Console.ForegroundColor = ConsoleColor.Green;
            if (map[x, y] == '#') Console.BackgroundColor = ConsoleColor.DarkGreen;
            if (map[x, y] == ' ') Console.ForegroundColor = ConsoleColor.Black;
            if (map[x, y] == ' ') Console.BackgroundColor = ConsoleColor.Black;
        }
        static void DrawPlayer()
        {
            Console.SetCursorPosition(playerPosX, playerPosY);
            Console.Write(playerAvatar);
        }
        static void DrawEnemy()
        {
            Console.SetCursorPosition(enemyPosX, enemyPosY);
            Console.Write(enemyAvatar);
        }
        static void MapUpdate()
        {

        }
        static void PlayerUpdate()
        {
            // read player input
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);

            int dx = 0;
            int dy = 0;
            

            while (Console.KeyAvailable)
            {
                keyInfo = Console.ReadKey(true);
            }

            if (keyInfo.Key == ConsoleKey.W) dy = -1;
            if (keyInfo.Key == ConsoleKey.A) dx = -1;
            if (keyInfo.Key == ConsoleKey.S) dy = 1;            
            if (keyInfo.Key == ConsoleKey.D) dx = 1;

            char nextTile = map[playerPosX + dx, playerPosY + dy];

            if (IsWall(nextTile)) return;

            playerPosX = playerPosX + dx;
            playerPosY = playerPosY + dy;
        }
        static bool IsWall(char tile)
        {
            if (tile == '#') return true;
            return false;
        }
        static void EnemyUpdate()
        {
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);

            int previousx = enemyPosX;
            int previousy = enemyPosY;

            // makes sure enemy does not move into wall (dosn't work)
            char nextTile = map[previousx, previousy];

            if (IsWall(nextTile)) 
            {
                enemyPosX = previousx;
                enemyPosY = previousy;
            }

            // enemy follows player 
            if (enemyPosX < playerPosX) enemyPosX++;
            else if (enemyPosX > playerPosX) enemyPosX--;
            if (enemyPosY < playerPosY) enemyPosY++;
            else if (enemyPosY > playerPosY) enemyPosY--;


        }
    }
}
