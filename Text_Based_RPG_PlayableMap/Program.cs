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
        static void Main(string[] args)
        {           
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
                    Console.Write(map[x, y]);
                }
                Console.WriteLine();
            }
        }
        static void PlayerMove()
        {

        }
        static void PlayerUpdate()
        {

        }
        static void EnemyMove()
        {

        }
        static void EnemyUpdate()
        {

        }
    }
}
