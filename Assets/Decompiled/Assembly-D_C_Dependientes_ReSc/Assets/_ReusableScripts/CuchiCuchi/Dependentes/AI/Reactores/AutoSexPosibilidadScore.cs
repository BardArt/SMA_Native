using System;
using Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.AutoSex;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores
{
	public abstract class AutoSexPosibilidadScore<THole> : AutoSexPosibilidadScore where THole : IHole
	{
		private ForcedUpdateId m_unpdateID;

		protected THole m_Hole;

		private ConsentNecesario m_ConsentNecesario;

		protected Deseos m_Deseos;

		private Personalidad m_Personalidad;

		private IAutoSexRangesGetter m_IAutoSexRangesGetter;

		public Deseos deseos => m_Deseos;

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

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_Resultados.evadingEsPositivo = UnityEngine.Random.value > 0.5f;
		}

		public void DoUpdate(IPeneConPartes pene, ICalculoDeInteracionEstimulanteConEstado calculo, int prioridadBase, out int prioridadResult)
		{
			if (m_unpdateID.IsCurrent() || !base.enabled)
			{
				prioridadResult = Mathf.RoundToInt((float)prioridadBase * m_Resultados.weightModV2);
				return;
			}
			m_unpdateID = ForcedUpdateId.current;
			m_Resultados.thresholds = Thresholds.Producir(m_Personalidad.GetTraitScore(trait));
			m_Resultados.algunaParteEnElPlano = false;
			m_Resultados.targetParte = null;
			float worldLength = pene.worldLength;
			Transform entrada = m_Hole.entrada;
			Vector3 worldOutHoleDirection = m_Hole.worldOutHoleDirection;
			Vector3 planePoint = entrada.position + worldOutHoleDirection * (pene.worldLengthFromUnderSkin / (float)pene.countDePartes);
			int num = Mathf.CeilToInt(Mathf.Lerp(1f, pene.countDePartes + 1, (pene.currentRealErectionValue / 100f).OutPow(m_Config.elegirTargetSegunEreccionPower)));
			if (!m_Resultados.algunaParteEnElPlano)
			{
				for (int num2 = num - 2; num2 >= 0; num2--)
				{
					PenisPart penisPart = pene.partesEnOrden[num2];
					Transform transform = penisPart.physicBone.transform;
					Vector3 vector = penisPart.mainCollider.ColliderTipLocalPosition();
					if (Math3dTvalle.PuntoEstaDelanteDePlano(worldOutHoleDirection, planePoint, transform.TransformPoint(vector)))
					{
						m_Resultados.algunaParteEnElPlano = true;
						m_Resultados.targetParte = transform;
						m_Resultados.targetLocalOffset = vector;
						m_Resultados.indexDeParte = num2;
						break;
					}
				}
			}
			if (!m_Resultados.algunaParteEnElPlano)
			{
				m_Resultados.targetParte = pene.parteBase;
				m_Resultados.targetLocalOffset = Vector3.zero;
				m_Resultados.indexDeParte = 0;
			}
			Vector3 vector2 = m_Resultados.targetParte.TransformPoint(m_Resultados.targetLocalOffset);
			m_Resultados.scoreV2 = (m_Resultados.scoreByDesires = AutoSexPosibilidadScore.GetScorePorDeseoPercentage(currentDeseoPercentage, deseosThresholdPositivo.deseoParaTeasing, deseosThresholdNegativo.deseoParaRechazarTeasing));
			m_IAutoSexRangesGetter.EsConsentido(paraEstimulado, paraParte, out var offsetModTactil, out var offsetModPenetracion);
			m_Resultados.penetracionEsConsentida = offsetModPenetracion >= 1f;
			if (offsetModTactil < 1f)
			{
				float t = Mathf.InverseLerp(0f, 1f, offsetModTactil);
				float scoreV = Mathf.Lerp(-1f, m_Config.maxScoreAtNoConsent, t);
				m_Resultados.scoreV2 = scoreV;
			}
			if (offsetModPenetracion < 1f)
			{
				float t2 = Mathf.InverseLerp(0f, 1f, offsetModPenetracion);
				float scoreV2 = Mathf.Lerp(-1f, m_Config.maxScoreAtNoConsent, t2);
				m_Resultados.scoreV2 = scoreV2;
			}
			float num3 = ((paraEstimulado == ParteDelCuerpoHumano.bocaInterno) ? 0.333f : 0f);
			if ((offsetModTactil >= 1f || offsetModPenetracion >= 1f) && m_Resultados.scoreV2 < num3)
			{
				m_Resultados.scoreV2 = num3;
			}
			m_Resultados.distanceToTarget = (vector2 - m_Hole.entrada.position).magnitude;
			float num4 = (m_Resultados.algunaParteEnElPlano ? 1f : 0.5f);
			float num5 = (pene.hidden ? 0.5f : 1f);
			m_Resultados.distanceToBase = (pene.parteBase.position - m_Hole.entrada.position).magnitude;
			float t3 = Mathf.InverseLerp(worldLength * 4f, worldLength * 2f, m_Resultados.distanceToBase);
			t3 = Mathf.Lerp(0.25f, 1f, t3);
			m_Resultados.weightModV2 = num4 * num5 * t3;
			prioridadResult = Mathf.RoundToInt((float)prioridadBase * m_Resultados.weightModV2);
			m_Resultados.weightV2 = ((m_Resultados.scoreV2 == 0f) ? 0f : Mathf.Lerp(m_Config.minWeight, 1f, Mathf.Abs(m_Resultados.scoreV2)));
			m_Resultados.weightV2 *= m_Resultados.weightModV2;
			float a = (config.maxProyection + config.minProyection) / 2f;
			if (m_Resultados.scoreV2 >= 0f)
			{
				m_Resultados.proyection = Mathf.Lerp(a, config.maxProyection, m_Resultados.scoreV2.OutPow(m_Config.proyectionOutPower));
			}
			else
			{
				m_Resultados.proyection = Mathf.Lerp(a, config.minProyection, (m_Resultados.scoreV2 * -1f).OutPow(m_Config.proyectionOutPower));
			}
			if (m_Resultados.scoreV2 >= 0f)
			{
				m_Resultados.anglesOffsets = Vector3.zero;
			}
			else
			{
				CalcularEvacion(vector2, m_Resultados.scoreV2, ref m_Resultados.anglesOffsets, ref m_Resultados.evadingEsPositivo);
			}
		}

		protected abstract void CalcularEvacion(Vector3 worldTargetPosition, float score, ref Vector3 anglesOffsets, ref bool evadingEsPositivo);
	}
	public abstract class AutoSexPosibilidadScore : CustomMonobehaviour
	{
		[Serializable]
		public class Config
		{
			[Obsolete("", true)]
			public bool tipPuedeSerTarget;

			public float minWeight = 0.75f;

			[Range(-1f, -0.333f)]
			public float maxScoreAtNoConsent = -0.333f;

			[NonSerialized]
			[Obsolete("", true)]
			public float maxScoreAtMuyEstrecho = -0.333f;

			[Tooltip("Mientras mas flacido, mas intenta mirar la base del pene")]
			public float elegirTargetSegunEreccionPower = 2f;

			[NonSerialized]
			[Obsolete]
			public float anguloHorizontalParaCambiarDeLado = 50f;

			[Range(0f, 1f)]
			public float minProyection = 0.333f;

			[Range(0f, 1f)]
			public float maxProyection = 1f;

			public float proyectionOutPower = 2f;

			[NonSerialized]
			[Obsolete]
			public float anguloVerticalDeEvacion;

			[NonSerialized]
			[Obsolete]
			public float anguloHorizontalDeEvacion = 60f;

			public float evacionOutPowerV2 = 3f;
		}

		[Serializable]
		public class Resultados
		{
			public Thresholds thresholds;

			public bool penetracionEsConsentida;

			public bool muyEstrecho;

			public float muyEstrechoOffsetMod;

			[Range(-1f, 1f)]
			public float scoreByDesires;

			[Range(-1f, 1f)]
			public float scoreV2;

			[Range(0f, 1f)]
			public float weightV2;

			public float weightModV2;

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

			public Transform targetParte;

			public Vector3 targetLocalOffset;

			public int indexDeParte;

			public float distanceToTarget;

			public float distanceToBase;

			public bool algunaParteEnElPlano;

			public float proyection;

			public bool evadingEsPositivo;

			public Vector3 anglesOffsets;
		}

		[Serializable]
		public struct Thresholds
		{
			private static Thresholds muyAlto = new Thresholds
			{
				scoreParaAsistencia = 0.15f,
				scoreParaConstantAsistencia = 0.4f,
				scoreMinParaAutoSex = 0.33f,
				scoreMaxParaAutoSex = 0.425f
			};

			private static Thresholds alto = new Thresholds
			{
				scoreParaAsistencia = 0.22500001f,
				scoreParaConstantAsistencia = 0.6f,
				scoreMinParaAutoSex = 0.495f,
				scoreMaxParaAutoSex = 0.63750005f
			};

			private static Thresholds normal = new Thresholds
			{
				scoreParaAsistencia = 0.3f,
				scoreParaConstantAsistencia = 0.8f,
				scoreMinParaAutoSex = 0.66f,
				scoreMaxParaAutoSex = 0.85f
			};

			private static Thresholds bajo = new Thresholds
			{
				scoreParaAsistencia = 0.33f,
				scoreParaConstantAsistencia = 0.88000005f,
				scoreMinParaAutoSex = 0.7260001f,
				scoreMaxParaAutoSex = 0.93500006f
			};

			private static Thresholds muyBajo = new Thresholds
			{
				scoreParaAsistencia = 0.36f,
				scoreParaConstantAsistencia = 1f,
				scoreMinParaAutoSex = 0.79200006f,
				scoreMaxParaAutoSex = 1f
			};

			public float scoreParaAsistencia;

			public float scoreParaConstantAsistencia;

			public float scoreMinParaAutoSex;

			public float scoreMaxParaAutoSex;

			public static Thresholds Producir(HumanTraitScore trait)
			{
				return trait switch
				{
					HumanTraitScore.normal => normal, 
					HumanTraitScore.alto => alto, 
					HumanTraitScore.muyAlto => muyAlto, 
					HumanTraitScore.bajo => bajo, 
					HumanTraitScore.muyBajo => muyBajo, 
					_ => throw new ArgumentOutOfRangeException(trait.ToString()), 
				};
			}
		}

		[SerializeField]
		protected Resultados m_Resultados = new Resultados();

		[SerializeField]
		protected Config m_Config = new Config();

		public abstract ParteQuePuedeEstimular paraParte { get; }

		public abstract IHole paraHole { get; }

		public Resultados resultados => m_Resultados;

		public static float GetScore(float scorePorDeseo, float scorePorEmocion, float scorePorPersonalidad)
		{
			return (scorePorDeseo * 6f + scorePorEmocion + scorePorPersonalidad) / 8f;
		}

		[Obsolete("", true)]
		public static float GetScorePorDeseo(float deseo, float deseoParaScorePositvo)
		{
			return MathfExtension.InverseLerpPolarizado(0f, deseoParaScorePositvo, 1f, deseo);
		}

		public static float GetScorePorDeseoPercentage(float deseo, float deseoParaScorePositvo, float deseoParaScoreNegativo)
		{
			if (deseo <= -100f)
			{
				return -1f;
			}
			if (deseo >= 100f)
			{
				return 1f;
			}
			if (deseo > deseoParaScoreNegativo && deseo < deseoParaScorePositvo)
			{
				return 0f;
			}
			if (deseo <= deseoParaScoreNegativo)
			{
				return Mathf.Lerp(-1f, 0f, Mathf.InverseLerp(-100f, deseoParaScoreNegativo, deseo));
			}
			if (deseo >= deseoParaScorePositvo)
			{
				return Mathf.Lerp(0f, 1f, Mathf.InverseLerp(deseoParaScorePositvo, 100f, deseo));
			}
			throw new ArgumentOutOfRangeException();
		}

		public static float GetScorePorEmocion(ReaccionHumana reaccion)
		{
			return reaccion.EsPositiva() ? 1 : (-1);
		}

		public static float GetScorePorPersonalidad(Personalidad m_Personalidad)
		{
			float num = m_Personalidad.GetTraitScore(TraitHumano.fijacion) switch
			{
				HumanTraitScore.normal => 1f, 
				HumanTraitScore.alto => 1.5f, 
				HumanTraitScore.muyAlto => 2f, 
				HumanTraitScore.bajo => 0.5f, 
				HumanTraitScore.muyBajo => 0f, 
				_ => throw new ArgumentOutOfRangeException("Score Not found"), 
			};
			float num2 = m_Personalidad.GetTraitScore(TraitHumano.curiosidad) switch
			{
				HumanTraitScore.normal => 1f, 
				HumanTraitScore.alto => 1.5f, 
				HumanTraitScore.muyAlto => 2f, 
				HumanTraitScore.bajo => 0.5f, 
				HumanTraitScore.muyBajo => 0f, 
				_ => throw new ArgumentOutOfRangeException("Score Not found"), 
			};
			float num3 = MathfExtension.LerpConMedio(0f, -1f, -3f, m_Personalidad.timidez);
			return Mathf.Clamp(num + num2 + num3, -1f, 1f);
		}
	}
}
