namespace Assets
{
	public interface IBufferDeMaxValueListiner
	{
		string name { get; }

		void OnEnqueue();

		bool OnMaxValue();
	}
}
