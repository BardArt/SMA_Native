using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous.Activables
{
	public interface IActivableAndOr
	{
		bool currentEstado { get; }

		ActivableMode mode { get; }

		bool isBinded { get; }

		event IActivableAndEventHandler<IActivableAndOr> onBinded;

		ModificadorDeBool ObtenerActivableModNotNull(Object obj);

		ModificadorDeBool ObtenerActivableModNotNull(string id);
	}
}
