namespace Assets.Base.BeachGirl.Mapas
{
	public interface IPenisBoneMap
	{
		string penisRoot { get; }

		string penisBase { get; }

		string penisTip { get; }

		string GetNameOfIndex(int index);
	}
}
