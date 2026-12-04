using System;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Respiracion;
using Assets._ReusableScripts.Succion;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi._CharactersBasics.Succion
{
	[RequireComponent(typeof(SuccionEngine))]
	public sealed class RespCoolDownDespuesDeLiberacionDePresion : CustomUpdatedMonobehaviourBase
	{
		public float explisvaCooldown = 3f;

		public float succionanteCooldown = 1f;

		private SuccionEngine m_SuccionEngine;

		private RespiracionEngine m_RespiracionEngine;

		private ModificadorDeBool m_mod;

		private CoolDown m_CoolDown = new CoolDown();

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_SuccionEngine = GetComponent<SuccionEngine>();
			m_RespiracionEngine = this.GetComponentEnRoot<RespiracionEngine>();
			if (m_RespiracionEngine == null)
			{
				throw new ArgumentNullException("m_RespiracionEngine", "m_RespiracionEngine null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_mod = m_RespiracionEngine.puedeRespirarAND.ObtenerModificadorNotNull(this);
			m_SuccionEngine.presionLiberada += M_SuccionEngine_presionLiberada;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if ((bool)m_SuccionEngine)
			{
				m_SuccionEngine.presionLiberada -= M_SuccionEngine_presionLiberada;
			}
			m_mod?.TryRemoverDeOwner();
		}

		private void M_SuccionEngine_presionLiberada(float presionLiberada, bool haySello, bool hayPiston, SuccionEngine sender)
		{
			if (presionLiberada > 0f)
			{
				m_CoolDown.ApplyNext(explisvaCooldown);
			}
			else
			{
				m_CoolDown.ApplyNext(succionanteCooldown);
			}
		}

		public override void OnUpdateEvent1()
		{
			m_mod.valor.valor = !m_CoolDown.isOn;
		}
	}
}
