namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer
{
	public interface ISystemaConUsers
	{
		string name { get; }

		bool existe { get; }

		void AddUser(IUserDeSystema user);

		void RemoveUser(IUserDeSystema user);
	}
}
