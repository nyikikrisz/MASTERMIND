using System.ComponentModel.Design;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading.Tasks.Dataflow;
Console.OutputEncoding = System.Text.Encoding.UTF8;

[DllImport("user32.dll")]
static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

const byte VK_F11 = 0x7A;
const uint KEYEVENTF_KEYUP = 0x0002;

static void TeljesKepernyo()
{
	keybd_event(VK_F11, 0x57, 0, UIntPtr.Zero);
	keybd_event(VK_F11, 0x57, KEYEVENTF_KEYUP, UIntPtr.Zero);
}


char menu()
{
    Console.BackgroundColor = ConsoleColor.Black;
    Console.ForegroundColor = ConsoleColor.White;
    char szam;
    char[] menupontok = { '0', '1', '2', '3' };
    bool jo;
    do
    {

        jo = false;
        Console.Clear();
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.SetCursorPosition(0, 0);
        Console.WriteLine("=======================MASTREMIND===========================");
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        
        Console.WriteLine("[1] Játék");
        
        Console.WriteLine("[2] Beállítások");
        
        Console.WriteLine("[3] Győztesek fala");
        
        Console.WriteLine("[0] Kilépés");
        Console.ResetColor();

        Console.Write("Az ön válasza: ");
        ConsoleKeyInfo key = Console.ReadKey();
        szam = key.KeyChar;
        Console.WriteLine();
        foreach (char c in menupontok)
        {
            if (szam == c)
            {
                jo = true;
                break;
            }
        }
        if (jo == false)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("X Az ön által megadott menüpont nem létezik X");
            Console.Beep();
            System.Threading.Thread.Sleep(1000);
        }


    } while (jo == false);


    Console.WriteLine();
    return szam;


}

