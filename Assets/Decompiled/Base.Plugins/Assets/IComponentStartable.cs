namespace Assets
{
	public interface IComponentStartable
	{
		bool isStared { get; }

		event CustomMonobehaviourEventHandler staring;

		event CustomMonobehaviourEventHandler justStared;

		event CustomMonobehaviourEventHandler stared;

		void ManualStart();
	}
}
