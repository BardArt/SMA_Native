using System.Collections.Generic;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public interface IHistorialColisiones<TCollision> : IHistorialColisionesEventos where TCollision : ColisionBasicaV2
	{
		int lastStateCount { get; }

		void InLastStateGetBy<T>(IList<T> result, bool buscarEnPadres = true, bool buscarEnRigids = false, IList<TCollision> resultCollision = null);
	}
}
