using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Estimulos
{
	public abstract class ViendoOSiendoVisto<T_Estimulante, T_Estimulado> : EstimuledBy<EstimuloVisual, T_Estimulante, T_Estimulado>, HistorialDeCollidersEnRadius.IListiner where T_Estimulante : Component where T_Estimulado : MonoBehaviour, IViendoOSiendoVistoUser
	{
		public class Pedido : HistorialDeCollidersEnRadius.Pedido
		{
			public Vector3 puntoVisual;

			public Vector3 direccionVisual;

			public float maxAngleDeVision;

			public float radiusIgnorandoCono;

			public bool descartarSiEstaFueraDeRango;
		}

		protected Pedido m_pedido;

		protected LayerMask m_checkMask;

		protected HistorialDeCollidersEnRadius m_historial;

		private HistorialDeCollidersEnRadius.Resultado.PredicateConScore m_predicate;

		private List<Collider> m_temp = new List<Collider>();

		private HashSet<T_Estimulante> m_filtradorTemp = new HashSet<T_Estimulante>();

		protected Dictionary<T_Estimulante, Collider> m_ColliderDeEstimulante = new Dictionary<T_Estimulante, Collider>();

		protected abstract bool buscandoTriggers { get; }

		protected abstract bool buscandoColliders { get; }

		protected abstract bool descartarSiEstaFueraDeRango { get; }

		protected abstract float maxDistanceMod { get; }

		protected abstract float distanceIgnorandoAngleMod { get; }

		protected abstract float maxAngleMod { get; }

		public Pedido currentPedido => m_pedido;

		protected sealed override bool clearBeforeUpdating => true;

		protected sealed override bool soloUnCalculoPorFrame => true;

		protected sealed override float maxTimeWaitingAsyncUpdate => 3f;

		protected sealed override bool syncUpdate => false;

		HistorialDeCollidersEnRadius.Pedido HistorialDeCollidersEnRadius.IListiner.pedido => m_pedido;

		protected ViendoOSiendoVisto(HistorialDeCollidersEnRadius historial, T_Estimulado estimulado, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado, LayerMask checkMask)
			: base(estimulado, PrioridadesDeObjetoEstimulado)
		{
			m_checkMask = checkMask;
			m_historial = historial;
			m_pedido = new Pedido();
			m_predicate = Filtrador;
		}

		private bool Filtrador(Collider collider, out float score)
		{
			if (!m_checkMask.Contains(collider.gameObject.layer))
			{
				score = float.MinValue;
				return false;
			}
			Vector3 posicion = collider.ClosestPointOnBounds(m_pedido.puntoVisual);
			if (posicion.EnCono(m_pedido.puntoVisual, m_pedido.direccionVisual, m_pedido.maxAngleDeVision, out var modAngle, out var modDistance, m_pedido.radius))
			{
				score = modAngle * 0.75f + modDistance * 0.25f;
				return true;
			}
			if (posicion.EnRadius(m_pedido.puntoVisual, m_pedido.radiusIgnorandoCono, out var modDistance2))
			{
				score = modDistance2 * 0.1f;
				return true;
			}
			score = float.MinValue;
			return !descartarSiEstaFueraDeRango;
		}

		protected sealed override bool AsyncUpdating()
		{
			if ((bool)m_historial && m_historial.isActiveAndEnabled)
			{
				if (m_historial.ContainsListiner(this))
				{
					return false;
				}
				ActualizarPedido();
				m_historial.RegisterListinerForNextUpdate(this);
				return true;
			}
			return false;
		}

		protected sealed override bool OnUpdating()
		{
			if (base.OnUpdating())
			{
				return m_historial.lastResultado.Count > 0;
			}
			return false;
		}

		protected virtual T_Estimulante GetEstimulanteFromColliderInVision(Collider collider)
		{
			return collider.GetComponentInParent<T_Estimulante>();
		}

		protected sealed override void LoadEstimulantes(List<T_Estimulante> resultado)
		{
			try
			{
				m_historial.lastResultado.ObtenerCollidersSortPorScoreDESC(m_predicate, m_temp, buscandoColliders, buscandoTriggers);
				for (int i = 0; i < m_temp.Count; i++)
				{
					Collider collider = m_temp[i];
					T_Estimulante estimulanteFromColliderInVision = GetEstimulanteFromColliderInVision(collider);
					if (!(estimulanteFromColliderInVision == null) && m_filtradorTemp.Add(estimulanteFromColliderInVision))
					{
						m_ColliderDeEstimulante.Add(estimulanteFromColliderInVision, collider);
						resultado.Add(estimulanteFromColliderInVision);
					}
				}
			}
			finally
			{
				m_filtradorTemp.Clear();
				m_temp.Clear();
			}
		}

		protected sealed override bool EstimulanteCargadoEsValido(T_Estimulante estimulante, int index)
		{
			MonoBehaviour monoBehaviour = estimulante as MonoBehaviour;
			if (monoBehaviour != null && !monoBehaviour.isActiveAndEnabled)
			{
				return false;
			}
			if (EstimulanteEsValido(estimulante))
			{
				return true;
			}
			m_ColliderDeEstimulante.Remove(estimulante);
			return false;
		}

		protected sealed override void OnEstimulanteDuplicado(T_Estimulante estimulante, int index)
		{
		}

		protected sealed override void OnEstimulanteIgnorado(T_Estimulante estimulante)
		{
		}

		protected sealed override void OnUpdated()
		{
			base.OnUpdated();
		}

		protected override void FinallyUpdated()
		{
			m_ColliderDeEstimulante.Clear();
		}

		protected abstract bool EstimulanteEsValido(T_Estimulante estimulante);

		protected abstract ParteDelCuerpoHumano ObtenerPartesPrincipalAEstimulo(T_Estimulante estimulante, EstimuloVisual estimulo);

		protected abstract void CargarPartesAEstimulo(T_Estimulante estimulante, EstimuloVisual estimulo);

		protected abstract DireccionDeEstimulo ObtenerTipoDeEstimulo(T_Estimulante estimulante, EstimuloVisual estimulo);

		private void CalcularDistancia(out float distancia, out Vector3 puntoVisual, out Vector3 direccionVisual)
		{
			if (base.estimulado.camara != null)
			{
				puntoVisual = base.estimulado.camara.position;
				direccionVisual = base.estimulado.camara.forward;
				distancia = base.estimulado.maxDistance;
				return;
			}
			Vector3 ojoDerechoPosicion = base.estimulado.ojoDerechoPosicion;
			Vector3 ojoIzqierdoPosicion = base.estimulado.ojoIzqierdoPosicion;
			Vector3 ojoDerechoDireccion = base.estimulado.ojoDerechoDireccion;
			Vector3 ojoIzqierdoDireccion = base.estimulado.ojoIzqierdoDireccion;
			puntoVisual = ojoDerechoPosicion + ojoIzqierdoPosicion;
			puntoVisual /= 2f;
			direccionVisual = ojoDerechoDireccion + ojoIzqierdoDireccion;
			direccionVisual = direccionVisual.normalized;
			if (Vector3.Angle(ojoDerechoDireccion, ojoIzqierdoDireccion) > 2f && Math3d.ClosestPointsOnTwoLines(out var closestPointLine, out var closestPointLine2, ojoDerechoPosicion, ojoDerechoDireccion, ojoIzqierdoPosicion, ojoIzqierdoDireccion))
			{
				Vector3 vector = closestPointLine + closestPointLine2;
				vector /= 2f;
				distancia = Mathf.Clamp((vector - puntoVisual).magnitude * 1.05f, 0f, base.estimulado.maxDistance * maxDistanceMod);
			}
			else
			{
				distancia = base.estimulado.maxDistance * maxDistanceMod;
			}
		}

		private void ActualizarPedido()
		{
			CalcularDistancia(out var distancia, out var puntoVisual, out var direccionVisual);
			m_pedido.incluirTriggers = false;
			m_pedido.layerMask = m_checkMask;
			m_pedido.radius = distancia;
			m_pedido.puntoVisual = puntoVisual;
			m_pedido.direccionVisual = direccionVisual;
			m_pedido.maxAngleDeVision = base.estimulado.maxAngleDeVision * maxAngleMod;
			m_pedido.radiusIgnorandoCono = Mathf.Min(distancia * 0.99f, base.estimulado.maxDistanceIgnorandoAngulo * distanceIgnorandoAngleMod);
			m_pedido.descartarSiEstaFueraDeRango = descartarSiEstaFueraDeRango;
			if (buscandoTriggers)
			{
				m_pedido.incluirTriggers = true;
			}
		}

		protected sealed override void Cleared()
		{
		}

		protected sealed override bool Clearing()
		{
			return true;
		}

		void HistorialDeCollidersEnRadius.IListiner.HistorialUpdated(HistorialDeCollidersEnRadius.Resultado resultado)
		{
			DoUpdate();
		}
	}
}
