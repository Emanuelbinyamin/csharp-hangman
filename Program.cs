using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Linq;

namespace Hangman
{
    internal class Program
    {
        static void WithColumn()
        {
            const string PIXEL = "\u2588\u2588";

            //
            Console.SetCursorPosition(26, 3);//ראש
            for (int j = 1; j <= 7; j++)
            {
                Console.Write(PIXEL);
            }
            Console.SetCursorPosition(0, 0);

            for (int i = 0; i < 18; i++)//עמוד
            {
                if (i == 0)
                    Console.Write(" ");
                Console.Write(PIXEL);
            }
            for (int i = 0; i < 2; i++)
            {
                Console.SetCursorPosition(32, 1 + i);
                Console.WriteLine(PIXEL);

            }//
            Console.ForegroundColor = ConsoleColor.DarkBlue;

            for (int i = 0; i < 25; i++)
            {
                Console.SetCursorPosition(1, 1 + i);
                Console.WriteLine(PIXEL);

            }

            for (int i = 0; i < 7; i++)
            {

                for (int J = 0; J < 2; J++)
                {
                    Console.Write(PIXEL);

                }
                Console.WriteLine();

            }
            for (int i = 0; i < 18; i++)//עמוד
            {
                Console.Write(PIXEL);
            }
        }
        static void Headcolomn()
        {
            const string PIXEL = "\u2588\u2588";

            Console.ForegroundColor = ConsoleColor.DarkGray;
            for (int i = 0; i < 12; i++)//עמוד שדרה
            {
                Console.SetCursorPosition(32, 10 + i);
                Console.WriteLine(PIXEL);

            }
        }

        static void Head()
        {
            const string PIXEL = "\u2588\u2588";



            Console.ForegroundColor = ConsoleColor.Green;
            Console.SetCursorPosition(30, 4);
            for (int j = 1; j <= 3; j++)
            {
                Console.Write(PIXEL);
            }

            Console.SetCursorPosition(28, 5);
            for (int j = 1; j <= 5; j++)
            {
                if (j == 2 || j == 4)
                {
                    Console.ForegroundColor = ConsoleColor.White;


                }
                else Console.ForegroundColor = ConsoleColor.Green;

                Console.Write(PIXEL);
            }
            Console.SetCursorPosition(27, 6);

            for (int j = 1; j <= 6; j++)
            {
                if (j == 1 || j == 6)
                {
                    Console.ForegroundColor = ConsoleColor.White;


                }
                else Console.ForegroundColor = ConsoleColor.Green;

                Console.Write(PIXEL);
            }
            Console.SetCursorPosition(27, 7);

            for (int j = 1; j <= 6; j++)
            {
                Console.Write(PIXEL);
            }
            Console.SetCursorPosition(28, 8);

            for (int j = 1; j <= 5; j++)
            {

                if (j == 3)
                {
                    Console.ForegroundColor = ConsoleColor.Red;


                }
                else Console.ForegroundColor = ConsoleColor.White;

                Console.Write(PIXEL);
            }
            Console.SetCursorPosition(30, 9);

            for (int j = 1; j <= 3; j++)
            {
                Console.Write(PIXEL);
            }



        }
        static void LegLeft()
        {
            const string PIXEL = "\u2588\u2588";


            for (int i = 0; i < 8; i++)//רגל שמאל
            {
                Console.SetCursorPosition(32 - i, 22 + i);
                Console.WriteLine(PIXEL);

            }


        }
        static void ArmRight2()
        {
            const string PIXEL = "\u2588\u2588";


            for (int i = 0; i < 8; i++)//יד ימין
            {
                Console.SetCursorPosition(32 + i, 13 + i);
                Console.WriteLine(PIXEL);

            }

        }
        static void ArmLeft2()
        {
            const string PIXEL = "\u2588\u2588";


            for (int i = 0; i < 8; i++)//יד ימין
            {
                Console.SetCursorPosition(32 - i, 13 + i);
                Console.WriteLine(PIXEL);

            }

        }
        static void LegRight()
        {

            const string PIXEL = "\u2588\u2588";

            for (int i = 0; i < 8; i++)//רגל ימין
            {
                Console.SetCursorPosition(32 + i, 22 + i);
                Console.WriteLine(PIXEL);

            }

        }
        static void ArmRight()
        {
            const string PIXEL = "\u2588\u2588";
            for (int i = 0; i < 8; i++)//יד ימין
            {
                Console.SetCursorPosition(32 + i, 15 - i);
                Console.WriteLine(PIXEL);

            }
        }
        static void ArmLeft()
        {
            const string PIXEL = "\u2588\u2588";
            for (int i = 0; i < 8; i++)//יד שמאל
            {
                Console.SetCursorPosition(32 - i, 15 - i);
                Console.WriteLine(PIXEL);

            }


        }
        static void comment(int nOfTimes)
        {
            if (nOfTimes == 0)
            {
                Console.WriteLine();
            }
            else
            {
                Console.SetCursorPosition(0, 40);
                Console.WriteLine("hhhhh");
                Console.WriteLine($"lost somthing!   {nOfTimes}");
            }
        }
        static void EQUAL5()
        {
            const string PIXEL = "\u2588\u2588";

            Console.Title = "Cool stuff";
            int x = 10;
            for (int f = 0; f <= 10; f++)
            {
                Console.SetCursorPosition(0, 40);
                if (x == 0)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine($"{PIXEL}  {x}.loser!  {PIXEL}  ");

                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine($"{PIXEL}  {x}.you are-  {PIXEL} ");
                }
                x -= 1;


                Console.ForegroundColor = (ConsoleColor)5;
                if (f % 4 == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;

                }
                if (f % 2 == 0)
                {
                    ArmLeft2();
                    ArmRight2();
                    LegLeft();
                    LegRight();
                    WithColumn();
                    Head();
                    Headcolomn();

                }
                else
                {
                    ArmLeft();
                    ArmRight();
                    LegLeft();
                    LegRight();
                    WithColumn();
                    Head();
                    Headcolomn();
                }

                Thread.Sleep(400);
                Console.Clear();


            }

        }
        /////////////////////////////////    
        ////////////////////////////////////
        /////////////////////////////////
        /////////////////////////////////

