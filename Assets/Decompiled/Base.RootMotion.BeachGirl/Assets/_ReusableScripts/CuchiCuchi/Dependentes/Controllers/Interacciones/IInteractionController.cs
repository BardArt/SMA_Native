using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using RootMotion.FinalIK;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones
{
	public interface IInteractionController
	{
		bool TryGetFreeNotLockedHand(out Side handSide, out FullBodyBipedEffector handEffector);

		bool AreBothHandsFree();

		bool IsLHandsFree();

		bool IsRHandsFree();

		[Obsolete("", true)]
		bool IsFijaPorAnimacionEnLayers(FullBodyBipedEffector fullBodyBipedEffector, int layerMinimo, int layerMaximo = int.MaxValue, bool OApoyando = true);

		bool IsFijaPorAnimacionEnLayers(FullBodyBipedEffector fullBodyBipedEffector, IKLayerFlag paraFlags, bool OApoyando = true);

		bool PuedeTrasladarse(FullBodyBipedEffector fullBodyBipedEffector);

		bool PuedeApoyarse(FullBodyBipedEffector fullBodyBipedEffector, bool esExtencion);

		[Obsolete("", true)]
		bool InteractuandoEnLayers(FullBodyBipedEffector fullBodyBipedEffector, int layerMinimo, int layerMaximo = int.MaxValue);

		bool InteractuandoEnLayers(FullBodyBipedEffector fullBodyBipedEffector, IKLayerFlag paraFlags);

		void ObtenerEjecutandose(FullBodyBipedEffector fullBodyBipedEffector, int layer, IList<IInteractionOrden> result);

		bool InteractuarTodos(InteraccionEstado estado, bool terminarDeInmediato, InteractionCallBackHandler justBeforeEjecucionCallBack = null);

		bool AlgunaEstaInteractuando(InteraccionInfo datos, int layer);

		[Obsolete("Usar el detener de la interaccion")]
		void DetenerInteracciones(InteraccionInfo info, int layer);
	}
}
