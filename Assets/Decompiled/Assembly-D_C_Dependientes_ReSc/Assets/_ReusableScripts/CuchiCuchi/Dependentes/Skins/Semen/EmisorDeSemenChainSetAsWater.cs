using System.Collections.Generic;
using Assets.Base.Tiempo.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.Semens;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Particulas.Skins;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Sonidos;
using Assets._ReusableScripts.Sonidos.Singletones;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Skins.Semen
{
	[RequireComponent(typeof(EmisorDeSemenChain))]
	public class EmisorDeSemenChainSetAsWater : CustomMonobehaviour
	{
		[SerializeField]
		private bool m_reducirLifeTimeRandom;

		private EmisorDeSemenChain m_emisor;

		private static List<BodyPartEnum> m_impactadasTEmp = new List<BodyPartEnum>();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_emisor = GetComponent<EmisorDeSemenChain>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_emisor.onChainCreated += M_emisor_onChainCreated;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_emisor != null)
			{
				m_emisor.onChainCreated -= M_emisor_onChainCreated;
			}
		}

		private void M_emisor_onChainCreated(SemenChain arg1, EmisorDeSemenChain arg2)
		{
			for (int i = 0; i < arg1.semenPuntos.Count; i++)
			{
				SemenPunto semenPunto = arg1.semenPuntos[i];
				SonidoProductor sonidoProductor = semenPunto.gameObject.AddComponent<SonidoProductor>();
				semenPunto.gameObject.AddComponent<DestroyGameObjectAfterTiempoDeJuego>().duration = 3600f;
				sonidoProductor.textura = TexturaDeObjetoSonoro.liquido;
				sonidoProductor.forma = FormaDeObjetoSonoro.circular;
				semenPunto.SetTipo(TipoDeSemen.water);
				semenPunto.onBinding += OnBindingHandler;
				semenPunto.reduceScaleByLifeTime = true;
				if (m_reducirLifeTimeRandom && Random.value > 0.5f)
				{
					semenPunto.duracionModificador.ObtenerModificadorNotNull(this).valor.valor = Random.value.InPow(3f);
				}
			}
		}

		private static void OnBindingHandler(Collision collision, Collider other, SemenPunto.OnBindingEventArgs args, SemenPunto sender)
		{
			args.AbortV2(IgnorarColliderPhysics: false, IgnorarColliderScript: true);
			float magnitude = collision.relativeVelocity.magnitude;
			ReproductorDeSonidosUnaVezGenerico reproductor = Singleton<ReproductorDeSonidosDeWaterDrops>.instance.reproductor;
			if (reproductor.EnRangoMinimo(magnitude) && collision.contactCount > 0)
			{
				SonidoProductor component = sender.GetComponent<SonidoProductor>();
				reproductor.RegistrarPedido(component, collision.GetContact(0).point, magnitude);
			}
			if (!(Random.value > 0.95f))
			{
				return;
			}
			HitSkinBasica hitSkinBasica = HitSkinBasica.ObtenerSkinDeCollider(other);
			if (!(hitSkinBasica != null))
			{
				return;
			}
			Vector3 metrosPorSegundo = sender.stepVelocity.metrosPorSegundo;
			if (!(metrosPorSegundo.sqrMagnitude > 0.0001f))
			{
				return;
			}
			Vector3 position = sender.body.transform.position;
			try
			{
				if (!hitSkinBasica.TryCalcularPartesImpactadasDeCollision(collision, other, out var _, m_impactadasTEmp, metrosPorSegundo, position) || m_impactadasTEmp.Count <= 0)
				{
					return;
				}
				SkinSensibleASemen component2 = hitSkinBasica.GetComponent<SkinSensibleASemen>();
				if (component2 != null && sender.ownerPene != null)
				{
					component2.RegistrarContacto(sender.ownerPene, TipoDeSemen.water, position, -metrosPorSegundo, metrosPorSegundo, m_impactadasTEmp);
				}
				CharAi componentEnRoot = hitSkinBasica.GetComponentEnRoot<CharAi>();
				if (componentEnRoot != null)
				{
					int cantidadARegistrar = Mathf.CeilToInt(20f / (float)m_impactadasTEmp.Count);
					for (int i = 0; i < m_impactadasTEmp.Count; i++)
					{
						BodyPartEnum parte = m_impactadasTEmp[i];
						Side side = hitSkinBasica.side;
						Side side2 = ((side != Side.none) ? side : parte.ParseASide());
						ParteDelCuerpoHumano parte2 = parte.ParseAParteHumana();
						componentEnRoot.RegistrarSemenSobreTemporal(parte2, TipoDeSemen.semen, side2, cantidadARegistrar);
					}
				}
			}
			finally
			{
				m_impactadasTEmp.Clear();
			}
		}
	}
}
