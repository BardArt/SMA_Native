using Assets.Base.Tiempo.Runtime;
using Assets.TValle.BeachGirl.Runtime.Semens;
using Assets._ReusableScripts.CuchiCuchi.Skins.Semen;
using Assets._ReusableScripts.Sonidos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Skins.Semen
{
	[RequireComponent(typeof(EmisorDeSemenChain))]
	public class EmisorDeSemenChainSetAsLube : CustomMonobehaviour
	{
		private EmisorDeSemenChain m_emisor;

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
				semenPunto.gameObject.AddComponent<SemenPuntoCollisionContraSkin>().bindProc = 1f;
				semenPunto.reduceScaleByLifeTime = true;
				semenPunto.SetTipo(TipoDeSemen.lubricante);
			}
		}
	}
}
