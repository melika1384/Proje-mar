using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proje_MAR
{
    internal class Program
    {
        static int width = 15;
        static int height = 15;
        static char[,] board = new char[width, height];
        static int playerX, playerY;
        static int health = 3;
        static int score = 0;
        static int moveCount = 0;
        static Random random = new Random();

        static void Main(string[] args)
        {

            initBoard();
            while (true)
            {
                Console.Clear();
                ShowBoard();
                Console.WriteLine("Health: " + health + " | Score: " + score);
                MovePlayer();
            }
            Console.ReadKey();
        }

        private static void MovePlayer() 
        {
            ConsoleKeyInfo key= Console.ReadKey(true);
            int newX = playerX;
            int newY = playerY;
            if (key.Key == ConsoleKey.UpArrow)
            {
                newX--;
            }
            else if(key.Key == ConsoleKey.DownArrow)
            {
                newX++;
            }
            else if ( key.Key == ConsoleKey.LeftArrow)
            {
                newY--;
            }
            else if (key.Key== ConsoleKey.RightArrow)
            {
               newY++;
            }
            else
            {
                return;
            }
           
            if (board[newX, newY] != '#')
            {
                if(board[newX, newY] == 'S')
                {
                    health--;
                    if (health <= 0) GameOver();
                }
                else if (board[newX, newY] == 'C')
                {
                    score++;
                }
                else if(board[newX, newY] == 'E')
                {
                    Console.Clear();
                    ShowBoard();
                    Console.WriteLine("Final Score:" + score);
                    Console.ReadKey();
                    return;
                }
                
                board[playerX, playerY] = '.';
                playerX=newX;
                playerY=newY;
                board[playerX, playerY] = '@';

                moveCount++;
                if (moveCount % 2 == 0) MoveSnakes();
            }
        }
        static void MoveSnakes()
        {
            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    if (board[i, j] == 'S')
                    {
                       //fasele
                        int distanceX, distanceY;

                        
                        if (playerX > i)
                            distanceX = playerX - i;
                        else
                            distanceX = i - playerX;

                        
                        if (playerY > j)
                            distanceY = playerY - j;
                        else
                            distanceY = j - playerY;

                        int moveX = 0, moveY = 0;

                        
                        if (distanceX > distanceY)
                        {
                          
                            if (playerX > i)
                                moveX = 1;
                            else
                                moveX = -1;
                        }
                        else
                        {
                            
                            if (playerY > j)
                                moveY = 1;
                            else
                                moveY = -1;
                        }

                        int newX = i + moveX;
                        int newY = j + moveY;

                        if (newX >= 0 && newX < width && newY >= 0 && newY < height &&
                           (board[newX, newY] == '.' || board[newX, newY] == '@'))
                        {
                            board[i, j] = '.';
                            board[newX, newY] = 'S';

                            
                            if (newX == playerX && newY == playerY)
                            {
                                health--;
                                if (health <= 0) GameOver();
                            }
                        }
                    }
                }
            }

        }
        static void GameOver()
        {
            Console.Clear();
            Console.WriteLine("Game Over! You ran of helth.");
            Console.WriteLine("Final score: " + score);
            Console.WriteLine("press any key to exit..");
            Console.ReadKey();
            
        }
            
        static void initBoard()
        {
            ClearBoard();
            initExtra(5, 10, 'C'); 
            initExtra(2, 5, 'S'); 
            initExtra(10, 20, '#');

            while (true)
            {
                int exitX = random.Next(1, width - 1);
                int exitY=random.Next(1, height - 1);
                if (board[exitX, exitY] == '.')
                {
                    board[exitX, exitY] = 'E';
                    break;
                }
            }

            PlacePlayer();
        }
        static void PlacePlayer()
        {
            while (true)
            {
                playerX = random.Next(1, width - 1);
                playerY = random.Next(1, height - 1);
                if (board[playerX, playerY] == '.')
                {
                    board[playerX, playerY] = '@';
                    break;
                }
            }
        }

        static void initExtra(int min,int max,char ch)
        {
            Random r= new Random();
            int count=r.Next(min,max);

            for (int i=0;i<count;i++)
            {
                while (true)
                {
                    int x = r.Next(1, width - 1);
                    int y = r.Next(1, height - 1);
                    if(board[x,y] == '.')
                    {
                        board[x,y] = ch;
                        break;
                    }
                }
            }
        }
        private static void ClearBoard()
        {
            for (int i = 0;i<width;i++) 
            { 
                for(int j = 0; j < height; j++)
                {
                    if (i == 0 || i == width - 1 || j == 0 || j == height - 1)
                        board[i, j] = '#';
                    else board[i, j] = '.';
                }
            }
        }
        private static void ShowBoard()
        {
            for (int i = 0; i < width; i++)
            {
                for(int j = 0;j < height; j++)
                {
                    Console.Write(board[i,j]);
                }
                Console.WriteLine();
            }
        }
    }
}