void animacio()
{

    Console.ForegroundColor = ConsoleColor.DarkCyan;
    bool braked = true;
    int kirasok = 0;
    while (braked)
    {
        int np = 1;
        int szamlalo = 0;
        braked = true;
        int sor = 0;
        Console.SetCursorPosition(104, 30);
        Console.Write("#");

        for (int i = 0; i < 416; i++)
        {

            Console.SetCursorPosition(104 + szamlalo * np, sor);
            Console.Write("#");
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);
                braked = false;
                break;
            }

            var sw = Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds < 5)
            { }


            if (i % 4 == 0)
            {
                szamlalo++;

            }

            sor = 0;
            if (i % 2 == 0)
            {
                np = np * (-1);
                sor = 30;
            }
        }

        np = 1;
        int fent = 0;
        int lent = 30;
        bool fentlent = false;
        if (braked)
        {
            for (int i = 0; i < 124; i++)
            {
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);
                    braked = false;
                    break;
                }

                Console.SetCursorPosition(szamlalo, sor);
                Console.WriteLine("#");
                var sw = Stopwatch.StartNew();
                while (sw.ElapsedMilliseconds < 5)
                { }
                if (i % 4 == 0)
                {
                    if (fentlent)
                    {
                        sor = lent;
                        fentlent = false;
                        lent--;
                    }

                    else
                    {
                        sor = fent;
                        fentlent = true;
                        fent++;
                    }
                }
                szamlalo = 0;
                if (i % 2 == 0)
                {
                    szamlalo = 208;
                }
            }
        }


        if (braked)
        {
            szamlalo = 0;
            Console.SetCursorPosition(104, 30);
            Console.Write(" ");
            Console.SetCursorPosition(104, 0);
            Console.Write(" ");
            for (int i = 0; i < 416; i++)
            {
                Console.SetCursorPosition(104 + szamlalo * np, sor);
                Console.Write(" ");
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);
                    braked = false;
                    break;
                }

                var sw = Stopwatch.StartNew();
                while (sw.ElapsedMilliseconds < 5)
                { }


                if (i % 4 == 0)
                {
                    szamlalo++;

                }

                sor = 0;
                if (i % 2 == 0)
                {
                    np = np * (-1);
                    sor = 30;
                }
            }
        }


        np = 1;
        fent = 0;
        lent = 30;
        fentlent = false;
        if (braked)
        {
            for (int i = 0; i < 124; i++)
            {
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);
                    braked = false;
                    break;
                }

                Console.SetCursorPosition(szamlalo, sor);
                Console.WriteLine(" ");
                var sw = Stopwatch.StartNew();
                while (sw.ElapsedMilliseconds < 5)
                { }
                if (i % 4 == 0)
                {
                    if (fentlent)
                    {
                        sor = lent;
                        fentlent = false;
                        lent--;
                    }

                    else
                    {
                        sor = fent;
                        fentlent = true;
                        fent++;
                    }
                }
                szamlalo = 0;
                if (i % 2 == 0)
                {
                    szamlalo = 208;
                }
            }
        }

        Console.SetCursorPosition(0, 1);

        string[] cim ={"■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■",
            "■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■",
            "■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■",
            "■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■",
            "■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■",
            "■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■",
            "■■■■■■■     ■■■■■■■■■     ■■■■■■■        ■■■■■■            ■■■■■                ■■■■            ■■■■■            ■■■■■■■     ■■■■■■■■■     ■■■■■      ■■■■■      ■■■■■■      ■■■■■            ■■■■■■■■■■■■■■■■■",
            "■■■■■■■      ■■■■■■■      ■■■■■■          ■■■■              ■■■■                ■■■■            ■■■■■             ■■■■■■      ■■■■■■■      ■■■■■      ■■■■■       ■■■■■      ■■■■■              ■■■■■■■■■■■■■■■",
            "■■■■■■■       ■■■■■       ■■■■■     ■■     ■■■     ■■■■■■■■■■■■■■■■■■■    ■■■■■■■■■■    ■■■■■■■■■■■■■    ■■■■■     ■■■■■       ■■■■■       ■■■■■      ■■■■■        ■■■■      ■■■■■    ■■■■■     ■■■■■■■■■■■■■■■",
            "■■■■■■■        ■■■        ■■■■     ■■■■     ■■     ■■■■■■■■■■■■■■■■■■■    ■■■■■■■■■■    ■■■■■■■■■■■■■    ■■■■■■     ■■■■        ■■■        ■■■■■      ■■■■■         ■■■      ■■■■■    ■■■■■■     ■■■■■■■■■■■■■■",
            "■■■■■■■         ■         ■■■     ■■■■■■     ■      ■■■■■■■■■■■■■■■■■■    ■■■■■■■■■■    ■■■■■■■■■■■■■    ■■■■■■     ■■■■         ■         ■■■■■      ■■■■■          ■■      ■■■■■    ■■■■■■■     ■■■■■■■■■■■■■",
            "■■■■■■■    ■■       ■■    ■■■     ■■■■■■     ■■        ■■■■■■■■■■■■■■■    ■■■■■■■■■■          ■■■■■■■    ■■■■■     ■■■■■    ■■       ■■    ■■■■■      ■■■■■    ■      ■      ■■■■■    ■■■■■■■     ■■■■■■■■■■■■■",
            "■■■■■■■    ■■■     ■■■    ■■■     ■■■■■■     ■■■■         ■■■■■■■■■■■■    ■■■■■■■■■■          ■■■■■■■            ■■■■■■■    ■■■     ■■■    ■■■■■      ■■■■■    ■■            ■■■■■    ■■■■■■■     ■■■■■■■■■■■■■",
            "■■■■■■■    ■■■■   ■■■■    ■■■                ■■■■■■         ■■■■■■■■■■    ■■■■■■■■■■    ■■■■■■■■■■■■■           ■■■■■■■■    ■■■■   ■■■■    ■■■■■      ■■■■■    ■■■           ■■■■■    ■■■■■■■     ■■■■■■■■■■■■■",
            "■■■■■■■    ■■■■■ ■■■■■    ■■■                ■■■■■■■■■        ■■■■■■■■    ■■■■■■■■■■    ■■■■■■■■■■■■■    ■■■     ■■■■■■■    ■■■■■ ■■■■■    ■■■■■      ■■■■■    ■■■■          ■■■■■    ■■■■■■■     ■■■■■■■■■■■■■",
            "■■■■■■■    ■■■■■■■■■■■    ■■■     ■■■■■■     ■■■■■■■■■■■       ■■■■■■■    ■■■■■■■■■■    ■■■■■■■■■■■■■    ■■■■     ■■■■■■    ■■■■■■■■■■■    ■■■■■      ■■■■■    ■■■■■         ■■■■■    ■■■■■■■     ■■■■■■■■■■■■■",
            "■■■■■■■    ■■■■■■■■■■■    ■■■     ■■■■■■     ■■■■■■■■■■■■      ■■■■■■■    ■■■■■■■■■■    ■■■■■■■■■■■■■    ■■■■■     ■■■■■    ■■■■■■■■■■■    ■■■■■      ■■■■■    ■■■■■■        ■■■■■    ■■■■■■■     ■■■■■■■■■■■■■",
            "■■■■■■■    ■■■■■■■■■■■    ■■■     ■■■■■■     ■■■■■■■■■■■■      ■■■■■■■    ■■■■■■■■■■    ■■■■■■■■■■■■■    ■■■■■■     ■■■■    ■■■■■■■■■■■    ■■■■■      ■■■■■    ■■■■■■■       ■■■■■    ■■■■■■      ■■■■■■■■■■■■■",
            "■■■■■■■    ■■■■■■■■■■■    ■■■     ■■■■■■     ■■     ■■■■      ■■■■■■■■    ■■■■■■■■■■    ■■■■■■■■■■■■■    ■■■■■■■     ■■■    ■■■■■■■■■■■    ■■■■■      ■■■■■    ■■■■■■■■      ■■■■■    ■■■■■      ■■■■■■■■■■■■■■",
            "■■■■■■■    ■■■■■■■■■■■    ■■■     ■■■■■■     ■■■            ■■■■■■■■■■    ■■■■■■■■■■            ■■■■■    ■■■■■■■■     ■■    ■■■■■■■■■■■    ■■■■■      ■■■■■    ■■■■■■■■■     ■■■■■              ■■■■■■■■■■■■■■■",
            "■■■■■■■    ■■■■■■■■■■■    ■■■     ■■■■■■     ■■■■          ■■■■■■■■■■■    ■■■■■■■■■■            ■■■■■    ■■■■■■■■■     ■    ■■■■■■■■■■■    ■■■■■      ■■■■■    ■■■■■■■■■■    ■■■■■            ■■■■■■■■■■■■■■■■■",
            "■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■",
            "■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■",
            "■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■",
            "■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■",
            "■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■",
            "■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■",
            "■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■",};

        string[] cim2 = {"                                                                                                                                                                                                              ",
            "                                                                                                                                                                                                              ",
            "                                                                                                                                                                                                              ",
            "                                                                                                                                                                                                              ",
            "                                                                                                                                                                                                              ",
            "                                                                                                                                                                                                              ",
            "      ■■■■■         ■■■■■       ■■■■■■■■      ■■■■■■■■■■■■     ■■■■■■■■■■■■■■■■     ■■■■■■■■■■■■■    ■■■■■■■■■■■■■     ■■■■■         ■■■■■    ■■■■■■    ■■■■■       ■■■■■■    ■■■■■■■■■■■■                    ",
            "      ■■■■■■       ■■■■■■      ■■■■■■■■■■    ■■■■■■■■■■■■■■    ■■■■■■■■■■■■■■■■     ■■■■■■■■■■■■■    ■■■■■■■■■■■■■■    ■■■■■■       ■■■■■■    ■■■■■■    ■■■■■■      ■■■■■■    ■■■■■■■■■■■■■■                  ",
            "      ■■■■■■■     ■■■■■■■     ■■■■■  ■■■■■   ■■■■■                   ■■■■           ■■■■■            ■■■■■    ■■■■■    ■■■■■■■     ■■■■■■■    ■■■■■■    ■■■■■■■     ■■■■■■    ■■■■■    ■■■■■                  ",
            "      ■■■■■■■■   ■■■■■■■■    ■■■■■    ■■■■■  ■■■■■                   ■■■■           ■■■■■            ■■■■■     ■■■■■   ■■■■■■■■   ■■■■■■■■    ■■■■■■    ■■■■■■■■    ■■■■■■    ■■■■■     ■■■■■                 ",
            "      ■■■■■■■■■ ■■■■■■■■■   ■■■■■      ■■■■■  ■■■■■■                 ■■■■           ■■■■■            ■■■■■     ■■■■■   ■■■■■■■■■ ■■■■■■■■■    ■■■■■■    ■■■■■■■■■   ■■■■■■    ■■■■■      ■■■■■                ",
            "      ■■■■  ■■■■■■■  ■■■■   ■■■■■      ■■■■■    ■■■■■■■■             ■■■■           ■■■■■■■■■■       ■■■■■    ■■■■■    ■■■■  ■■■■■■■  ■■■■    ■■■■■■    ■■■■■■■■■■  ■■■■■■    ■■■■■      ■■■■■                ",
            "      ■■■■   ■■■■■   ■■■■   ■■■■■      ■■■■■      ■■■■■■■■■          ■■■■           ■■■■■■■■■■       ■■■■■■■■■■■■■     ■■■■   ■■■■■   ■■■■    ■■■■■■    ■■■■■ ■■■■■ ■■■■■■    ■■■■■      ■■■■■                ",
            "      ■■■■    ■■■    ■■■■   ■■■■■■■■■■■■■■■■        ■■■■■■■■■■       ■■■■           ■■■■■            ■■■■■■■■■■■■      ■■■■    ■■■    ■■■■    ■■■■■■    ■■■■■  ■■■■■■■■■■■    ■■■■■      ■■■■■                ",
            "      ■■■■     ■     ■■■■   ■■■■■■■■■■■■■■■■           ■■■■■■■■      ■■■■           ■■■■■            ■■■■■   ■■■■■     ■■■■     ■     ■■■■    ■■■■■■    ■■■■■   ■■■■■■■■■■    ■■■■■      ■■■■■                ",
            "      ■■■■           ■■■■   ■■■■■      ■■■■■             ■■■■■■■     ■■■■           ■■■■■            ■■■■■    ■■■■■    ■■■■           ■■■■    ■■■■■■    ■■■■■    ■■■■■■■■■    ■■■■■      ■■■■■                ",
            "      ■■■■           ■■■■   ■■■■■      ■■■■■              ■■■■■■     ■■■■           ■■■■■            ■■■■■     ■■■■■   ■■■■           ■■■■    ■■■■■■    ■■■■■     ■■■■■■■■    ■■■■■      ■■■■■                ",
            "      ■■■■           ■■■■   ■■■■■      ■■■■■              ■■■■■■     ■■■■           ■■■■■            ■■■■■      ■■■■■  ■■■■           ■■■■    ■■■■■■    ■■■■■      ■■■■■■■    ■■■■■     ■■■■■                 ",
            "      ■■■■           ■■■■   ■■■■■      ■■■■■  ■■■■■     ■■■■■■       ■■■■           ■■■■■            ■■■■■       ■■■■■ ■■■■           ■■■■    ■■■■■■    ■■■■■       ■■■■■■    ■■■■■    ■■■■■                  ",
            "      ■■■■           ■■■■   ■■■■■      ■■■■■   ■■■■■■■■■■■■■         ■■■■           ■■■■■■■■■■■■■    ■■■■■        ■■■■■■■■■           ■■■■    ■■■■■■    ■■■■■        ■■■■■    ■■■■■■■■■■■■■■                  ",
            "      ■■■■           ■■■■   ■■■■■      ■■■■■    ■■■■■■■■■■           ■■■■           ■■■■■■■■■■■■■    ■■■■■         ■■■■■■■■           ■■■■    ■■■■■■    ■■■■■         ■■■■    ■■■■■■■■■■■■                    ",
            "                                                                                                                                                                                                              ",
            "                                                                                                                                                                                                              ",
            "                                                                                                                                                                                                              ",
            "                                                                                                                                                                                                              ",
            "                                                                                                                                                                                                              ",
            "                                                                                                                                                                                                              ",
            "                                                                                                                                                                                                              ",
            "                                                                                                                                                                                                              ",
            "                                                                                                                                                                                                              ", };

        if (braked)
        {

            if (kirasok % 2 == 0)
            {
                for (int i = 0; i < cim.Length; i++)
                {
                    Console.WriteLine(cim[i]);
                    Thread.Sleep(100);
                    if (Console.KeyAvailable)
                    {
                        ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);
                        braked = false;
                        break;
                    }
                }
                Console.BackgroundColor = ConsoleColor.DarkCyan;
                Console.ForegroundColor = ConsoleColor.Black;

                kirasok = 1;
            }
            else
            {
                for (int i = 0; i < cim.Length; i++)
                {
                    Console.WriteLine(cim2[i]);
                    Thread.Sleep(100);
                    if (Console.KeyAvailable)
                    {
                        ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);
                        braked = false;
                        break;
                    }
                }
                Console.BackgroundColor = ConsoleColor.Black;
                Console.ForegroundColor = ConsoleColor.DarkCyan;

                kirasok = 0;
                Thread.Sleep(100);
            }

            for (int i = 0; i < 100; i++)
            {
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);
                    braked = false;
                    break;
                }

                Thread.Sleep(10);
            }
            Console.Clear();
        }
    }
    Console.BackgroundColor = ConsoleColor.Black;
    Console.ForegroundColor = ConsoleColor.White;
}

