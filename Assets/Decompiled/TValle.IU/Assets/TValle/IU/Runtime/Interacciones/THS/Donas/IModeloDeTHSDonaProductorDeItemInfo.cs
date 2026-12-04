using System.Collections.Generic;

namespace Assets.TValle.IU.Runtime.Interacciones.THS.Donas
{
	public interface IModeloDeTHSDonaProductorDeItemInfo
	{
		int count { get; }

		List<THSDonaController.RadialItemData> ObtenerModelos(out THSDonaController.OnEventoSimpleHandler onShowed, out THSDonaController.OnEventoSimpleHandler onClosed, out THSDonaController.OnEventoSimpleHandler onAceptar, out THSDonaController.OnEventoSimpleHandler onGoBack, LoaderDeTHSDona caller);
	}
}
