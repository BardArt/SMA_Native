using System;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Sexual;
using UnityEngine;

namespace Assets._ReusableScripts.Succion
{
	[RequireComponent(typeof(SuccionEngine))]
	public class SuccMod_PresionRomperSelloSegunPistonRadius : CustomMonobehaviour
	{
		public float weigth = 1f;

		public float defaultPistonRadiusLocal = 0.015f;

		private SuccionEngine m_SuccionEngine;

		private IBocaHole m_hole;

		[SerializeField]
		private ModificadorDeFloat m_mod;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_SuccionEngine = GetComponent<SuccionEngine>();
			m_hole = this.GetComponentEnRoot<IBocaHole>();
			if (m_hole == null)
			{
				throw new ArgumentNullException("m_hole", "m_hole null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_mod = m_SuccionEngine.modificableDePresionParaRomperSello.ObtenerModificadorNotNull(this);
			m_SuccionEngine.updating += M_SuccionEngine_updating;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_mod.TryRemoverDeOwner();
			if ((bool)m_SuccionEngine)
			{
				m_SuccionEngine.updating -= M_SuccionEngine_updating;
			}
		}

		private void M_SuccionEngine_updating(SuccionEngine obj)
		{
			IPene pene = m_hole.PenetradoPor();
			if (pene == null)
			{
				m_mod.valor.valor = 1f;
				return;
			}
			float num = pene.worldMaxWidth * 0.5f;
			num /= m_hole.worldScaleReal;
			float b = Mathf.Clamp(MathfExtension.InverseLerpUnclamped(0f, defaultPistonRadiusLocal, num), 0.1f, 10f);
			b = Mathf.Lerp(1f, b, weigth);
			m_mod.valor.valor = b * b;
		}
	}
}
