using System;
using System.Collections.Generic;
using System.Text;

namespace Chest
{
	public class TreasureChest
	{
		private int AmountOfGold { get; set; } = 0;
		private bool Locked { get; set; } = false;
		public void AddGold(int amount)
		{
			if (!Locked)
			{
				AmountOfGold += amount;
				Console.WriteLine($"Gold added: {amount}");
			}
			else
			{
				Console.WriteLine("This chest is locked");
			}
		}
		public void RemoveGold(int amount)
		{
			if (!Locked)
			{
				if (AmountOfGold - amount < 0)
				{
					Console.WriteLine("Cannot remove more gold than is in chest.");
				}
				else
				{
					AmountOfGold -= amount;
					Console.WriteLine($"Gold removed: {amount}");
				}
			}
			else
			{
				Console.WriteLine("This chest is locked");
			}
		}
		public void GetAmountOfGold()
		{
			if (!Locked)
			{
				Console.WriteLine($"Current gold: {AmountOfGold}");
			}
			else
			{
				Console.WriteLine("This chest is locked");
			}
		}
		public void Lock()
		{
			Locked = true;
		}
		public void Unlock()
		{
			Locked = false;
		}
	}
}
