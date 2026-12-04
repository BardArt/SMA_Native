using System;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public interface IBasicUser<TColision, TData> where TColision : ColisionBasicaV2
	{
		event Action<object> onDisabled;

		bool PoblarColision(TColision fromPool, TData data);
	}
}