int[] kerdezes(int[] ossz, int kodhossz, bool ism)
{
    Console.WriteLine("\n");
    int[] tipp = new int[kodhossz];
    string tippstr;
    string[] tippstringsplit = new string[kodhossz];
    var pozicio = Console.GetCursorPosition();
    bool joellenorzo = true;
    do
    {
        pozicio = Console.GetCursorPosition();
        Console.Write("A tipped ('szam (szóköz) szam'  formátumban): ");
        tippstr = Console.ReadLine();
        tippstringsplit = tippstr.Split(' ');

        joellenorzo = true;

        if (tippstringsplit.Length != kodhossz)
        {
            joellenorzo = false;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.SetCursorPosition(pozicio.Left, pozicio.Top);
            Console.Write("                                                                                                     ");
            Console.SetCursorPosition(pozicio.Left, pozicio.Top);
            Console.Write($"A tipped hossza nem megfelelő");
            Console.ResetColor();
            Thread.Sleep(2000);
            Console.SetCursorPosition(pozicio.Left, pozicio.Top);
            Console.Write("                                                                                                     ");
            Console.SetCursorPosition(pozicio.Left, pozicio.Top);
        }

        if (joellenorzo)
        {
            for (int i = 0; i < kodhossz; i++)
            {
                bool jo = int.TryParse(tippstringsplit[i], out tipp[i]);
                if (!jo)
                {
                    joellenorzo = false;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.SetCursorPosition(pozicio.Left, pozicio.Top);
                    Console.Write("                                                                                                     ");
                    Console.SetCursorPosition(pozicio.Left, pozicio.Top);
                    Console.Write($"A formátum nem megfelelő! ");
                    Console.ResetColor();
                    Thread.Sleep(2000);
                    Console.SetCursorPosition(pozicio.Left, pozicio.Top);
                    Console.Write("                                                                                                     ");
                    Console.SetCursorPosition(pozicio.Left, pozicio.Top);
                    break;
                }
            }
        }



        int szamol = 0;
        for (int i = 0; i < kodhossz; i++)
        {
            if (ism == false)
            {
                foreach (char t2 in tippstr)
                {
                    szamol = 0;
                    if (tippstr[i] == t2)
                        szamol++;
                }
                if (szamol > 1)
                {
                    joellenorzo = false;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.SetCursorPosition(pozicio.Left, pozicio.Top);
                    Console.Write("                                                                                                     ");
                    Console.SetCursorPosition(pozicio.Left, pozicio.Top);
                    Console.Write($"Ne ismételd a számot!");
                    Console.ResetColor();
                    Thread.Sleep(2000);
                    Console.SetCursorPosition(pozicio.Left, pozicio.Top);
                    Console.Write("                                                                                                     ");
                    Console.SetCursorPosition(pozicio.Left, pozicio.Top);
                    break;

                }
            }

            bool jo = false;
            foreach (int o in ossz)
            {

                if (tipp[i] == o)
                    jo = true;
            }
            if (jo == false)
            {
                joellenorzo = false;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.SetCursorPosition(pozicio.Left, pozicio.Top);
                Console.Write("                                                                                                     ");
                Console.SetCursorPosition(pozicio.Left, pozicio.Top);
                Console.Write($"Az általad megadott szám nem értelmezhető");
                Console.ResetColor();
                Thread.Sleep(2000);
                Console.SetCursorPosition(pozicio.Left, pozicio.Top);
                Console.Write("                                                                                                     ");
                Console.SetCursorPosition(pozicio.Left, pozicio.Top);
            }


        }
    } while (!joellenorzo);


    return tipp;

}


