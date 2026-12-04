using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Calculadores.Abstracts;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Calculadores
{
	public class PlacerMalePorSelfToques : CalculadorDeCambioDeEmocionPorEstimulo
	{
		[Serializable]
		public class SimpleConfig
		{
			public float generacion = 25f;

			public RangeValueV2 intervaloDeGeneracion = new RangeValueV2(0.2f, 0.5f);

			public float promedioMod = 1f;

			public float modPorEncima = 1f;

			public float modPorDebajo;
		}

		[SerializeField]
		private TouchesEnFrameDeMain m_toques;

		[SerializeField]
		private SimpleConfig m_SimpleConfig = new SimpleConfig();

		[SerializeField]
		[ReadOnlyUI]
		private float m_generacionEnFrame;

		public override bool cambiosExisteEnFrame => m_generacionEnFrame > 0f;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_toques == null)
			{
				throw new ArgumentNullException("m_penetraciones", "m_penetraciones null reference.");
			}
		}

		protected override void Updating(float deltaTime)
		{
			m_generacionEnFrame = 0f;
		}

		protected override void DoUpdate(ref float generadoNoLimitado, ref float generadoLimitado, float deltaTime)
		{
			float total = base.emo.value.total;
			generadoNoLimitado = 0f;
			generadoLimitado = 0f;
			if (m_toques.frameTouchSelfDeParteEstimulante.Count <= 0)
			{
				return;
			}
			for (int i = 0; i < ParteQuePuedeEstimularHelper.partesQPuedenEstimularPorPrioridadDESC.Count; i++)
			{
				ParteQuePuedeEstimular parteQuePuedeEstimular = ParteQuePuedeEstimularHelper.partesQPuedenEstimularPorPrioridadDESC[i];
				if (m_toques.frameTouchSelfDeParteEstimulante.TryGetValue((0, (int)parteQuePuedeEstimular), out (EstimuloTactil, (EstimuloTactil, int)) value))
				{
					EstimuloTactil item = value.Item1;
					ParteDelCuerpoHumano parte = item.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed);
					float max = MaxEmocionPorParteEstimulante(parteQuePuedeEstimular) * MaxEmocionPorParteEstimulada(parte);
					float num = UmbralBasico.Calcular(item.velocidadRelativaEmuladaMaxima, deltaTime, UmbralBasico.TipoDeCambio.porSegundo, m_SimpleConfig.intervaloDeGeneracion, m_SimpleConfig.generacion, SpotBonuses.none, m_SimpleConfig.promedioMod, m_SimpleConfig.modPorEncima, m_SimpleConfig.modPorDebajo).estimulacionGeneradaEnFrame * ModPorParteEstimulante(parteQuePuedeEstimular) * ModPorParteEstimulada(parte);
					float num2 = Mathf.Clamp(Mathf.Clamp(total + generadoLimitado + num, 0f, max) - total, 0f, num);
					generadoNoLimitado += num;
					generadoLimitado += num2;
				}
			}
		}

		private float MaxEmocionPorParteEstimulante(ParteQuePuedeEstimular parte)
		{
			if (parte == ParteQuePuedeEstimular.pene)
			{
				return 999f;
			}
			return 0f;
		}

		private float MaxEmocionPorParteEstimulada(ParteDelCuerpoHumano parte)
		{
			if (parte == ParteDelCuerpoHumano.manos)
			{
				return 3f;
			}
			return 0f;
		}

		private float ModPorParteEstimulante(ParteQuePuedeEstimular parte)
		{
			if (parte == ParteQuePuedeEstimular.pene)
			{
				return 4f * Mathf.Lerp(1f, Singleton<ConfiguracionGeneralDeCheats>.instance.heroPenisPlacerGainMod, base.emo.value.mod.OutPow(2f));
			}
			return 0f;
		}

		private float ModPorParteEstimulada(ParteDelCuerpoHumano parte)
		{
			if (parte == ParteDelCuerpoHumano.manos)
			{
				return 1f;
			}
			return 0f;
		}
	}
}
