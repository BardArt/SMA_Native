using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.AI.Reactores.Effector;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Orgasmo.Effectors
{
	public class ReactorConEffectorAOrgasmo : ReactorConEffector<ICalculoDeEstimulo>
	{
		[Serializable]
		public class CurvaSmoothOutConfig
		{
			public float outPower = 1f;

			public float startMod = 0.5f;
		}

		[SerializeField]
		private float m_normalFixUpMod = 0.9f;

		[SerializeField]
		private float m_normalFixRightMod = 0.66f;

		[SerializeField]
		private AnimationCurve m_curvaUsando;

		private Personalidad m_Personalidad;

		private VagController m_VagController;

		private IContraccionesDeOrgasmo m_ContraccionesDeOrgasmo;

		private IDuracionDeOrgasmo m_DuracionDeOrgasmo;

		public CurvaSmoothOutConfig curvaSmoothOutConfig = new CurvaSmoothOutConfig();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_DuracionDeOrgasmo = this.GetComponentEnRoot<IDuracionDeOrgasmo>();
			if (m_DuracionDeOrgasmo == null)
			{
				throw new ArgumentNullException("m_DuracionDeOrgasmo", "m_DuracionDeOrgasmo null reference.");
			}
			m_ContraccionesDeOrgasmo = this.GetComponentEnRoot<IContraccionesDeOrgasmo>();
			if (m_ContraccionesDeOrgasmo == null)
			{
				throw new ArgumentNullException("m_ContraccionesDeOrgasmo", "m_ContraccionesDeOrgasmo null reference.");
			}
			HolesControllersCollection componentEnRoot = this.GetComponentEnRoot<HolesControllersCollection>();
			if (!componentEnRoot.isAwaken)
			{
				componentEnRoot.ManualAwake();
			}
			m_VagController = componentEnRoot.vagController;
			if (m_VagController == null)
			{
				throw new ArgumentNullException("m_VagController", "m_VagController null reference.");
			}
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
		}

		protected override bool CalculoEsValido(ICalculoDeEstimulo calculo)
		{
			return calculo.EsOrgasmo();
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimulo calculo)
		{
			return 1f;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimulo calculo)
		{
			return 1f;
		}

		private float ObtenerModPorPersonalidadDeDistancia()
		{
			return m_Personalidad.GetTraitScore(TraitHumano.orgasmoReaccionDeHips) switch
			{
				HumanTraitScore.normal => 1f, 
				HumanTraitScore.alto => 2f, 
				HumanTraitScore.muyAlto => 3f, 
				HumanTraitScore.bajo => 0.5f, 
				HumanTraitScore.muyBajo => 1f / 3f, 
				_ => throw new ArgumentOutOfRangeException(m_Personalidad.GetTraitScore(TraitHumano.orgasmoReaccionDeHips).ToString()), 
			};
		}

		protected override bool ReaccionarCalculo(ICalculoDeEstimulo calculo)
		{
			effectorConfig.effectorDefaultDuration = (effectorConfig.effectorsTipoCoolDownTime = (baseConfig.coolDownGeneral = m_DuracionDeOrgasmo.currentDuracionTotalDeOrgasmo * 0.66f));
			effectorConfig.effectorDefaultLocalDistanceRandomRangeModV2 = (effectorConfig.effectorDefaultDurationRandomRangeModV2 = 0.1f);
			EffectorsController.Tipo a = EffectorsController.Tipo.rightThigh;
			EffectorsController.Tipo? b = EffectorsController.Tipo.leftThigh;
			if (ReactorConEffector<ICalculoDeEstimulo>.TiposEstanAtados(ref a, ref b, dependencias.interactionEffectorController, out var _, out var _, debugLogEffector))
			{
				return false;
			}
			if (ReactorConEffector<ICalculoDeEstimulo>.TiposEstanEnCoolDown(ref a, ref b, coolDownPorTipo, debugLogEffector))
			{
				return false;
			}
			int prioridad = int.MaxValue;
			if (!ReactorConEffector<ICalculoDeEstimulo>.ControlladorEstaLibre(ref a, ref b, prioridad, dependencias.effectorsController, inclusive: true, debugLogEffector))
			{
				return false;
			}
			float num = ObtenerDistanciaDeEffector() * ObtenerModPorPersonalidadDeDistancia() * ObtenerDistanciaModPorOxigeno(TipoDeOxigeno.ahogamiento);
			num *= dependencias.character.escala;
			Vector3 normalized = ObtenerNormalDelEstimulo(m_VagController.holeController.hole.worldOutHoleDirection, a, corregirUpPlane: true, corregirRightPlane: true, m_normalFixUpMod, m_normalFixRightMod).normalized;
			if (effectorConfig.invertirNormales)
			{
				normalized *= -1f;
			}
			AnimationCurve original = Singleton<CollecionDeCurvasParaEmocionesReacciones>.instance.ObtenerCurvaMaxValue(calculo.emocion.reaccion);
			original = original.MoverHaciaAdelanteConInicialEnZero(0.25f, fixTimeRange: true, fixValueRange: true);
			Keyframe[] array = new Keyframe[Mathf.CeilToInt((float)m_ContraccionesDeOrgasmo.currentContraccionesDeOrgasmo * 0.66f) * original.length];
			float num2 = original.Duracion();
			for (int i = 0; i < array.Length; i++)
			{
				int index = i % original.length;
				Keyframe keyframe = original[index];
				int num3 = Mathf.FloorToInt((float)i / (float)original.length);
				keyframe.time += num2 * (float)num3;
				array[i] = keyframe;
			}
			float num4 = array.Duracion();
			array.SmoothOut(num4 * curvaSmoothOutConfig.startMod, curvaSmoothOutConfig.outPower);
			array.Normalizar();
			m_curvaUsando = new AnimationCurve(array);
			float num5 = ObtenerTiempoDeEffector();
			num5 *= ObtenerDuracionModPorOxigeno(TipoDeOxigeno.ahogamiento);
			if (debugDraw)
			{
				dependencias.effectorsController.ObtenerBoneDeTipo(a);
				if (b.HasValue)
				{
					dependencias.effectorsController.ObtenerBoneDeTipo(b.Value);
				}
			}
			if (debugLogEffector)
			{
				MonoBehaviour.print("-enviando de tipo " + a.ToString() + ".");
				if (b.HasValue)
				{
					MonoBehaviour.print("-enviando de tipo " + b.Value.ToString() + ".");
				}
			}
			bool num6 = dependencias.effectorsController.TryMove(a, normalized.normalized * num, num5, prioridad, prioridadInclusive: true, m_curvaUsando, convinable: true, b);
			if (num6)
			{
				coolDownPorTipo.Apply(a);
				if (b.HasValue)
				{
					coolDownPorTipo.Apply(b.Value);
				}
			}
			return num6;
		}
	}
}
