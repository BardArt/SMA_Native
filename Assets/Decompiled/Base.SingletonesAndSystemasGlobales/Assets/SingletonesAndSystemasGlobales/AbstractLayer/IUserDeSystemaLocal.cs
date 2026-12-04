namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer
{
	public interface IUserDeSystemaLocal : IUserDeSystema
	{
		void OnSystemaDisabled();

		void OnSystemaReEnabled();

		void OnSystemaDestroyed();
	}
	public interface IUserDeSystemaLocal<TSystema> : IUserDeSystema<TSystema>, IUserDeSystema, IUserDeSystemaLocal
	{
	}
}
