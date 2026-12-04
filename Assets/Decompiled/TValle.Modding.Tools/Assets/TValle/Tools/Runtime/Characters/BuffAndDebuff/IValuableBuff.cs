namespace Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff
{
	public interface IValuableBuff<T> where T : struct
	{
		T buffValue { get; }
	}
}
