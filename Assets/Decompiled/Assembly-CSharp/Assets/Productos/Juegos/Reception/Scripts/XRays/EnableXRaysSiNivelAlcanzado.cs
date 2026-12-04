using System;
using System.Collections;
using Assets.Productos.Juegos.Reception.Scripts.Genetica.Eventos;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.XRays;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.XRays
{
	[Obsolete("", true)]
	[RequireComponent(typeof(XRaysParaFemaleCharacter))]
	public class EnableXRaysSiNivelAlcanzado : CustomMonobehaviour
	{
		public float nivelParaBoca = 999f;

		public float nivelParaPelvis = 999f;

		[ReadOnlyUI]
		[SerializeField]
		private ModificadorDeBool m_nivelBocaAlzanzado;

		[ReadOnlyUI]
		[SerializeField]
		private ModificadorDeBool m_nivelPelvisAlzanzado;

		private XRaysParaFemaleCharacter m_XRaysParaFemaleCharacter;

		private CoroutineCapsule m_checker;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_XRaysParaFemaleCharacter = GetComponent<XRaysParaFemaleCharacter>();
			m_checker = new CoroutineCapsule(CheckRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_nivelBocaAlzanzado = m_XRaysParaFemaleCharacter.canShowBocaAND.ObtenerModificadorNotNull(this);
			m_nivelPelvisAlzanzado = m_XRaysParaFemaleCharacter.canShowPelvisAND.ObtenerModificadorNotNull(this);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_nivelPelvisAlzanzado?.TryRemoverDeOwner();
			m_nivelBocaAlzanzado?.TryRemoverDeOwner();
		}

		private IEnumerator CheckRutine()
		{
			yield return new WaitForSeconds(UnityEngine.Random.value * 3f);
			WaitForSeconds w = new WaitForSeconds(33f);
			while (true)
			{
				if (!Singleton<PiscinasDeEventosDeEntrevista>.IsInScene)
				{
					m_nivelPelvisAlzanzado.valor.valor = m_nivelBocaAlzanzado.valor.valor = true;
				}
				else
				{
					float num = Singleton<PiscinasDeEventosDeEntrevista>.instance.GetNivelIgnorandoInicial();
					if (num >= nivelParaBoca)
					{
						m_nivelBocaAlzanzado.valor.valor = true;
					}
					else
					{
						m_nivelBocaAlzanzado.valor.valor = false;
					}
					if (num >= nivelParaPelvis)
					{
						m_nivelPelvisAlzanzado.valor.valor = true;
					}
					else
					{
						m_nivelPelvisAlzanzado.valor.valor = false;
					}
				}
				yield return w;
			}
		}
	}
}
