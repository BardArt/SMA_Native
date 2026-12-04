using System;
using UnityEngine;

namespace Assets._ReusableScripts.Succion
{
	[RequireComponent(typeof(SuccionEngine))]
	public class SuccMod_PresionRomperSelloSegunSelloWeight : CustomMonobehaviour
	{
		public float minMod = 0.1f;

		public float maxMod = 1f;

		private SuccionEngine m_SuccionEngine;

		private ICharacterChupador m_chupador;

		[SerializeField]
		private ModificadorDeFloat m_mod;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_SuccionEngine = GetComponent<SuccionEngine>();
			m_chupador = this.GetComponentEnRoot<ICharacterChupador>();
			if (m_chupador == null)
			{
				throw new ArgumentNullException("m_chupador", "m_chupador null reference.");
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
			m_mod.valor.valor = Mathf.Lerp(minMod, maxMod, m_chupador.aislamientoWeight);
		}
	}
}
