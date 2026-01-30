using Chest;
public class Program
{
	public static void Main()
	{
		TreasureChest chest = new TreasureChest();
		chest.GetAmountOfGold();
		chest.AddGold(100);
		chest.GetAmountOfGold();
		chest.RemoveGold(25);
		chest.GetAmountOfGold();
		chest.RemoveGold(76);
		chest.GetAmountOfGold();
		chest.Lock();
		chest.AddGold(100);
		chest.RemoveGold(25);
		chest.GetAmountOfGold();
		chest.Unlock();
		chest.GetAmountOfGold();
	}
}