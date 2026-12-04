namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer
{
	public interface IUserDeSystema
	{
		int instanceID { get; }

		bool enabled { get; set; }
	}
	public interface IUserDeSystema<TSystema> : IUserDeSystema
	{
		void Scheduling(TSystema system, bool firstSchedulingForUser);

		void Completed(TSystema system);
	}
}