List<int> ellenorzes(int[] kod, int[] tipp, bool szinhelyesseg)
{

    int joszin = 0;
    int johelyen = 0;
    List<int> ertekeles = new List<int>();
    for (int i = 0; i < kod.Length; i++)
    {
        for (int j = 0; j < tipp.Length; j++)
        {
            if (kod[i] == tipp[j])
            {
                if (j == i)
                {
                    joszin--;
                    johelyen++;
                    if (szinhelyesseg)
                        ertekeles.Add(i);
                }
                else
                    joszin++;
            }
        }
    }
    ertekeles.Insert(0, joszin);
    ertekeles.Insert(0, johelyen);
    return ertekeles;
}

void ellenorzesrajz(List<int>ellenorzes, (int Left,int Top) poz, int ossz)
{
    if (poz.Left>200)
        Console.WriteLine();

    Console.WriteLine("╔═════════════╗");
    Console.SetCursorPosition(poz.Left, poz.Top + 1);
    Console.WriteLine("║             ║");
    Console.SetCursorPosition(poz.Left, poz.Top + 2);
    Console.WriteLine("║             ║");
    Console.SetCursorPosition(poz.Left, poz.Top + 3);
    Console.WriteLine("╚═════════════╝");

    Console.SetCursorPosition(poz.Left+2, poz.Top + 1);
    if (ossz < 8)
    {
        for (int j = 0; j < 2; j++)
        {
            for (int i = 0; i < ossz / 2; i++)
            {
                if (ellenorzes[0] != 0)
                {
                    Console.Write("⚫ ");
                    ellenorzes[0]--;
                }
                else if (ellenorzes[1] != 0)
                {
                    Console.Write("⚪ ");
                    ellenorzes[1]--;
                }
                else
                {
                    Console.Write(" 0 ");
                }
            }
            Console.SetCursorPosition(poz.Left+2, poz.Top + 2);
        }
    }
    else
    {
        Console.SetCursorPosition(poz.Left + 2, poz.Top + 1);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Jó helyen: {ellenorzes[0]} db");

        Console.SetCursorPosition(poz.Left + 2, poz.Top + 2);
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine($"Jó szín: {ellenorzes[1]} db");

        Console.ResetColor();
    }


}

