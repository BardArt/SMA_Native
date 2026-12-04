using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.Respiracion;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Controladores.Respiracion
{
	public class RespiracionFrecuenciaPorEmociones : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public struct Valores
		{
			public float placer;

			public float rage;

			public float dolor;
		}

		[Serializable]
		public class Config
		{
			public float disminucionPorPuntoDePlacer = 0.5f;

			public float disminucionPorPuntoDeRage = 0.1f;

			public float disminucionPorPuntoDeDolor = 0.05f;
		}

		private Personalidad m_Personalidad;

		private Placer m_Placer;

		private Rage m_Rage;

		private Dolor m_Dolor;

		private RespiracionEngine m_RespiracionEngine;

		[ReadOnlyUI]
		[SerializeField]
		private Valores m_targets;

		[ReadOnlyUI]
		[SerializeField]
		private float m_lastChanged;

		public Config config = new Config();

		private CoolDown m_cooldownStart = new CoolDown();

		public override int updateEvent1Index => 2;

		private float Mod()
		{
			TraitHumano trait = TraitHumano.estadoFisicoEmociones;
			HumanTraitScore traitScore = m_Personalidad.GetTraitScore(trait);
			return traitScore switch
			{
				HumanTraitScore.normal => 1f, 
				HumanTraitScore.alto => 0.8f, 
				HumanTraitScore.muyAlto => 2f / 3f, 
				HumanTraitScore.bajo => 1.25f, 
				HumanTraitScore.muyBajo => 1.5f, 
				_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
			};
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Placer = this.GetComponentEnRoot<Placer>();
			m_Rage = this.GetComponentEnRoot<Rage>();
			m_Dolor = this.GetComponentEnRoot<Dolor>();
			if (m_Placer == null)
			{
				throw new ArgumentNullException("m_Placer", "m_Placer null reference.");
			}
			if (m_Rage == null)
			{
				throw new ArgumentNullException("m_Rage", "m_Rage null reference.");
			}
			if (m_Dolor == null)
			{
				throw new ArgumentNullException("m_Dolor", "m_Dolor null reference.");
			}
			m_RespiracionEngine = this.GetComponentEnRoot<RespiracionEngine>();
			if (m_RespiracionEngine == null)
			{
				throw new ArgumentNullException("m_SonidoDeRespiracion", "m_SonidoDeRespiracion null reference.");
			}
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_cooldownStart.ApplyNext(3f);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
		}

		public override void OnUpdateEvent1()
		{
			if (!m_cooldownStart.isOn)
			{
				float num = Mod();
				m_targets.placer = m_Placer.valueChangedAmountMayorAZero * config.disminucionPorPuntoDePlacer * num;
				m_targets.rage = m_Rage.valueChangedAmountMayorAZero * config.disminucionPorPuntoDeRage * num;
				m_targets.dolor = m_Dolor.valueChangedAmountMayorAZero * config.disminucionPorPuntoDeDolor * num;
				m_lastChanged = m_targets.placer + m_targets.rage + m_targets.dolor;
				if (m_RespiracionEngine.saturacionDeOxigeno > 90f)
				{
					m_lastChanged = Mathf.Clamp(m_lastChanged, 0f, m_RespiracionEngine.saturacionDeOxigeno - 90f);
				}
				else
				{
					m_lastChanged = 0f;
				}
				m_RespiracionEngine.ChangeSaturacionNext(0f - m_lastChanged);
			}
		}
	}
}
