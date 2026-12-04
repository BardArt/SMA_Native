using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Modificadores
{
	public sealed class ModificadorDeGananciaSegunSaturacionDeOxigeno : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Config
		{
			public float gananciaMinima;

			public float gananciaMaxima = 1f;

			public float outPowerV2 = 1f;
		}

		public Config config = new Config();

		private ICharacterRespirador m_ICharacterRespirador;

		private Emocion m_emocion;

		[SerializeReference]
		private ModificadorDeFloat m_mod;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ICharacterRespirador = this.GetComponentEnRoot<ICharacterRespirador>();
			if (m_ICharacterRespirador == null)
			{
				throw new ArgumentNullException("m_ICharacterRespirador", "m_ICharacterRespirador null reference.");
			}
			m_emocion = GetComponentInParent<Emocion>();
			if (m_emocion == null)
			{
				throw new ArgumentNullException("m_emocion", "m_emocion null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_mod = m_emocion.multiplicadorDeAumento.ObtenerModificadorNotNull(this);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_mod?.TryRemoverDeOwner();
			m_mod = null;
		}

		public override void OnUpdateEvent1()
		{
			float t = 1f - m_ICharacterRespirador.ahogadoWeight.OutPow(config.outPowerV2);
			m_mod.valor.valor = Mathf.Lerp(config.gananciaMinima, config.gananciaMaxima, t);
		}
	}
}