void tablarajz(int[] kode, bool szamoke)
{
    Dictionary<int, string> emojikod = new Dictionary<int, string>();
    emojikod[0] = "🔴";
    emojikod[1] = "🟠";
    emojikod[2] = "🟡";
    emojikod[3] = "🟢";
    emojikod[4] = "🔵";
    emojikod[5] = "🟣";
    emojikod[6] = "🟤";

    string[] kod = new string[kode.Length];
    bool arnyekkod = false;
    for (int i = 0; i < kode.Length; i++)
    {
        if (kode[i] == -1)
            arnyekkod = true;
    }
    if (arnyekkod)
    {
        for (int i = 0; i < kode.Length; i++)
        {
            if (kode[i] == -1)
                kod[i] = "X ";
            else
                kod[i] = kode[i].ToString();
        }
    }
    else
    {
        if (szamoke)
        {
            for (int i = 0; i < kode.Length; i++)
            {
                kod[i] = kode[i].ToString();
                kod[i] += " ";
            }
        }
        else
        {
            for (int i = 0; i < kode.Length; i++)
            {
                kod[i] = emojikod[kode[i]];
            }
        }
    }

    int ujsorszamlalo = 0;
    Console.WriteLine("\n");
    for (int i = 0; i < kod.Length; i++)
    {
        var poz = Console.GetCursorPosition();
        Console.WriteLine("╔══════╗");

        Console.SetCursorPosition(poz.Left, poz.Top + 1);
        if (kod[i].Length < 9)
        {
            Console.WriteLine($"║  {kod[i]}  ║");
        }
        else
        {
            Console.WriteLine($"║  {kod[i]}   ║");
        }
        Console.SetCursorPosition(poz.Left, poz.Top + 2);
        Console.Write("╚══════╝");


        poz.Left += 8;
        Console.SetCursorPosition(poz.Left, poz.Top);

        if (ujsorszamlalo == 25)
        {
            Console.WriteLine("\n\n");
            ujsorszamlalo = 0;
        }
        else
            ujsorszamlalo++;
    }



}


