using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.IO;
using System.Threading.Tasks;

namespace Termos
{
	public class Program
	{
		public static void Main(string[] args)
		{
			Console.Clear();
			Console.ForegroundColor = ConsoleColor.Green;
			Boot();

		}

		public static void Boot()
		{
			Console.WriteLine("Kodanjf1313");
			Thread.Sleep(2000);
			Console.Clear();
			Screen();
		}

		public static void Screen()
		{
			Console.Clear();
			Logo();
		}

		public static void Logo()
		{
			Console.WriteLine(@" _____   ___   ___   __  __    ___    ___
|_   _| | __| | _ \ |  \/  |  / _ \  / __|
  | |   | _|  |   / | |\/| | | (_) | \__ \
  |_|   |___| |_|_\ |_|  |_|  \___/  |___/
");
			Console.WriteLine("\nTermos: Os Build 1B");
			Input();
		}

		public static void Input()
		{
			Console.WriteLine("What to do?");
			string InputS = Console.ReadLine();
			String InputS2 = InputS.ToUpper();
			if (InputS2 == "#INFO")
			{
				Logo();
			}
			if (InputS2 == "#MISSINGNO")
			{
				MN();
			}
			if (InputS2 == "#COMMANDS")
			{
				Help();
			}
			if (InputS2 == "#TIME")
			{
				Time();
			}
			if (InputS2 == "#GAME")
			{
				//Game();
				Time();
			}
			if (InputS2 == "#CLOCK")
			{
				Clock();
			}
			if (InputS2 == "#READFILE")
			{
				Read();
			}
			if (InputS2 == "#WRITEFILE")
			{
				Read();
			}
			if (InputS2 == "#POWEROFF")
			{
				Environment.Exit(0);
			}
			else
			{
				Input();
			}
		}
		public static void MN()
		{
			Console.WriteLine(@"
           ┌───┐
           |#  |
           |   |
       ┌───┘   |
       | #     |
       └───────┘
");
			Input();
		}
		public static void Help()
		{
			Console.WriteLine("\nInfo: Displays System Infomation");
			Console.WriteLine("\nCommands: What This Is");

			Console.WriteLine("\nTime: Whats the time\n");

			Console.WriteLine(@"Clock: 100% Good Time");
			Console.WriteLine("\nPowerOff: Powers Off");

			Console.WriteLine("WRITEFILE: Writes to file");
			Console.WriteLine("READFILE: Reads file");
			Input();
		}
		public static void Time()
		{
			var TimeS = DateTime.Now;
			Console.WriteLine(TimeS.ToString("\nHH:mm \n"));
			Input();
		}
		public static void Round()
		{
			Console.WriteLine("Number: ");
			//string InputN =  Convert.ToDecimal(Console.ReadLine());
			//Console.WriteLine(Math.Round(InputN));
			Input();
		}
		public static void Clock()
		{
			Console.Clear();
			var TimeC = DateTime.Now;
			var TimeC2 = TimeC;
			Console.WriteLine(TimeC.ToString("\nHH:mm \n"));
			while (true)
			{
				if (TimeC2 != DateTime.Now)
				{
					TimeC = DateTime.Now;
					Console.Clear();
					TimeC2 = TimeC;
					Console.WriteLine(TimeC.ToString("\nHH:mm \n"));
				}
			}
		}
		public static void Read()
		{
			string fileText = File.ReadAllText("Text.txt");
			Console.WriteLine(fileText);
			Input();
		}
		public static void Write()
		{
			string fileText = File.ReadAllText("Text.txt");
			Console.WriteLine(fileText);
			Input();
		}
		public static void Frame()
		{
			Console.WriteLine(@"                                                                                 
                                                                                
                                                                                
                                ,,:::,.                                         
                            @@@@@@@@@@@@@@@I                                    
                           @@@#         @@@@@                                   
                          @@@&  .         @@@                                   
           .              @@@  @@@ @@#    Y@@M                                  
                         .@@@      IM      @@@                                  
                         &@@X              @@@                                  
                         @@@   @@@@@@@     @@@                                  
                         @@@   @@@@@@@:  0@@@&                                  
                         @@@,X        @@@@@@                                    
                          @@@@@@@@@@@@@@@;                                      
                           @@@@@W O@@@@@                                        
                           !@@@      i@@@Z                                      
                           @@@         @@@                                      
                          @@@           @@@                                     
                         @@@M           @@@                                     
                        ;@@@            @@@                                     
                        @@@             #@@!                                    
     .                 @@@Q             8@@O                                    
                       @@@              &@@O                                    
                      .@@@              @@@,                                    
        .              @@@              @@@                                     
                       @@@              @@@                                     
");

		}
		//public static void Game()
		//{
		//var PXP = 0;
		//var PX = 0;
		//List<string> XL = new List<string> { "-", "-", "-", "-", "-" };
		//XL[PX] = "0";
		//Console.WriteLine("\n" + string.Join(" ", XL));
		//while (true)
		//{
		//var Key = ReadKey();
		//if (Key.Key == ConsoleKey.D)
		//{
		//	PX = PX + 1;
		//	PXP = PX - 1;
		//	XL[PXP] = "-";
		//	XL[PX] = "0";
		//	Console.WriteLine("\n" + string.Join(" ", XL));
		//}
		//}
		//}
	}
}