using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cubes
{

    internal class Program
    {
        static int[,,] board = new int[5, 5, 5]; //0 sa boş 1-7=0 hücredeki parçenin numarasi
        static int[,,] puzzle = new int[5, 5, 5]; //0 sa boş 1-7=0 hücredeki parçanın numarasi
        static int[,,] cursor = new int[3, 3, 3]; //0 sa boş 1-7=0 hücredeki parçanın numarasi


        static int pieceNumber = 0;
        static int boardColumn3D = 2, boardLine3D = 27;
        static int boardColumn2D = 46, boardLine2D = 2;
        static int puzzleColumn3D = 2, puzzleLine3D = 56;
        static int puzzleColumn2D = 46, puzzleLine2D = 31;
        static int cursorColumn3D = 65, cursorLine3D = 27;
        static int cursorColumn2D = 112, cursorLine2D = 27;
        static int pieceInfoColumn = 84, pieceInfoLine = 20;
        static int[] piecePlaced = new int[7];
        static int curPiece = 1;                   // aktif parça (1-7), oyun 1 ile başlıyor
        static int cx = 0, cy = 0, cz = 0;         // cursor'ın Board'daki HÜCRE konumu
        static int[,,] view = new int[5, 5, 5];   // board + cursor birleşik görünümü (çizilen dizi)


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

            for (int z = view.GetLength(2) - 1; z >= 0; z--) // arkadan öne doğru yazdırma.
            {
                for (int y = 0; y < view.GetLength(1); y++) // aşağıdan yukarıya doğru yazdırma.
                {
                    for (int x = 0; x < view.GetLength(0); x++) // soldan sağa doğru yazdırma.
                    {
                        if (view[x, y, z] != 0)
                        {
                            // yan yana küp yazarken x ekseninde 6 birim öteleniyor
                            // arka arkaya(z) yazarken ise x ekseninde 2 birim artıyo
                            // y ekseninde 2 birimyukarı çıkıyor  

                            //yani y si 2 azalıyor üst üste küp yazarken ise y si 3 birim değişiyor ve koordinatları tam oturtmak için başta tanımladığım boardColumn ve boardLine dan yararlanıyorum.

                            Cube(view[x, y, z], boardColumn3D + (6 * x) + (2 * z), boardLine3D - (3 * y) - (2 * z));
                        }
                    }
                }
            }

            Console.ForegroundColor = ConsoleColor.White;

        }

        static void Board2D()
        {
            for (int z = 0; z < 5; z++)
            {
                for (int y = 4; y >= 0; y--)
                {
                    Console.SetCursorPosition(50 + (8 * y), 2 + (4 - z));
                    for (int x = 0; x < 5; x++)
                    {
                        if (view[x, z, y] == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.Write(".");
                        }
                        else
                        {
                            Console.Write(view[x, z, y]);               //[x,z,y] şeklinde tanımlanmış buraya bir bakalım
                        }
                    }
                }
            }
            Console.ForegroundColor = ConsoleColor.White;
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

            Console.ForegroundColor = ConsoleColor.White;
        }
        static void Cursor2D()
        {
            for (int z = 0; z < 3; z++)
            {
                for (int y = 2; y >= 0; y--)
                {
                    Console.SetCursorPosition(93 + (5 * y), 10 + (4 - z));
                    for (int x = 0; x < 3; x++)
                    {
                        if (cursor[x, z, y] == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.Write(".");
                        }
                        else
                        {
                            Console.Write(cursor[x, z, y]);
                        }
                    }
                }
            }
            Console.ForegroundColor = ConsoleColor.White;
        }
        static void PieceInfo()
        {
            Console.SetCursorPosition(110, 12);
            Console.WriteLine("Piece:{0}", curPiece);
            Console.SetCursorPosition(110, 13);
            Console.WriteLine("x: " + cx);
            Console.SetCursorPosition(110, 14);
            Console.WriteLine("y: " + cy);
            Console.SetCursorPosition(110, 15);
            Console.WriteLine("z: " + cz);
            Console.SetCursorPosition(110, 16);
            Console.WriteLine("coll: ");
            Console.SetCursorPosition(110, 17);
            Console.WriteLine($"cube: 0/" + curPiece);

            Console.SetCursorPosition(123, 12);
            Console.WriteLine("Pieces:");
            Console.SetCursorPosition(125, 13);
            Console.WriteLine("1:" + piecePlaced[0]);
            Console.SetCursorPosition(125, 14);
            Console.WriteLine("2:" + piecePlaced[1]);
            Console.SetCursorPosition(125, 15);
            Console.WriteLine("3:" + piecePlaced[2]);
            Console.SetCursorPosition(125, 16);
            Console.WriteLine("4:" + piecePlaced[3]);
            Console.SetCursorPosition(125, 17);
            Console.WriteLine("5:" + piecePlaced[4]);
            Console.SetCursorPosition(125, 18);
            Console.WriteLine("6:" + piecePlaced[5]);
            Console.SetCursorPosition(125, 19);
            Console.WriteLine("7:" + piecePlaced[6]);
        }
        static void KeepInside()
        {
            int maxX = board.GetLength(0) - 1 - PieceMax(0);
            if (cx > maxX)
            {
                cx = maxX;
            }
            int maxY = board.GetLength(1) - 1 - PieceMax(1);
            if (cy > maxY)
            {
                cy = maxY;
            }


            int maxZ = board.GetLength(2) - 1 - PieceMax(2);
            if (cz > maxZ)
            {
                cz = maxZ;
            }
        }

        static void ChangeCurrentPiece(int direction)
        {
            curPiece += direction;

            if (curPiece < 1) { curPiece = 7; }
            if (curPiece > 7) { curPiece = 1; }



            for (int x = 0; x < 3; x++)
            {
                for (int y = 0; y < 3; y++)
                {
                    for (int z = 0; z < 3; z++)
                    {
                        cursor[x, y, z] = 0;

                    }
                }
            }

            Pieces();
            KeepInside();
        }
        static void Pieces()
        {
            switch (curPiece)
            {
                case 1: cursor[0, 0, 0] = curPiece; cursor[1, 0, 0] = curPiece; cursor[0, 1, 0] = curPiece; break;
                case 2:
                    cursor[0, 0, 0] = curPiece; cursor[1, 0, 0] = curPiece;
                    cursor[2, 0, 0] = curPiece; cursor[0, 1, 0] = curPiece;
                    break;
                case 3:
                    cursor[0, 0, 0] = curPiece; cursor[1, 0, 0] = curPiece;
                    cursor[2, 0, 0] = curPiece; cursor[1, 1, 0] = curPiece;
                    break;
                case 4:
                    cursor[0, 0, 0] = curPiece; cursor[1, 0, 0] = curPiece;
                    cursor[1, 1, 0] = curPiece; cursor[2, 1, 0] = curPiece;
                    break;
                case 5:
                    cursor[0, 0, 0] = curPiece; cursor[0, 1, 0] = curPiece;
                    cursor[0, 0, 1] = curPiece; cursor[1, 0, 1] = curPiece;
                    break;
                case 6:
                    cursor[0, 0, 0] = curPiece; cursor[1, 0, 0] = curPiece;
                    cursor[0, 0, 1] = curPiece; cursor[0, 1, 1] = curPiece;
                    break;
                case 7:
                    cursor[0, 0, 0] = curPiece; cursor[1, 0, 0] = curPiece;
                    cursor[0, 1, 0] = curPiece; cursor[0, 0, 1] = curPiece;
                    break;
            }
        }
        //Parçanın boyutunu bulmak için ekstradan böyle bir fonksiyon oluşturdum 
        static int PieceMax(int axis)   // 0 = x, 1 = y, 2 = z
        {
            int max = 0;
            for (int x = 0; x < 3; x++)
                for (int y = 0; y < 3; y++)
                    for (int z = 0; z < 3; z++)
                        if (cursor[x, y, z] != 0)
                        {
                            int v;
                            if (axis == 0)
                            {
                                v = x;
                            }
                            else if (axis == 1)
                            {
                                v = y;
                            }
                            else
                            {
                                v = z;
                            }
                            if (v > max)
                                max = v;
                        }
            return max;
        }

        static void Move(int dx, int dy, int dz)
        {
            int nx = cx + dx, ny = cy + dy, nz = cz + dz;   // gidilmek istenen yeni hücre

            // Cursorın orijini Board içinde kalmalı (0-4) parçanın kalanı taşabilir
            if (nx < 0 || nx + PieceMax(0) >= board.GetLength(0)) return;

            if (ny < 0 || ny + PieceMax(1) >= board.GetLength(1)) return;

            if (nz < 0 || nz + PieceMax(2) >= board.GetLength(2)) return;

            cx = nx; cy = ny; cz = nz;
        }
        static void BuildView()
        {
            // 1) Boardu viewa kopyala 
            for (int x = 0; x < board.GetLength(0); x++)
            {
                for (int y = 0; y < board.GetLength(1); y++)
                {
                    for (int z = 0; z < board.GetLength(2); z++)
                    {
                        view[x, y, z] = board[x, y, z];
                    }
                }
            }

            // 2) Cursor küplerini cx cy cz kadar kaydırıp üstüne yaz
            for (int x = 0; x < cursor.GetLength(0); x++)
            {
                for (int y = 0; y < cursor.GetLength(1); y++)
                {
                    for (int z = 0; z < cursor.GetLength(2); z++)
                    {
                        if (cursor[x, y, z] != 0)
                        {
                            int bx = cx + x, by = cy + y, bz = cz + z;   // küpün Boarddaki yeri

                            bool inside = bx < view.GetLength(0) && by < view.GetLength(1) && bz < view.GetLength(2);
                            if (inside)
                            {
                                if (view[bx, by, bz] != 0) view[bx, by, bz] = -1;   // çakışma
                                else view[bx, by, bz] = cursor[x, y, z];            // boş yer
                            }
                            // inside değilse küp Board dışında çizilmez
                        }
                    }
                }
            }
        }

        static void Place()
        {
            if (piecePlaced[curPiece - 1] == 1) { return; } // parça ya yerleşmiştir ya da yerleşmemiştir dolayısıyla her parçadan birer tane olup space edilmeden önce bu kontrole ihtiyac duyulur.


            BuildView(); //önizleme yapan fonksiyon aracılığı ile çakışma kontrolu yapılır.
            for (int x = 0; x < view.GetLength(0); x++)
            {
                for (int y = 0; y < view.GetLength(1); y++)
                {
                    for (int z = 0; z < view.GetLength(2); z++)
                    {
                        if (view[x, y, z] == -1)
                            return;

                    }
                }
            }

            for (int x = 0; x < cursor.GetLength(0); x++)
                for (int y = 0; y < cursor.GetLength(1); y++)
                    for (int z = 0; z < cursor.GetLength(2); z++)
                        if (cursor[x, y, z] != 0)
                            if ((cx + x >= board.GetLength(0) || cy + y >= board.GetLength(1) || cz + z >= board.GetLength(2)) || (cx + x < 0 || cy + y < 0 || cz + z < 0))
                                return;


            //önizleme üzerinden buildview ile cakışma ve taşma kontrolü yapılan parçayı boarda yerleştiririz.


            for (int x = 0; x < cursor.GetLength(0); x++)
            {
                for (int y = 0; y < cursor.GetLength(1); y++)
                {
                    for (int z = 0; z < cursor.GetLength(2); z++)
                    {
                        if (cursor[x, y, z] != 0)
                        {
                            board[cx + x, cy + y, cz + z] = cursor[x, y, z];

                        }

                    }
                }
            }
            piecePlaced[curPiece - 1] = 1;

        }





        static void Delete()
        {
            for (int x = 0; x < board.GetLength(0); x++)
            {
                for (int y = 0; y < board.GetLength(1); y++)
                {
                    for (int z = 0; z < board.GetLength(2); z++)
                    {
                        if (board[x, y, z] == curPiece)
                            board[x, y, z] = 0;

                    }
                }
            }

            piecePlaced[curPiece - 1] = 0;
        }
















        static int colorMode = 0; // 0 = kat 1 = parça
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
                case ConsoleKey.D9: cx = 0; cy = 0; cz = 0; break;
                case ConsoleKey.NumPad9: cx = 0; cy = 0; cz = 0; break;
                case ConsoleKey.Escape: return false;
            }
            return true;
        }

        static void Color(int a) // 7 ye bölümünden kalana göre renk ataması içine pieceNumber atılacak.
        {
            switch (a % 7)
            {
                case -1: Console.ForegroundColor = ConsoleColor.Red; break;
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
            if (a != -1)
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
            else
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
                Console.WriteLine("| {0} {0} | +", 'X');
                Console.SetCursorPosition(x, y - 1);
                Color(a);
                Console.WriteLine("| {0} {0} |/", 'X');
                Console.SetCursorPosition(x, y);
                Color(a);
                Console.WriteLine("+-----+");
            }
        }
        static void Main(string[] args)
        {
            Console.WindowWidth = 140;
            Console.WindowHeight = 58;

            Console.CursorVisible = false;
            Pieces();

            while (true)
            {
                Console.Clear();   // her turda ekranı temizle 
                BuildView();       // board  cursor birleşik görünümü hazırla
                Console.SetCursorPosition(0, 29);
                Console.Write("=======================================================================================================================================");

                Board2D();
                Board3D();
                Puzzle2D();
                Puzzle3D();
                Cursor2D();
                Cursor3D();
                PieceInfo();

                ButtonProcess(Console.ReadKey(true).Key);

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

















                //////////////////





            }


            Console.ReadLine();
        }
    }
}

