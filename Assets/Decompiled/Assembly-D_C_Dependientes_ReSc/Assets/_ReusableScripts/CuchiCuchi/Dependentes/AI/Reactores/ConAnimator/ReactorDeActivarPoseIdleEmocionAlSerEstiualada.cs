using System;
using System.Collections;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ControllerPoses;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.ConAnimator
{
	public class ReactorDeActivarPoseIdleEmocionAlSerEstiualada : ReactorACalculoDeEstimulo<ICalculoDeInteracionEstimulante>
	{
		private CoroutineCapsule m_corutina;

		private SimpleFemalePoseLoader m_SimpleFemalePoseLoader;

		private Personalidad m_Personalidad;

		public float duracion = 10f;

		[SerializeField]
		[ReadOnlyUI]
		private float m_timeLeft;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentWeight;

		[SerializeField]
		[ReadOnlyUI]
		private float m_targetWeight;

		[NonSerialized]
		private float m_vel;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_SimpleFemalePoseLoader = this.GetComponentEnRoot<SimpleFemalePoseLoader>();
			if (m_SimpleFemalePoseLoader == null)
			{
				throw new ArgumentNullException("m_SimpleFemalePoseLoader", "m_SimpleFemalePoseLoader null reference.");
			}
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			m_corutina = new CoroutineCapsule(SetPoseIdleValorRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
		}

		protected override bool CalculoEsValido(ICalculoDeInteracionEstimulante calculo)
		{
			return calculo.estimuloBasico.tipo == DireccionDeEstimulo.recibida;
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeInteracionEstimulante calculo)
		{
			return 1f;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeInteracionEstimulante calculo)
		{
			return 1f;
		}

		protected override bool ReaccionarCalculo(ICalculoDeInteracionEstimulante calculo)
		{
			float weigthDeScore = m_Personalidad.GetTraitScore(TraitHumano.expresividad).GetWeigthDeScore();
			float num = Mathf.Lerp(0.6666f, 1.5f, weigthDeScore);
			float num2;
			float targetWeight;
			switch (calculo.estimuloBasico.tipoDeEstimulo.GetTipoBasico())
			{
			case TipoDeEstimuloBasico.visual:
				num2 = 0.5f;
				targetWeight = 0.5f;
				break;
			case TipoDeEstimuloBasico.verbal:
				num2 = 0.75f;
				targetWeight = 0.75f;
				break;
			case TipoDeEstimuloBasico.tactil:
				num2 = 1f;
				targetWeight = 1f;
				break;
			case TipoDeEstimuloBasico.coital:
				num2 = 1.5f;
				targetWeight = 1f;
				break;
			default:
				throw new ArgumentOutOfRangeException(calculo.estimuloBasico.tipoDeEstimulo.GetTipoBasico().ToString());
			}
			float b = duracion * num * num2;
			m_timeLeft = Mathf.Max(m_timeLeft, b);
			m_targetWeight = targetWeight;
			return true;
		}

		private IEnumerator SetPoseIdleValorRutine()
		{
			while (true)
			{
				yield return null;
				m_timeLeft -= Time.deltaTime;
				if (m_timeLeft <= 0f)
				{
					m_timeLeft = 0f;
					m_targetWeight = 0f;
				}
				if (m_currentWeight > m_targetWeight)
				{
					m_currentWeight = Mathf.SmoothDamp(m_currentWeight, m_targetWeight, ref m_vel, 1f);
				}
				else
				{
					m_currentWeight = Mathf.SmoothDamp(m_currentWeight, m_targetWeight, ref m_vel, 0.2f);
				}
				m_SimpleFemalePoseLoader.animator.SetFloat(FemaleAnimController.FemaleAnimatorVariables.PoseEstimuladaWeight, m_currentWeight);
			}
		}
	}
}
