using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.Penes;
using Assets._ReusableScripts.CuchiCuchi;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Penises
{
	public class ModPenisSizePorCheats : CustomMonobehaviour
	{
		[ReadOnlyUI]
		[SerializeField]
		private ModificadorDeFloat m_largoMod;

		[ReadOnlyUI]
		[SerializeField]
		private ModificadorDeFloat m_anchoModMod;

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
			m_anchoModMod = m_PeneSizeModificable.anchoModModificable.ObtenerModificadorNotNull(this);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared && m_PeneSizeModificable != null)
			{
				m_largoMod = m_PeneSizeModificable.sizeModificable.ObtenerModificadorNotNull(this);
				m_anchoModMod = m_PeneSizeModificable.anchoModModificable.ObtenerModificadorNotNull(this);
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_largoMod?.TryRemoverDeOwner();
			m_anchoModMod?.TryRemoverDeOwner();
		}

		private IEnumerator CheckRutine()
		{
			yield return new WaitForSeconds(Random.value);
			WaitForSeconds w = new WaitForSeconds(1f);
			while (true)
			{
				if (m_largoMod != null && m_anchoModMod != null)
				{
					if (!Singleton<ConfiguracionGeneralDeCheats>.IsInScene)
					{
						m_largoMod.valor.valor = (m_anchoModMod.valor.valor = 1f);
					}
					else
					{
						m_largoMod.valor.valor = Singleton<ConfiguracionGeneralDeCheats>.instance.penisLargoMod;
						m_anchoModMod.valor.valor = Singleton<ConfiguracionGeneralDeCheats>.instance.penisAnchoMod;
					}
				}
				yield return w;
			}
		}
	}
}
