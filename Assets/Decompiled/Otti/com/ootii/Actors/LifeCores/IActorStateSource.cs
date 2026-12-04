namespace com.ootii.Actors.LifeCores
{
	public interface IActorStateSource
	{
		bool StateExists(string rName);

		void RemoveState(string rName);

		int GetStateValue(string rName);

		void SetStateValue(string rName, int rValue);
	}
}
