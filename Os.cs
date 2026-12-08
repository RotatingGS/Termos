using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Termos
{
	public class Program
	{
		public static void Main(string[] args)
		{
			Console.ForegroundColor = ConsoleColor.Green;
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
				Game();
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

			Console.WriteLine("\nTime: Whats the time");
			Input();
		}
		public static void Time()
		{
			var TimeS = DateTime.Now;
			Console.WriteLine(TimeS.ToString("\nHH:mm \n"));
			Input();
		}
		public static void Game()
		{
			var PXP = 0;
			var PX = 0;
			List<string> XL = new List<string> { "-", "-", "-", "-", "-" };
			XL[PX] = "0";
			Console.WriteLine("\n" + string.Join(" ", XL));
			while (true)
			{
				var Key = Console.ReadKey();
				if (Key.Key == ConsoleKey.D)
				{
					i
					PX = PX + 1;
					PXP = PX - 1;
					XL[PXP] = "-";
					XL[PX] = "0";
					Console.WriteLine("\n" + string.Join(" ", XL));
				}
			}
		}
	}
}