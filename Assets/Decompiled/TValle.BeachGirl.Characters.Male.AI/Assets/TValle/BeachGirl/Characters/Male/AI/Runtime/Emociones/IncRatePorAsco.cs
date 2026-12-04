using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Emociones
{
	public class IncRatePorAsco : CustomMonobehaviour
	{
		[Serializable]
		public class Config
		{
			public float rateModAtMaxAsco = 0.1f;

			public float rateModOutPower = 1.25f;
		}

		private PlacerMale m_placer;

		[SerializeField]
		private ModificadorDeFloat m_modificador;

		private AscoMale m_asco;

		public Config config = new Config();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_placer = GetComponentInParent<PlacerMale>();
			if (m_placer == null)
			{
				throw new ArgumentNullException("m_placer", "m_placer null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_modificador = m_placer.multiplicadorDeAumento.ObtenerModificadorNotNull(this);
			m_placer.beforeUpdate += M_placer_beforeUpdate;
			if (m_placer.isInitiated)
			{
				LoadAscoEmo(m_placer);
			}
			else
			{
				m_placer.onInitiated += LoadAscoEmo;
			}
		}

		private void LoadAscoEmo(object emo)
		{
			m_asco = m_placer.maleOwner.asco as AscoMale;
			if (m_asco == null)
			{
				throw new ArgumentNullException("m_asco", "m_asco null reference.");
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_modificador?.TryRemoverDeOwner();
			if (m_placer != null)
			{
				m_placer.beforeUpdate -= M_placer_beforeUpdate;
			}
		}

		private void M_placer_beforeUpdate(Emocion obj)
		{
			if (Singleton<ConfiguracionGeneralDeCheats>.instance.heroResisteEyaculaciones)
			{
				m_modificador.valor.valor = 1f;
				return;
			}
			float mod = m_asco.value.mod;
			m_modificador.valor.valor = Mathf.Lerp(1f, config.rateModAtMaxAsco, mod).OutPow(config.rateModOutPower);
		}
	}
}
