using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace pbl2_deneme
{
    internal class Program
    {
        static int[,,] board = new int[5, 5, 5]; //0 sa boş 1 ise dolu
        static int[,,] puzzle = new int[5, 5, 5]; //0 sa boş 1 ise dolu
        static int[,,] cursor = new int[3, 3, 3]; //0 sa boş 1 ise dolu]


        static int pieceNumber = 0;
        static int boardColumn3D = 2, boardLine3D = 27;
        static int boardColumn2D = 46, boardLine2D = 2;
        static int puzzleColumn3D = 2, puzzleLine3D = 56;
        static int puzzleColumn2D = 46, puzzleLine2D = 31;
        static int cursorColumn3D = 65, cursorLine3D = 27;
        static int cursorColumn2D = 112, cursorLine2D = 27;
        static int pieceInfoColumn = 84, pieceInfoLine = 20;
        static bool[] piecePlaced = new bool[7];
        static int curPiece = 0; // aktif seçili parça. değişken
        static int curPieceX = 0, curPieceY = 0;


        static void Board3D()
        {
            Console.SetCursorPosition(12, 2);
            Console.Write(".");
            Console.SetCursorPosition(42, 2);
            Console.Write(".");
            Console.SetCursorPosition(2, 12);
            Console.Write(".");
            Console.SetCursorPosition(32, 12);
            Console.Write(".");

            for (int i = 0; i <= 10; i += 2)
            {
                for (int j = boardColumn3D + i; j <= 32 + i; j += 6)
                {
                    Console.SetCursorPosition(j, boardLine3D - i);
                    Console.Write(".");
                }
            }

            for (int z = board.GetLength(2) - 1; z >= 0; z--) // arkadan öne doğru yazdırma.
            {
                for (int y = 0; y < board.GetLength(1); y++) // aşağıdan yukarıya doğru yazdırma.
                {
                    for (int x = 0; x < board.GetLength(0); x++) // soldan sağa doğru yazdırma.
                    {
                        if (board[x, y, z] != 0)
                        {
                            // yan yana küp yazarken x ekseninde 6 birim öteleniyor arka arkaya(z) yazarken ise x ekseninde 2 birim artarken y ekseninde 2 birimyukarı çıkıyor  
                            //yani y si 2 azalıyor üst üste küp yazarken ise y si 3 birim değişiyor ve koordinatları tam oturtmak için baştatanımladığım boardColumn ve boardLine dan yararlanıyorum.
                            Cube(board[x, y, z], boardColumn3D + (6 * x) + (2 * z), boardLine3D - (3 * y) - (2 * z));
                        }
                    }
                }
            }

            Console.SetCursorPosition(0, 29);
            Console.Write("=======================================================================================================================================");
        }
        static void Board2D()
        {
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    Console.SetCursorPosition(50 + 8 * i, 2 + j);
                    Console.Write(".....  ");
                }
            }
        }
        static void Puzzle3D()
        {
            Console.SetCursorPosition(42, 31);
            Console.Write(".");
            Console.SetCursorPosition(12, 31);
            Console.Write(".");
            Console.SetCursorPosition(32, 41);
            Console.Write(".");
            Console.SetCursorPosition(2, 41);
            Console.Write(".");

            for (int i = 0; i <= 10; i += 2)
            {
                for (int j = puzzleColumn3D + i; j <= 32 + i; j += 6)
                {
                    Console.SetCursorPosition(j, puzzleLine3D - i);
                    Console.Write(".");
                }
            }

            for (int z = puzzle.GetLength(2) - 1; z >= 0; z--) // arkadan öne doğru yazdırma.
            {
                for (int y = 0; y < puzzle.GetLength(1); y++) // aşağıdan yukarıya doğru yazdırma.
                {
                    for (int x = 0; x < puzzle.GetLength(0); x++) // soldan sağa doğru yazdırma.
                    {
                        if (puzzle[x, y, z] != 0)
                        {
                            Cube(puzzle[x, y, z], puzzleColumn3D + (6 * x) + (2 * z), puzzleLine3D - (3 * y) - (2 * z));
                        }
                    }
                }
            }
        }
        static void Puzzle2D()
        {
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    Console.SetCursorPosition(50 + 8 * i, 31 + j);
                    Console.Write(".....  ");
                }
            }
        }
        static void Cursor3D()
        {
            Console.SetCursorPosition(71, 12);
            Console.Write(".");
            Console.SetCursorPosition(89, 12);
            Console.Write(".");
            Console.SetCursorPosition(65, 18);
            Console.Write(".");
            Console.SetCursorPosition(83, 18);
            Console.Write(".");


            for (int i = 0; i <= 6; i += 2)
            {
                for (int j = cursorColumn3D + i; j <= cursorColumn3D + 18 + i; j += 6)
                {
                    Console.SetCursorPosition(j, cursorLine3D - i);
                    Console.Write(".");
                }
            }

            for (int z = cursor.GetLength(2) - 1; z >= 0; z--) // arkadan öne doğru yazdırma.
            {
                for (int y = 0; y < cursor.GetLength(1); y++) // aşağıdan yukarıya doğru yazdırma.
                {
                    for (int x = 0; x < cursor.GetLength(0); x++) // soldan sağa doğru yazdırma.
                    {
                        if (cursor[x, y, z] != 0)
                        {
                            Cube(cursor[x, y, z], cursorColumn3D + (6 * x) + (2 * z), cursorLine3D - (3 * y) - (2 * z));
                        }
                    }
                }
            }
        }
        static void Cursor2D()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.SetCursorPosition(95 + 5 * i, 12 + j);
                    Console.Write("...  ");
                }
            }
        }
        static void Move(int x, int y, int z)
        {
            curPieceX += (6 * x) + (2 * z);
            curPieceY += (3 * y) + (2 * z);
        }
        static void ChangeCurrentPiece(int direction)
        {
            curPiece += direction;
            if (curPiece == 1) { cursor[0, 0, 0] = 1; cursor[0, 1, 0] = 1; cursor[1, 0, 0] = 1; }
            if (curPiece == 2) { cursor[0, 0, 0] = 1; cursor[1, 0, 0] = 1; cursor[2, 0, 0] = 1; cursor[0, 1, 0] = 1; }
            if (curPiece == 3) { cursor[0, 0, 0] = 1; cursor[1, 0, 0] = 1; cursor[2, 0, 0] = 1; cursor[1, 1, 0] = 1; }
        }
        static void Place()
        {

        }
        static void Delete()
        {

        }
        static int colorMode = 0; // 0 = kat, 1 = parça
        static bool ButtonProcess(ConsoleKey button)
        {
            switch (button)
            {
                case ConsoleKey.LeftArrow: Move(-1, 0, 0); break;
                case ConsoleKey.RightArrow: Move(1, 0, 0); break;
                case ConsoleKey.UpArrow: Move(0, 1, 0); break;
                case ConsoleKey.DownArrow: Move(0, -1, 0); break;
                case ConsoleKey.P: Move(0, 0, 1); break;
                case ConsoleKey.L: Move(0, 0, -1); break;
                case ConsoleKey.Spacebar: Place(); break;
                case ConsoleKey.Delete: Delete(); break;
                case ConsoleKey.O: ChangeCurrentPiece(1); break;
                case ConsoleKey.K: ChangeCurrentPiece(-1); break;
                case ConsoleKey.D5: colorMode = 1 - colorMode; break;
                case ConsoleKey.NumPad5: colorMode = 1 - colorMode; break;
                case ConsoleKey.D9: curPieceX = 0; curPieceY = 0; break;
                case ConsoleKey.NumPad9: curPieceX = 0; curPieceY = 0; break;
                case ConsoleKey.Escape: return false;
            }
            return true;
        }

        static void Color(int a) // 7 ye bölümünden kalana göre renk ataması içine pieceNumber atılacak.
        {
            switch (a % 7)
            {
                case 1: Console.ForegroundColor = ConsoleColor.White; break;
                case 2: Console.ForegroundColor = ConsoleColor.Yellow; break;
                case 3: Console.ForegroundColor = ConsoleColor.Green; break;
                case 4: Console.ForegroundColor = ConsoleColor.Red; break;
                case 5: Console.ForegroundColor = ConsoleColor.Magenta; break;
                case 6: Console.ForegroundColor = ConsoleColor.Blue; break;
                case 0: Console.ForegroundColor = ConsoleColor.DarkGray; break;
            }
        }

        static void Cube(int a, int x, int y) // 1 küp x te 9 birim y de 6 birim kaplıyor.
        {
            Console.SetCursorPosition(x + 2, y - 5);
            Color(a);
            Console.WriteLine("+-----+");
            Color(a);
            Console.SetCursorPosition(x + 1, y - 4);
            Color(a);
            Console.WriteLine("/     /|");
            Console.SetCursorPosition(x, y - 3);
            Color(a);
            Console.WriteLine("+-----+ |");
            Console.SetCursorPosition(x, y - 2);
            Color(a);
            Console.WriteLine("| {0} {0} | +", a);
            Console.SetCursorPosition(x, y - 1);
            Color(a);
            Console.WriteLine("| {0} {0} |/", a);
            Console.SetCursorPosition(x, y);
            Color(a);
            Console.WriteLine("+-----+");
        }
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        static void Main(string[] args)
        {
            Console.WindowWidth = 140;
            Console.WindowHeight = 58;

            //board[0, 0, 0] = 1;
            //board[0, 1, 0] = 1;
            //board[0, 2, 0] = 1;
            //board[0, 3, 0] = 1;
            //board[0, 4, 0] = 1;

            //puzzle[0, 0, 1] = 1;
            //puzzle[0, 1, 1] = 1;
            //puzzle[0, 1, 0] = 1;
            //puzzle[0, 0, 4] = 1;

            while (true)
            {
                ButtonProcess(Console.ReadKey(true).Key);

                Board3D();
                Board2D();
                Puzzle3D();
                Puzzle2D();
                Cursor3D();
                Cursor2D();

                Console.CursorVisible = false;





                //curPiece = 4;
                //Cube(curPiece, 2, 27);
                //Cube(curPiece, 8, 27);
                //Cube(curPiece, 8, 24);
                //Cube(curPiece, 14, 24);

                //curPiece = 5;
                //Cube(curPiece, 4, 25);
                //Cube(curPiece, 10, 25);
                //Cube(curPiece, 2, 27);
                //Cube(curPiece, 2, 24);

                //curPiece = 6;
                //Cube(curPiece, 4, 25);
                //Cube(curPiece, 4, 22);
                //Cube(curPiece, 2, 27);
                //Cube(curPiece, 8, 27);

                //curPiece = 7;
                //Cube(curPiece, 4, 25);
                //Cube(curPiece, 2, 27);
                //Cube(curPiece, 8, 27);
                //Cube(curPiece, 2, 24);























            }


            Console.ReadLine();
        }
    }
}