int jatek(int[] beallitasok)
{
    //A szabélyok és a színkod kiírása 
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.DarkCyan;
    Console.WriteLine("════════════════════════════ Játék ════════════════════════════");
    Console.ResetColor();
    string szinszam;

    if (beallitasok[0] <= 7)
        szinszam = "Szinek";
    else
        szinszam = "Szamok";

    string lathatoe;
    if (beallitasok[3] == 1)
        lathatoe = "IGEN";
    else
        lathatoe = "NEM ";

    Console.WriteLine("╔═════════════ Beállítások ═════════════╗");
   Console.WriteLine($"║ {szinszam} száma:{beallitasok[0]}");
   Console.WriteLine($"║ Amennyit ki kell találnod: {beallitasok[1]}");
   Console.WriteLine($"║ Körök száma: {beallitasok[2]}");

   Console.Write($"║ Helyláthatóság: ");

    if (beallitasok[3] == 1)
        Console.ForegroundColor = ConsoleColor.DarkGreen;
    else
        Console.ForegroundColor = ConsoleColor.DarkRed;
    Console.WriteLine($"{lathatoe}");
    Console.ResetColor();

	Console.Write($"║ Színismétlés: ");

	if (beallitasok[4] == 1)
		Console.ForegroundColor = ConsoleColor.DarkGreen;
	else
		Console.ForegroundColor = ConsoleColor.DarkRed;
	Console.WriteLine($"{lathatoe}");
	Console.ResetColor();
	Console.WriteLine("╚═══════════════════════════════════════╝");

	for (int i = 2; i < 7; i++)
	{
		Console.SetCursorPosition(40, i);
		Console.Write("║");
	}
	Console.SetCursorPosition(0, 8);

    if (beallitasok[0]<=7)
    {
		Dictionary<int, string> emojikod = new Dictionary<int, string>();
		emojikod[0] = "🔴";
		emojikod[1] = "🟠";
		emojikod[2] = "🟡";
		emojikod[3] = "🟢";
		emojikod[4] = "🔵";
		emojikod[5] = "🟣";
		emojikod[6] = "🟤";
		Console.SetCursorPosition(43,1);
		Console.Write("╔═ Színkódok ═╗");
        int szinszamlalo = 0;
		for (int i = 2; i < beallitasok[0]+2; i++)
        {
            Console.SetCursorPosition(43, i);
			Console.WriteLine($"║    {emojikod[szinszamlalo]}: {szinszamlalo}    ║");
            szinszamlalo++;
		}
		Console.SetCursorPosition(43, beallitasok[0]+2);
		Console.WriteLine("╚═════════════╝");
	}

    //A Kód generálása
	int[] kod = new int[beallitasok[1]];
    int szamlalo = 0;
    int szam;
    bool Jo=true;
    if (beallitasok[4] == 1)
    {
        for (int i = 0; i < kod.Length; i++)
        {
			kod[i] = Random.Shared.Next(0, beallitasok[0] );
        }
    }
    else
    {
        while (szamlalo != beallitasok[1])
		{
            Jo = true;
			szam = Random.Shared.Next(0, beallitasok[0]);
            foreach (int k in  kod)
            {
                if (k == szam)
                    Jo = false;
            }
            if (Jo)
            {
                kod[szamlalo] = szam;
                szamlalo++;
            }
		}
	}
    bool szamoke = true;
    if (beallitasok[0] <= 7)
        szamoke = false;


    Console.WriteLine();
    int[] arnyekkod = new int[kod.Length];

    for (int i = 0;i<kod.Length;i++)
    {
        arnyekkod[i] = -1;
    }

    var arnypoz = Console.GetCursorPosition();
    tablarajz(arnyekkod, szamoke);
	
	Console.WriteLine();



	int[] tipp= new int[kod.Length];
    int[] osszes= new int[beallitasok[0]];

    bool ismetles;
    if (beallitasok[4] == 1)
        ismetles = true;
    else
        ismetles= false;

    for (int i = 0; i < osszes.Length; i++)
        osszes[i] = i;

    bool szinhelyesseg;
    if (beallitasok[3] == 1)
        szinhelyesseg = true;
    else
        szinhelyesseg = false;
    for (int i = 0;i < beallitasok[2];i++)
    {

        if (!szinhelyesseg) //Szinhelyesség nincs
        {
            tipp = kerdezes(osszes, kod.Length, ismetles);
            tablarajz(tipp, szamoke);
            var poz = Console.GetCursorPosition();

            ellenorzesrajz(ellenorzes(kod, tipp, szinhelyesseg), poz, beallitasok[1]);
            Console.WriteLine();




        }
        else
        {
            tipp = kerdezes(osszes, kod.Length, ismetles);
            tablarajz(tipp, szamoke);
            var poz = Console.GetCursorPosition();

            ellenorzesrajz(ellenorzes(kod, tipp, szinhelyesseg), poz, beallitasok[1]);
            Console.WriteLine();

            poz = Console.GetCursorPosition();
            List<int> ellenorzo = ellenorzes(kod, tipp, szinhelyesseg);

            for (int e = 0; e < arnyekkod.Length; e++)
            {
                if (i + 2 < ellenorzo.Count)
                {
                    if (i == ellenorzo[i + 2])
                    {
                        arnyekkod[i] = kod[i];
                    }
                }
            }

            Console.SetCursorPosition(arnypoz.Left, arnypoz.Top);
            tablarajz(arnyekkod, szamoke);
            Console.SetCursorPosition(poz.Left, poz.Top);
        }
    }
    return 1;
}







Thread.Sleep(1000);
TeljesKepernyo();
Thread.Sleep(1000);



int[] beallitasok = { 9, 9, 5, 1, 1 };  //{Szinek száma, Kitalálni való szinek száma, körök száma, A színhelyesség láthatósága(0=nem, 1=igen), Színismétlés(0=nem, 1=igen)     26
animacio();
switch (menu())
{
    case '1':
        jatek(beallitasok);
        break;
}



