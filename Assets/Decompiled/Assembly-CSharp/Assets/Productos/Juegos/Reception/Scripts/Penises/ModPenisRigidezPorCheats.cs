using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.Penes;
using Assets._ReusableScripts.CuchiCuchi;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Penises
{
	public class ModPenisRigidezPorCheats : CustomMonobehaviour
	{
		[ReadOnlyUI]
		[SerializeField]
		private ModificadorDeFloat m_Mod;

		private CoroutineCapsule m_checker;

		private PeneRigidesModificable m_PeneRigidesModificable;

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
			while (m_PeneRigidesModificable == null)
			{
				m_PeneRigidesModificable = this.GetComponentEnRoot<Penis>(includeInactive: true)?.GetComponent<PeneRigidesModificable>();
				if (m_PeneRigidesModificable == null)
				{
					yield return null;
				}
			}
			m_Mod = m_PeneRigidesModificable.modificable.ObtenerModificadorNotNull(this);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared && m_PeneRigidesModificable != null)
			{
				m_Mod = m_PeneRigidesModificable.modificable.ObtenerModificadorNotNull(this);
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_Mod?.TryRemoverDeOwner();
		}

		private IEnumerator CheckRutine()
		{
			yield return new WaitForSeconds(Random.value);
			WaitForSeconds w = new WaitForSeconds(1f);
			while (true)
			{
				if (m_Mod != null)
				{
					if (!Singleton<ConfiguracionGeneralDeCheats>.IsInScene)
					{
						m_Mod.valor.valor = 1f;
					}
					else
					{
						m_Mod.valor.valor = Singleton<ConfiguracionGeneralDeCheats>.instance.penisRigidezMod;
					}
				}
				yield return w;
			}
		}
	}
}