        static void Main(string[] args)
        {
            // המשתמש מכניס שמות, והוא יצטרך לנחש את אחד מהם, בדיוק.
            // אני רוצה שמהם הוא יצטרך לכתוב אותו אות.
            Console.BackgroundColor = ConsoleColor.Gray;
            const string PIXEL = "\u2588\u2588";
            Console.SetWindowSize(70, 50);
            Console.Title = "insert information please";
            string[] str = new string[4];
            Console.WriteLine($"insert {str.Length} names:");

            for (int i = 0; i < str.Length; i++)
            {
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                Console.WriteLine($"name {i + 1}:");
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                str[i] = Console.ReadLine();
                Console.WriteLine();
            }
            for (int i = 0; i < str.Length; i++)
            {
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                Console.WriteLine($"{str[i]}");
            }


            Console.Clear();
            Console.BackgroundColor = ConsoleColor.Gray;

            Thread.Sleep(500);
            WithColumn();
            int countgh = 0;
            int nOfTimes = 0;
            string s100;
            while (nOfTimes != 5)
            {

                Console.SetCursorPosition(0, 34);
                s100 = Console.ReadLine();

                for (int i = 0; i < str.Length; i++)
                {
                    if (str[i] != s100)
                        countgh++;
                }
                if (countgh >= str.Length)
                {
                    countgh = 0;
                    nOfTimes += 1;


                }
                else//true{
                {
                    nOfTimes = 0;
                    Console.Clear();
                    Console.Title = "Cool stuff";
                    //louding page
                    int m = 0;
                    int sumc = 3;
                    for (int v = 0; v < sumc; v++)
                    {



                        for (int k = 0; k < 15; k++)
                        {
                            m++;
                            Console.SetCursorPosition(5, 10 + m);

                            Thread.Sleep(0015);
                            for (int j = 0; j < 20; j++)
                            {

                                if (j % 5 == 0)
                                {
                                    Console.Write(" ");

                                }
                                if (j % 2 == 0)
                                {
                                    Console.ForegroundColor = (ConsoleColor)k;
                                    Console.Write(PIXEL);
                                }

                                else
                                {
                                    Console.ForegroundColor = (ConsoleColor)k + 1;
                                    Console.Write(PIXEL);
                                }
                                if (sumc == 5)
                                    sumc = j - 4;
                                else
                                    sumc += 1;//countless-my idea all of it.
                            }
                            Console.WriteLine();

                        }


                    }
                    Thread.Sleep(2000);



                    Console.ReadKey();
                }
                if (nOfTimes == 1)
                {
                    Head();
                    Headcolomn();
                }
                if (nOfTimes == 2)
                {
                    ArmLeft();
                }
                if (nOfTimes == 3)
                {
                    ArmRight();
                }
                if (nOfTimes == 4)
                {
                    LegRight();
                }
                if (nOfTimes == 5)
                {
                    Console.Clear();

                    EQUAL5();
                }


            }

            Console.Clear();



            

        }
    }
}

