using System;
using System.Collections;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Updater;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Modificadores
{
	public sealed class ModificadorDeValorSegunSaturacionDeOxigeno : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Config
		{
			public bool affectedByFatigue = true;

			public float valorAlZeroDeSaturacion = 100f;

			public float valorAl100DeSaturacion;

			public float outPower = 3f;
		}

		public Config config = new Config();

		private ICharacterRespirador m_ICharacterRespirador;

		private Emocion m_emocion;

		[SerializeReference]
		private ModificadorDeFloat m_mod;

		[SerializeField]
		private float m_currentFatigue;

		private CoolDown m_updateFatigueCooldDown = new CoolDown();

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
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (m_emocion?.owner?.owner == null)
			{
				yield return null;
			}
			ICharacter ch = m_emocion.owner.owner;
			while (!ch.isStared && !ch.loaded)
			{
				yield return null;
			}
			ICharacterIdentificable asBindable = m_emocion.owner.owner as ICharacterIdentificable;
			while (!asBindable.isBinded)
			{
				yield return null;
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_mod = m_emocion.sumadorDeValor.ObtenerModificadorNotNull(this);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_mod?.TryRemoverDeOwner();
			m_mod = null;
		}

		public override void OnUpdateEvent1()
		{
			float num = 1f - m_currentFatigue;
			if (config.affectedByFatigue)
			{
				if (!m_updateFatigueCooldDown.isOn)
				{
					if (m_emocion.owner.owner is ICharacterUnico)
					{
						m_currentFatigue = MemoriaDeNpc.GetApplyableFatigueMod(GlobalSingletonV2<MemoriaJson>.instance, ((ICharacterUnico)m_emocion.owner.owner).ID_UnicoString, 0.5f);
					}
					m_updateFatigueCooldDown.ApplyNext(10f);
				}
				num = 1f - m_currentFatigue;
			}
			else
			{
				num = 1f;
			}
			float a = config.valorAlZeroDeSaturacion * num;
			float t = m_ICharacterRespirador.saturacionDeOxigenoWeigth.OutPow(config.outPower);
			m_mod.valor.valor = Mathf.Lerp(a, config.valorAl100DeSaturacion, t);
		}
	}
}
