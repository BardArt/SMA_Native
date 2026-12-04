using System;
using Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.AutoSex;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores
{
	public abstract class AutoSexScore<THole> : AutoSexScore where THole : IHole
	{
		private ForcedUpdateId m_unpdateID;

		protected THole m_Hole;

		protected ConsentNecesario m_ConsentNecesario;

		protected Deseos m_Deseos;

		protected Personalidad m_Personalidad;

		private IAutoSexRangesGetter m_IAutoSexRangesGetter;

		public abstract Deseos.ThresholdPositivo deseosThresholdPositivo { get; }

		public abstract Deseos.ThresholdNegativo deseosThresholdNegativo { get; }

		public abstract ParteDelCuerpoHumano paraEstimulado { get; }

		public abstract float currentDeseoPercentage { get; }

		protected abstract TraitHumano trait { get; }

		public override IHole paraHole => m_Hole;

		public Config config => m_Config;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Hole = this.GetComponentEnRoot<THole>();
			if (m_Hole == null)
			{
				throw new ArgumentNullException("m_Hole", "m_Hole null reference.");
			}
			m_ConsentNecesario = this.GetComponentEnRoot<ConsentNecesario>();
			if (m_ConsentNecesario == null)
			{
				throw new ArgumentNullException("m_ConsentNecesario", "m_ConsentNecesario null reference.");
			}
			m_Deseos = this.GetComponentEnRoot<Deseos>();
			if (m_Deseos == null)
			{
				throw new ArgumentNullException("m_Deseos", "m_Deseos null reference.");
			}
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			m_IAutoSexRangesGetter = this.GetComponentEnRoot<IAutoSexRangesGetter>();
			if (m_IAutoSexRangesGetter == null)
			{
				throw new ArgumentNullException("m_IAutoSexRangesGetter", "m_IAutoSexRangesGetter null reference.");
			}
		}

		public void DoUpdate(IPeneConPartes pene, ICalculoDeInteracionEstimulanteConEstado calculo)
		{
			if (!m_unpdateID.IsCurrent() && base.enabled)
			{
				m_unpdateID = ForcedUpdateId.current;
				m_Resultados.thresholds = AutoSexPosibilidadScore.Thresholds.Producir(m_Personalidad.GetTraitScore(trait));
				m_Resultados.targetTransform = pene.lookAtTarget;
				Vector3 position = m_Resultados.targetTransform.position;
				m_Resultados.scoreV2 = (m_Resultados.scoreByDesires = AutoSexPosibilidadScore.GetScorePorDeseoPercentage(currentDeseoPercentage, deseosThresholdPositivo.deseoParaSex, deseosThresholdNegativo.deseoParaRechazarSex));
				m_Resultados.distanceToTarget = (position - m_Hole.entrada.position).magnitude;
				m_Resultados.weightTeasing = 1f;
				m_IAutoSexRangesGetter.EsConsentido(paraEstimulado, paraParte, out var offsetModTactil, out var offsetModPenetracion);
				m_Resultados.penetracionEsConsentida = offsetModPenetracion >= 1f;
				float num = Mathf.Min(offsetModTactil, offsetModPenetracion);
				float num2 = ((paraEstimulado == ParteDelCuerpoHumano.bocaInterno) ? 0.333f : 0f);
				if (num < 1f)
				{
					float t = Mathf.InverseLerp(0f, 1f, num);
					float scoreV = Mathf.Lerp(-1f, m_Config.maxScoreAtNoConsent, t);
					m_Resultados.scoreV2 = scoreV;
				}
				else if (num >= 1f && m_Resultados.scoreV2 < num2)
				{
					m_Resultados.scoreV2 = num2;
				}
				m_Resultados.muyEstrecho = m_IAutoSexRangesGetter.EsMuyApretado(pene.worldMaxWidth, paraEstimulado, paraParte, out var offsetMod);
				m_Resultados.muyEstrechoOffsetMod = offsetMod;
				if (m_Resultados.muyEstrecho)
				{
					m_Resultados.scoreV2 = -1f;
				}
				if (m_Resultados.scoreV2 >= 0f)
				{
					m_Resultados.proyection = config.maxProyection;
				}
				else
				{
					m_Resultados.proyection = Mathf.Lerp(config.maxProyection, config.minProyection, (m_Resultados.scoreV2 * -1f).OutPow(m_Config.proyectionOutPower));
				}
			}
		}
	}
	public abstract class AutoSexScore : CustomMonobehaviour
	{
		[Serializable]
		public class Config
		{
			[Range(-1f, -0.333f)]
			public float maxScoreAtNoConsent = -0.333f;

			[NonSerialized]
			[Obsolete("", true)]
			public float maxScoreAtMuyEstrecho = -0.333f;

			[Range(0f, 1f)]
			public float minProyection;

			[Range(0f, 1f)]
			public float maxProyection = 0.6f;

			public float proyectionOutPower = 2f;
		}

		[Serializable]
		public class Resultados
		{
			public AutoSexPosibilidadScore.Thresholds thresholds;

			public bool penetracionEsConsentida;

			public bool muyEstrecho;

			public float muyEstrechoOffsetMod;

			[Range(-1f, 1f)]
			public float scoreByDesires;

			[Range(-1f, 1f)]
			public float scoreV2;

			[Range(0f, 1f)]
			public float weightTeasing;

			[NonSerialized]
			[Obsolete("", true)]
			public float score;

			[NonSerialized]
			[Obsolete("", true)]
			public float scorePorDeseo;

			[NonSerialized]
			[Obsolete("", true)]
			public float scorePorEmocion;

			[NonSerialized]
			[Obsolete("", true)]
			public float scorePorPersonalidad;

			public Transform targetTransform;

			public float distanceToTarget;

			public float proyection;
		}

		[SerializeField]
		protected Resultados m_Resultados = new Resultados();

		[SerializeField]
		protected Config m_Config = new Config();

		public abstract ParteQuePuedeEstimular paraParte { get; }

		public abstract IHole paraHole { get; }

		public Resultados resultados => m_Resultados;
	}
}
