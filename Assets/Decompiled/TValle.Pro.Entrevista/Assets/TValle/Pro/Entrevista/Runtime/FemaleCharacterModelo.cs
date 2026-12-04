using System;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Animations;
using Assets._ReusableScripts.Globales;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime
{
	public class FemaleCharacterModelo : CustomMonobehaviour, IFemeninityWeightProducer
	{
		private FemaleChar m_character;

		private Personalidad m_Personalidad;

		private ModificableDeFloat m_modelingExpModificable = new ModificableDeFloat(1f);

		[ReadOnlyUI]
		[SerializeField]
		private float m_defaultFemeninity;

		[ReadOnlyUI]
		[SerializeField]
		private float m_defaultModelingExpV2;

		[ReadOnlyUI]
		[SerializeField]
		private float m_lastFemeninity;

		[ReadOnlyUI]
		[SerializeField]
		private float m_lastModelingExpV2;

		[SerializeField]
		private float m_FemeninityAddOverride;

		public ModificableDeFloat modelingExpModificable => m_modelingExpModificable;

		public float femeninityWeight
		{
			get
			{
				m_lastFemeninity = Mathf.InverseLerp(0.5f, 2.5f, GetFemininityScore());
				return m_lastFemeninity;
			}
		}

		public float prom => femeninityWeight;

		public float adding => m_FemeninityAddOverride;

		public float modding => 1f;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = this.GetComponentEnRoot<FemaleChar>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			if (m_character.isMemoryLoaded || m_Personalidad.isStared)
			{
				throw new NotSupportedException("character debe cargarse al mismo tiempo");
			}
			m_character.charMemoryJustLoaded += CharMemoryJustLoaded;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
		}

		private void CharMemoryJustLoaded(Character obj)
		{
			m_defaultFemeninity += m_Personalidad.GetTraitScore(TraitHumano.gustoPorModelaje).GetWeigthDeScore();
			m_defaultFemeninity += m_Personalidad.GetTraitScore(TraitHumano.gustoPorModelajeHerotico).GetWeigthDeScore();
			m_defaultFemeninity += m_Personalidad.GetTraitScore(TraitHumano.gustoPorModelajeUnderwear).GetWeigthDeScore();
			m_defaultModelingExpV2 = m_defaultFemeninity / 3f;
		}

		public float GetDesiredComisionByPobrezaYAvaricia()
		{
			float num = 1f - m_Personalidad.GetTraitScore(TraitHumano.pobreza).GetWeigthDeScore();
			float weigthDeScore = m_Personalidad.GetTraitScore(TraitHumano.gustoPorDinero).GetWeigthDeScore();
			float t = num * 0.25f + weigthDeScore * 0.75f;
			float num2 = Mathf.Lerp(30f, 80f, t);
			float weigthDeScore2 = m_Personalidad.GetTraitScore(TraitHumano.gustoPorModelaje).GetWeigthDeScore();
			float weigthDeScore3 = m_Personalidad.GetTraitScore(TraitHumano.gustoPorModelajeUnderwear).GetWeigthDeScore();
			float weigthDeScore4 = m_Personalidad.GetTraitScore(TraitHumano.gustoPorModelajeHerotico).GetWeigthDeScore();
			float t2 = weigthDeScore2 * 0.2f + weigthDeScore3 * 0.3f + weigthDeScore4 * 0.5f;
			float num3 = MathfExtension.LerpConMedio(num2 * 0.875f, num2, num2 * 1.0625f, t2);
			float weigthDeScore5 = m_Personalidad.GetTraitScore(TraitHumano.inteligencia).GetWeigthDeScore();
			num2 = Mathf.Lerp(num3 * 0.875f, num3 * 1.0588235f, weigthDeScore5);
			return Mathf.RoundToInt(num2);
		}

		public float GetDesiredSalaryByPobrezaYAvaricia()
		{
			float num = 1f - m_Personalidad.GetTraitScore(TraitHumano.pobreza).GetWeigthDeScore();
			float weigthDeScore = m_Personalidad.GetTraitScore(TraitHumano.gustoPorDinero).GetWeigthDeScore();
			float t = num * 0.25f + weigthDeScore * 0.75f;
			float num2 = Mathf.Lerp(100f, 1000f, t);
			float weigthDeScore2 = m_Personalidad.GetTraitScore(TraitHumano.gustoPorModelaje).GetWeigthDeScore();
			float weigthDeScore3 = m_Personalidad.GetTraitScore(TraitHumano.gustoPorModelajeUnderwear).GetWeigthDeScore();
			float weigthDeScore4 = m_Personalidad.GetTraitScore(TraitHumano.gustoPorModelajeHerotico).GetWeigthDeScore();
			float t2 = weigthDeScore2 * 0.2f + weigthDeScore3 * 0.3f + weigthDeScore4 * 0.5f;
			float num3 = MathfExtension.LerpConMedio(num2 * 0.9f, num2, num2 * 1.1f, t2);
			float weigthDeScore5 = m_Personalidad.GetTraitScore(TraitHumano.inteligencia).GetWeigthDeScore();
			num2 = Mathf.Lerp(num3 * 0.9f, num3 * 1.090909f, weigthDeScore5);
			return Mathf.Round(num2 / 5f) * 5f;
		}

		public float GetDesiredComisionByGustosModelaje()
		{
			float weigthDeScore = m_Personalidad.GetTraitScore(TraitHumano.gustoPorModelaje).GetWeigthDeScore();
			float weigthDeScore2 = m_Personalidad.GetTraitScore(TraitHumano.gustoPorModelajeUnderwear).GetWeigthDeScore();
			float weigthDeScore3 = m_Personalidad.GetTraitScore(TraitHumano.gustoPorModelajeHerotico).GetWeigthDeScore();
			float t = weigthDeScore * 0.2f + weigthDeScore2 * 0.3f + weigthDeScore3 * 0.5f;
			float num = Mathf.Lerp(30f, 80f, t);
			float weigthDeScore4 = m_Personalidad.GetTraitScore(TraitHumano.gustoPorDinero).GetWeigthDeScore();
			float num2 = MathfExtension.LerpConMedio(num * 0.8888f, num, num * 1.125f, weigthDeScore4);
			float weigthDeScore5 = m_Personalidad.GetTraitScore(TraitHumano.pobreza).GetWeigthDeScore();
			float num3 = Mathf.Lerp(num2, num2 * 0.75f, weigthDeScore5);
			float weigthDeScore6 = m_Personalidad.GetTraitScore(TraitHumano.inteligencia).GetWeigthDeScore();
			return Mathf.RoundToInt(Mathf.Lerp(num3, num3 * 1.05555f, weigthDeScore6));
		}

		public float GetDesiredSalaryByGustosModelaje()
		{
			float weigthDeScore = m_Personalidad.GetTraitScore(TraitHumano.gustoPorModelaje).GetWeigthDeScore();
			float weigthDeScore2 = m_Personalidad.GetTraitScore(TraitHumano.gustoPorModelajeUnderwear).GetWeigthDeScore();
			float weigthDeScore3 = m_Personalidad.GetTraitScore(TraitHumano.gustoPorModelajeHerotico).GetWeigthDeScore();
			float t = weigthDeScore * 0.2f + weigthDeScore2 * 0.3f + weigthDeScore3 * 0.5f;
			float num = Mathf.Lerp(100f, 1000f, t);
			float weigthDeScore4 = m_Personalidad.GetTraitScore(TraitHumano.gustoPorDinero).GetWeigthDeScore();
			float num2 = MathfExtension.LerpConMedio(num * 0.8f, num, num * 1.25f, weigthDeScore4);
			float weigthDeScore5 = m_Personalidad.GetTraitScore(TraitHumano.pobreza).GetWeigthDeScore();
			float a = Mathf.Lerp(num2, num2 * 0.5f, weigthDeScore5);
			float weigthDeScore6 = m_Personalidad.GetTraitScore(TraitHumano.inteligencia).GetWeigthDeScore();
			return Mathf.Round(Mathf.Lerp(a, num2 * 1.2f, weigthDeScore6) / 5f) * 5f;
		}

		public static float ProbDeIrAOtraAgencia(float exp, float probabilidadOriginal)
		{
			return 1f - (1f - probabilidadOriginal) * Mathf.Pow(0.9f, exp);
		}

		public static float DescuentoDeSalarioPorExp(float exp, float salario)
		{
			float num = 0.35f * (1f - Mathf.Exp(-0.15f * exp));
			return salario * (1f - num);
		}

		public static float DescuentoDeComisionPorExp(float exp, float comision)
		{
			float num = 0.2f * (1f - Mathf.Exp(-0.1f * exp));
			return comision * (1f - num);
		}

		public float GetModelingExp()
		{
			m_lastModelingExpV2 = m_modelingExpModificable.ModificarValor(m_defaultModelingExpV2 + MemoriaDeSMAModelosFemeninas.TryGetModelingExpNotModified(GlobalSingletonV2<MemoriaJson>.instance, m_character.ID_Unico.ToString(), 0f));
			return m_lastModelingExpV2;
		}

		public float GetFemininityScore()
		{
			return m_modelingExpModificable.ModificarValor(m_defaultFemeninity + MemoriaDeSMAModelosFemeninas.TryGetModelingExpNotModified(GlobalSingletonV2<MemoriaJson>.instance, m_character.ID_Unico.ToString(), 0f));
		}

		public int GetModelingExpInt(int min = 0, int max = 2)
		{
			return Mathf.Clamp(Mathf.FloorToInt(GetModelingExp()), min, max);
		}
	}
}
