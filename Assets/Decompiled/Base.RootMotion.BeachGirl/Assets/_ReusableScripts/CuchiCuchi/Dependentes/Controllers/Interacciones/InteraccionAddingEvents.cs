using System;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones
{
	public interface InteraccionAddingEvents
	{
		event Action<Interaccion, IInteraccionesDeCharacter> addedTo;

		event Action<Interaccion, IInteraccionesDeCharacter> removingFrom;

		event Action<Interaccion, IInteraccionesDeCharacter> removedFrom;

		void AddedTo(IInteraccionesDeCharacter interaccionesDeCharacter);

		void RemovingFrom(IInteraccionesDeCharacter interaccionesDeCharacter);

		void RemovedFrom(IInteraccionesDeCharacter interaccionesDeCharacter);
	}
}
