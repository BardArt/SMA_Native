using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Estimulos
{
	public abstract class ViendoA<T_Estimulante, T_Estimulado> : ViendoOSiendoVisto<T_Estimulante, T_Estimulado>, IViendoA where T_Estimulante : Component where T_Estimulado : MonoBehaviour, IViendoOSiendoVistoUser
	{
		protected ViendoA(HistorialDeCollidersEnRadius historial, T_Estimulado estimulado, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado, LayerMask checkMask)
			: base(historial, estimulado, PrioridadesDeObjetoEstimulado, checkMask)
		{
		}

		protected sealed override void PoblarEstimuloDeEstimulante(T_Estimulante estimulante, EstimuloVisual emptyEstimulo)
		{
			emptyEstimulo.tipoDeEstimulo = TipoDeEstimulo.visual;
			Collider collider = m_ColliderDeEstimulante[estimulante];
			Transform transformEstimulante = ObtenerTransformEstimulanteDeCollider(estimulante, collider);
			emptyEstimulo.DefinirReferencias(base.estimulado, base.prioridadesDeObjetoEstimulado, estimulante, transformEstimulante, null);
			emptyEstimulo.side = Side.none;
			if ((bool)base.estimulado.camara)
			{
				emptyEstimulo.DefinirTransformEstimuladoYVectoresDeEstimuloVisual(base.estimulado.cabeza, emptyEstimulo.transformEstimulante, -m_pedido.direccionVisual, collider.ClosestPointOnBounds(m_pedido.puntoVisual), m_pedido.puntoVisual, base.estimulado.camara);
			}
			else
			{
				emptyEstimulo.DefinirTransformEstimuladoYVectoresDeEstimuloVisual(base.estimulado.ojoIzqierdo, emptyEstimulo.transformEstimulante, -m_pedido.direccionVisual, collider.ClosestPointOnBounds(m_pedido.puntoVisual), m_pedido.puntoVisual, base.estimulado.ojoDerecho);
			}
			emptyEstimulo.tipo = ObtenerTipoDeEstimulo(estimulante, emptyEstimulo);
			emptyEstimulo.AddParteEstimulada(ObtenerPartesPrincipalAEstimulo(estimulante, emptyEstimulo));
			CargarPartesAEstimulo(estimulante, emptyEstimulo);
		}

		protected virtual Transform ObtenerTransformEstimulanteDeCollider(T_Estimulante estimulante, Collider collider)
		{
			return collider.transform;
		}

		protected sealed override DireccionDeEstimulo ObtenerTipoDeEstimulo(T_Estimulante estimulante, EstimuloVisual estimulo)
		{
			return DireccionDeEstimulo.dada;
		}

		protected abstract ParteQuePuedeEstimular GetParteEstimulante(ICharacter estimulante, EstimuloVisual estimulo);

		protected sealed override void FinallyUpdated()
		{
			base.FinallyUpdated();
		}

		public bool ContieneEstimuloVisual<T_estimulo>(ICharacter estimulante, out T_estimulo estimulo, out ParteQuePuedeEstimular estimulanteParte) where T_estimulo : EstimuloVisual
		{
			if (!ContieneEstimuloV3<T_estimulo>(estimulante, out estimulo))
			{
				estimulanteParte = ParteQuePuedeEstimular.None;
				return false;
			}
			estimulanteParte = GetParteEstimulante(estimulante, estimulo);
			return true;
		}
	}
}
