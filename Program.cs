using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.IO;
using System.Globalization;
using System.Dynamic;


namespace Denemeler
{



    internal class Program
    {
        static void shape1()
        {
            string shape = File.ReadAllText("shape1.txt");
            string fixedshape = shape.Replace("\r\n", " ").Replace(" ", "");
            //Console.WriteLine(fixedshape1);

            char[,,] cube = new char[3, 3, 3];
            int counter = 0;

            for (int i = 0; i < cube.GetLength(0); i++)
            {
                for (int j = 0; j < cube.GetLength(1); j++)
                {
                    for (int k = 0; k < cube.GetLength(2); k++)
                    {
                        cube[i, j, k] = fixedshape[counter];
                        counter++;
                    }
                }
            }

            for (int i = 0; i < cube.GetLength(0); i++)
            {

                for (int j = 0; j < cube.GetLength(1); j++)
                {
                    Console.Write(" ");
                    for (int k = 0; k < cube.GetLength(2); k++)
                    {
                        Console.Write(cube[i, j, k]);
                    }
                }
                Console.WriteLine();
            }
        }

//************************************************************************************************************************************
        static void shape2()
        {
            string shape = File.ReadAllText("shape2.txt");
            string fixedshape = shape.Replace("\r\n", " ").Replace(" ", "");
            //Console.WriteLine(fixedshape1);

            char[,,] cube = new char[3, 3, 3];
            int counter = 0;

            for (int i = 0; i < cube.GetLength(0); i++)
            {
                for (int j = 0; j < cube.GetLength(1); j++)
                {
                    for (int k = 0; k < cube.GetLength(2); k++)
                    {
                        cube[i, j, k] = fixedshape[counter];
                        counter++;
                    }
                }
            }

            for (int i = 0; i < cube.GetLength(0); i++)
            {

                for (int j = 0; j < cube.GetLength(1); j++)
                {
                    Console.Write(" ");
                    for (int k = 0; k < cube.GetLength(2); k++)
                    {
                        Console.Write(cube[i, j, k]);
                    }
                }
                Console.WriteLine();
            }
        }

//*************************************************************************************************************************************
        static void shape3()
        {
            string shape = File.ReadAllText("shape3.txt");
            string fixedshape = shape.Replace("\r\n", " ").Replace(" ", "");
            //Console.WriteLine(fixedshape1);

            char[,,] cube = new char[3, 3, 3];
            int counter = 0;

            for (int i = 0; i < cube.GetLength(0); i++)
            {
                for (int j = 0; j < cube.GetLength(1); j++)
                {
                    for (int k = 0; k < cube.GetLength(2); k++)
                    {
                        cube[i, j, k] = fixedshape[counter];
                        counter++;
                    }
                }
            }

            for (int i = 0; i < cube.GetLength(0); i++)
            {

                for (int j = 0; j < cube.GetLength(1); j++)
                {
                    Console.Write(" ");
                    for (int k = 0; k < cube.GetLength(2); k++)
                    {
                        Console.Write(cube[i, j, k]);
                    }
                }
                Console.WriteLine();
            }
        }

//***************************************************************************************************************************************
        static void shape4()
        {
            string shape = File.ReadAllText("shape4.txt");
            string fixedshape = shape.Replace("\r\n", " ").Replace(" ", "");
            //Console.WriteLine(fixedshape1);

            char[,,] cube = new char[3, 3, 3];
            int counter = 0;

            for (int i = 0; i < cube.GetLength(0); i++)
            {
                for (int j = 0; j < cube.GetLength(1); j++)
                {
                    for (int k = 0; k < cube.GetLength(2); k++)
                    {
                        cube[i, j, k] = fixedshape[counter];
                        counter++;
                    }
                }
            }

            for (int i = 0; i < cube.GetLength(0); i++)
            {

                for (int j = 0; j < cube.GetLength(1); j++)
                {
                    Console.Write(" ");
                    for (int k = 0; k < cube.GetLength(2); k++)
                    {
                        Console.Write(cube[i, j, k]);
                    }
                }
                Console.WriteLine();
            }
        }

//******************************************************************************************************************************************
        static void shape5()
        {
            string shape = File.ReadAllText("shape5.txt");
            string fixedshape = shape.Replace("\r\n", " ").Replace(" ", "");
            //Console.WriteLine(fixedshape1);

            char[,,] cube = new char[3, 3, 3];
            int counter = 0;

            for (int i = 0; i < cube.GetLength(0); i++)
            {
                for (int j = 0; j < cube.GetLength(1); j++)
                {
                    for (int k = 0; k < cube.GetLength(2); k++)
                    {
                        cube[i, j, k] = fixedshape[counter];
                        counter++;
                    }
                }
            }

            for (int i = 0; i < cube.GetLength(0); i++)
            {

                for (int j = 0; j < cube.GetLength(1); j++)
                {
                    Console.Write(" ");
                    for (int k = 0; k < cube.GetLength(2); k++)
                    {
                        Console.Write(cube[i, j, k]);
                    }
                }
                Console.WriteLine();
            }
        }

//*********************************************************************************************************************************************
        static void shape6()
        {
            string shape = File.ReadAllText("shape6.txt");
            string fixedshape = shape.Replace("\r\n", " ").Replace(" ", "");
            //Console.WriteLine(fixedshape1);

            char[,,] cube = new char[3, 3, 3];
            int counter = 0;

            for (int i = 0; i < cube.GetLength(0); i++)
            {
                for (int j = 0; j < cube.GetLength(1); j++)
                {
                    for (int k = 0; k < cube.GetLength(2); k++)
                    {
                        cube[i, j, k] = fixedshape[counter];
                        counter++;
                    }
                }
            }

            for (int i = 0; i < cube.GetLength(0); i++)
            {

                for (int j = 0; j < cube.GetLength(1); j++)
                {
                    Console.Write(" ");
                    for (int k = 0; k < cube.GetLength(2); k++)
                    {
                        Console.Write(cube[i, j, k]);
                    }
                }
                Console.WriteLine();
            }
        }

//**********************************************************************************************************************************************
        static void shape7()
        {
            string shape = File.ReadAllText("shape7.txt");
            string fixedshape = shape.Replace("\r\n", " ").Replace(" ", "");
            //Console.WriteLine(fixedshape1);

            char[,,] cube = new char[3, 3, 3];
            int counter = 0;

            for (int i = 0; i < cube.GetLength(0); i++)
            {
                for (int j = 0; j < cube.GetLength(1); j++)
                {
                    for (int k = 0; k < cube.GetLength(2); k++)
                    {
                        cube[i, j, k] = fixedshape[counter];
                        counter++;
                    }
                }
            }

            for (int i = 0; i < cube.GetLength(0); i++)
            {

                for (int j = 0; j < cube.GetLength(1); j++)
                {
                    Console.Write(" ");
                    for (int k = 0; k < cube.GetLength(2); k++)
                    {
                        Console.Write(cube[i, j, k]);
                    }
                }
                Console.WriteLine();
            }
        }



      
        
        
        
        
        
        
        static void Main(string[] args)
        {


            shape1();
            Console.WriteLine();
            Console.WriteLine();
            shape2();
            Console.WriteLine();
            Console.WriteLine();
            shape3();
            Console.WriteLine();
            Console.WriteLine();
            shape4();
            Console.WriteLine();
            Console.WriteLine();
            shape5();
            Console.WriteLine();
            Console.WriteLine();
            shape6();
            Console.WriteLine();    
            Console.WriteLine();    
            shape7();


            

        }
    }


        }


            
        
  
