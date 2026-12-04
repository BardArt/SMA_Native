using System;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public interface IHistorialColisionesEventos
	{
		event Action<ColisionBasicaV2> collisionEnterBase;

		event Action<ColisionBasicaV2> collisionStayBase;

		event Action<ColisionBasicaV2> collisionExitBase;
	}
}
