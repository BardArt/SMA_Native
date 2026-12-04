using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Estimulos
{
	public abstract class SiendoVistoPorCharacter<T_EstimulanteCharacter, T_Estimulado> : ViendoOSiendoVisto<T_EstimulanteCharacter, T_Estimulado> where T_EstimulanteCharacter : AnimatorCharacter where T_Estimulado : MonoBehaviour, IViendoOSiendoVistoUser
	{
		private Dictionary<T_EstimulanteCharacter, int> m_parteDeCharacter = new Dictionary<T_EstimulanteCharacter, int>();

		private Dictionary<T_EstimulanteCharacter, int> m_sideDeCharacter = new Dictionary<T_EstimulanteCharacter, int>();

		private Dictionary<T_EstimulanteCharacter, Vector3> m_puntoVisualDeCharacter = new Dictionary<T_EstimulanteCharacter, Vector3>();

		private Dictionary<T_EstimulanteCharacter, Vector3> m_direccionVisualDeCharacter = new Dictionary<T_EstimulanteCharacter, Vector3>();

		private Dictionary<T_EstimulanteCharacter, RaycastHit> m_HitDeCharacter = new Dictionary<T_EstimulanteCharacter, RaycastHit>();

		private Dictionary<T_EstimulanteCharacter, HitSkinBasica> m_SkinVistaDeCharacter = new Dictionary<T_EstimulanteCharacter, HitSkinBasica>();

		[SerializeField]
		private float m_precision;

		protected SiendoVistoPorCharacter(HistorialDeCollidersEnRadius historial, T_Estimulado estimulado, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado, LayerMask checkMask, float precision)
			: base(historial, estimulado, PrioridadesDeObjetoEstimulado, checkMask)
		{
			m_precision = precision;
		}

		protected sealed override bool EstimulanteEsValido(T_EstimulanteCharacter estimulante)
		{
			if (!BodyPartEnumHelpler.ViendoParametros(estimulante, out var puntoVisualDeCharacter, out var direccionVisualDeCharacter))
			{
				return false;
			}
			int layer = BodyPartEnumHelpler.ViendoSkinLayer();
			RaycastHit hit;
			HitSkinBasica hitSkinBasica = BodyPartEnumHelpler.ViendoSkin(puntoVisualDeCharacter, direccionVisualDeCharacter, out hit, m_pedido.radius, layer, base.estimulado.scala, m_precision);
			if (hitSkinBasica == null)
			{
				return false;
			}
			if (hitSkinBasica.requiereBodyPartEnumCalculo.HasValue)
			{
				m_parteDeCharacter.Add(estimulante, (int)hitSkinBasica.requiereBodyPartEnumCalculo.Value.ParseAParteHumana());
				m_sideDeCharacter.Add(estimulante, (int)hitSkinBasica.side);
				m_puntoVisualDeCharacter.Add(estimulante, puntoVisualDeCharacter);
				m_direccionVisualDeCharacter.Add(estimulante, direccionVisualDeCharacter);
				m_HitDeCharacter.Add(estimulante, hit);
				m_SkinVistaDeCharacter.Add(estimulante, hitSkinBasica);
				return true;
			}
			HitSkin hitSkin = hitSkinBasica as HitSkin;
			if (hitSkin == null)
			{
				return false;
			}
			if (!Singleton<FemaleHeroBodyPartHitCalculador>.instance.CalcularParteImpactada(hitSkin.hitParte, hit, out var result))
			{
				return false;
			}
			m_parteDeCharacter.Add(estimulante, (int)result.ParseAParteHumana());
			m_sideDeCharacter.Add(estimulante, (int)hitSkinBasica.side);
			m_puntoVisualDeCharacter.Add(estimulante, puntoVisualDeCharacter);
			m_direccionVisualDeCharacter.Add(estimulante, direccionVisualDeCharacter);
			m_HitDeCharacter.Add(estimulante, hit);
			m_SkinVistaDeCharacter.Add(estimulante, hitSkin);
			return true;
		}

		protected sealed override void PoblarEstimuloDeEstimulante(T_EstimulanteCharacter estimulante, EstimuloVisual emptyEstimulo)
		{
			bool enRango = true;
			if (BodyPartEnumHelpler.ViendoParametros(estimulante, out var puntoVisualDeCharacter, out var _))
			{
				enRango = puntoVisualDeCharacter.EnCono(m_pedido.puntoVisual, m_pedido.direccionVisual, m_pedido.maxAngleDeVision, m_pedido.radius) || puntoVisualDeCharacter.EnRadius(m_pedido.puntoVisual, m_pedido.radiusIgnorandoCono);
			}
			RaycastHit raycastHit = m_HitDeCharacter[estimulante];
			EstimuloVisual.PoblarEstimuloDeObservador(emptyEstimulo, base.prioridadesDeObjetoEstimulado, enRango, estimulante, null, base.estimulado, m_SkinVistaDeCharacter[estimulante].boneTarget, m_puntoVisualDeCharacter[estimulante], m_direccionVisualDeCharacter[estimulante], raycastHit.normal, raycastHit.point, ObtenerPartesPrincipalAEstimulo(estimulante, emptyEstimulo), (Side)m_sideDeCharacter[estimulante], ObtenerTipoDeEstimulo(estimulante, emptyEstimulo));
			emptyEstimulo.SetTipoDeEstimuloVisual(TipoDeEstimuloVisual.normal);
		}

		protected sealed override DireccionDeEstimulo ObtenerTipoDeEstimulo(T_EstimulanteCharacter estimulante, EstimuloVisual estimulo)
		{
			return DireccionDeEstimulo.recibida;
		}

		protected sealed override ParteDelCuerpoHumano ObtenerPartesPrincipalAEstimulo(T_EstimulanteCharacter estimulante, EstimuloVisual estimulo)
		{
			return (ParteDelCuerpoHumano)m_parteDeCharacter[estimulante];
		}

		protected sealed override void CargarPartesAEstimulo(T_EstimulanteCharacter estimulante, EstimuloVisual estimulo)
		{
		}

		protected sealed override void FinallyUpdated()
		{
			base.FinallyUpdated();
			m_parteDeCharacter.Clear();
			m_sideDeCharacter.Clear();
			m_puntoVisualDeCharacter.Clear();
			m_direccionVisualDeCharacter.Clear();
			m_HitDeCharacter.Clear();
			m_SkinVistaDeCharacter.Clear();
		}
	}
}
