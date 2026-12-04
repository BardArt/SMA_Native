using System;
using Assets._ReusableScripts.Controllers;

namespace Assets._ReusableScripts
{
	public interface IControladorDirecto : IComponentStartable
	{
		event Action<ControllerMultipleDirectoModificableDeUnSoloFloat> updating;

		event Action<ControllerMultipleDirectoModificableDeUnSoloFloat> updated;

		int IndexDeKey(string key);

		ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ObtenerOrdenesDeID(string id, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden tipo);

		ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ObtenerOrdenesDeID(int index, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden tipo);

		ControllerMultipleDirectoModificableDeUnSoloFloat.Valor ObtenerValorActual(string id);

		ControllerMultipleDirectoModificableDeUnSoloFloat.Valor ObtenerValorActual(int index);
	}
}
