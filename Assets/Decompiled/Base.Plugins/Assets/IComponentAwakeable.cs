namespace Assets
{
	public interface IComponentAwakeable
	{
		bool isAwaken { get; }

		void ManualAwake();
	}
}
