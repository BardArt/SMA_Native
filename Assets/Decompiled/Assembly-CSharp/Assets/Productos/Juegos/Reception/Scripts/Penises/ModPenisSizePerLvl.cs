using System;
using System.Collections;
using Assets.Productos.Juegos.Reception.Scripts.Genetica.Eventos;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.Penes;
using Assets._ReusableScripts.CuchiCuchi;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Penises
{
	[Obsolete("ya nivel no da tamaño de pene", true)]
	public class ModPenisSizePerLvl : CustomMonobehaviour
	{
		public float lvlInterval = 0.1f;

		public float modPerLvlAmount = 0.006065f;

		[ReadOnlyUI]
		[SerializeField]
		private ModificadorDeFloat m_largoMod;

		private CoroutineCapsule m_checker;

		private PeneSizeModificable m_PeneSizeModificable;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_checker = new CoroutineCapsule(CheckRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (m_PeneSizeModificable == null)
			{
				m_PeneSizeModificable = this.GetComponentEnRoot<Penis>(includeInactive: true)?.GetComponent<PeneSizeModificable>();
				if (m_PeneSizeModificable == null)
				{
					yield return null;
				}
			}
			m_largoMod = m_PeneSizeModificable.sizeModificable.ObtenerModificadorNotNull(this);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared && m_PeneSizeModificable != null)
			{
				m_largoMod = m_PeneSizeModificable.sizeModificable.ObtenerModificadorNotNull(this);
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_largoMod?.TryRemoverDeOwner();
		}

		private IEnumerator CheckRutine()
		{
			yield return new WaitForSeconds(UnityEngine.Random.value * 3f);
			WaitForSeconds w = new WaitForSeconds(33f);
			while (true)
			{
				if (m_largoMod != null)
				{
					if (!Singleton<PiscinasDeEventosDeEntrevista>.IsInScene)
					{
						m_largoMod.valor.valor = 1f;
					}
					else
					{
						float num = ((float)Singleton<PiscinasDeEventosDeEntrevista>.instance.GetNivelIgnorandoInicial() - 1f) / lvlInterval;
						m_largoMod.valor.valor = 1f + num * modPerLvlAmount;
					}
				}
				yield return w;
			}
		}
	}
}
